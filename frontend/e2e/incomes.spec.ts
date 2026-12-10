import { expect, test, type APIRequestContext, type Page } from "@playwright/test";

import { createIncome, deleteIncome, type TestSession } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";

const INCOMES_API = /\/api\/incomes/;
const PAGE_SIZE = 10;
const TOTAL_INCOMES = PAGE_SIZE + 1;

async function seedNumberedIncomes(request: APIRequestContext, session: TestSession) {
  for (let day = 1; day <= TOTAL_INCOMES; day++) {
    await createIncome(request, session, {
      amount: 1000 + day,
      date: `2026-12-${String(day).padStart(2, "0")}`,
      source: "Salario",
      description: `Ingreso ${day}`,
    });
  }
}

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
    await seedNumberedIncomes(request, session);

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

test.describe("ingresos, formulario", () => {
  test("crear un ingreso lo agrega a la lista y avisa", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto("/incomes");

    await page.getByRole("button", { name: "Registrar ingreso" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo ingreso" });
    await dialog.getByLabel("Monto").fill("8500");
    await dialog.getByLabel("Fecha").fill("2026-12-05");
    await dialog.getByLabel("Fuente").fill("Freelance");
    await dialog.getByLabel(/Descripción/).fill("Diseño de logo");
    await dialog.getByRole("button", { name: "Guardar ingreso" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Ingreso guardado")).toBeVisible();
    await expect(page.getByText("Freelance · +$8,500.00")).toBeVisible();
    const row = page.getByRole("row").filter({ hasText: "Diseño de logo" });
    await expect(row).toContainText("05 dic");
    await expect(row).toContainText("Freelance");
    await expect(row).toContainText("+$8,500.00");
  });

  test("monto, fecha y fuente se rechazan antes de enviar", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto("/incomes");
    let sent = false;
    await page.route(INCOMES_API, (route) => {
      if (route.request().method() === "POST") sent = true;
      return route.continue();
    });

    await page.getByRole("button", { name: "Registrar ingreso" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo ingreso" });
    await dialog.getByLabel("Fecha").fill("");
    await dialog.getByRole("button", { name: "Guardar ingreso" }).click();

    await expect(dialog.getByText("El monto es obligatorio")).toBeVisible();
    await expect(dialog.getByText("La fecha es obligatoria")).toBeVisible();
    await expect(dialog.getByText("La fuente es obligatoria")).toBeVisible();

    await dialog.getByLabel("Monto").fill("-500");
    await dialog.getByLabel("Fuente").fill("x".repeat(101));
    await dialog.getByRole("button", { name: "Guardar ingreso" }).click();
    await expect(dialog.getByText("El monto debe ser mayor que cero")).toBeVisible();
    await expect(dialog.getByText("La fuente no puede superar los 100 caracteres")).toBeVisible();
    expect(sent).toBe(false);
  });

  test("un monto que la API rechaza muestra su error en el campo", async ({ page, request }) => {
    await signInNewUser(page, request);
    await page.goto("/incomes");

    await page.getByRole("button", { name: "Registrar ingreso" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo ingreso" });
    await dialog.getByLabel("Monto").fill("12345678901234567");
    await dialog.getByLabel("Fuente").fill("Salario");
    await dialog.getByRole("button", { name: "Guardar ingreso" }).click();

    await expect(dialog.getByText(/El monto admite hasta 18 dígitos/)).toBeVisible();
    await expect(dialog.getByLabel("Monto")).toHaveAttribute("aria-invalid", "true");
    await expect(dialog).toBeVisible();
  });

  test("editar un ingreso cambia sus datos en la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createIncome(request, session, {
      amount: 8500,
      date: "2026-12-05",
      source: "Freelance",
      description: "Diseño de logo",
    });
    await page.goto("/incomes");

    await page.getByRole("button", { name: "Editar Diseño de logo" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar ingreso" });
    await expect(dialog.getByLabel("Monto")).toHaveValue("8500.00");
    await expect(dialog.getByLabel("Fecha")).toHaveValue("2026-12-05");
    await expect(dialog.getByLabel("Fuente")).toHaveValue("Freelance");
    await dialog.getByLabel("Monto").fill("52000");
    await dialog.getByLabel("Fecha").fill("2026-12-01");
    await dialog.getByLabel("Fuente").fill("Salario");
    await dialog.getByLabel(/Descripción/).fill("Pago de diciembre");
    await dialog.getByRole("button", { name: "Guardar ingreso" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Salario · +$52,000.00")).toBeVisible();
    const row = page.getByRole("row").filter({ hasText: "Pago de diciembre" });
    await expect(row).toContainText("01 dic");
    await expect(row).toContainText("Salario");
    await expect(row).toContainText("+$52,000.00");
    await expect(page.getByRole("row").filter({ hasText: "Diseño de logo" })).toHaveCount(0);
  });

  test("editar un ingreso eliminado muestra el aviso y actualiza la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createIncome(request, session, { amount: 52000, date: "2026-12-01", source: "Salario", description: "Pago de diciembre" });
    const gone = await createIncome(request, session, {
      amount: 8500,
      date: "2026-12-05",
      source: "Freelance",
      description: "Diseño de logo",
    });
    await page.goto("/incomes");

    await page.getByRole("button", { name: "Editar Diseño de logo" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar ingreso" });
    await deleteIncome(request, session, gone.id);
    await dialog.getByLabel("Monto").fill("9000");
    await dialog.getByRole("button", { name: "Guardar ingreso" }).click();

    await expect(page.getByRole("dialog", { name: "Este ingreso ya no existe" })).toBeVisible();
    await page.getByRole("button", { name: "Entendido" }).click();
    await expect(page.getByRole("row").filter({ hasText: "Diseño de logo" })).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: "Pago de diciembre" })).toBeVisible();
  });
});

test.describe("ingresos, eliminar", () => {
  test("confirmar elimina el ingreso y actualiza la paginacion", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedNumberedIncomes(request, session);
    await page.goto("/incomes");
    await expect(page.getByText(`Mostrando 1–${PAGE_SIZE} de ${TOTAL_INCOMES}`)).toBeVisible();

    await page.getByRole("button", { name: "Eliminar Ingreso 11" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar este ingreso?" });
    await expect(dialog).toContainText("«Salario» de $1,011.00 del 11 dic");
    await dialog.getByRole("button", { name: "Eliminar ingreso" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Ingreso eliminado")).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Ingreso 11" })).toHaveCount(0);
    await expect(page.getByText(`Mostrando 1–${PAGE_SIZE} de ${PAGE_SIZE}`)).toBeVisible();
  });

  test("eliminar el unico ingreso de la ultima pagina vuelve a la pagina anterior", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedNumberedIncomes(request, session);
    await page.goto("/incomes");
    await page.getByRole("button", { name: "Página 2" }).click();
    await expect(page.getByText(`Mostrando ${TOTAL_INCOMES}–${TOTAL_INCOMES} de ${TOTAL_INCOMES}`)).toBeVisible();

    await page.getByRole("button", { name: "Eliminar Ingreso 1" }).click();
    await page.getByRole("dialog", { name: "¿Eliminar este ingreso?" }).getByRole("button", { name: "Eliminar ingreso" }).click();

    await expect(page.getByText(`Mostrando 1–${PAGE_SIZE} de ${PAGE_SIZE}`)).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Ingreso " })).toHaveCount(PAGE_SIZE);
  });

  test("cancelar conserva el ingreso", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createIncome(request, session, {
      amount: 8500,
      date: "2026-12-05",
      source: "Freelance",
      description: "Diseño de logo",
    });
    await page.goto("/incomes");

    await page.getByRole("button", { name: "Eliminar Diseño de logo" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar este ingreso?" });
    await dialog.getByRole("button", { name: "Cancelar" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: "Diseño de logo" })).toBeVisible();
    await expect(page.getByText("Ingreso eliminado")).toHaveCount(0);
  });

  test("eliminar un ingreso que ya no existe muestra el aviso y actualiza la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createIncome(request, session, { amount: 52000, date: "2026-12-01", source: "Salario", description: "Pago de diciembre" });
    const gone = await createIncome(request, session, {
      amount: 8500,
      date: "2026-12-05",
      source: "Freelance",
      description: "Diseño de logo",
    });
    await page.goto("/incomes");

    await page.getByRole("button", { name: "Eliminar Diseño de logo" }).click();
    await deleteIncome(request, session, gone.id);
    await page.getByRole("dialog", { name: "¿Eliminar este ingreso?" }).getByRole("button", { name: "Eliminar ingreso" }).click();

    await expect(page.getByRole("dialog", { name: "Este ingreso ya no existe" })).toBeVisible();
    await page.getByRole("button", { name: "Entendido" }).click();
    await expect(page.getByRole("row").filter({ hasText: "Diseño de logo" })).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: "Pago de diciembre" })).toBeVisible();
  });
});

