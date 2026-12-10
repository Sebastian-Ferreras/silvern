import { expect, test, type Page } from "@playwright/test";

import { createBudget, createCategory, createExpense } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";

const BUDGETS_API = /\/api\/budgets/;
const DECEMBER_2026 = "/budgets?year=2026&month=12";
const MONTH_NAMES = [
  "Enero",
  "Febrero",
  "Marzo",
  "Abril",
  "Mayo",
  "Junio",
  "Julio",
  "Agosto",
  "Septiembre",
  "Octubre",
  "Noviembre",
  "Diciembre",
];

function budgetCard(page: Page, categoryName: string) {
  return page.getByRole("article", { name: categoryName });
}

test.describe("presupuestos, vista del mes", () => {
  test("muestra solo los presupuestos del mes con el nombre de su categoria", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const housing = await createCategory(request, session, "Vivienda");
    const leisure = await createCategory(request, session, "Ocio");
    await createBudget(request, session, { categoryId: housing.id, year: 2026, month: 12, limitAmount: 18000 });
    await createBudget(request, session, { categoryId: leisure.id, year: 2026, month: 11, limitAmount: 3000 });

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "Presupuestos", level: 1 })).toBeVisible();
    await expect(page.getByText("Diciembre 2026")).toBeVisible();
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Vivienda"]);
  });

  test("cada tarjeta muestra gastado, disponible y porcentaje del mes", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    await createBudget(request, session, { categoryId: food.id, year: 2026, month: 12, limitAmount: 1000 });
    await createExpense(request, session, { categoryId: food.id, amount: 150, date: "2026-12-03", description: "Mercado" });
    await createExpense(request, session, { categoryId: food.id, amount: 100, date: "2026-12-20", description: "Cena" });
    await createExpense(request, session, { categoryId: food.id, amount: 400, date: "2026-11-28", description: "Despensa" });

    await page.goto(DECEMBER_2026);

    const card = budgetCard(page, "Alimentación");
    await expect(card.getByText("25 %")).toBeVisible();
    await expect(card.getByText("Disponible")).toBeVisible();
    await expect(card.getByText("$750.00")).toBeVisible();
    await expect(card).toContainText("$250.00 de $1,000.00");
    await expect(card.getByText("En orden")).toBeVisible();
  });

  test("cada estado se marca segun el uso del limite", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const services = await createCategory(request, session, "Servicios");
    const food = await createCategory(request, session, "Alimentación");
    const housing = await createCategory(request, session, "Vivienda");
    const transport = await createCategory(request, session, "Transporte");
    for (const [category, limitAmount, amount] of [
      [services, 1000, 790],
      [food, 1000, 800],
      [housing, 500, 500],
      [transport, 1000, 1200],
    ] as const) {
      await createBudget(request, session, { categoryId: category.id, year: 2026, month: 12, limitAmount });
      await createExpense(request, session, { categoryId: category.id, amount, date: "2026-12-10", description: "Pago" });
    }

    await page.goto(DECEMBER_2026);

    const servicesCard = budgetCard(page, "Servicios");
    await expect(servicesCard.getByText("79 %")).toBeVisible();
    await expect(servicesCard.getByText("En orden")).toBeVisible();

    const foodCard = budgetCard(page, "Alimentación");
    await expect(foodCard.getByText("80 %")).toBeVisible();
    await expect(foodCard.getByText("Al límite")).toBeVisible();

    const housingCard = budgetCard(page, "Vivienda");
    await expect(housingCard.getByText("100 %")).toBeVisible();
    await expect(housingCard.getByText("Disponible")).toBeVisible();
    await expect(housingCard.getByText("$0.00")).toBeVisible();
    await expect(housingCard.getByText("Al límite")).toBeVisible();

    const transportCard = budgetCard(page, "Transporte");
    await expect(transportCard.getByText("120 %")).toBeVisible();
    await expect(transportCard.getByText("Excedido por")).toBeVisible();
    await expect(transportCard.getByText("$200.00")).toBeVisible();
    await expect(transportCard.getByText("Excedido", { exact: true })).toBeVisible();
  });

  test("las flechas cambian al mes anterior y al siguiente", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const leisure = await createCategory(request, session, "Ocio");
    const housing = await createCategory(request, session, "Vivienda");
    const travel = await createCategory(request, session, "Viajes");
    await createBudget(request, session, { categoryId: leisure.id, year: 2026, month: 11, limitAmount: 3000 });
    await createBudget(request, session, { categoryId: housing.id, year: 2026, month: 12, limitAmount: 18000 });
    await createBudget(request, session, { categoryId: travel.id, year: 2027, month: 1, limitAmount: 6000 });

    await page.goto(DECEMBER_2026);
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Vivienda"]);

    await page.getByRole("button", { name: "Mes siguiente" }).click();

    await expect(page.getByText("Enero 2027")).toBeVisible();
    await expect(page).toHaveURL(/year=2027&month=1$/);
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Viajes"]);

    await page.getByRole("button", { name: "Mes anterior" }).click();
    await page.getByRole("button", { name: "Mes anterior" }).click();

    await expect(page.getByText("Noviembre 2026")).toBeVisible();
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Ocio"]);
  });

  test("sin mes en la URL abre el mes actual", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Educación");
    const today = new Date();
    await createBudget(request, session, {
      categoryId: category.id,
      year: today.getFullYear(),
      month: today.getMonth() + 1,
      limitAmount: 2500,
    });

    await page.goto("/budgets");

    await expect(page.getByText(`${MONTH_NAMES[today.getMonth()]} ${today.getFullYear()}`)).toBeVisible();
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Educación"]);
  });

  test("un mes sin presupuestos muestra el estado vacio", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "No hay presupuestos en diciembre" })).toBeVisible();
  });

  test("con la API caida muestra el error y reintentar recupera los presupuestos", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Vivienda");
    await createBudget(request, session, { categoryId: category.id, year: 2026, month: 12, limitAmount: 18000 });
    await page.route(BUDGETS_API, (route) => route.abort());

    await page.goto(DECEMBER_2026);

    await expect(page.getByRole("heading", { name: "No pudimos cargar tus presupuestos" })).toBeVisible();

    await page.unroute(BUDGETS_API);
    await page.getByRole("button", { name: "Reintentar" }).click();

    await expect(budgetCard(page, "Vivienda")).toBeVisible();
  });
});

