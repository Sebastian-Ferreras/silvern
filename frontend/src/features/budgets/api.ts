import { apiClient } from "@/lib/api/client";

export type Budget = {
  id: number;
  categoryId: number;
  categoryName: string;
  year: number;
  month: number;
  limit: number;
};

export const BUDGETS_QUERY_KEY = ["budgets"] as const;

// Coincide con MaxPageSize del backend y alcanza para todas las categorias de un mes
const BUDGETS_PAGE_SIZE = 100;

export async function fetchMonthBudgets(year: number, month: number): Promise<Budget[]> {
  const { data, error } = await apiClient.GET("/api/budgets", {
    params: { query: { Year: year, Month: month, Page: 1, PageSize: BUDGETS_PAGE_SIZE } },
  });
  if (error || !data) throw new Error("No se pudieron cargar los presupuestos");

  return (data.items ?? []).flatMap((item) =>
    item.id === undefined ||
    item.categoryId === undefined ||
    item.year === undefined ||
    item.month === undefined ||
    item.limitAmount === undefined
      ? []
      : [
          {
            id: item.id,
            categoryId: item.categoryId,
            categoryName: item.categoryName ?? "",
            year: item.year,
            month: item.month,
            limit: item.limitAmount,
          },
        ],
  );
}
