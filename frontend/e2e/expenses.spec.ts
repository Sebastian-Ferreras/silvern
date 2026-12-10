import { expect, test, type APIRequestContext, type Page } from "@playwright/test";

import { createCategory, createExpense, deleteCategory, deleteExpense, type TestSession } from "./fixtures/api";
import { signInNewUser } from "./fixtures/session";

const EXPENSES_API = /\/api\/expenses/;
const PAGE_SIZE = 10;
const TOTAL_EXPENSES = PAGE_SIZE + 1;

test.describe("gastos, lista", () => {
  test("cada fila muestra fecha, descripcion, categoria, metodo y monto", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    await createExpense(request, session, {
      categoryId: food.id,
      amount: 2340,
      date: "2026-12-08",
      description: "Supermercado",
      paymentMethod: "Card",
    });

    await page.goto("/expenses");

    await expect(page.getByRole("heading", { name: "Gastos", level: 1 })).toBeVisible();
    const row = page.getByRole("row").filter({ hasText: "Supermercado" });
    await expect(row).toContainText("08 dic");
    await expect(row).toContainText("Tarjeta");
    await expect(row).toContainText("Alimentación");
    await expect(row).toContainText("−$2,340.00");
    await expect(page.getByText("Mostrando 1–1 de 1")).toBeVisible();
  });

  test("con 11 gastos la segunda pagina muestra el ultimo", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Varios");
    for (let day = 1; day <= TOTAL_EXPENSES; day++) {
      await createExpense(request, session, {
        categoryId: category.id,
        amount: 100 + day,
        date: `2026-12-${String(day).padStart(2, "0")}`,
        description: `Gasto ${day}`,
      });
    }

    await page.goto("/expenses");

    await expect(page.getByRole("row").filter({ hasText: "Gasto" })).toHaveCount(PAGE_SIZE);
    await expect(page.getByText("Mostrando 1–10 de 11")).toBeVisible();

    await page.getByRole("button", { name: "Página 2" }).click();

    await expect(page.getByText("Mostrando 11–11 de 11")).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Gasto" })).toHaveCount(1);
    await expect(page.getByRole("row").filter({ hasText: "Gasto 1" })).toContainText("01 dic");
    await expect(page.getByRole("button", { name: "Página siguiente" })).toBeDisabled();
  });

  test("sin gastos muestra el estado vacio", async ({ page, request }) => {
    await signInNewUser(page, request);

    await page.goto("/expenses");

    await expect(page.getByRole("heading", { name: "Todavía no registras gastos" })).toBeVisible();
  });

  test("con la API caida muestra el error y reintentar recupera la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Salud");
    await createExpense(request, session, {
      categoryId: category.id,
      amount: 1200,
      date: "2026-12-03",
      description: "Farmacia",
    });
    await page.route(EXPENSES_API, (route) => route.abort());

    await page.goto("/expenses");

    await expect(page.getByRole("heading", { name: "No pudimos cargar tus gastos" })).toBeVisible();

    await page.unroute(EXPENSES_API);
    await page.getByRole("button", { name: "Reintentar" }).click();

    await expect(page.getByRole("row").filter({ hasText: "Farmacia" })).toBeVisible();
  });
});

