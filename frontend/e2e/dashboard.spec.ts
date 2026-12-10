import { expect, test, type APIRequestContext, type Page } from "@playwright/test";

import { API_URL } from "./constants";
import { createBudget, createCategory, createExpense, createIncome, type TestSession } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";

const SUMMARY_API = /\/api\/summary/;
const DECEMBER_2026 = "/?year=2026&month=12";
const EMPTY_MONTH = "/?year=2030&month=1";

type SummaryCategory = { categoryName: string; spent: number; budget: number | null; usedPercentage: number | null };

type Summary = { totalIncomes: number; totalExpenses: number; balance: number; categories: SummaryCategory[] };

function kpiCard(page: Page, label: "Ingresos" | "Gastos" | "Balance") {
  return page.getByRole("region", { name: label });
}

function categoryCard(page: Page) {
  return page.getByRole("region", { name: "Gasto por categoría" });
}

function categoryRow(page: Page, name: string) {
  return categoryCard(page).getByRole("listitem").filter({ hasText: name });
}

function formatMoney(amount: number) {
  return `$${amount.toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
}

async function fetchSummary(request: APIRequestContext, session: TestSession, year: number, month: number) {
  const response = await request.get(`${API_URL}/api/summary/${year}/${month}`, {
    headers: { Authorization: `Bearer ${session.token}` },
  });
  expect(response.ok()).toBe(true);
  return (await response.json()) as Summary;
}

async function seedCategory(
  request: APIRequestContext,
  session: TestSession,
  { name, spent, limit }: { name: string; spent: number; limit?: number },
) {
  const category = await createCategory(request, session, name);
  if (spent > 0) {
    await createExpense(request, session, { categoryId: category.id, amount: spent, date: "2026-12-08", description: name });
  }
  if (limit !== undefined) {
    await createBudget(request, session, { categoryId: category.id, year: 2026, month: 12, limitAmount: limit });
  }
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

test.describe("panel, gasto por categoria", () => {
  test("montos, limites y porcentajes son los del resumen de la API en su orden", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Comida", spent: 450, limit: 600 });
    await seedCategory(request, session, { name: "Transporte", spent: 900, limit: 1000 });
    await seedCategory(request, session, { name: "Hogar", spent: 120 });
    const { categories } = await fetchSummary(request, session, 2026, 12);
    expect(categories.map((category) => category.categoryName)).toEqual(["Transporte", "Comida", "Hogar"]);

    await page.goto(DECEMBER_2026);

    await expect(categoryCard(page)).toContainText("$1,470.00");
    await expect(categoryCard(page)).toContainText("en 3 categorías");
    await expect(categoryCard(page).getByRole("listitem")).toHaveCount(categories.length);
    for (const [index, category] of categories.entries()) {
      const row = categoryCard(page).getByRole("listitem").nth(index);
      await expect(row).toContainText(category.categoryName);
      await expect(row).toContainText(formatMoney(category.spent));
      if (category.budget !== null) {
        await expect(row).toContainText(`/ ${formatMoney(category.budget)}`);
        await expect(row).toContainText(`${Math.round(category.usedPercentage ?? 0)} %`);
      }
    }
    await expect(categoryRow(page, "Transporte").getByText("90 %")).toHaveClass(/text-warning/);
    await expect(categoryRow(page, "Comida").getByText("75 %")).not.toHaveClass(/text-warning|text-destructive/);
  });

  test("una categoria excedida se destaca en rojo", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Ocio", spent: 650, limit: 500 });

    await page.goto(DECEMBER_2026);

    const row = categoryRow(page, "Ocio");
    await expect(row).toContainText("$650.00 / $500.00");
    await expect(row.getByText("130 %")).toHaveClass(/text-destructive/);
  });

  test("una categoria sin presupuesto muestra sin limite", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Regalos", spent: 75 });

    await page.goto(DECEMBER_2026);

    const row = categoryRow(page, "Regalos");
    await expect(row).toContainText("$75.00");
    await expect(row).not.toContainText("/");
    await expect(row.getByText("Sin límite")).toBeVisible();
  });

  test("ver gastos lleva a la pagina de gastos", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Mascotas", spent: 60 });
    await page.goto(DECEMBER_2026);

    await categoryCard(page).getByRole("link", { name: "Ver gastos" }).click();

    await expect(page).toHaveURL(/\/expenses$/);
  });
});

function budgetTotalCard(page: Page) {
  return page.getByRole("region", { name: "Presupuesto total" });
}

function budgetStat(page: Page, label: "Gastado" | "Límite" | "Disponible") {
  return budgetTotalCard(page)
    .locator("dl > div")
    .filter({ has: page.getByText(label, { exact: true }) })
    .locator("dd");
}

test.describe("panel, presupuesto total", () => {
  test("suma los limites y lo gastado de las categorias con presupuesto", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Comida", spent: 450, limit: 600 });
    await seedCategory(request, session, { name: "Transporte", spent: 900, limit: 1000 });
    await seedCategory(request, session, { name: "Hogar", spent: 120 });
    const { categories } = await fetchSummary(request, session, 2026, 12);
    const budgeted = categories.filter((category) => category.budget !== null);
    const limit = budgeted.reduce((total, category) => total + (category.budget ?? 0), 0);
    const spent = budgeted.reduce((total, category) => total + category.spent, 0);
    expect({ limit, spent }).toEqual({ limit: 1600, spent: 1350 });

    await page.goto(DECEMBER_2026);

    await expect(budgetStat(page, "Gastado")).toHaveText(formatMoney(spent));
    await expect(budgetStat(page, "Límite")).toHaveText(formatMoney(limit));
    await expect(budgetStat(page, "Disponible")).toHaveText(formatMoney(limit - spent));
    await expect(budgetStat(page, "Disponible")).toHaveClass(/text-positive/);
    await expect(budgetTotalCard(page)).toContainText(`${Math.round((spent / limit) * 100)} %`);
    await expect(budgetTotalCard(page)).toContainText("usado");
  });

  test("un disponible negativo se muestra en rojo", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Ocio", spent: 650, limit: 500 });

    await page.goto(DECEMBER_2026);

    await expect(budgetStat(page, "Disponible")).toHaveText("−$150.00");
    await expect(budgetStat(page, "Disponible")).toHaveClass(/text-destructive/);
    await expect(budgetTotalCard(page)).toContainText("130 %");
  });

  test("lista las categorias excedidas con su exceso", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Ocio", spent: 650, limit: 500 });
    await seedCategory(request, session, { name: "Cine", spent: 300, limit: 200 });
    await seedCategory(request, session, { name: "Comida", spent: 100, limit: 400 });

    await page.goto(DECEMBER_2026);

    const overCard = page.getByRole("region", { name: "2 categorías excedidas" });
    await expect(overCard).toContainText("Pasaron su límite de diciembre");
    await expect(overCard.getByRole("listitem")).toHaveCount(2);
    await expect(overCard.getByRole("listitem").filter({ hasText: "Ocio" })).toContainText("+$150.00");
    await expect(overCard.getByRole("listitem").filter({ hasText: "Cine" })).toContainText("+$100.00");
    await expect(overCard).not.toContainText("Comida");

    await overCard.getByRole("link", { name: "Ver presupuestos" }).click();

    await expect(page).toHaveURL(/\/budgets\?year=2026&month=12$/);
  });

  test("una sola categoria excedida se nombra en singular", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Ropa", spent: 210, limit: 200 });

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("region", { name: "1 categoría excedida" })).toContainText("+$10.00");
  });

  test("sin categorias sobre su limite muestra todo en orden", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Salud", spent: 400, limit: 400 });

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("region", { name: "Todo en orden" })).toContainText(
      "Ninguna categoría pasó su límite este mes.",
    );
    await expect(page.getByText(/excedidas?$/)).toHaveCount(0);
  });

  test("sin presupuestos en el mes invita a crear uno", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedCategory(request, session, { name: "Libros", spent: 90 });

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "Sin presupuestos este mes" })).toBeVisible();
    await expect(budgetTotalCard(page)).toHaveCount(0);

    await page.getByRole("link", { name: "Crear presupuesto" }).click();

    await expect(page).toHaveURL(/\/budgets\?year=2026&month=12$/);
  });
});

async function expectNoHorizontalOverflow(page: Page) {
  const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
  expect(overflow).toBeLessThanOrEqual(0);
}

test.describe("panel, mes sin movimientos", () => {
  test("un usuario nuevo ve el mes vacio con los totales en cero", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "Todavía no hay movimientos en diciembre" })).toBeVisible();
    await expect(kpiCard(page, "Ingresos")).toContainText("$0.00");
    await expect(kpiCard(page, "Gastos")).toContainText("$0.00");
    await expect(kpiCard(page, "Balance")).toContainText("$0.00");
    await expect(categoryCard(page)).toHaveCount(0);
    await expect(page.getByRole("heading", { name: "Sin presupuestos este mes" })).toHaveCount(0);
  });

  test("registrar ingreso lleva a la pagina de ingresos", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto(DECEMBER_2026);

    await page.getByRole("link", { name: "Registrar ingreso" }).click();

    await expect(page).toHaveURL(/\/incomes$/);
  });

  test("registrar gasto lleva a la pagina de gastos", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto(DECEMBER_2026);

    await page.getByRole("link", { name: "Registrar gasto" }).click();

    await expect(page).toHaveURL(/\/expenses$/);
  });
});

test.describe("panel, movil", () => {
  test.use({ viewport: { width: 375, height: 812 } });

  test("con datos muestra selector, tarjetas y barras sin desborde horizontal", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createIncome(request, session, { amount: 3000, date: "2026-12-01", source: "Salario" });
    await seedCategory(request, session, { name: "Alimentación", spent: 900, limit: 600 });
    await seedCategory(request, session, { name: "Transporte", spent: 300 });

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("button", { name: "Mes anterior" })).toBeVisible();
    await expect(page.getByRole("button", { name: "Mes siguiente" })).toBeVisible();
    for (const label of ["Ingresos", "Gastos", "Balance"] as const) await expect(kpiCard(page, label)).toBeVisible();
    await expect(categoryCard(page)).toBeVisible();
    await expect(categoryCard(page).locator("[aria-hidden] > i")).toHaveCount(2);
    await expect(categoryRow(page, "Alimentación").locator("[aria-hidden] > div")).toBeVisible();
    await expect(categoryRow(page, "Transporte").locator("[aria-hidden] > div")).toBeVisible();
    await expect(budgetTotalCard(page)).toBeVisible();
    await expect(page.getByRole("region", { name: "1 categoría excedida" })).toBeVisible();
    await expectNoHorizontalOverflow(page);
  });

  test("el mes vacio muestra sus acciones sin desborde horizontal", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "Todavía no hay movimientos en diciembre" })).toBeVisible();
    await expect(page.getByRole("link", { name: "Registrar ingreso" })).toBeVisible();
    await expect(page.getByRole("link", { name: "Registrar gasto" })).toBeVisible();
    await expectNoHorizontalOverflow(page);
  });
});
