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

export type MonthSpending = { total: number; spentByCategory: Map<number, number> };

export async function fetchMonthSpending(year: number, month: number): Promise<MonthSpending> {
  const { data, error } = await apiClient.GET("/api/summary/{year}/{month}", { params: { path: { year, month } } });
  if (error || !data) throw new Error("No se pudo cargar el gasto del mes");

  const spentByCategory = new Map<number, number>();
  for (const item of data.categories ?? []) {
    if (item.categoryId !== undefined) spentByCategory.set(item.categoryId, item.spent ?? 0);
  }
  return { total: data.totalExpenses ?? 0, spentByCategory };
}

// Con PageSize 1 solo interesa el totalCount de la respuesta
export async function fetchCategoryExpenseCount(categoryId: number, from: string, to: string): Promise<number> {
  const { data, error } = await apiClient.GET("/api/expenses", {
    params: { query: { Page: 1, PageSize: 1, CategoryId: categoryId, From: from, To: to } },
  });
  if (error || !data) throw new Error("No se pudo contar los gastos de la categoría");
  return data.totalCount ?? 0;
}
