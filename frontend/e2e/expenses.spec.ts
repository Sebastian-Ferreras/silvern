import { expect, test, type APIRequestContext, type Page } from "@playwright/test";

import { createCategory, createExpense, type TestSession } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";

const EXPENSES_API = /\/api\/expenses/;
const PAGE_SIZE = 10;
const TOTAL_EXPENSES = PAGE_SIZE + 1;

test.describe("gastos, lista", () => {
  test("cada fila muestra fecha, descripcion, categoria, metodo y monto", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    await createExpense(request, session, {
      categoryId: food.id,
      amount: 2340,
      date: "2026-12-08",
      description: "Supermercado",
      paymentMethod: "Card",
    });

    await page.goto("/expenses");

    await expect(page.getByRole("heading", { name: "Gastos", level: 1 })).toBeVisible();
    const row = page.getByRole("row").filter({ hasText: "Supermercado" });
    await expect(row).toContainText("08 dic");
    await expect(row).toContainText("Tarjeta");
    await expect(row).toContainText("Alimentación");
    await expect(row).toContainText("−$2,340.00");
    await expect(page.getByText("Mostrando 1–1 de 1")).toBeVisible();
  });

  test("con 11 gastos la segunda pagina muestra el ultimo", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Varios");
    for (let day = 1; day <= TOTAL_EXPENSES; day++) {
      await createExpense(request, session, {
        categoryId: category.id,
        amount: 100 + day,
        date: `2026-12-${String(day).padStart(2, "0")}`,
        description: `Gasto ${day}`,
      });
    }

    await page.goto("/expenses");

    await expect(page.getByRole("row").filter({ hasText: "Gasto" })).toHaveCount(PAGE_SIZE);
    await expect(page.getByText("Mostrando 1–10 de 11")).toBeVisible();

    await page.getByRole("button", { name: "Página 2" }).click();

    await expect(page.getByText("Mostrando 11–11 de 11")).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Gasto" })).toHaveCount(1);
    await expect(page.getByRole("row").filter({ hasText: "Gasto 1" })).toContainText("01 dic");
    await expect(page.getByRole("button", { name: "Página siguiente" })).toBeDisabled();
  });

  test("sin gastos muestra el estado vacio", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto("/expenses");

    await expect(page.getByRole("heading", { name: "Todavía no registras gastos" })).toBeVisible();
  });

  test("con la API caida muestra el error y reintentar recupera la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Salud");
    await createExpense(request, session, {
      categoryId: category.id,
      amount: 1200,
      date: "2026-12-03",
      description: "Farmacia",
    });
    await page.route(EXPENSES_API, (route) => route.abort());

    await page.goto("/expenses");

    await expect(page.getByRole("heading", { name: "No pudimos cargar tus gastos" })).toBeVisible();

    await page.unroute(EXPENSES_API);
    await page.getByRole("button", { name: "Reintentar" }).click();

    await expect(page.getByRole("row").filter({ hasText: "Farmacia" })).toBeVisible();
  });
});

async function seedFilterData(page: Page, request: APIRequestContext) {
  const session: TestSession = await signInNewUser(page, request);
  const food = await createCategory(request, session, "Alimentación");
  const transport = await createCategory(request, session, "Transporte");
  await createExpense(request, session, {
    categoryId: food.id,
    amount: 2340,
    date: "2026-12-01",
    description: "Supermercado",
    paymentMethod: "Card",
  });
  await createExpense(request, session, {
    categoryId: food.id,
    amount: 420,
    date: "2026-12-10",
    description: "Almuerzo",
    paymentMethod: "Cash",
  });
  await createExpense(request, session, {
    categoryId: transport.id,
    amount: 1500,
    date: "2026-12-20",
    description: "Gasolina",
    paymentMethod: "Cash",
  });
  return { food, transport };
}

