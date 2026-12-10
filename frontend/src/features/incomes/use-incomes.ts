import { keepPreviousData, useQuery } from "@tanstack/react-query";

import { fetchIncomePage, INCOMES_QUERY_KEY, type IncomeFilters } from "./api";

export function useIncomes(page: number, filters: IncomeFilters, enabled: boolean) {
  return useQuery({
    queryKey: [...INCOMES_QUERY_KEY, { page, filters }],
    queryFn: () => fetchIncomePage(page, filters),
    placeholderData: keepPreviousData,
    enabled,
  });
}
