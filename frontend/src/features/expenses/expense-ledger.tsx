"use client";

import { CalendarX, Pencil, Receipt, SearchX, X } from "lucide-react";
import { useState } from "react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { Ledger } from "@/components/ledger/ledger";
import { LedgerSkeleton } from "@/components/ledger/ledger-skeleton";
import { Pager } from "@/components/ledger/pager";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { getCategoryTint } from "@/features/categories/category-tint";
import { formatMoney, formatShortDate } from "@/lib/format";

import { EXPENSES_PAGE_SIZE, NO_DESCRIPTION_LABEL, type Expense } from "./api";
import { PAYMENT_METHODS } from "./payment-methods";
import { ExpenseFilterBar } from "./expense-filters";
import { ExpenseDeleteButton } from "./expense-delete-button";
import { ExpenseFormDialog } from "./expense-form-dialog";
import { ExpenseNotFoundDialog } from "./expense-not-found-dialog";
import { NewExpenseButton } from "./new-expense-button";
import { useExpenseFilters } from "./use-expense-filters";
import { useExpenses } from "./use-expenses";

function toLedgerRow(expense: Expense, onNotFound: () => void) {
  const method = PAYMENT_METHODS[expense.paymentMethod];

  return {
    id: expense.id,
    icon: method.icon,
    title: expense.description || NO_DESCRIPTION_LABEL,
    meta: [formatShortDate(expense.date), method.label],
    tag: expense.categoryName,
    tagColor: getCategoryTint(expense.categoryId),
    amount: formatMoney(expense.amount, "-"),
    tone: "negative" as const,
    actions: (
      <>
        <ExpenseFormDialog
          expense={expense}
          onNotFound={onNotFound}
          trigger={
            <Button variant="ghost" size="icon" aria-label={`Editar ${expense.description || NO_DESCRIPTION_LABEL}`} title="Editar">
              <Pencil />
            </Button>
          }
        />
        <ExpenseDeleteButton expense={expense} onNotFound={onNotFound} />
      </>
    ),
  };
}

// El aviso vive aqui y no en la fila porque al refrescar la lista la fila del gasto eliminado se desmonta
export function ExpenseLedger() {
  const [notFoundOpen, setNotFoundOpen] = useState(false);

  return (
    <>
      <ExpenseLedgerContent onNotFound={() => setNotFoundOpen(true)} />
      <ExpenseNotFoundDialog open={notFoundOpen} onOpenChange={setNotFoundOpen} />
    </>
  );
}

function ExpenseLedgerContent({ onNotFound }: { onNotFound: () => void }) {
  const { filters, activeCount, hasInvalidRange, updateFilters, clearFilters } = useExpenseFilters();
  const filtersKey = JSON.stringify(filters);
  const [pageState, setPageState] = useState({ key: filtersKey, page: 1 });
  // Al cambiar los filtros se vuelve a la primera pagina sin un efecto
  const page = pageState.key === filtersKey ? pageState.page : 1;
  const { data, isPending, isError, refetch } = useExpenses(page, filters, !hasInvalidRange);

  // Si se elimina el ultimo gasto de la ultima pagina, esa pagina deja de existir
  if (data && page > 1 && data.items.length === 0 && data.totalCount > 0) {
    setPageState({ key: filtersKey, page: data.totalPages });
  }

  const filterBar = (
    <ExpenseFilterBar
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
        <LedgerSkeleton rows={EXPENSES_PAGE_SIZE} />
      </Card>
    );
  }

  if (isError) {
    return (
      <Card className="overflow-hidden">
        {filterBar}
        <ErrorState what="tus gastos" onRetry={() => void refetch()} />
      </Card>
    );
  }

  if (data.totalCount === 0 && activeCount === 0) {
    return (
      <Card>
        <EmptyState
          icon={Receipt}
          title="Todavía no registras gastos"
          description="Anota tu primer gasto para empezar a ver en qué se va tu dinero."
          actions={<NewExpenseButton label="Registrar gasto" />}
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
          title="Ningún gasto coincide con los filtros"
          description="Prueba con otro rango de fechas o quita algún filtro."
          actions={
            <Button variant="outline" onClick={clearFilters}>
              <X data-icon="inline-start" />
              Limpiar filtros
            </Button>
          }
        />
      ) : (
        <>
          <Ledger tagHeading="Categoría" rows={data.items.map((expense) => toLedgerRow(expense, onNotFound))} />
          <Pager
            page={data.page}
            pageSize={EXPENSES_PAGE_SIZE}
            totalCount={data.totalCount}
            totalPages={data.totalPages}
            onPageChange={(next) => setPageState({ key: filtersKey, page: next })}
          />
        </>
      )}
    </Card>
  );
}
