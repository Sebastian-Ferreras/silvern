"use client";

import { NewRecordButton } from "@/components/ledger/new-record-button";

import { BudgetFormDialog } from "./budget-form-dialog";
import { useBudgetMonth } from "./use-budget-month";

type NewBudgetButtonProps = { collapseOnMobile?: boolean; label?: string };

export function NewBudgetButton({ collapseOnMobile = false, label = "Nuevo presupuesto" }: NewBudgetButtonProps) {
  const { period } = useBudgetMonth();

  return (
    <BudgetFormDialog
      period={period}
      trigger={<NewRecordButton label={label} collapseOnMobile={collapseOnMobile} />}
    />
  );
}
