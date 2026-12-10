import { useQuery } from "@tanstack/react-query";

import { SUMMARY_QUERY_KEY } from "@/lib/query/keys";
import type { YearMonth } from "@/lib/use-current-month";

import { fetchMonthlySummary } from "./api";

export function useMonthlySummary(period: YearMonth | null) {
  return useQuery({
    queryKey: [...SUMMARY_QUERY_KEY, period?.year, period?.month],
    queryFn: () => fetchMonthlySummary(period!.year, period!.month),
    enabled: period !== null,
  });
}
