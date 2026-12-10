import { useMutation, useQueryClient } from "@tanstack/react-query";

import { CATEGORIES_QUERY_KEY } from "@/features/categories/api";
import { parseAmount } from "@/lib/amount";
import { apiClient } from "@/lib/api/client";
import { isNotFound, readApiFailure, type ApiFailure } from "@/lib/api/problem";
import { SUMMARY_QUERY_KEY } from "@/lib/query/keys";

import { EXPENSES_QUERY_KEY, type Expense } from "./api";
import { isPaymentMethod, type ExpenseValues } from "./schemas";

export class ExpenseRequestError extends Error {
  constructor(readonly failure: ApiFailure) {
    super(failure.message);
  }
}

function toRequestBody(values: ExpenseValues) {
  if (!isPaymentMethod(values.paymentMethod)) throw new Error("Método de pago inválido");

  return {
    amount: parseAmount(values.amount),
    date: values.date,
    description: values.description.trim() || null,
    categoryId: Number(values.categoryId),
    paymentMethod: values.paymentMethod,
  };
}

function useRefreshAfterChange() {
  const queryClient = useQueryClient();

  // Las metricas de categorias y el resumen dependen de los gastos
  return () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: EXPENSES_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: CATEGORIES_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: SUMMARY_QUERY_KEY }),
    ]);
}

export function useSaveExpense(expense?: Expense) {
  const refresh = useRefreshAfterChange();

  return useMutation({
    mutationFn: async (values: ExpenseValues) => {
      const body = toRequestBody(values);
      const { error, response } = expense
        ? await apiClient.PUT("/api/expenses/{id}", { params: { path: { id: expense.id } }, body })
        : await apiClient.POST("/api/expenses", { body });

      if (!response.ok) throw new ExpenseRequestError(readApiFailure(response.status, error));
    },
    onSuccess: refresh,
    // Solo si el gasto ya no existe porque con otro error recargar las categorias vaciaria el selector y taparia el error de la API
    onError: (error) => {
      if (error instanceof ExpenseRequestError && isNotFound(error.failure)) void refresh();
    },
  });
}

export function useDeleteExpense(expense: Expense) {
  const refresh = useRefreshAfterChange();

  return useMutation({
    mutationFn: async () => {
      const { error, response } = await apiClient.DELETE("/api/expenses/{id}", {
        params: { path: { id: expense.id } },
      });

      if (!response.ok) throw new ExpenseRequestError(readApiFailure(response.status, error));
    },
    onSuccess: refresh,
    onError: (error) => {
      if (error instanceof ExpenseRequestError && isNotFound(error.failure)) void refresh();
    },
  });
}
