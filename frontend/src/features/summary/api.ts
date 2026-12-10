import { apiClient } from "@/lib/api/client";

export type CategorySummary = {
  categoryId: number;
  categoryName: string;
  spent: number;
  limit: number | null;
  usedPercentage: number | null;
};

export type MonthlySummary = {
  totalExpenses: number;
  totalIncomes: number;
  balance: number;
  categories: CategorySummary[];
};

export async function fetchMonthlySummary(year: number, month: number): Promise<MonthlySummary> {
  const { data, error } = await apiClient.GET("/api/summary/{year}/{month}", { params: { path: { year, month } } });
  if (error || !data) throw new Error("No se pudo cargar el resumen del mes");

  const categories = (data.categories ?? []).flatMap((item) =>
    item.categoryId === undefined
      ? []
      : [
          {
            categoryId: item.categoryId,
            categoryName: item.categoryName ?? "",
            spent: item.spent ?? 0,
            limit: item.budget ?? null,
            usedPercentage: item.usedPercentage ?? null,
          },
        ],
  );

  return {
    totalExpenses: data.totalExpenses ?? 0,
    totalIncomes: data.totalIncomes ?? 0,
    balance: data.balance ?? 0,
    categories,
  };
}
