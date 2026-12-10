import type { YearMonth } from "@/lib/use-current-month";

export const HOME_PATH = "/";
export const EXPENSES_PATH = "/expenses";
export const INCOMES_PATH = "/incomes";
export const CATEGORIES_PATH = "/categories";
export const BUDGETS_PATH = "/budgets";

export function getMonthHref(path: string, { year, month }: YearMonth): string {
  return `${path}?year=${year}&month=${month}`;
}
