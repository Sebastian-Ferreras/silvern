import { useQuery } from "@tanstack/react-query";

import { CATEGORIES_QUERY_KEY, fetchAllCategories } from "./api";

export function useAllCategories() {
  return useQuery({ queryKey: CATEGORIES_QUERY_KEY, queryFn: fetchAllCategories });
}
