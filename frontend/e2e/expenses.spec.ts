import { expect, test } from "@playwright/test";

import { createCategory, createExpense } from "./fixtures/api";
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
