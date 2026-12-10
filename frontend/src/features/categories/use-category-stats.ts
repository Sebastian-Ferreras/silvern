import { useQueries } from "@tanstack/react-query";

import { EXPENSES_QUERY_KEY } from "@/features/expenses/api";
import { useMonthlySummary } from "@/features/summary/use-monthly-summary";
import { toIsoDate } from "@/lib/format";
import { useCurrentMonth } from "@/lib/use-current-month";

import { fetchCategoryExpenseCount, type Category } from "./api";

export type CategoryStats = { count: number; spent: number; sharePercent: number };

export type CategoryStatsState = { status: "pending" } | { status: "error" } | { status: "ready"; stats: CategoryStats };

// El conteo usa el mismo mes que el monto para que el mosaico no mezcle periodos
function monthRange(year: number, month: number): [string, string] {
  return [toIsoDate(new Date(year, month - 1, 1)), toIsoDate(new Date(year, month, 0))];
}

export function useCategoryStats(categories: Category[]): Map<number, CategoryStatsState> {
  const period = useCurrentMonth();
  const summary = useMonthlySummary(period);
  const counts = useQueries({
    queries: categories.map((category) => ({
      queryKey: [...EXPENSES_QUERY_KEY, "count", category.id, period?.year, period?.month],
      queryFn: () => fetchCategoryExpenseCount(category.id, ...monthRange(period!.year, period!.month)),
      enabled: period !== null,
    })),
  });

  const spentByCategory = new Map(summary.data?.categories.map((item) => [item.categoryId, item.spent]));

  const states = new Map<number, CategoryStatsState>();
  categories.forEach((category, index) => {
    const count = counts[index];
    if (summary.isError || count.isError) {
      states.set(category.id, { status: "error" });
    } else if (!summary.data || count.data === undefined) {
      states.set(category.id, { status: "pending" });
    } else {
      const total = summary.data.totalExpenses;
      const spent = spentByCategory.get(category.id) ?? 0;
      const sharePercent = total > 0 ? Math.round((spent / total) * 100) : 0;
      states.set(category.id, { status: "ready", stats: { count: count.data, spent, sharePercent } });
    }
  });
  return states;
}
