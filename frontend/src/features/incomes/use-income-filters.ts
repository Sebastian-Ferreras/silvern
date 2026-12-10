"use client";

import { DATE_RANGE_FIELDS, useUrlFilters } from "@/lib/filters/use-url-filters";

import { EMPTY_FILTERS } from "./api";

export function useIncomeFilters() {
  return useUrlFilters({ fields: DATE_RANGE_FIELDS, empty: EMPTY_FILTERS });
}
