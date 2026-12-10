"use client";

import { NewRecordButton } from "@/components/ledger/new-record-button";
import { useMonthParam } from "@/lib/use-month-param";

import { BudgetFormDialog } from "./budget-form-dialog";

type NewBudgetButtonProps = { collapseOnMobile?: boolean; label?: string };

export function NewBudgetButton({ collapseOnMobile = false, label = "Nuevo presupuesto" }: NewBudgetButtonProps) {
  const { period } = useMonthParam();

  return (
    <BudgetFormDialog
      period={period}
      trigger={<NewRecordButton label={label} collapseOnMobile={collapseOnMobile} />}
    />
  );
}
