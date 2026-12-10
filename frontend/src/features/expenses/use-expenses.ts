import { keepPreviousData, useQuery } from "@tanstack/react-query";

import { EXPENSES_QUERY_KEY, fetchExpensePage } from "./api";

export function useExpenses(page: number) {
  return useQuery({
    queryKey: [...EXPENSES_QUERY_KEY, { page }],
    queryFn: () => fetchExpensePage(page),
    placeholderData: keepPreviousData,
  });
}
