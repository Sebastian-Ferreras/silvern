"use client";

import { useState } from "react";

type ListPageData = {
  items: unknown[];
  totalCount: number;
  totalPages: number;
};

export function useListPage(filters: unknown) {
  const filtersKey = JSON.stringify(filters);
  const [pageState, setPageState] = useState({ key: filtersKey, page: 1 });
  // Al cambiar los filtros se vuelve a la primera pagina sin un efecto
  const page = pageState.key === filtersKey ? pageState.page : 1;

  return {
    page,
    setPage: (next: number) => setPageState({ key: filtersKey, page: next }),
    // Si se elimina el ultimo registro de la ultima pagina, esa pagina deja de existir
    fixEmptyPage: (data: ListPageData | undefined) => {
      if (data && page > 1 && data.items.length === 0 && data.totalCount > 0) {
        setPageState({ key: filtersKey, page: data.totalPages });
      }
    },
  };
}
