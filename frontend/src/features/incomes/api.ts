import { apiClient } from "@/lib/api/client";

export type Income = {
  id: number;
  amount: number;
  date: string;
  source: string;
  description: string | null;
};

export type IncomePage = {
  items: Income[];
  page: number;
  totalCount: number;
  totalPages: number;
};

export const INCOMES_QUERY_KEY = ["incomes"] as const;
export const INCOMES_PAGE_SIZE = 10;

export async function fetchIncomePage(page: number): Promise<IncomePage> {
  const { data, error } = await apiClient.GET("/api/incomes", {
    params: { query: { Page: page, PageSize: INCOMES_PAGE_SIZE } },
  });
  if (error || !data) throw new Error("No se pudieron cargar los ingresos");

  const items = (data.items ?? []).flatMap((item) =>
    item.id === undefined || item.amount === undefined || !item.date
      ? []
      : [
          {
            id: item.id,
            amount: item.amount,
            date: item.date,
            source: item.source ?? "",
            description: item.description ?? null,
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