test.describe("presupuestos, resumen y filtro por estado", () => {
  function statusFilter(page: Page) {
    return page.getByRole("radiogroup", { name: "Filtrar por estado" });
  }

  test("el resumen suma los limites y lo gastado del mes", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    const transport = await createCategory(request, session, "Transporte");
    await createBudget(request, session, { categoryId: food.id, year: 2026, month: 12, limitAmount: 1000 });
    await createBudget(request, session, { categoryId: transport.id, year: 2026, month: 12, limitAmount: 500 });
    await createExpense(request, session, { categoryId: food.id, amount: 250, date: "2026-12-05", description: "Mercado" });
    await createExpense(request, session, { categoryId: transport.id, amount: 300, date: "2026-12-08", description: "Taxi" });
    await createExpense(request, session, { categoryId: food.id, amount: 900, date: "2026-11-30", description: "Despensa" });

    await page.goto(DECEMBER_2026);

    const summary = page.getByRole("region", { name: "Resumen de presupuestos" });
    await expect(summary.getByText("Te quedan en diciembre")).toBeVisible();
    await expect(summary.getByText("$950.00", { exact: true })).toBeVisible();
    await expect(summary.getByText("de $1,500.00 presupuestados")).toBeVisible();
    await expect(summary.getByText("$550.00 gastado")).toBeVisible();
    await expect(summary.getByText("37 %")).toBeVisible();
  });

  test("si el gasto supera lo presupuestado el restante sale negativo", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const leisure = await createCategory(request, session, "Ocio");
    await createBudget(request, session, { categoryId: leisure.id, year: 2026, month: 12, limitAmount: 500 });
    await createExpense(request, session, { categoryId: leisure.id, amount: 700, date: "2026-12-12", description: "Concierto" });

    await page.goto(DECEMBER_2026);

    const summary = page.getByRole("region", { name: "Resumen de presupuestos" });
    await expect(summary.getByText("−$200.00")).toBeVisible();
    await expect(summary.getByText("$700.00 gastado")).toBeVisible();
    await expect(summary.getByText("140 %")).toBeVisible();
  });

  test("el filtro cuenta cada estado y muestra solo sus tarjetas", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const services = await createCategory(request, session, "Servicios");
    const education = await createCategory(request, session, "Educación");
    const food = await createCategory(request, session, "Alimentación");
    const transport = await createCategory(request, session, "Transporte");
    for (const [category, limitAmount, amount] of [
      [services, 1000, 300],
      [education, 1000, 100],
      [food, 1000, 850],
      [transport, 1000, 1200],
    ] as const) {
      await createBudget(request, session, { categoryId: category.id, year: 2026, month: 12, limitAmount });
      await createExpense(request, session, { categoryId: category.id, amount, date: "2026-12-10", description: "Pago" });
    }

    await page.goto(DECEMBER_2026);

    const filter = statusFilter(page);
    await expect(filter).toHaveText(/Todos\s*4\s*En orden\s*2\s*Al límite\s*1\s*Excedidos\s*1/);
    await expect(filter.getByRole("radio", { name: /^Todos/ })).toBeChecked();

    await filter.getByText("En orden").click();
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Servicios", "Educación"]);

    await filter.getByText("Al límite").click();
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Alimentación"]);

    await filter.getByText("Excedidos").click();
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Transporte"]);

    await filter.getByText("Todos").click();
    await expect(page.getByRole("article")).toHaveCount(4);
  });

  test("cambiar de mes vuelve el filtro a todos", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const housing = await createCategory(request, session, "Vivienda");
    const travel = await createCategory(request, session, "Viajes");
    await createBudget(request, session, { categoryId: housing.id, year: 2026, month: 12, limitAmount: 18000 });
    await createBudget(request, session, { categoryId: travel.id, year: 2027, month: 1, limitAmount: 6000 });

    await page.goto(DECEMBER_2026);
    await statusFilter(page).getByText("Excedidos").click();
    await expect(page.getByRole("article")).toHaveCount(0);

    await page.getByRole("button", { name: "Mes siguiente" }).click();

    await expect(page.getByText("Enero 2027")).toBeVisible();
    await expect(statusFilter(page).getByRole("radio", { name: /^Todos/ })).toBeChecked();
    await expect(budgetCard(page, "Viajes")).toBeVisible();
  });

  test("un estado sin presupuestos muestra el aviso y ver todos los recupera", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const housing = await createCategory(request, session, "Vivienda");
    await createBudget(request, session, { categoryId: housing.id, year: 2026, month: 12, limitAmount: 18000 });

    await page.goto(DECEMBER_2026);
    await statusFilter(page).getByText("Excedidos").click();

    await expect(page.getByRole("heading", { name: "No hay presupuestos con ese estado" })).toBeVisible();
    await expect(page.getByRole("article")).toHaveCount(0);

    await page.getByRole("button", { name: "Ver todos" }).click();

    await expect(budgetCard(page, "Vivienda")).toBeVisible();
    await expect(statusFilter(page).getByRole("radio", { name: /^Todos/ })).toBeChecked();
  });
});