test.describe("gastos, formulario", () => {
  test("crear un gasto lo agrega a la lista y avisa", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Alimentación");
    await page.goto("/expenses");

    await page.getByRole("button", { name: "Registrar gasto" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo gasto" });
    await dialog.getByLabel("Monto").fill("2340.50");
    await dialog.getByLabel("Fecha").fill("2026-12-08");
    await pickOption(page, "Categoría", "Alimentación");
    await dialog.getByText("Tarjeta").click();
    await dialog.getByLabel(/Descripción/).fill("Supermercado");
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Gasto guardado")).toBeVisible();
    const row = page.getByRole("row").filter({ hasText: "Supermercado" });
    await expect(row).toContainText("08 dic");
    await expect(row).toContainText("Tarjeta");
    await expect(row).toContainText("Alimentación");
    await expect(row).toContainText("−$2,340.50");
  });

  test("los obligatorios y el monto cero se rechazan antes de enviar", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Alimentación");
    await page.goto("/expenses");
    let sent = false;
    await page.route(EXPENSES_API, (route) => {
      if (route.request().method() === "POST") sent = true;
      return route.continue();
    });

    await page.getByRole("button", { name: "Registrar gasto" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo gasto" });
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();

    await expect(dialog.getByText("El monto es obligatorio")).toBeVisible();
    await expect(dialog.getByText("La categoría es obligatoria")).toBeVisible();
    await expect(dialog.getByText("El método de pago es obligatorio")).toBeVisible();

    await dialog.getByLabel("Monto").fill("0");
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();
    await expect(dialog.getByText("El monto debe ser mayor que cero")).toBeVisible();
    await dialog.getByLabel("Fecha").fill("");
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();
    await expect(dialog.getByText("La fecha es obligatoria")).toBeVisible();
    expect(sent).toBe(false);
  });

  test("editar un gasto cambia sus datos en la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    await createCategory(request, session, "Transporte");
    await createExpense(request, session, {
      categoryId: food.id,
      amount: 2340,
      date: "2026-12-08",
      description: "Supermercado",
      paymentMethod: "Card",
    });
    await page.goto("/expenses");

    await page.getByRole("button", { name: "Editar Supermercado" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar gasto" });
    await expect(dialog.getByLabel("Monto")).toHaveValue("2340.00");
    await expect(dialog.getByLabel("Fecha")).toHaveValue("2026-12-08");
    await expect(dialog.getByRole("combobox", { name: "Categoría" })).toContainText("Alimentación");
    await expect(dialog.getByRole("radio", { name: "Tarjeta" })).toBeChecked();
    await dialog.getByLabel("Monto").fill("1500");
    await pickOption(page, "Categoría", "Transporte");
    await dialog.getByText("Efectivo").click();
    await dialog.getByLabel(/Descripción/).fill("Gasolina");
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Gasto guardado")).toBeVisible();
    const row = page.getByRole("row").filter({ hasText: "Gasolina" });
    await expect(row).toContainText("Transporte");
    await expect(row).toContainText("Efectivo");
    await expect(row).toContainText("−$1,500.00");
    await expect(page.getByRole("row").filter({ hasText: "Supermercado" })).toHaveCount(0);
  });

  test("una categoria borrada con el formulario abierto muestra el error de la API", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await createCategory(request, session, "Alimentación");
    const temporary = await createCategory(request, session, "Temporal");
    await page.goto("/expenses");

    await page.getByRole("button", { name: "Registrar gasto" }).click();
    const dialog = page.getByRole("dialog", { name: "Nuevo gasto" });
    await dialog.getByLabel("Monto").fill("50");
    await pickOption(page, "Categoría", "Temporal");
    await dialog.getByText("Efectivo").click();
    await deleteCategory(request, session, temporary.id);
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();

    await expect(dialog.getByText("La categoría no es válida")).toBeVisible();
    await expect(dialog).toBeVisible();
  });

  test("editar un gasto eliminado muestra el aviso y actualiza la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    await createExpense(request, session, { categoryId: food.id, amount: 100, date: "2026-12-01", description: "Almuerzo" });
    const gone = await createExpense(request, session, {
      categoryId: food.id,
      amount: 200,
      date: "2026-12-02",
      description: "Supermercado",
    });
    await page.goto("/expenses");

    await page.getByRole("button", { name: "Editar Supermercado" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar gasto" });
    await deleteExpense(request, session, gone.id);
    await dialog.getByLabel("Monto").fill("250");
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();

    await expect(page.getByRole("dialog", { name: "Este gasto ya no existe" })).toBeVisible();
    await page.getByRole("button", { name: "Entendido" }).click();
    await expect(page.getByRole("row").filter({ hasText: "Supermercado" })).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: "Almuerzo" })).toBeVisible();
  });
});

