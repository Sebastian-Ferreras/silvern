import { expect, test } from "@playwright/test";

test.describe("sesion", () => {
  test("abrir una ruta privada sin sesion lleva al login", async ({ page }) => {
    await page.goto("/");

    await expect(page).toHaveURL(/\/login$/);
    await expect(page.getByRole("button", { name: "Iniciar sesión" })).toBeVisible();
  });
});
