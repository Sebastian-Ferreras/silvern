import { useMutation, useQueryClient } from "@tanstack/react-query";

import { apiClient } from "@/lib/api/client";
import { readApiFailure } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";

import { CATEGORIES_QUERY_KEY, type Category } from "./api";
import type { CategoryValues } from "./schemas";

export function useSaveCategory(category?: Category) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (values: CategoryValues) => {
      const { error, response } = category
        ? await apiClient.PUT("/api/categories/{id}", { params: { path: { id: category.id } }, body: values })
        : await apiClient.POST("/api/categories", { body: values });

      if (!response.ok) throw new ApiRequestError(readApiFailure(response.status, error));
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CATEGORIES_QUERY_KEY }),
  });
}

export function useDeleteCategory(category: Category) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async () => {
      const { error, response } = await apiClient.DELETE("/api/categories/{id}", {
        params: { path: { id: category.id } },
      });

      if (!response.ok) throw new ApiRequestError(readApiFailure(response.status, error));
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: CATEGORIES_QUERY_KEY }),
  });
}
