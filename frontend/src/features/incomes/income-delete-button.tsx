"use client";

import { RecordDeleteButton } from "@/components/ledger/record-delete-button";
import { formatMoney, formatShortDate, NO_DESCRIPTION_LABEL } from "@/lib/format";

import type { Income } from "./api";
import { useDeleteIncome } from "./use-income-mutations";

type IncomeDeleteButtonProps = {
  income: Income;
  onNotFound: () => void;
};

export function IncomeDeleteButton({ income, onNotFound }: IncomeDeleteButtonProps) {
  const { mutateAsync, isPending } = useDeleteIncome(income);

  return (
    <RecordDeleteButton
      recordLabel={income.description || NO_DESCRIPTION_LABEL}
      title="¿Eliminar este ingreso?"
      description={`Se eliminará «${income.source}» de ${formatMoney(income.amount)} del ${formatShortDate(income.date)}. Esta acción no se puede deshacer.`}
      confirmLabel="Eliminar ingreso"
      errorTitle="No pudimos eliminar el ingreso"
      success={{ title: "Ingreso eliminado", description: `«${income.source}» ya no está en tu lista` }}
      isPending={isPending}
      onDelete={mutateAsync}
      onNotFound={onNotFound}
    />
  );
}