test.describe("presupuestos, formulario", () => {
  async function pickOption(page: Page, selectName: string, optionName: string) {
    await page.getByRole("combobox", { name: selectName }).click();
    await page.getByRole("option", { name: optionName, exact: true }).click();
  }

  test("crear un presupuesto parte del mes elegido, lo agrega y avisa", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Transporte");
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Nuevo presupuesto" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo presupuesto" });
    await expect(dialog.getByRole("combobox", { name: "Mes" })).toContainText("Diciembre");
    await expect(dialog.getByLabel("Año")).toHaveValue("2026");
    await pickOption(page, "Categoría", "Transporte");
    await dialog.getByLabel("Límite").fill("5000");
    await dialog.getByRole("button", { name: "Guardar presupuesto" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Presupuesto guardado")).toBeVisible();
    await expect(page.getByText("Transporte · $5,000.00 en diciembre")).toBeVisible();
    await expect(budgetCard(page, "Transporte")).toContainText("$0.00 de $5,000.00");
  });

  test("editar un presupuesto cambia su limite", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const transport = await createCategory(request, session, "Transporte");
    await createBudget(request, session, { categoryId: transport.id, year: 2026, month: 12, limitAmount: 1000 });
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Editar presupuesto de Transporte" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar presupuesto" });
    await expect(dialog.getByText("Ajusta el límite de Transporte para diciembre.")).toBeVisible();
    await expect(dialog.getByRole("combobox", { name: "Categoría" })).toContainText("Transporte");
    await expect(dialog.getByLabel("Límite")).toHaveValue("1000.00");
    await dialog.getByLabel("Límite").fill("1500");
    await dialog.getByRole("button", { name: "Guardar presupuesto" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Presupuesto guardado")).toBeVisible();
    await expect(budgetCard(page, "Transporte")).toContainText("$0.00 de $1,500.00");
  });

  test("al editar la descripcion nombra la categoria y el mes elegidos", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const transport = await createCategory(request, session, "Transporte");
    await createCategory(request, session, "Ocio");
    await createBudget(request, session, { categoryId: transport.id, year: 2026, month: 12, limitAmount: 1000 });
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Editar presupuesto de Transporte" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar presupuesto" });
    await pickOption(page, "Categoría", "Ocio");
    await pickOption(page, "Mes", "Noviembre");

    await expect(dialog.getByText("Ajusta el límite de Ocio para noviembre.")).toBeVisible();
  });

  test("los obligatorios, el año fuera de rango y el limite cero se rechazan antes de enviar", async ({
    page,
    request,
  }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Transporte");
    await page.goto(DECEMBER_2026);
    let sent = false;
    await page.route(BUDGETS_API, (route) => {
      if (route.request().method() === "POST") sent = true;
      return route.continue();
    });

    await page.getByRole("button", { name: "Nuevo presupuesto" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo presupuesto" });
    await dialog.getByLabel("Año").fill("");
    await dialog.getByRole("button", { name: "Guardar presupuesto" }).click();

    await expect(dialog.getByText("La categoría es obligatoria")).toBeVisible();
    await expect(dialog.getByText("El año es obligatorio")).toBeVisible();
    await expect(dialog.getByText("El límite es obligatorio")).toBeVisible();

    await dialog.getByLabel("Año").fill("1999");
    await dialog.getByLabel("Límite").fill("0");
    await dialog.getByRole("button", { name: "Guardar presupuesto" }).click();

    await expect(dialog.getByText("El año debe estar entre 2000 y 2100")).toBeVisible();
    await expect(dialog.getByText("El límite debe ser mayor que cero")).toBeVisible();
    expect(sent).toBe(false);
  });

  test("un presupuesto repetido muestra el aviso de la API junto a la categoria", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    await createBudget(request, session, { categoryId: food.id, year: 2026, month: 12, limitAmount: 8000 });
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Nuevo presupuesto" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo presupuesto" });
    await pickOption(page, "Categoría", "Alimentación");
    await dialog.getByLabel("Límite").fill("10000");
    await dialog.getByRole("button", { name: "Guardar presupuesto" }).click();

    await expect(dialog.getByText("Ya existe un presupuesto para esa categoría en ese mes")).toBeVisible();
    await expect(dialog.getByRole("combobox", { name: "Categoría" })).toHaveAttribute("aria-invalid", "true");
  });

  test("mover un presupuesto a un mes donde su categoria ya tiene uno responde 409", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const transport = await createCategory(request, session, "Transporte");
    await createBudget(request, session, { categoryId: transport.id, year: 2026, month: 11, limitAmount: 4000 });
    await createBudget(request, session, { categoryId: transport.id, year: 2026, month: 12, limitAmount: 5000 });
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Editar presupuesto de Transporte" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar presupuesto" });
    await pickOption(page, "Mes", "Noviembre");
    await dialog.getByRole("button", { name: "Guardar presupuesto" }).click();

    await expect(dialog.getByText("Ya existe un presupuesto para esa categoría en ese mes")).toBeVisible();
  });
});

