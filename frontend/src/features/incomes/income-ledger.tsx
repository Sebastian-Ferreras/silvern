"use client";

import { Pencil, Wallet } from "lucide-react";
import { useState } from "react";

import { EmptyState } from "@/components/feedback/empty-state";
import { NotFoundDialog } from "@/components/feedback/not-found-dialog";
import { FilteredLedger } from "@/components/ledger/filtered-ledger";
import { useListPage } from "@/components/ledger/use-list-page";
import { Button } from "@/components/ui/button";
import { formatMoney, formatShortDate, NO_DESCRIPTION_LABEL } from "@/lib/format";
import { getTextTint } from "@/lib/tints";

import { INCOMES_PAGE_SIZE, type Income } from "./api";
import { IncomeDeleteButton } from "./income-delete-button";
import { IncomeFilterBar } from "./income-filters";
import { IncomeFormDialog } from "./income-form-dialog";
import { NewIncomeButton } from "./new-income-button";
import { useIncomeFilters } from "./use-income-filters";
import { useIncomes } from "./use-incomes";

function toLedgerRow(income: Income, onNotFound: () => void) {
  const title = income.description || NO_DESCRIPTION_LABEL;

  return {
    id: income.id,
    icon: Wallet,
    title,
    meta: [formatShortDate(income.date)],
    tag: income.source,
    tagColor: getTextTint(income.source),
    amount: formatMoney(income.amount, "+"),
    tone: "positive" as const,
    actions: (
      <>
        <IncomeFormDialog
          income={income}
          onNotFound={onNotFound}
          trigger={
            <Button variant="ghost" size="icon" aria-label={`Editar ${title}`} title="Editar">
              <Pencil />
            </Button>
          }
        />
        <IncomeDeleteButton income={income} onNotFound={onNotFound} />
      </>
    ),
  };
}

// El aviso vive aqui y no en la fila porque al refrescar la lista la fila del ingreso eliminado se desmonta
export function IncomeLedger() {
  const [notFoundOpen, setNotFoundOpen] = useState(false);

  return (
    <>
      <IncomeLedgerContent onNotFound={() => setNotFoundOpen(true)} />
      <NotFoundDialog
        open={notFoundOpen}
        onOpenChange={setNotFoundOpen}
        title="Este ingreso ya no existe"
        description="Puede que lo hayas eliminado desde otra pestaña. Actualizamos la lista para que veas lo más reciente."
      />
    </>
  );
}

function IncomeLedgerContent({ onNotFound }: { onNotFound: () => void }) {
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
      toRow={(income) => toLedgerRow(income, onNotFound)}
      errorWhat="tus ingresos"
      emptyState={
        <EmptyState
          icon={Wallet}
          title="Todavía no registras ingresos"
          description="Anota tu salario u otras entradas para que el balance del mes tenga sentido."
          actions={<NewIncomeButton label="Registrar ingreso" />}
        />
      }
      noResults={{ title: "No hay ingresos en ese rango", description: "Prueba con otras fechas o quita el filtro." }}
      onRetry={() => void refetch()}
      onClear={clearFilters}
      onPageChange={setPage}
    />
  );
}
