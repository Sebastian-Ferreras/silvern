import { expect, test } from "@playwright/test";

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
