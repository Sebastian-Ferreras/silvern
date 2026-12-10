"use client";

import { usePathname, useRouter, useSearchParams, type ReadonlyURLSearchParams } from "next/navigation";
import { useEffect, useMemo, useRef } from "react";

import { EMPTY_FILTERS, type ExpenseFilters } from "./api";
import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";

const ISO_DATE_PATTERN = /^\d{4}-\d{2}-\d{2}$/;

const PARAM = { from: "from", to: "to", category: "category", method: "method" } as const;

function readDate(value: string | null): string {
  return value && ISO_DATE_PATTERN.test(value) ? value : "";
}

function readCategoryId(value: string | null): number | null {
  const id = Number(value);
  return Number.isInteger(id) && id > 0 ? id : null;
}

function readMethod(value: string | null): PaymentMethod | null {
  return value !== null && value in PAYMENT_METHODS ? (value as PaymentMethod) : null;
}

function parseFilters(params: ReadonlyURLSearchParams): ExpenseFilters {
  return {
    from: readDate(params.get(PARAM.from)),
    to: readDate(params.get(PARAM.to)),
    categoryId: readCategoryId(params.get(PARAM.category)),
    method: readMethod(params.get(PARAM.method)),
  };
}

function toSearch(filters: ExpenseFilters): string {
  const params = new URLSearchParams();
  if (filters.from) params.set(PARAM.from, filters.from);
  if (filters.to) params.set(PARAM.to, filters.to);
  if (filters.categoryId !== null) params.set(PARAM.category, String(filters.categoryId));
  if (filters.method) params.set(PARAM.method, filters.method);
  return params.toString();
}

export function useExpenseFilters() {
  const params = useSearchParams();
  const router = useRouter();
  const pathname = usePathname();
  const filters = useMemo(() => parseFilters(params), [params]);

  // La URL tarda en reflejar un cambio, y dos cambios seguidos partirian de los mismos filtros y perderian el primero
  const latestFilters = useRef(filters);
  useEffect(() => {
    latestFilters.current = filters;
  }, [filters]);

  function replaceFilters(next: ExpenseFilters) {
    latestFilters.current = next;
    const search = toSearch(next);
    router.replace(search ? `${pathname}?${search}` : pathname, { scroll: false });
  }

  const activeCount = Object.values(filters).filter((value) => value !== "" && value !== null).length;
  // Las fechas aaaa-mm-dd se ordenan igual como texto que como fecha
  const hasInvalidRange = filters.from !== "" && filters.to !== "" && filters.from > filters.to;

  return {
    filters,
    activeCount,
    hasInvalidRange,
    updateFilters: (patch: Partial<ExpenseFilters>) => replaceFilters({ ...latestFilters.current, ...patch }),
    clearFilters: () => replaceFilters(EMPTY_FILTERS),
  };
}
