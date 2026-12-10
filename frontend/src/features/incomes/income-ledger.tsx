"use client";

import { Wallet } from "lucide-react";

import { EmptyState } from "@/components/feedback/empty-state";
import { FilteredLedger } from "@/components/ledger/filtered-ledger";
import { useListPage } from "@/components/ledger/use-list-page";
import { formatMoney, formatShortDate, NO_DESCRIPTION_LABEL } from "@/lib/format";
import { getTextTint } from "@/lib/tints";

import { INCOMES_PAGE_SIZE, type Income } from "./api";
import { IncomeFilterBar } from "./income-filters";
import { useIncomeFilters } from "./use-income-filters";
import { useIncomes } from "./use-incomes";

function toLedgerRow(income: Income) {
  return {
    id: income.id,
    icon: Wallet,
    title: income.description || NO_DESCRIPTION_LABEL,
    meta: [formatShortDate(income.date)],
    tag: income.source,
    tagColor: getTextTint(income.source),
    amount: formatMoney(income.amount, "+"),
    tone: "positive" as const,
  };
}

export function IncomeLedger() {
  const { filters, activeCount, hasInvalidRange, updateFilters, clearFilters } = useIncomeFilters();
  const { page, setPage, fixEmptyPage } = useListPage(filters);
  const { data, isPending, isError, refetch } = useIncomes(page, filters, !hasInvalidRange);
  fixEmptyPage(data);

  return (
    <FilteredLedger
      filterBar={
        <IncomeFilterBar
          filters={filters}
          activeCount={activeCount}
          hasInvalidRange={hasInvalidRange}
          totalCount={data?.totalCount}
          onChange={updateFilters}
          onClear={clearFilters}
        />
      }
      data={data}
      isPending={isPending}
      isError={isError}
      hasInvalidRange={hasInvalidRange}
      activeCount={activeCount}
      pageSize={INCOMES_PAGE_SIZE}
      tagHeading="Fuente"
      toRow={toLedgerRow}
      errorWhat="tus ingresos"
      emptyState={
        <EmptyState
          icon={Wallet}
          title="Todavía no registras ingresos"
          description="Anota tu salario u otras entradas para que el balance del mes tenga sentido."
        />
      }
      noResults={{ title: "No hay ingresos en ese rango", description: "Prueba con otras fechas o quita el filtro." }}
      onRetry={() => void refetch()}
      onClear={clearFilters}
      onPageChange={setPage}
    />
  );
}
