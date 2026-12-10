import { expect, test, type APIRequestContext, type Page } from "@playwright/test";

import { createIncome } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";

const INCOMES_API = /\/api\/incomes/;
const PAGE_SIZE = 10;
const TOTAL_INCOMES = PAGE_SIZE + 1;

test.describe("ingresos, lista", () => {
  test("cada fila muestra fecha, descripcion, fuente y monto", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createIncome(request, session, {
      amount: 8500,
      date: "2026-12-05",
      source: "Freelance",
      description: "Diseño de logo",
    });
    await createIncome(request, session, { amount: 1750, date: "2026-10-20", source: "Reembolso" });

    await page.goto("/incomes");

    await expect(page.getByRole("heading", { name: "Ingresos", level: 1 })).toBeVisible();
    const row = page.getByRole("row").filter({ hasText: "Diseño de logo" });
    await expect(row).toContainText("05 dic");
    await expect(row).toContainText("Freelance");
    await expect(row).toContainText("+$8,500.00");
    const withoutDescription = page.getByRole("row").filter({ hasText: "Reembolso" });
    await expect(withoutDescription).toContainText("Sin descripción");
    await expect(withoutDescription).toContainText("20 oct");
    await expect(page.getByText("Mostrando 1–2 de 2")).toBeVisible();
  });

  test("con 11 ingresos la segunda pagina muestra el ultimo", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    for (let day = 1; day <= TOTAL_INCOMES; day++) {
      await createIncome(request, session, {
        amount: 1000 + day,
        date: `2026-12-${String(day).padStart(2, "0")}`,
        source: "Salario",
        description: `Ingreso ${day}`,
      });
    }

    await page.goto("/incomes");

    await expect(page.getByRole("row").filter({ hasText: "Ingreso" })).toHaveCount(PAGE_SIZE);
    await expect(page.getByText("Mostrando 1–10 de 11")).toBeVisible();

    await page.getByRole("button", { name: "Página 2" }).click();

    await expect(page.getByText("Mostrando 11–11 de 11")).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Ingreso" })).toHaveCount(1);
    await expect(page.getByRole("row").filter({ hasText: "Ingreso 1" })).toContainText("01 dic");
    await expect(page.getByRole("button", { name: "Página siguiente" })).toBeDisabled();
  });

  test("sin ingresos muestra el estado vacio", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto("/incomes");

    await expect(page.getByRole("heading", { name: "Todavía no registras ingresos" })).toBeVisible();
  });

  test("con la API caida muestra el error y reintentar recupera la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createIncome(request, session, {
      amount: 52000,
      date: "2026-12-01",
      source: "Salario",
      description: "Pago de diciembre",
    });
    await page.route(INCOMES_API, (route) => route.abort());

    await page.goto("/incomes");

    await expect(page.getByRole("heading", { name: "No pudimos cargar tus ingresos" })).toBeVisible();

    await page.unroute(INCOMES_API);
    await page.getByRole("button", { name: "Reintentar" }).click();

    await expect(page.getByRole("row").filter({ hasText: "Pago de diciembre" })).toBeVisible();
  });
});

async function seedFilterData(page: Page, request: APIRequestContext) {
  const session = await signInNewUser(page, request);
  await createIncome(request, session, { amount: 52000, date: "2026-12-01", source: "Salario", description: "Pago de diciembre" });
  await createIncome(request, session, { amount: 8500, date: "2026-12-10", source: "Freelance", description: "Diseño de logo" });
  await createIncome(request, session, { amount: 6000, date: "2026-12-20", source: "Venta", description: "Bicicleta usada" });
}

function incomeRows(page: Page) {
  return page.getByRole("row").filter({ hasText: /Pago de diciembre|Diseño de logo|Bicicleta usada/ });
}

test.describe("ingresos, filtros", () => {
  test("desde y hasta incluyen los ingresos de sus extremos", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes");
    await expect(incomeRows(page)).toHaveCount(3);

    await page.getByLabel("Desde").fill("2026-12-10");
    await expect(incomeRows(page)).toHaveCount(2);

    await page.getByLabel("Hasta").fill("2026-12-20");
    await expect(incomeRows(page)).toHaveCount(2);
    await expect(page.getByRole("row").filter({ hasText: "Diseño de logo" })).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Bicicleta usada" })).toBeVisible();
    await expect(page).toHaveURL(/from=2026-12-10&to=2026-12-20/);
    await expect(page.getByText("2 filtros activos")).toBeVisible();

    await page.getByLabel("Hasta").fill("2026-12-10");
    await expect(incomeRows(page)).toHaveCount(1);
    await expect(incomeRows(page)).toContainText("Diseño de logo");
  });

  test("limpiar filtros restaura la lista completa", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes?from=2026-12-15");
    await expect(incomeRows(page)).toHaveCount(1);
    await expect(page.getByText("1 filtro activo")).toBeVisible();

    await page.getByRole("button", { name: "Limpiar filtros" }).click();

    await expect(incomeRows(page)).toHaveCount(3);
    await expect(page).not.toHaveURL(/from=/);
    await expect(page.getByText(/filtros? activos?/)).toHaveCount(0);
  });

  test("un rango invertido muestra su error sin llamar a la API", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes");
    await page.getByLabel("Desde").fill("2026-12-20");
    await expect(incomeRows(page)).toHaveCount(1);

    let incomeRequests = 0;
    await page.route(INCOMES_API, (route) => {
      incomeRequests++;
      return route.continue();
    });
    await page.getByLabel("Hasta").fill("2026-12-01");

    await expect(page.getByText("La fecha inicial no puede ser posterior a la fecha final", { exact: true })).toBeVisible();
    await expect(page.getByRole("heading", { name: "Revisa el rango de fechas" })).toBeVisible();
    expect(incomeRequests).toBe(0);
  });

  test("sin resultados muestra el aviso y limpiar recupera la lista", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes?from=2026-01-01&to=2026-01-31");

    await expect(page.getByRole("heading", { name: "No hay ingresos en ese rango" })).toBeVisible();

    await page.getByRole("main").getByRole("button", { name: "Limpiar filtros" }).last().click();

    await expect(incomeRows(page)).toHaveCount(3);
  });
});
