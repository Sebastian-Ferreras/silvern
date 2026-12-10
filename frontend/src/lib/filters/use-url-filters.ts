"use client";

import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { useEffect, useMemo, useRef } from "react";

export type FilterValue = string | number | null;

export type DateRangeFilters = { from: string; to: string };

export type FilterField<V extends FilterValue> = {
  param: string;
  read: (value: string | null) => V;
};

export type FilterFields<T extends DateRangeFilters> = { [K in keyof T]: FilterField<T[K] & FilterValue> };

const ISO_DATE_PATTERN = /^\d{4}-\d{2}-\d{2}$/;

export function readIsoDate(value: string | null): string {
  return value && ISO_DATE_PATTERN.test(value) ? value : "";
}

export const DATE_RANGE_FIELDS: FilterFields<DateRangeFilters> = {
  from: { param: "from", read: readIsoDate },
  to: { param: "to", read: readIsoDate },
};

function isActive(value: FilterValue): boolean {
  return value !== "" && value !== null;
}

function parseFilters<T extends DateRangeFilters>(fields: FilterFields<T>, params: Pick<URLSearchParams, "get">): T {
  const filters: Partial<T> = {};
  for (const key of Object.keys(fields) as (keyof T)[]) {
    filters[key] = fields[key].read(params.get(fields[key].param));
  }
  return filters as T;
}

function toSearch<T extends DateRangeFilters>(fields: FilterFields<T>, filters: T): string {
  const params = new URLSearchParams();
  for (const key of Object.keys(fields) as (keyof T)[]) {
    const value = filters[key] as FilterValue;
    if (isActive(value)) params.set(fields[key].param, String(value));
  }
  return params.toString();
}

type UrlFiltersOptions<T extends DateRangeFilters> = {
  fields: FilterFields<T>;
  empty: T;
};

export function useUrlFilters<T extends DateRangeFilters>({ fields, empty }: UrlFiltersOptions<T>) {
  const params = useSearchParams();
  const router = useRouter();
  const pathname = usePathname();
  const filters = useMemo(() => parseFilters(fields, params), [fields, params]);

  // La URL tarda en reflejar un cambio, y dos cambios seguidos partirian de los mismos filtros y perderian el primero
  const latestFilters = useRef(filters);
  useEffect(() => {
    latestFilters.current = filters;
  }, [filters]);

  function replaceFilters(next: T) {
    latestFilters.current = next;
    const search = toSearch(fields, next);
    router.replace(search ? `${pathname}?${search}` : pathname, { scroll: false });
  }

  const activeCount = (Object.values(filters) as FilterValue[]).filter(isActive).length;
  // Las fechas aaaa-mm-dd se ordenan igual como texto que como fecha
  const hasInvalidRange = filters.from !== "" && filters.to !== "" && filters.from > filters.to;

  return {
    filters,
    activeCount,
    hasInvalidRange,
    updateFilters: (patch: Partial<T>) => replaceFilters({ ...latestFilters.current, ...patch }),
    clearFilters: () => replaceFilters(empty),
  };
}
