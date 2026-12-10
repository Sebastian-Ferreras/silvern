import { useQuery } from "@tanstack/react-query";

import { useMonthlySummary } from "@/features/summary/use-monthly-summary";
import type { YearMonth } from "@/lib/use-current-month";

import { BUDGETS_QUERY_KEY, fetchMonthBudgets, type Budget } from "./api";

export type BudgetOverviewItem = Budget & { spent: number };

export type UnbudgetedCategory = { categoryId: number; categoryName: string; spent: number };

export type BudgetOverview =
  | { status: "pending" }
  | { status: "error"; retry: () => void }
  | { status: "ready"; budgets: BudgetOverviewItem[]; unbudgeted: UnbudgetedCategory[] };

// El listado de presupuestos trae el id y el limite y el resumen trae lo gastado en cada categoria
export function useBudgetOverview(period: YearMonth | null): BudgetOverview {
  const budgets = useQuery({
    queryKey: [...BUDGETS_QUERY_KEY, period?.year, period?.month],
    queryFn: () => fetchMonthBudgets(period!.year, period!.month),
    enabled: period !== null,
  });
  const summary = useMonthlySummary(period);

  if (budgets.isError || summary.isError) {
    return {
      status: "error",
      retry: () => {
        if (budgets.isError) void budgets.refetch();
        if (summary.isError) void summary.refetch();
      },
    };
  }
  if (!budgets.data || !summary.data) return { status: "pending" };

  const spentByCategory = new Map(summary.data.categories.map((item) => [item.categoryId, item.spent]));
  const items = budgets.data
    .map((budget) => ({ ...budget, spent: spentByCategory.get(budget.categoryId) ?? 0 }))
    .sort((a, b) => b.spent - a.spent || a.categoryName.localeCompare(b.categoryName, "es"));

  // El resumen solo trae categorias con gasto o con limite y ya viene ordenado por gasto
  const unbudgeted = summary.data.categories
    .filter((item) => item.limit === null)
    .map(({ categoryId, categoryName, spent }) => ({ categoryId, categoryName, spent }));

  return { status: "ready", budgets: items, unbudgeted };
}
