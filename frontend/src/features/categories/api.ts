import { apiClient } from "@/lib/api/client";

export type Category = { id: number; name: string };

export const CATEGORIES_QUERY_KEY = ["categories"] as const;

// Coincide con MaxPageSize del backend
const CATEGORIES_PAGE_SIZE = 100;

export async function fetchAllCategories(): Promise<Category[]> {
  const { data, error } = await apiClient.GET("/api/categories", {
    params: { query: { Page: 1, PageSize: CATEGORIES_PAGE_SIZE } },
  });
  if (error || !data) throw new Error("No se pudieron cargar las categorías");

  return (data.items ?? []).flatMap((item) =>
    item.id === undefined || !item.name ? [] : [{ id: item.id, name: item.name }],
  );
}