test.describe("presupuestos, categorias sin limite", () => {
  test("una categoria con gasto y sin presupuesto se muestra sin limite", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const housing = await createCategory(request, session, "Vivienda");
    const leisure = await createCategory(request, session, "Ocio");
    const travel = await createCategory(request, session, "Viajes");
    await createBudget(request, session, { categoryId: housing.id, year: 2026, month: 12, limitAmount: 18000 });
    await createExpense(request, session, { categoryId: leisure.id, amount: 300, date: "2026-12-04", description: "Cine" });
    await createExpense(request, session, { categoryId: leisure.id, amount: 150, date: "2026-12-18", description: "Museo" });
    await createExpense(request, session, { categoryId: travel.id, amount: 900, date: "2026-11-20", description: "Vuelo" });

    await page.goto(DECEMBER_2026);

    const card = budgetCard(page, "Ocio");
    await expect(card.getByText("Sin límite")).toBeVisible();
    await expect(card).toContainText("Llevas $450.00 gastado este mes sin un tope definido.");
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Vivienda", "Ocio"]);

    const filter = page.getByRole("radiogroup", { name: "Filtrar por estado" });
    await expect(filter).toHaveText(/Todos\s*2\s*En orden\s*1\s*Al límite\s*0\s*Excedidos\s*0/);
    await filter.getByText("En orden").click();
    await expect(page.getByRole("article").getByRole("heading")).toHaveText(["Vivienda"]);
  });

  test("fijar el limite abre el formulario con la categoria y la convierte en presupuesto", async ({
    page,
    request,
  }) => {
    const session = await signInNewUser(page, request);
    const leisure = await createCategory(request, session, "Ocio");
    await createCategory(request, session, "Transporte");
    await createExpense(request, session, { categoryId: leisure.id, amount: 450, date: "2026-12-04", description: "Cine" });
    await page.goto(DECEMBER_2026);

    await budgetCard(page, "Ocio").getByRole("button", { name: "Fijar límite" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo presupuesto" });
    await expect(dialog.getByRole("combobox", { name: "Categoría" })).toContainText("Ocio");
    await expect(dialog.getByRole("combobox", { name: "Mes" })).toContainText("Diciembre");
    await expect(dialog.getByLabel("Año")).toHaveValue("2026");
    await dialog.getByLabel("Límite").fill("3000");
    await dialog.getByRole("button", { name: "Guardar presupuesto" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Ocio · $3,000.00 en diciembre")).toBeVisible();
    const card = budgetCard(page, "Ocio");
    await expect(card).toContainText("$450.00 de $3,000.00");
    await expect(card.getByText("Sin límite")).toHaveCount(0);
    await expect(card.getByText("15 %")).toBeVisible();
  });
});

test.describe("presupuestos, eliminar", () => {
  test("confirmar elimina el presupuesto y sus gastos siguen", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const leisure = await createCategory(request, session, "Ocio");
    const housing = await createCategory(request, session, "Vivienda");
    await createBudget(request, session, { categoryId: leisure.id, year: 2026, month: 12, limitAmount: 3000 });
    await createBudget(request, session, { categoryId: housing.id, year: 2026, month: 12, limitAmount: 18000 });
    await createExpense(request, session, { categoryId: leisure.id, amount: 450, date: "2026-12-04", description: "Cine" });
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Eliminar presupuesto de Ocio" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar el presupuesto de Ocio?" });
    await expect(
      dialog.getByText("Se quitará el límite de $3,000.00 de diciembre 2026. Tus gastos no se borran."),
    ).toBeVisible();
    await dialog.getByRole("button", { name: "Eliminar presupuesto" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Presupuesto eliminado")).toBeVisible();
    const card = budgetCard(page, "Ocio");
    await expect(card.getByText("Sin límite")).toBeVisible();
    await expect(card).toContainText("Llevas $450.00 gastado este mes sin un tope definido.");
    await expect(page.getByRole("region", { name: "Resumen de presupuestos" })).toContainText(
      "de $18,000.00 presupuestados",
    );

    await page.goto("/expenses");
    await expect(page.getByText("Cine")).toBeVisible();
  });

  test("eliminar el unico presupuesto de un mes sin gastos muestra el estado vacio", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const housing = await createCategory(request, session, "Vivienda");
    await createBudget(request, session, { categoryId: housing.id, year: 2026, month: 12, limitAmount: 18000 });
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Eliminar presupuesto de Vivienda" }).click();
    await page.getByRole("button", { name: "Eliminar presupuesto", exact: true }).click();

    await expect(page.getByRole("heading", { name: "No hay presupuestos en diciembre" })).toBeVisible();
  });

  test("cancelar conserva el presupuesto", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const leisure = await createCategory(request, session, "Ocio");
    await createBudget(request, session, { categoryId: leisure.id, year: 2026, month: 12, limitAmount: 3000 });
    await page.goto(DECEMBER_2026);

    await page.getByRole("button", { name: "Eliminar presupuesto de Ocio" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar el presupuesto de Ocio?" });
    await dialog.getByRole("button", { name: "Cancelar" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(budgetCard(page, "Ocio")).toContainText("$0.00 de $3,000.00");
  });
});
