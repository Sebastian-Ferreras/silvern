"use client";

import { RecordDeleteButton } from "@/components/ledger/record-delete-button";
import { formatMoney, formatMonthName } from "@/lib/format";

import type { Budget } from "./api";
import { useDeleteBudget } from "./use-budget-mutations";

type BudgetDeleteButtonProps = {
  budget: Budget;
  onNotFound: () => void;
};

export function BudgetDeleteButton({ budget, onNotFound }: BudgetDeleteButtonProps) {
  const { mutateAsync, isPending } = useDeleteBudget(budget);
  const monthName = formatMonthName(budget.month);

  return (
    <RecordDeleteButton
      recordLabel={`presupuesto de ${budget.categoryName}`}
      title={`¿Eliminar el presupuesto de ${budget.categoryName}?`}
      description={`Se quitará el límite de ${formatMoney(budget.limit)} de ${monthName} ${budget.year}. Tus gastos no se borran.`}
      confirmLabel="Eliminar presupuesto"
      errorTitle="No pudimos eliminar el presupuesto"
      success={{ title: "Presupuesto eliminado", description: `${budget.categoryName} ya no tiene límite en ${monthName}` }}
      isPending={isPending}
      onDelete={mutateAsync}
      onNotFound={onNotFound}
    />
  );
}
