"use client";

import { RecordDeleteButton } from "@/components/ledger/record-delete-button";
import { formatMoney, formatShortDate, NO_DESCRIPTION_LABEL } from "@/lib/format";

import type { Expense } from "./api";
import { useDeleteExpense } from "./use-expense-mutations";

type ExpenseDeleteButtonProps = {
  expense: Expense;
  onNotFound: () => void;
};

export function ExpenseDeleteButton({ expense, onNotFound }: ExpenseDeleteButtonProps) {
  const { mutateAsync, isPending } = useDeleteExpense(expense);
  const label = expense.description || NO_DESCRIPTION_LABEL;

  return (
    <RecordDeleteButton
      recordLabel={label}
      title="¿Eliminar este gasto?"
      description={`Se eliminará «${label}» de ${formatMoney(expense.amount)} del ${formatShortDate(expense.date)}. Esta acción no se puede deshacer.`}
      confirmLabel="Eliminar gasto"
      errorTitle="No pudimos eliminar el gasto"
      success={{ title: "Gasto eliminado", description: `«${label}» ya no está en tu lista` }}
      isPending={isPending}
      onDelete={mutateAsync}
      onNotFound={onNotFound}
    />
  );
}
