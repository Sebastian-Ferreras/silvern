"use client";

import { Trash2 } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

import { ConfirmDialog } from "@/components/feedback/confirm-dialog";
import { Button } from "@/components/ui/button";
import { isNetworkError, isNotFound, OFFLINE_MESSAGE } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";
import { formatMoney, formatShortDate, NO_DESCRIPTION_LABEL } from "@/lib/format";

import type { Income } from "./api";
import { useDeleteIncome } from "./use-income-mutations";

type IncomeDeleteButtonProps = {
  income: Income;
  onNotFound: () => void;
};

export function IncomeDeleteButton({ income, onNotFound }: IncomeDeleteButtonProps) {
  const [open, setOpen] = useState(false);
  const { mutateAsync, isPending } = useDeleteIncome(income);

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
      toast.error("No pudimos eliminar el ingreso", {
        description: error instanceof ApiRequestError ? error.message : isNetworkError(error) ? OFFLINE_MESSAGE : undefined,
      });
      return;
    }

    setOpen(false);
    toast.success("Ingreso eliminado", { description: `«${income.source}» ya no está en tu lista` });
  }

  return (
    <>
      <Button
        variant="ghost"
        size="icon"
        aria-label={`Eliminar ${income.description || NO_DESCRIPTION_LABEL}`}
        title="Eliminar"
        onClick={() => setOpen(true)}
      >
        <Trash2 />
      </Button>
      <ConfirmDialog
        open={open}
        onOpenChange={setOpen}
        icon={Trash2}
        title="¿Eliminar este ingreso?"
        description={`Se eliminará «${income.source}» de ${formatMoney(income.amount)} del ${formatShortDate(income.date)}. Esta acción no se puede deshacer.`}
        confirmLabel="Eliminar ingreso"
        isPending={isPending}
        onConfirm={() => void confirmDelete()}
      />
    </>
  );
}
