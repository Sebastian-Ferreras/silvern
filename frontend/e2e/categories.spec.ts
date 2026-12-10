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

test.describe("categorias, formulario", () => {
  test("crear una categoria la agrega a la lista y avisa", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto("/categories");

    await page.getByRole("button", { name: "Nueva categoría" }).first().click();
    const dialog = page.getByRole("dialog", { name: "Nueva categoría" });
    await dialog.getByLabel("Nombre").fill("Mascotas");
    await dialog.getByRole("button", { name: "Guardar categoría" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Mascotas"]);
    await expect(page.getByText("Categoría creada")).toBeVisible();
    await expect(page.getByText("Ya puedes usar «Mascotas» en tus gastos")).toBeVisible();
  });

  test("nombre vacio se rechaza antes de enviar", async ({ page, request }) => {
    await signInNewUser(page, request);
    let sent = false;
    await page.route(CATEGORIES_API, (route) => {
      if (route.request().method() === "POST") sent = true;
      return route.continue();
    });
    await page.goto("/categories");

    await page.getByRole("button", { name: "Nueva categoría" }).first().click();
    const dialog = page.getByRole("dialog", { name: "Nueva categoría" });
    await dialog.getByRole("button", { name: "Guardar categoría" }).click();

    await expect(dialog.getByText("El nombre es obligatorio")).toBeVisible();
    expect(sent).toBe(false);
  });

  test("nombre repetido muestra el error de la API junto al campo", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Transporte");
    await page.goto("/categories");

    await page.getByRole("button", { name: "Nueva categoría" }).first().click();
    const dialog = page.getByRole("dialog", { name: "Nueva categoría" });
    await dialog.getByLabel("Nombre").fill("Transporte");
    await dialog.getByRole("button", { name: "Guardar categoría" }).click();

    await expect(dialog.getByText("Ya existe una categoría con ese nombre")).toBeVisible();
    await expect(dialog.getByLabel("Nombre")).toHaveAttribute("aria-invalid", "true");
    await expect(dialog).toBeVisible();
  });

  test("editar una categoria cambia su nombre", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Servicios");
    await page.goto("/categories");

    await page.getByRole("button", { name: "Editar Servicios" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar categoría" });
    await expect(dialog.getByLabel("Nombre")).toHaveValue("Servicios");
    await dialog.getByLabel("Nombre").fill("Servicios del hogar");
    await dialog.getByRole("button", { name: "Guardar categoría" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Servicios del hogar"]);
    await expect(page.getByText("Categoría actualizada")).toBeVisible();
  });

  test("reabrir nueva categoria tras crear o cancelar muestra el campo vacio", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto("/categories");
    const newButton = page.getByRole("button", { name: "Nueva categoría" }).first();
    const dialog = page.getByRole("dialog", { name: "Nueva categoría" });

    await newButton.click();
    await dialog.getByLabel("Nombre").fill("Mascotas");
    await dialog.getByRole("button", { name: "Guardar categoría" }).click();
    await expect(dialog).toHaveCount(0);

    await newButton.click();
    await expect(dialog.getByLabel("Nombre")).toHaveValue("");
    await dialog.getByLabel("Nombre").fill("Borrador");
    await dialog.getByRole("button", { name: "Cancelar" }).click();
    await expect(dialog).toHaveCount(0);

    await newButton.click();
    await expect(dialog.getByLabel("Nombre")).toHaveValue("");
  });

  test("cancelar una edicion y reabrir muestra el nombre guardado", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Servicios");
    await page.goto("/categories");
    const dialog = page.getByRole("dialog", { name: "Editar categoría" });

    await page.getByRole("button", { name: "Editar Servicios" }).click();
    await dialog.getByLabel("Nombre").fill("Cambio sin guardar");
    await dialog.getByRole("button", { name: "Cancelar" }).click();
    await expect(dialog).toHaveCount(0);

    await page.getByRole("button", { name: "Editar Servicios" }).click();
    await expect(dialog.getByLabel("Nombre")).toHaveValue("Servicios");
  });
});

test.describe("categorias, eliminar", () => {
  test("confirmar elimina la categoria y avisa", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Educación");
    await createCategory(request, session, "Ocio");
    await page.goto("/categories");

    await page.getByRole("button", { name: "Eliminar Educación" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar «Educación»?" });
    await dialog.getByRole("button", { name: "Eliminar categoría" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Ocio"]);
    await expect(page.getByText("Categoría eliminada")).toBeVisible();
  });

  test("cancelar conserva la categoria", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Salud");
    await page.goto("/categories");

    await page.getByRole("button", { name: "Eliminar Salud" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar «Salud»?" });
    await dialog.getByRole("button", { name: "Cancelar" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Salud"]);
  });

  test("una categoria con gastos muestra el motivo y no se elimina", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const housing = await createCategory(request, session, "Vivienda");
    await createExpense(request, session, {
      categoryId: housing.id,
      amount: 1200,
      date: "2026-12-01",
      description: "Alquiler",
    });
    await page.goto("/categories");

    await page.getByRole("button", { name: "Eliminar Vivienda" }).click();
    await page.getByRole("dialog", { name: "¿Eliminar «Vivienda»?" }).getByRole("button", { name: "Eliminar categoría" }).click();

    const blocked = page.getByRole("dialog", { name: "No puedes eliminar «Vivienda»" });
    await expect(blocked).toBeVisible();
    await blocked.getByRole("button", { name: "Entendido" }).click();

    await expect(blocked).toHaveCount(0);
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Vivienda"]);
  });
});

// El mosaico mide el mes en curso, por eso las fechas se calculan en vez de fijarlas
function dayOfCurrentMonth(day: number): string {
  const today = new Date();
  const month = String(today.getMonth() + 1).padStart(2, "0");
  return `${today.getFullYear()}-${month}-${String(day).padStart(2, "0")}`;
}

test.describe("categorias, gasto del mes", () => {
  test("con gastos del mes muestra conteo, monto y porcentaje", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentos");
    const transport = await createCategory(request, session, "Transporte");
    await createExpense(request, session, { categoryId: food.id, amount: 100, date: dayOfCurrentMonth(1), description: "Almuerzo" });
    await createExpense(request, session, { categoryId: food.id, amount: 200, date: dayOfCurrentMonth(2), description: "Cena" });
    await createExpense(request, session, { categoryId: transport.id, amount: 100, date: dayOfCurrentMonth(3), description: "Taxi" });

    await page.goto("/categories");

    const foodTile = page.getByRole("article").filter({ has: page.getByRole("heading", { name: "Alimentos" }) });
    await expect(foodTile.getByText("2 gastos")).toBeVisible();
    await expect(foodTile.getByText("$300.00")).toBeVisible();
    await expect(foodTile.getByText("75 %")).toBeVisible();

    const transportTile = page.getByRole("article").filter({ has: page.getByRole("heading", { name: "Transporte" }) });
    await expect(transportTile.getByText("1 gasto", { exact: true })).toBeVisible();
    await expect(transportTile.getByText("$100.00")).toBeVisible();
    await expect(transportTile.getByText("25 %")).toBeVisible();
  });

  test("sin gastos el mosaico muestra ceros", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Salud");

    await page.goto("/categories");

    const tile = page.getByRole("article").filter({ has: page.getByRole("heading", { name: "Salud" }) });
    await expect(tile.getByText("0 gastos")).toBeVisible();
    await expect(tile.getByText("$0.00")).toBeVisible();
    await expect(tile.getByText("0 %")).toBeVisible();
  });

  test("un gasto de otro mes cuenta pero no suma al mes", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Viajes");
    await createExpense(request, session, { categoryId: category.id, amount: 500, date: "2020-01-15", description: "Vuelo" });

    await page.goto("/categories");

    const tile = page.getByRole("article").filter({ has: page.getByRole("heading", { name: "Viajes" }) });
    await expect(tile.getByText("1 gasto", { exact: true })).toBeVisible();
    await expect(tile.getByText("$0.00")).toBeVisible();
    await expect(tile.getByText("0 %")).toBeVisible();
  });
});