test.describe("gastos, eliminar", () => {
  test("confirmar elimina el gasto y actualiza la paginacion", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedNumberedExpenses(request, session);
    await page.goto("/expenses");
    await expect(page.getByText(`Mostrando 1–${PAGE_SIZE} de ${TOTAL_EXPENSES}`)).toBeVisible();

    await page.getByRole("button", { name: "Eliminar Gasto 11" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar este gasto?" });
    await expect(dialog).toContainText("«Gasto 11» de $111.00 del 11 dic");
    await dialog.getByRole("button", { name: "Eliminar gasto" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByText("Gasto eliminado")).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Gasto 11" })).toHaveCount(0);
    await expect(page.getByText(`Mostrando 1–${PAGE_SIZE} de ${PAGE_SIZE}`)).toBeVisible();
  });

  test("eliminar el unico gasto de la ultima pagina vuelve a la pagina anterior", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    await seedNumberedExpenses(request, session);
    await page.goto("/expenses");
    await page.getByRole("button", { name: "Siguiente" }).click();
    await expect(page.getByText(`Mostrando ${TOTAL_EXPENSES}–${TOTAL_EXPENSES} de ${TOTAL_EXPENSES}`)).toBeVisible();

    await page.getByRole("button", { name: /^Eliminar Gasto/ }).click();
    await page.getByRole("dialog", { name: "¿Eliminar este gasto?" }).getByRole("button", { name: "Eliminar gasto" }).click();

    await expect(page.getByText(`Mostrando 1–${PAGE_SIZE} de ${PAGE_SIZE}`)).toBeVisible();
    await expect(page.getByRole("row").filter({ hasText: "Gasto " })).toHaveCount(PAGE_SIZE);
  });

  test("cancelar conserva el gasto", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Alimentación");
    await createExpense(request, session, {
      categoryId: category.id,
      amount: 2340,
      date: "2026-12-08",
      description: "Supermercado",
    });
    await page.goto("/expenses");

    await page.getByRole("button", { name: "Eliminar Supermercado" }).click();
    const dialog = page.getByRole("dialog", { name: "¿Eliminar este gasto?" });
    await dialog.getByRole("button", { name: "Cancelar" }).click();

    await expect(dialog).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: "Supermercado" })).toBeVisible();
    await expect(page.getByText("Gasto eliminado")).toHaveCount(0);
  });

  test("eliminar un gasto que ya no existe muestra el aviso y actualiza la lista", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const category = await createCategory(request, session, "Alimentación");
    await createExpense(request, session, { categoryId: category.id, amount: 100, date: "2026-12-01", description: "Almuerzo" });
    const gone = await createExpense(request, session, {
      categoryId: category.id,
      amount: 200,
      date: "2026-12-02",
      description: "Supermercado",
    });
    await page.goto("/expenses");

    await page.getByRole("button", { name: "Eliminar Supermercado" }).click();
    await deleteExpense(request, session, gone.id);
    await page.getByRole("dialog", { name: "¿Eliminar este gasto?" }).getByRole("button", { name: "Eliminar gasto" }).click();

    await expect(page.getByRole("dialog", { name: "Este gasto ya no existe" })).toBeVisible();
    await page.getByRole("button", { name: "Entendido" }).click();
    await expect(page.getByRole("row").filter({ hasText: "Supermercado" })).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: "Almuerzo" })).toBeVisible();
  });
});

async function seedNumberedExpenses(request: APIRequestContext, session: TestSession) {
  const category = await createCategory(request, session, "Varios");
  for (let day = 1; day <= TOTAL_EXPENSES; day++) {
    await createExpense(request, session, {
      categoryId: category.id,
      amount: 100 + day,
      date: `2026-12-${String(day).padStart(2, "0")}`,
      description: `Gasto ${day}`,
    });
  }
}

async function seedFilterData(page: Page, request: APIRequestContext) {
  const session: TestSession = await signInNewUser(page, request);
  const food = await createCategory(request, session, "Alimentación");
  const transport = await createCategory(request, session, "Transporte");
  await createExpense(request, session, {
    categoryId: food.id,
    amount: 2340,
    date: "2026-12-01",
    description: "Supermercado",
    paymentMethod: "Card",
  });
  await createExpense(request, session, {
    categoryId: food.id,
    amount: 420,
    date: "2026-12-10",
    description: "Almuerzo",
    paymentMethod: "Cash",
  });
  await createExpense(request, session, {
    categoryId: transport.id,
    amount: 1500,
    date: "2026-12-20",
    description: "Gasolina",
    paymentMethod: "Cash",
  });
  return { food, transport };
}

function expenseRows(page: Page) {
  return page.getByRole("row").filter({ hasText: /Supermercado|Almuerzo|Gasolina/ });
}

async function pickOption(page: Page, selectName: string, optionName: string) {
  await page.getByRole("combobox", { name: selectName }).click();
  await page.getByRole("option", { name: optionName }).click();
}

