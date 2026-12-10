import { useMutation, useQueryClient } from "@tanstack/react-query";

import { parseAmount } from "@/lib/amount";
import { apiClient } from "@/lib/api/client";
import { isNotFound, readApiFailure } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";
import { SUMMARY_QUERY_KEY } from "@/lib/query/keys";

import { BUDGETS_QUERY_KEY, type Budget } from "./api";
import type { BudgetValues } from "./schemas";

function toRequestBody(values: BudgetValues) {
  return {
    categoryId: Number(values.categoryId),
    year: Number(values.year),
    month: Number(values.month),
    limitAmount: parseAmount(values.limitAmount),
  };
}

function useRefreshAfterChange() {
  const queryClient = useQueryClient();

  // El resumen del mes trae el limite de cada categoria
  return () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: BUDGETS_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: SUMMARY_QUERY_KEY }),
    ]);
}

export function useSaveBudget(budget?: Budget) {
  const refresh = useRefreshAfterChange();

  return useMutation({
    mutationFn: async (values: BudgetValues) => {
      const body = toRequestBody(values);
      const { error, response } = budget
        ? await apiClient.PUT("/api/budgets/{id}", { params: { path: { id: budget.id } }, body })
        : await apiClient.POST("/api/budgets", { body });

      if (!response.ok) throw new ApiRequestError(readApiFailure(response.status, error));
    },
    onSuccess: refresh,
    onError: (error) => {
      if (error instanceof ApiRequestError && isNotFound(error.failure)) void refresh();
    },
  });
}

export function useDeleteBudget(budget: Budget) {
  const refresh = useRefreshAfterChange();

  return useMutation({
    mutationFn: async () => {
      const { error, response } = await apiClient.DELETE("/api/budgets/{id}", {
        params: { path: { id: budget.id } },
      });

      if (!response.ok) throw new ApiRequestError(readApiFailure(response.status, error));
    },
    onSuccess: refresh,
    onError: (error) => {
      if (error instanceof ApiRequestError && isNotFound(error.failure)) void refresh();
    },
  });
}