async function seedFilterData(page: Page, request: APIRequestContext) {
  const session = await signInNewUser(page, request);
  const incomes = [
    { amount: 52000, date: "2026-12-01", source: "Salario", description: "Pago de diciembre" },
    { amount: 8500, date: "2026-12-10", source: "Freelance", description: "Diseño de logo" },
    { amount: 6000, date: "2026-12-20", source: "Venta", description: "Bicicleta usada" },
  ];
  for (const income of incomes) {
    await createIncome(request, session, income);
  }
}

function incomeRows(page: Page) {
  return page.getByRole("row").filter({ hasText: /Pago de diciembre|Diseño de logo|Bicicleta usada/ });
}

test.describe("ingresos, filtros", () => {
  test("desde y hasta incluyen los ingresos de sus extremos", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes");
    await expect(incomeRows(page)).toHaveCount(3);

    await page.getByLabel("Desde").fill("2026-12-10");
    await expect(incomeRows(page)).toHaveCount(2);
    await expect(incomeRows(page).filter({ hasText: "Pago de diciembre" })).toHaveCount(0);

    await page.getByLabel("Hasta").fill("2026-12-10");
    await expect(incomeRows(page)).toHaveCount(1);
    await expect(incomeRows(page)).toContainText("Diseño de logo");
    await expect(page).toHaveURL(/from=2026-12-10&to=2026-12-10/);
    await expect(page.getByText("2 filtros activos")).toBeVisible();
  });

  test("limpiar filtros restaura la lista completa", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes?from=2026-12-15");
    await expect(incomeRows(page)).toHaveCount(1);
    await expect(page.getByText("1 filtro activo")).toBeVisible();

    await page.getByRole("button", { name: "Limpiar filtros" }).click();

    await expect(incomeRows(page)).toHaveCount(3);
    await expect(page).not.toHaveURL(/from=/);
    await expect(page.getByText(/filtros? activos?/)).toHaveCount(0);
  });

  test("un rango invertido muestra su error sin llamar a la API", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes");
    await page.getByLabel("Desde").fill("2026-12-20");
    await expect(incomeRows(page)).toHaveCount(1);

    let incomeRequests = 0;
    await page.route(INCOMES_API, (route) => {
      incomeRequests++;
      return route.continue();
    });
    await page.getByLabel("Hasta").fill("2026-12-01");

    await expect(page.getByText("La fecha inicial no puede ser posterior a la fecha final", { exact: true })).toBeVisible();
    await expect(page.getByRole("heading", { name: "Revisa el rango de fechas" })).toBeVisible();
    expect(incomeRequests).toBe(0);
  });

  test("sin resultados muestra el aviso y limpiar recupera la lista", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/incomes?from=2026-01-01&to=2026-01-31");

    await expect(page.getByRole("heading", { name: "No hay ingresos en ese rango" })).toBeVisible();

    await page.getByRole("main").getByRole("button", { name: "Limpiar filtros" }).last().click();

    await expect(incomeRows(page)).toHaveCount(3);
  });
});
