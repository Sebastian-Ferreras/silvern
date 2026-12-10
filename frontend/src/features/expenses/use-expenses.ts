import { keepPreviousData, useQuery } from "@tanstack/react-query";

import { EXPENSES_QUERY_KEY, fetchExpensePage, type ExpenseFilters } from "./api";

export function useExpenses(page: number, filters: ExpenseFilters, enabled: boolean) {
  return useQuery({
    queryKey: [...EXPENSES_QUERY_KEY, { page, filters }],
    queryFn: () => fetchExpensePage(page, filters),
    placeholderData: keepPreviousData,
    enabled,
  });
}
