import { expect, test } from "@playwright/test";

import { registerUser } from "./fixtures/users";

test.describe("sesion", () => {
  test("abrir una ruta privada sin sesion lleva al login", async ({ page }) => {
    await page.goto("/expenses");

    await expect(page).toHaveURL(/\/login$/);
    await expect(page.getByRole("button", { name: "Iniciar sesión" })).toBeVisible();
  });

  test("cerrar sesion impide volver al panel", async ({ page, request }) => {
    const user = await registerUser(request);

    await page.goto("/login");
    await page.getByLabel("Correo electrónico").fill(user.email);
    await page.getByLabel("Contraseña", { exact: true }).fill(user.password);
    await page.getByRole("button", { name: "Iniciar sesión" }).click();
    await expect(page.getByRole("heading", { name: "Resumen del mes" })).toBeVisible();

    await page.getByRole("button", { name: "Cerrar sesión" }).click();
    await expect(page).toHaveURL(/\/login$/);

    await page.goto("/");
    await expect(page).toHaveURL(/\/welcome$/);
  });

  test("un token vencido lleva al login con el aviso de sesion expirada", async ({ page }) => {
    const expiredSession = {
      token: "token-vencido",
      expiresAt: new Date(Date.now() - 60_000).toISOString(),
      user: { id: 1, name: "Demo", email: "demo@silvern.test" },
    };
    await page.addInitScript((session) => {
      window.localStorage.setItem("silvern.session", JSON.stringify(session));
    }, expiredSession);

    await page.goto("/");

    await expect(page).toHaveURL(/\/login\?reason=expired$/);
    await expect(page.getByText("Tu sesión expiró")).toBeVisible();
  });

  test("un token que la API rechaza lleva al login con el aviso desde gastos", async ({ page }) => {
    const rejectedSession = {
      token: "token-rechazado",
      expiresAt: new Date(Date.now() + 3_600_000).toISOString(),
      user: { id: 1, name: "Demo", email: "demo@silvern.test" },
    };
    await page.addInitScript((session) => {
      window.localStorage.setItem("silvern.session", JSON.stringify(session));
    }, rejectedSession);

    await page.goto("/expenses");

    await expect(page).toHaveURL(/\/login\?reason=expired$/);
    await expect(page.getByText("Tu sesión expiró")).toBeVisible();
  });
});
