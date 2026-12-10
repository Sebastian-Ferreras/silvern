import { expect, test } from "@playwright/test";

import { categoryRow, kpiCard } from "./fixtures/dashboard";
import { pickOption } from "./fixtures/forms";
import { signInNewUser } from "./fixtures/session";

const CATEGORY_NAME = "Mascotas";
const EXPENSE_AMOUNT = "845.50";
const EXPENSE_TOTAL = "$845.50";

test.describe("flujo de gasto", () => {
  test("una categoria y un gasto creados desde la interfaz aparecen en el panel", async ({ page, request }) => {
    await signInNewUser(page, request);
    const navigation = page.getByRole("navigation");

    await page.goto("/categories");
    await page.getByRole("button", { name: "Nueva categoría" }).first().click();
    const categoryDialog = page.getByRole("dialog", { name: "Nueva categoría" });
    await categoryDialog.getByLabel("Nombre").fill(CATEGORY_NAME);
    await categoryDialog.getByRole("button", { name: "Guardar categoría" }).click();
    await expect(categoryDialog).toHaveCount(0);
    await expect(page.getByRole("article").getByRole("heading", { name: CATEGORY_NAME })).toBeVisible();

    await navigation.getByRole("link", { name: "Gastos" }).click();
    await expect(page).toHaveURL(/\/expenses$/);
    await page.getByRole("button", { name: "Registrar gasto" }).first().click();
    const expenseDialog = page.getByRole("dialog", { name: "Nuevo gasto" });
    await expenseDialog.getByLabel("Monto").fill(EXPENSE_AMOUNT);
    await pickOption(page, "Categoría", CATEGORY_NAME);
    await expenseDialog.getByText("Efectivo").click();
    await expenseDialog.getByRole("button", { name: "Guardar gasto" }).click();
    await expect(expenseDialog).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: CATEGORY_NAME })).toContainText(`−${EXPENSE_TOTAL}`);

    await navigation.getByRole("link", { name: "Panel" }).click();

    await expect(page.getByRole("heading", { name: "Resumen del mes", level: 1 })).toBeVisible();
    await expect(kpiCard(page, "Gastos")).toContainText(EXPENSE_TOTAL);
    await expect(kpiCard(page, "Gastos")).toContainText("1 gasto registrado");
    await expect(categoryRow(page, CATEGORY_NAME)).toContainText(EXPENSE_TOTAL);
  });
});
