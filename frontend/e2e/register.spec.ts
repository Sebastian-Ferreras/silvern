import { randomUUID } from "node:crypto";

import { expect, test } from "@playwright/test";

import { registerUser } from "./fixtures/users";

const NAME = "Usuario Prueba";
const PASSWORD = "Clave1234";

test.describe("registro", () => {
  test("registro valido lleva al login con el aviso", async ({ page }) => {
    await page.goto("/register");
    await page.getByLabel("Nombre").fill(NAME);
    await page.getByLabel("Correo electrónico").fill(`e2e-${randomUUID()}@silvern.test`);
    await page.getByLabel("Contraseña", { exact: true }).fill(PASSWORD);
    await page.getByLabel("Confirmar contraseña").fill(PASSWORD);
    await page.getByRole("button", { name: "Crear cuenta" }).click();

    await expect(page).toHaveURL("/login?registered=1");
    await expect(page.getByText("Cuenta creada")).toBeVisible();
  });

  test("muestra los errores junto a cada campo antes de enviar", async ({ page }) => {
    await page.goto("/register");

    await page.getByLabel("Nombre").fill("D");
    await page.getByLabel("Correo electrónico").fill("demo@silvern");
    await page.getByLabel("Contraseña", { exact: true }).fill("Clavesilvern");
    await page.getByLabel("Confirmar contraseña").fill("Clave1234");
    await page.getByLabel("Nombre").focus();

    await expect(page.getByText("El nombre debe tener entre 2 y 100 caracteres")).toBeVisible();
    await expect(page.getByText("El correo electrónico no tiene un formato válido")).toBeVisible();
    await expect(page.getByText("La contraseña debe tener al menos un número")).toBeVisible();
    await expect(page.getByText("Las contraseñas no coinciden")).toBeVisible();
    await expect(page).toHaveURL(/\/register$/);
  });

  test("correo duplicado muestra el error junto al correo", async ({ page, request }) => {
    const user = await registerUser(request);

    await page.goto("/register");
    await page.getByLabel("Nombre").fill(user.name);
    await page.getByLabel("Correo electrónico").fill(user.email);
    await page.getByLabel("Contraseña", { exact: true }).fill(user.password);
    await page.getByLabel("Confirmar contraseña").fill(user.password);
    await page.getByRole("button", { name: "Crear cuenta" }).click();

    await expect(page.getByText("Ya existe una cuenta con ese correo electrónico")).toBeVisible();
    await expect(page.getByRole("link", { name: "Inicia sesión" }).first()).toBeVisible();
    await expect(page).toHaveURL(/\/register$/);
  });
});
