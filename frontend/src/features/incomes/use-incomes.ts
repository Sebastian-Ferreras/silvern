import { keepPreviousData, useQuery } from "@tanstack/react-query";

import { fetchIncomePage, INCOMES_QUERY_KEY } from "./api";

export function useIncomes(page: number) {
  return useQuery({
    queryKey: [...INCOMES_QUERY_KEY, { page }],
    queryFn: () => fetchIncomePage(page),
    placeholderData: keepPreviousData,
  });
}
