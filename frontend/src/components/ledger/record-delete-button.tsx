"use client";

import { Trash2 } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

import { ConfirmDialog } from "@/components/feedback/confirm-dialog";
import { Button } from "@/components/ui/button";
import { isNetworkError, isNotFound, OFFLINE_MESSAGE } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";

type RecordDeleteButtonProps = {
  recordLabel: string;
  title: string;
  description: string;
  confirmLabel: string;
  errorTitle: string;
  success: { title: string; description: string };
  isPending: boolean;
  onDelete: () => Promise<unknown>;
  onNotFound: () => void;
};

export function RecordDeleteButton({
  recordLabel,
  title,
  description,
  confirmLabel,
  errorTitle,
  success,
  isPending,
  onDelete,
  onNotFound,
}: RecordDeleteButtonProps) {
  const [open, setOpen] = useState(false);

  // Una promesa y no los callbacks de mutate: al refrescar la lista la fila se desmonta y esos callbacks ya no corren
  async function confirmDelete() {
    try {
      await onDelete();
    } catch (error) {
      setOpen(false);
      if (error instanceof ApiRequestError && isNotFound(error.failure)) {
        onNotFound();
        return;
      }
      toast.error(errorTitle, {
        description: error instanceof ApiRequestError ? error.message : isNetworkError(error) ? OFFLINE_MESSAGE : undefined,
      });
      return;
    }

    setOpen(false);
    toast.success(success.title, { description: success.description });
  }

  return (
    <>
      <Button variant="ghost" size="icon" aria-label={`Eliminar ${recordLabel}`} title="Eliminar" onClick={() => setOpen(true)}>
        <Trash2 />
      </Button>
      <ConfirmDialog
        open={open}
        onOpenChange={setOpen}
        icon={Trash2}
        title={title}
        description={description}
        confirmLabel={confirmLabel}
        isPending={isPending}
        onConfirm={() => void confirmDelete()}
      />
    </>
  );
}
