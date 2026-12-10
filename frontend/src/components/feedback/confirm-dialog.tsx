import { Loader2 } from "lucide-react";

import { Button } from "@/components/ui/button";
import { DialogClose } from "@/components/ui/dialog";

import { MessageDialog, type MessageDialogProps } from "./message-dialog";

type ConfirmDialogProps = Pick<MessageDialogProps, "open" | "onOpenChange" | "icon" | "title" | "description"> & {
  confirmLabel: string;
  isPending: boolean;
  onConfirm: () => void;
};

export function ConfirmDialog({ confirmLabel, isPending, onConfirm, ...message }: ConfirmDialogProps) {
  return (
    <MessageDialog tone="negative" {...message}>
      <DialogClose render={<Button type="button" variant="outline" disabled={isPending} />}>Cancelar</DialogClose>
      <Button type="button" variant="destructive" disabled={isPending} onClick={onConfirm}>
        {isPending ? (
          <>
            <Loader2 className="animate-spin" />
            Eliminando…
          </>
        ) : (
          confirmLabel
        )}
      </Button>
    </MessageDialog>
  );
}
