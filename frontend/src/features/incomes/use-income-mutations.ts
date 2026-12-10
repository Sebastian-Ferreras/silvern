import { useMutation, useQueryClient } from "@tanstack/react-query";

import { parseAmount } from "@/lib/amount";
import { apiClient } from "@/lib/api/client";
import { isNotFound, readApiFailure } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";
import { SUMMARY_QUERY_KEY } from "@/lib/query/keys";

import { INCOMES_QUERY_KEY, type Income } from "./api";
import type { IncomeValues } from "./schemas";

function toRequestBody(values: IncomeValues) {
  return {
    amount: parseAmount(values.amount),
    date: values.date,
    source: values.source.trim(),
    description: values.description.trim() || null,
  };
}

function useRefreshAfterChange() {
  const queryClient = useQueryClient();

  // El resumen del mes depende de los ingresos
  return () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: INCOMES_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: SUMMARY_QUERY_KEY }),
    ]);
}

export function useSaveIncome(income?: Income) {
  const refresh = useRefreshAfterChange();

  return useMutation({
    mutationFn: async (values: IncomeValues) => {
      const body = toRequestBody(values);
      const { error, response } = income
        ? await apiClient.PUT("/api/incomes/{id}", { params: { path: { id: income.id } }, body })
        : await apiClient.POST("/api/incomes", { body });

      if (!response.ok) throw new ApiRequestError(readApiFailure(response.status, error));
    },
    onSuccess: refresh,
    onError: (error) => {
      if (error instanceof ApiRequestError && isNotFound(error.failure)) void refresh();
    },
  });
}

export function useDeleteIncome(income: Income) {
  const refresh = useRefreshAfterChange();

  return useMutation({
    mutationFn: async () => {
      const { error, response } = await apiClient.DELETE("/api/incomes/{id}", {
        params: { path: { id: income.id } },
      });

      if (!response.ok) throw new ApiRequestError(readApiFailure(response.status, error));
    },
    onSuccess: refresh,
    onError: (error) => {
      if (error instanceof ApiRequestError && isNotFound(error.failure)) void refresh();
    },
  });
}
