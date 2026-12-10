"use client";

import { Pencil, Receipt } from "lucide-react";
import { useState } from "react";

import { EmptyState } from "@/components/feedback/empty-state";
import { NotFoundDialog } from "@/components/feedback/not-found-dialog";
import { FilteredLedger } from "@/components/ledger/filtered-ledger";
import { useListPage } from "@/components/ledger/use-list-page";
import { Button } from "@/components/ui/button";
import { getCategoryTint } from "@/features/categories/category-tint";
import { formatMoney, formatShortDate, NO_DESCRIPTION_LABEL } from "@/lib/format";

import { EXPENSES_PAGE_SIZE, type Expense } from "./api";
import { PAYMENT_METHODS } from "./payment-methods";
import { ExpenseFilterBar } from "./expense-filters";
import { ExpenseDeleteButton } from "./expense-delete-button";
import { ExpenseFormDialog } from "./expense-form-dialog";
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
      <NotFoundDialog
        open={notFoundOpen}
        onOpenChange={setNotFoundOpen}
        title="Este gasto ya no existe"
        description="Puede que lo hayas eliminado desde otra pestaña. Actualizamos la lista para que veas lo más reciente."
      />
    </>
  );
}

function ExpenseLedgerContent({ onNotFound }: { onNotFound: () => void }) {
  const { filters, activeCount, hasInvalidRange, updateFilters, clearFilters } = useExpenseFilters();
  const { page, setPage, fixEmptyPage } = useListPage(filters);
  const { data, isPending, isError, refetch } = useExpenses(page, filters, !hasInvalidRange);
  fixEmptyPage(data);

  return (
    <FilteredLedger
      filterBar={
        <ExpenseFilterBar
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
      pageSize={EXPENSES_PAGE_SIZE}
      tagHeading="Categoría"
      toRow={(expense) => toLedgerRow(expense, onNotFound)}
      errorWhat="tus gastos"
      emptyState={
        <EmptyState
          icon={Receipt}
          title="Todavía no registras gastos"
          description="Anota tu primer gasto para empezar a ver en qué se va tu dinero."
          actions={<NewExpenseButton label="Registrar gasto" />}
        />
      }
      noResults={{
        title: "Ningún gasto coincide con los filtros",
        description: "Prueba con otro rango de fechas o quita algún filtro.",
      }}
      onRetry={() => void refetch()}
      onClear={clearFilters}
      onPageChange={setPage}
    />
  );
}
