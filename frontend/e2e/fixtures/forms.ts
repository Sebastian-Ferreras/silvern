import type { Page } from "@playwright/test";

export async function pickOption(page: Page, selectName: string, optionName: string) {
  await page.getByRole("combobox", { name: selectName }).click();
  await page.getByRole("option", { name: optionName }).click();
}
