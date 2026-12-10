import { expect, test, type Page } from "@playwright/test";

import { signInNewUser } from "./fixtures/session";

const WELCOME_HEADING = "Tus finanzas, claras y en orden.";

function welcomeHeading(page: Page) {
  return page.getByRole("heading", { name: WELCOME_HEADING, level: 1 });
}

test.describe("presentacion", () => {
  test("entrar al panel sin sesion muestra la presentacion", async ({ page }) => {
    await page.goto("/");

    await expect(page).toHaveURL(/\/welcome$/);
    await expect(welcomeHeading(page)).toBeVisible();
    await expect(page.getByRole("heading", { name: "Todo lo que necesitas, nada más" })).toBeVisible();
    await expect(page.getByRole("heading", { name: "Empieza en tres pasos" })).toBeVisible();
    await expect(page.getByRole("heading", { name: "Toma el control de tu mes" })).toBeVisible();
  });

  test("comenzar lleva al login", async ({ page }) => {
    await page.goto("/welcome");

    await page.getByRole("link", { name: "Comenzar" }).first().click();

    await expect(page).toHaveURL(/\/login$/);
  });

  test("iniciar sesion lleva al login", async ({ page }) => {
    await page.goto("/welcome");

    await page.getByRole("link", { name: "Iniciar sesión" }).click();

    await expect(page).toHaveURL(/\/login$/);
  });

  test("crear cuenta lleva al registro", async ({ page }) => {
    await page.goto("/welcome");

    await page.getByRole("link", { name: "Crear cuenta" }).click();

    await expect(page).toHaveURL(/\/register$/);
  });

  test("con sesion la presentacion lleva al panel", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto("/welcome");

    await expect(page).toHaveURL(/\/$/);
    await expect(page.getByRole("heading", { name: "Resumen del mes", level: 1 })).toBeVisible();
    await expect(welcomeHeading(page)).toHaveCount(0);
  });

  test("con sesion abrir el panel no muestra la presentacion", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto("/");

    await expect(page.getByRole("heading", { name: "Resumen del mes", level: 1 })).toBeVisible();
    await expect(page).toHaveURL(/\/$/);
  });
});

test.describe("presentacion, movil", () => {
  test.use({ viewport: { width: 375, height: 812 } });

  test("se ve completa sin desborde horizontal", async ({ page }) => {
    await page.goto("/welcome");

    await expect(welcomeHeading(page)).toBeVisible();
    await expect(page.getByRole("link", { name: "Iniciar sesión" })).toBeInViewport({ ratio: 1 });
    await expect(page.getByRole("link", { name: "Crear cuenta" })).toBeInViewport({ ratio: 1 });
    await expect(page.getByRole("img", { name: "Vista previa del resumen del mes" })).toBeVisible();
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflow).toBeLessThanOrEqual(0);
  });
});
