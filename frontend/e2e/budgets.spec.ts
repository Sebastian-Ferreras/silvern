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
