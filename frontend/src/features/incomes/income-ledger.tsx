"use client";

import { CalendarX, SearchX, Wallet, X } from "lucide-react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { Ledger } from "@/components/ledger/ledger";
import { LedgerSkeleton } from "@/components/ledger/ledger-skeleton";
import { Pager } from "@/components/ledger/pager";
import { useListPage } from "@/components/ledger/use-list-page";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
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

  const filterBar = (
    <IncomeFilterBar
      filters={filters}
      activeCount={activeCount}
      hasInvalidRange={hasInvalidRange}
      totalCount={data?.totalCount}
      onChange={updateFilters}
      onClear={clearFilters}
    />
  );

  if (hasInvalidRange) {
    return (
      <Card className="overflow-hidden">
        {filterBar}
        <EmptyState
          icon={CalendarX}
          tone="neutral"
          title="Revisa el rango de fechas"
          description="La fecha inicial no puede ser posterior a la fecha final."
        />
      </Card>
    );
  }

  if (isPending) {
    return (
      <Card className="overflow-hidden">
        {filterBar}
        <LedgerSkeleton rows={INCOMES_PAGE_SIZE} />
      </Card>
    );
  }

  if (isError) {
    return (
      <Card className="overflow-hidden">
        {filterBar}
        <ErrorState what="tus ingresos" onRetry={() => void refetch()} />
      </Card>
    );
  }

  if (data.totalCount === 0 && activeCount === 0) {
    return (
      <Card>
        <EmptyState
          icon={Wallet}
          title="Todavía no registras ingresos"
          description="Anota tu salario u otras entradas para que el balance del mes tenga sentido."
        />
      </Card>
    );
  }

  return (
    <Card className="overflow-hidden">
      {filterBar}
      {data.totalCount === 0 ? (
        <EmptyState
          icon={SearchX}
          tone="neutral"
          title="No hay ingresos en ese rango"
          description="Prueba con otras fechas o quita el filtro."
          actions={
            <Button variant="outline" onClick={clearFilters}>
              <X data-icon="inline-start" />
              Limpiar filtros
            </Button>
          }
        />
      ) : (
        <>
          <Ledger tagHeading="Fuente" rows={data.items.map(toLedgerRow)} />
          <Pager
            page={data.page}
            pageSize={INCOMES_PAGE_SIZE}
            totalCount={data.totalCount}
            totalPages={data.totalPages}
            onPageChange={setPage}
          />
        </>
      )}
    </Card>
  );
}
