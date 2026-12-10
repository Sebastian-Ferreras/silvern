import type { Page } from "@playwright/test";

export function kpiCard(page: Page, label: "Ingresos" | "Gastos" | "Balance") {
  return page.getByRole("region", { name: label });
}

export function categoryCard(page: Page) {
  return page.getByRole("region", { name: "Gasto por categoría" });
}

export function categoryRow(page: Page, name: string) {
  return categoryCard(page).getByRole("listitem").filter({ hasText: name });
}
