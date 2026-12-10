import { apiClient } from "@/lib/api/client";

import type { PaymentMethod } from "./payment-methods";

export type Expense = {
  id: number;
  amount: number;
  date: string;
  description: string | null;
  categoryId: number;
  categoryName: string;
  paymentMethod: PaymentMethod;
};

export type ExpenseFilters = {
  from: string;
  to: string;
  categoryId: number | null;
  method: PaymentMethod | null;
};

export const EMPTY_FILTERS: ExpenseFilters = { from: "", to: "", categoryId: null, method: null };

export type ExpensePage = {
  items: Expense[];
  page: number;
  totalCount: number;
  totalPages: number;
};

export const EXPENSES_QUERY_KEY = ["expenses"] as const;
export const EXPENSES_PAGE_SIZE = 10;
export const NO_DESCRIPTION_LABEL = "Sin descripción";

export async function fetchExpensePage(page: number, filters: ExpenseFilters): Promise<ExpensePage> {
  const { data, error } = await apiClient.GET("/api/expenses", {
    params: {
      query: {
        Page: page,
        PageSize: EXPENSES_PAGE_SIZE,
        From: filters.from || undefined,
        To: filters.to || undefined,
        CategoryId: filters.categoryId ?? undefined,
        PaymentMethod: filters.method ?? undefined,
      },
    },
  });
  if (error || !data) throw new Error("No se pudieron cargar los gastos");

  const items = (data.items ?? []).flatMap((item) =>
    item.id === undefined ||
    item.amount === undefined ||
    !item.date ||
    item.categoryId === undefined ||
    !item.paymentMethod
      ? []
      : [
          {
            id: item.id,
            amount: item.amount,
            date: item.date,
            description: item.description ?? null,
            categoryId: item.categoryId,
            categoryName: item.categoryName ?? "",
            paymentMethod: item.paymentMethod,
          },
        ],
  );

  return {
    items,
    page: data.page ?? page,
    totalCount: data.totalCount ?? 0,
    totalPages: data.totalPages ?? 1,
  };
}
