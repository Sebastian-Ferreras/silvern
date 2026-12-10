import { expect, test } from "@playwright/test";

import { createCategory, createExpense, loginUser } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";
import { registerUser } from "./fixtures/users";

const CATEGORIES_API = /\/api\/categories/;

test.describe("categorias, lista", () => {
  test("sin categorias muestra el estado vacio", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto("/categories");

    await expect(page.getByRole("heading", { name: "Categorías", level: 1 })).toBeVisible();
    await expect(page.getByRole("heading", { name: "Crea tu primera categoría" })).toBeVisible();
    await expect(page.getByRole("article")).toHaveCount(0);
  });

  test("con datos muestra los mosaicos ordenados por nombre", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const housing = await createCategory(request, session, "Vivienda");
    await createCategory(request, session, "Transporte");
    await createCategory(request, session, "Alimentos");
    await createExpense(request, session, {
      categoryId: housing.id,
      amount: 1200,
      date: "2026-12-01",
      description: "Alquiler",
    });

    await page.goto("/categories");

    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Alimentos", "Transporte", "Vivienda"]);
    await expect(page.getByText("Cómo funcionan")).toBeVisible();
  });

  test("con la API caida muestra el error y reintentar recupera la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Salud");
    await page.route(CATEGORIES_API, (route) => route.abort());

    await page.goto("/categories");

    await expect(page.getByRole("heading", { name: "No pudimos cargar tus categorías" })).toBeVisible();

    await page.unroute(CATEGORIES_API);
    await page.getByRole("button", { name: "Reintentar" }).click();

    await expect(page.getByRole("article").getByRole("heading", { name: "Salud" })).toBeVisible();
    await expect(page.getByRole("heading", { name: "No pudimos cargar tus categorías" })).toHaveCount(0);
  });

  test("un usuario no ve las categorias de otro", async ({ page, request }) => {
    const other = await loginUser(request, await registerUser(request));
    await createCategory(request, other, "Ajena");
    const own = await signInNewUser(page, request);
    await createCategory(request, own, "Propia");

    await page.goto("/categories");

    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Propia"]);
  });
});