test.describe("gastos, filtros", () => {
  test("desde y hasta limitan la lista por fecha", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");
    await expect(expenseRows(page)).toHaveCount(3);

    await page.getByLabel("Desde").fill("2026-12-05");
    await expect(expenseRows(page)).toHaveCount(2);

    await page.getByLabel("Hasta").fill("2026-12-15");
    await expect(expenseRows(page)).toHaveCount(1);
    await expect(expenseRows(page)).toContainText("Almuerzo");
    await expect(page).toHaveURL(/from=2026-12-05&to=2026-12-15/);
    await expect(page.getByText("2 filtros activos")).toBeVisible();
  });

  test("categoria y metodo filtran solos y combinados", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");

    await pickOption(page, "Categoría", "Alimentación");
    await expect(expenseRows(page)).toHaveCount(2);
    await expect(page.getByText("1 filtro activo")).toBeVisible();

    await pickOption(page, "Método de pago", "Efectivo");
    await expect(expenseRows(page)).toHaveCount(1);
    await expect(expenseRows(page)).toContainText("Almuerzo");
    await expect(page.getByText("2 filtros activos")).toBeVisible();

    await pickOption(page, "Categoría", "Todas");
    await expect(expenseRows(page)).toHaveCount(2);
    await expect(page.getByText("1 filtro activo")).toBeVisible();
  });

  test("limpiar filtros restaura la lista completa", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");
    await pickOption(page, "Método de pago", "Tarjeta");
    await expect(expenseRows(page)).toHaveCount(1);

    await page.getByRole("button", { name: "Limpiar filtros" }).click();

    await expect(expenseRows(page)).toHaveCount(3);
    await expect(page).not.toHaveURL(/method=/);
    await expect(page.getByText(/filtros? activos?/)).toHaveCount(0);
  });

  test("un rango invertido muestra su error sin llamar a la API", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");
    await page.getByLabel("Desde").fill("2026-12-20");
    await expect(expenseRows(page)).toHaveCount(1);

    let expenseRequests = 0;
    await page.route(EXPENSES_API, (route) => {
      expenseRequests++;
      return route.continue();
    });
    await page.getByLabel("Hasta").fill("2026-12-01");

    await expect(page.getByText("La fecha inicial no puede ser posterior a la fecha final", { exact: true })).toBeVisible();
    await expect(page.getByRole("heading", { name: "Revisa el rango de fechas" })).toBeVisible();
    expect(expenseRequests).toBe(0);
  });

  test("sin resultados muestra el aviso y limpiar recupera la lista", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/expenses");

    await pickOption(page, "Categoría", "Transporte");
    await pickOption(page, "Método de pago", "Tarjeta");

    await expect(page.getByRole("heading", { name: "Ningún gasto coincide con los filtros" })).toBeVisible();

    await page.getByRole("main").getByRole("button", { name: "Limpiar filtros" }).last().click();

    await expect(expenseRows(page)).toHaveCount(3);
  });

  test("ver sus gastos desde una categoria bloqueada llega filtrado", async ({ page, request }) => {
    await seedFilterData(page, request);
    await page.goto("/categories");

    await page.getByRole("button", { name: "Eliminar Transporte" }).click();
    await page.getByRole("dialog", { name: "¿Eliminar «Transporte»?" }).getByRole("button", { name: "Eliminar categoría" }).click();
    await page.getByRole("dialog", { name: "No puedes eliminar «Transporte»" }).getByRole("link", { name: "Ver sus gastos" }).click();

    await expect(page).toHaveURL(/\/expenses\?category=\d+/);
    await expect(expenseRows(page)).toHaveCount(1);
    await expect(expenseRows(page)).toContainText("Gasolina");
  });
});

test.describe("gastos, movil", () => {
  test.use({ viewport: { width: 375, height: 812 } });

  test("se puede editar y eliminar un gasto desde el telefono", async ({ page, request }) => {
    const session = await signInNewUser(page, request);
    const food = await createCategory(request, session, "Alimentación");
    await createExpense(request, session, { categoryId: food.id, amount: 100, date: "2026-12-01", description: "Almuerzo" });
    await createExpense(request, session, { categoryId: food.id, amount: 200, date: "2026-12-02", description: "Cena" });
    await page.goto("/expenses");

    await page.getByRole("button", { name: "Editar Almuerzo" }).click();
    const dialog = page.getByRole("dialog", { name: "Editar gasto" });
    await dialog.getByLabel("Monto").fill("150");
    await dialog.getByRole("button", { name: "Guardar gasto" }).click();
    await expect(dialog).toHaveCount(0);
    await expect(page.getByRole("row").filter({ hasText: "Almuerzo" })).toContainText("−$150.00");

    await page.getByRole("button", { name: "Eliminar Cena" }).click();
    await page.getByRole("dialog", { name: "¿Eliminar este gasto?" }).getByRole("button", { name: "Eliminar gasto" }).click();
    await expect(page.getByRole("row").filter({ hasText: "Cena" })).toHaveCount(0);
  });
});
