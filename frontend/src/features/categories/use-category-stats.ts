import { useQueries, useQuery } from "@tanstack/react-query";
import { useEffect, useState } from "react";

import { EXPENSES_QUERY_KEY } from "@/features/expenses/api";
import { toIsoDate } from "@/lib/format";
import { SUMMARY_QUERY_KEY } from "@/lib/query/keys";

import { fetchCategoryExpenseCount, fetchMonthSpending, type Category } from "./api";

export type CategoryStats = { count: number; spent: number; sharePercent: number };

export type CategoryStatsState = { status: "pending" } | { status: "error" } | { status: "ready"; stats: CategoryStats };

// El conteo usa el mismo mes que el monto para que el mosaico no mezcle periodos
function monthRange(year: number, month: number): [string, string] {
  return [toIsoDate(new Date(year, month - 1, 1)), toIsoDate(new Date(year, month, 0))];
}

export function useCategoryStats(categories: Category[]): Map<number, CategoryStatsState> {
  // La fecha actual no se puede leer al renderizar porque el prerender la congelaria en el build
  const [period, setPeriod] = useState<{ year: number; month: number } | null>(null);
  useEffect(() => {
    const today = new Date();
    // eslint-disable-next-line react-hooks/set-state-in-effect
    setPeriod({ year: today.getFullYear(), month: today.getMonth() + 1 });
  }, []);

  const summary = useQuery({
    queryKey: [...SUMMARY_QUERY_KEY, period?.year, period?.month],
    queryFn: () => fetchMonthSpending(period!.year, period!.month),
    enabled: period !== null,
  });
  const counts = useQueries({
    queries: categories.map((category) => ({
      queryKey: [...EXPENSES_QUERY_KEY, "count", category.id, period?.year, period?.month],
      queryFn: () => fetchCategoryExpenseCount(category.id, ...monthRange(period!.year, period!.month)),
      enabled: period !== null,
    })),
  });

  const states = new Map<number, CategoryStatsState>();
  categories.forEach((category, index) => {
    const count = counts[index];
    if (summary.isError || count.isError) {
      states.set(category.id, { status: "error" });
    } else if (!summary.data || count.data === undefined) {
      states.set(category.id, { status: "pending" });
    } else {
      const spent = summary.data.spentByCategory.get(category.id) ?? 0;
      const sharePercent = summary.data.total > 0 ? Math.round((spent / summary.data.total) * 100) : 0;
      states.set(category.id, { status: "ready", stats: { count: count.data, spent, sharePercent } });
    }
  });
  return states;
}
