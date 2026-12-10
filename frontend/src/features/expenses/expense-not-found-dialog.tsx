import { SearchX } from "lucide-react";

import { MessageDialog } from "@/components/feedback/message-dialog";
import { Button } from "@/components/ui/button";
import { DialogClose } from "@/components/ui/dialog";

type ExpenseNotFoundDialogProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
};

export function ExpenseNotFoundDialog({ open, onOpenChange }: ExpenseNotFoundDialogProps) {
  return (
    <MessageDialog
      open={open}
      onOpenChange={onOpenChange}
      icon={SearchX}
      tone="warning"
      title="Este gasto ya no existe"
      description="Puede que lo hayas eliminado desde otra pestaña. Actualizamos la lista para que veas lo más reciente."
    >
      <DialogClose render={<Button type="button" />}>Entendido</DialogClose>
    </MessageDialog>
  );
}