function expenseRows(page: Page) {
  return page.getByRole("row").filter({ hasText: /Supermercado|Almuerzo|Gasolina/ });
}

async function pickOption(page: Page, selectName: string, optionName: string) {
  await page.getByRole("combobox", { name: selectName }).click();
  await page.getByRole("option", { name: optionName }).click();
}

test.describe("gastos, filtros", () => {
  test("desde y hasta limitan la lista por fecha", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");
    await expect(expenseRows(page)).toHaveCount(3);

    await page.getByLabel("Desde").fill("2026-12-05");
    await expect(expenseRows(page)).toHaveCount(2);

    await page.getByLabel("Hasta").fill("2026-12-15");
    await expect(expenseRows(page)).toHaveCount(1);
    await expect(expenseRows(page)).toContainText("Almuerzo");
    await expect(page).toHaveURL(/from=2026-12-05&to=2026-12-15/);
    await expect(page.getByText("2 filtros activos")).toBeVisible();
  });

  test("categoria y metodo filtran solos y combinados", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");

    await pickOption(page, "Categoría", "Alimentación");
    await expect(expenseRows(page)).toHaveCount(2);
    await expect(page.getByText("1 filtro activo")).toBeVisible();

    await pickOption(page, "Método de pago", "Efectivo");
    await expect(expenseRows(page)).toHaveCount(1);
    await expect(expenseRows(page)).toContainText("Almuerzo");
    await expect(page.getByText("2 filtros activos")).toBeVisible();

    await pickOption(page, "Categoría", "Todas");
    await expect(expenseRows(page)).toHaveCount(2);
    await expect(page.getByText("1 filtro activo")).toBeVisible();
  });

  test("limpiar filtros restaura la lista completa", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");
    await pickOption(page, "Método de pago", "Tarjeta");
    await expect(expenseRows(page)).toHaveCount(1);

    await page.getByRole("button", { name: "Limpiar filtros" }).click();

    await expect(expenseRows(page)).toHaveCount(3);
    await expect(page).not.toHaveURL(/method=/);
    await expect(page.getByText(/filtros? activos?/)).toHaveCount(0);
  });

  test("un rango invertido muestra su error sin llamar a la API", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");
    await page.getByLabel("Desde").fill("2026-12-20");
    await expect(expenseRows(page)).toHaveCount(1);

    let expenseRequests = 0;
    await page.route(EXPENSES_API, (route) => {
      expenseRequests++;
      return route.continue();
    });
    await page.getByLabel("Hasta").fill("2026-12-01");

    await expect(page.getByText("La fecha inicial no puede ser posterior a la fecha final", { exact: true })).toBeVisible();
    await expect(page.getByRole("heading", { name: "Revisa el rango de fechas" })).toBeVisible();
    expect(expenseRequests).toBe(0);
  });

  test("sin resultados muestra el aviso y limpiar recupera la lista", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");

    await pickOption(page, "Categoría", "Transporte");
    await pickOption(page, "Método de pago", "Tarjeta");

    await expect(page.getByRole("heading", { name: "Ningún gasto coincide con los filtros" })).toBeVisible();

    await page.getByRole("main").getByRole("button", { name: "Limpiar filtros" }).last().click();

    await expect(expenseRows(page)).toHaveCount(3);
  });

  test("ver sus gastos desde una categoria bloqueada llega filtrado", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/categories");

    await page.getByRole("button", { name: "Eliminar Transporte" }).click();
    await page.getByRole("dialog", { name: "¿Eliminar «Transporte»?" }).getByRole("button", { name: "Eliminar categoría" }).click();
    await page.getByRole("dialog", { name: "No puedes eliminar «Transporte»" }).getByRole("link", { name: "Ver sus gastos" }).click();

    await expect(page).toHaveURL(/\/expenses\?category=\d+/);
    await expect(expenseRows(page)).toHaveCount(1);
    await expect(expenseRows(page)).toContainText("Gasolina");
  });
});
