import { expect, test } from "@playwright/test";

import { registerUser } from "./fixtures/users";

test.describe("inicio de sesion", () => {
  test("login correcto lleva al panel", async ({ page, request }) => {
    const user = await registerUser(request);

    await page.goto("/login");
    await page.getByLabel("Correo electrónico").fill(user.email);
    await page.getByLabel("Contraseña", { exact: true }).fill(user.password);
    await page.getByRole("button", { name: "Iniciar sesión" }).click();

    await expect(page).toHaveURL("/");
    await expect(page.getByRole("heading", { name: "Resumen del mes" })).toBeVisible();
  });

  test("login incorrecto muestra el aviso de credenciales", async ({ page, request }) => {
    const user = await registerUser(request);

    await page.goto("/login");
    await page.getByLabel("Correo electrónico").fill(user.email);
    await page.getByLabel("Contraseña", { exact: true }).fill("Incorrecta99");
    await page.getByRole("button", { name: "Iniciar sesión" }).click();

    await expect(page.getByText("Correo electrónico o contraseña incorrectos")).toBeVisible();
    await expect(page).toHaveURL(/\/login$/);
  });
});
