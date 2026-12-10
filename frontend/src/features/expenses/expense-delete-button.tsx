"use client";

import { Trash2 } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

import { ConfirmDialog } from "@/components/feedback/confirm-dialog";
import { Button } from "@/components/ui/button";
import { isNetworkError, isNotFound, OFFLINE_MESSAGE } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";
import { formatMoney, formatShortDate } from "@/lib/format";

import { NO_DESCRIPTION_LABEL, type Expense } from "./api";
import { useDeleteExpense } from "./use-expense-mutations";

type ExpenseDeleteButtonProps = {
  expense: Expense;
  onNotFound: () => void;
};

export function ExpenseDeleteButton({ expense, onNotFound }: ExpenseDeleteButtonProps) {
  const [open, setOpen] = useState(false);
  const { mutateAsync, isPending } = useDeleteExpense(expense);
  const label = expense.description || NO_DESCRIPTION_LABEL;

  // mutateAsync y no los callbacks de mutate: al refrescar la lista la fila se desmonta y esos callbacks ya no corren
  async function confirmDelete() {
    try {
      await mutateAsync();
    } catch (error) {
      setOpen(false);
      if (error instanceof ApiRequestError && isNotFound(error.failure)) {
        onNotFound();
        return;
      }
      toast.error("No pudimos eliminar el gasto", {
        description: error instanceof ApiRequestError ? error.message : isNetworkError(error) ? OFFLINE_MESSAGE : undefined,
      });
      return;
    }

    setOpen(false);
    toast.success("Gasto eliminado", { description: `«${label}» ya no está en tu lista` });
  }

  return (
    <>
      <Button variant="ghost" size="icon" aria-label={`Eliminar ${label}`} title="Eliminar" onClick={() => setOpen(true)}>
        <Trash2 />
      </Button>
      <ConfirmDialog
        open={open}
        onOpenChange={setOpen}
        icon={Trash2}
        title="¿Eliminar este gasto?"
        description={`Se eliminará «${label}» de ${formatMoney(expense.amount)} del ${formatShortDate(expense.date)}. Esta acción no se puede deshacer.`}
        confirmLabel="Eliminar gasto"
        isPending={isPending}
        onConfirm={() => void confirmDelete()}
      />
    </>
  );
}
