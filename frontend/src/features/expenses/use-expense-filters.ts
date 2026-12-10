"use client";

import { DATE_RANGE_FIELDS, useUrlFilters, type FilterFields } from "@/lib/filters/use-url-filters";

import { EMPTY_FILTERS, type ExpenseFilters } from "./api";
import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";

function readCategoryId(value: string | null): number | null {
  const id = Number(value);
  return Number.isInteger(id) && id > 0 ? id : null;
}

function readMethod(value: string | null): PaymentMethod | null {
  return value !== null && value in PAYMENT_METHODS ? (value as PaymentMethod) : null;
}

const EXPENSE_FILTER_FIELDS: FilterFields<ExpenseFilters> = {
  ...DATE_RANGE_FIELDS,
  categoryId: { param: "category", read: readCategoryId },
  method: { param: "method", read: readMethod },
};

export function useExpenseFilters() {
  return useUrlFilters({ fields: EXPENSE_FILTER_FIELDS, empty: EMPTY_FILTERS });
}
