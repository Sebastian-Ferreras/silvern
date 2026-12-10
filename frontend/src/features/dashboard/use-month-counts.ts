import { useQuery } from "@tanstack/react-query";

import { EMPTY_FILTERS as EMPTY_EXPENSE_FILTERS, EXPENSES_QUERY_KEY, fetchExpensePage } from "@/features/expenses/api";
import { EMPTY_FILTERS as EMPTY_INCOME_FILTERS, fetchIncomePage, INCOMES_QUERY_KEY } from "@/features/incomes/api";
import { toIsoDate } from "@/lib/format";
import type { YearMonth } from "@/lib/use-current-month";

const FIRST_PAGE = 1;

export type MonthCounts = { incomes?: number; expenses?: number };

function getMonthRange({ year, month }: YearMonth) {
  return { from: toIsoDate(new Date(year, month - 1, 1)), to: toIsoDate(new Date(year, month, 0)) };
}

// Se usa la misma forma de clave que los listados para que sus mutaciones tambien refresquen los conteos
export function useMonthCounts(period: YearMonth | null): MonthCounts {
  const range = period ? getMonthRange(period) : { from: "", to: "" };
  const expenseFilters = { ...EMPTY_EXPENSE_FILTERS, ...range };
  const incomeFilters = { ...EMPTY_INCOME_FILTERS, ...range };

  const expenses = useQuery({
    queryKey: [...EXPENSES_QUERY_KEY, { page: FIRST_PAGE, filters: expenseFilters }],
    queryFn: () => fetchExpensePage(FIRST_PAGE, expenseFilters),
    enabled: period !== null,
  });
  const incomes = useQuery({
    queryKey: [...INCOMES_QUERY_KEY, { page: FIRST_PAGE, filters: incomeFilters }],
    queryFn: () => fetchIncomePage(FIRST_PAGE, incomeFilters),
    enabled: period !== null,
  });

  return { expenses: expenses.data?.totalCount, incomes: incomes.data?.totalCount };
}
