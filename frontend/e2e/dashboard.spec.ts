import { expect, test, type APIRequestContext, type Page } from "@playwright/test";

import { API_URL } from "./constants";
import { createCategory, createExpense, createIncome, type TestSession } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";

const SUMMARY_API = /\/api\/summary/;
const DECEMBER_2026 = "/?year=2026&month=12";
const EMPTY_MONTH = "/?year=2030&month=1";

function kpiCard(page: Page, label: "Ingresos" | "Gastos" | "Balance") {
  return page.getByRole("region", { name: label });
}

async function fetchSummary(request: APIRequestContext, session: TestSession, year: number, month: number) {
  const response = await request.get(`${API_URL}/api/summary/${year}/${month}`, {
    headers: { Authorization: `Bearer ${session.token}` },
  });
  expect(response.ok()).toBe(true);
  return (await response.json()) as { totalIncomes: number; totalExpenses: number; balance: number };
}

async function seedMonth(
  request: APIRequestContext,
  session: TestSession,
  { date, incomes, expenses }: { date: string; incomes: number[]; expenses: number[] },
) {
  const category = await createCategory(request, session, `Varios ${date}`);
  for (const amount of incomes) await createIncome(request, session, { amount, date, source: "Salario" });
  for (const amount of expenses) {
    await createExpense(request, session, { categoryId: category.id, amount, date, description: "Compra" });
  }
}

test.describe("panel, totales del mes", () => {
  test("ingresos, gastos y balance son los del resumen de la API", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedMonth(request, session, { date: "2026-12-05", incomes: [3000, 2000], expenses: [1200, 300] });
    await seedMonth(request, session, { date: "2026-11-30", incomes: [900], expenses: [999] });
    const summary = await fetchSummary(request, session, 2026, 12);
    expect(summary).toMatchObject({ totalIncomes: 5000, totalExpenses: 1500, balance: 3500 });

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "Resumen del mes", level: 1 })).toBeVisible();
    await expect(kpiCard(page, "Ingresos")).toContainText("$5,000.00");
    await expect(kpiCard(page, "Gastos")).toContainText("$1,500.00");
    await expect(kpiCard(page, "Balance")).toContainText("+$3,500.00");
  });

  test("un balance positivo muestra el porcentaje de ingresos que queda libre", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedMonth(request, session, { date: "2026-12-10", incomes: [4000], expenses: [1000] });

    await page.goto(DECEMBER_2026);

    const balance = kpiCard(page, "Balance");
    await expect(balance.getByText("+$3,000.00")).toHaveClass(/text-positive/);
    await expect(balance.getByText("75.0 %")).toBeVisible();
    await expect(balance).toContainText("de tus ingresos queda libre");
  });

  test("un balance negativo se muestra en rojo con su aviso", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedMonth(request, session, { date: "2026-12-10", incomes: [1000], expenses: [1500] });

    await page.goto(DECEMBER_2026);

    const balance = kpiCard(page, "Balance");
    await expect(balance.getByText("−$500.00")).toHaveClass(/text-destructive/);
    await expect(balance.getByText("Gastaste más de lo que entró")).toBeVisible();
    await expect(balance).not.toContainText("queda libre");
  });

  test("un mes sin ingresos muestra los totales en cero y lo indica", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto(EMPTY_MONTH);

    await expect(kpiCard(page, "Ingresos")).toContainText("$0.00");
    await expect(kpiCard(page, "Gastos")).toContainText("$0.00");
    await expect(kpiCard(page, "Balance")).toContainText("$0.00");
    await expect(kpiCard(page, "Balance").getByText("Sin ingresos este mes")).toBeVisible();
  });

  test("las flechas cambian el mes en la URL y sus totales", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedMonth(request, session, { date: "2026-12-15", incomes: [2500], expenses: [400] });
    await seedMonth(request, session, { date: "2026-11-15", incomes: [1800], expenses: [700] });

    await page.goto(DECEMBER_2026);
    await expect(kpiCard(page, "Ingresos")).toContainText("$2,500.00");

    await page.getByRole("button", { name: "Mes anterior" }).click();

    await expect(page).toHaveURL(/\/\?year=2026&month=11$/);
    await expect(page.getByText("Noviembre 2026")).toBeVisible();
    await expect(kpiCard(page, "Ingresos")).toContainText("$1,800.00");
    await expect(kpiCard(page, "Gastos")).toContainText("$700.00");

    await page.getByRole("button", { name: "Mes siguiente" }).click();

    await expect(page).toHaveURL(/\/\?year=2026&month=12$/);
    await expect(kpiCard(page, "Gastos")).toContainText("$400.00");
  });

  test("con la API caida muestra el error y reintentar recupera los totales", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedMonth(request, session, { date: "2026-12-01", incomes: [1200], expenses: [200] });
    await page.route(SUMMARY_API, (route) => route.abort());

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "No pudimos cargar el resumen del mes" })).toBeVisible();
    await expect(kpiCard(page, "Ingresos")).toHaveCount(0);

    await page.unroute(SUMMARY_API);
    await page.getByRole("button", { name: "Reintentar" }).click();

    await expect(kpiCard(page, "Ingresos")).toContainText("$1,200.00");
    await expect(page.getByRole("heading", { name: "No pudimos cargar el resumen del mes" })).toHaveCount(0);
  });
});

test.describe("panel, conteos del mes", () => {
  test("cuenta solo los movimientos del mes y no el dia 1 del siguiente", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedMonth(request, session, { date: "2026-12-01", incomes: [100], expenses: [10, 20] });
    await seedMonth(request, session, { date: "2026-12-31", incomes: [200], expenses: [30] });
    await seedMonth(request, session, { date: "2027-01-01", incomes: [300], expenses: [40] });
    await seedMonth(request, session, { date: "2026-11-30", incomes: [400], expenses: [50] });

    await page.goto(DECEMBER_2026);

    await expect(kpiCard(page, "Ingresos")).toContainText("2 ingresos registrados");
    await expect(kpiCard(page, "Gastos")).toContainText("3 gastos registrados");
  });

  test("un solo movimiento se cuenta en singular", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedMonth(request, session, { date: "2026-12-20", incomes: [800], expenses: [80] });

    await page.goto(DECEMBER_2026);

    await expect(kpiCard(page, "Ingresos")).toContainText("1 ingreso registrado");
    await expect(kpiCard(page, "Gastos")).toContainText("1 gasto registrado");
  });

  test("nuevo ingreso lleva a la pagina de ingresos", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto(DECEMBER_2026);

    await kpiCard(page, "Ingresos").getByRole("link", { name: "Nuevo ingreso" }).click();

    await expect(page).toHaveURL(/\/incomes$/);
  });

  test("nuevo gasto lleva a la pagina de gastos", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto(DECEMBER_2026);

    await kpiCard(page, "Gastos").getByRole("link", { name: "Nuevo gasto" }).click();

    await expect(page).toHaveURL(/\/expenses$/);
  });
});
