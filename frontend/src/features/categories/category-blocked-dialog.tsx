import { Lock } from "lucide-react";
import Link from "next/link";

import { MessageDialog } from "@/components/feedback/message-dialog";
import { Button } from "@/components/ui/button";
import { DialogClose } from "@/components/ui/dialog";

import type { Category } from "./api";

type CategoryBlockedDialogProps = {
  category: Category;
  open: boolean;
  onOpenChange: (open: boolean) => void;
};

export function CategoryBlockedDialog({ category, open, onOpenChange }: CategoryBlockedDialogProps) {
  return (
    <MessageDialog
      open={open}
      onOpenChange={onOpenChange}
      icon={Lock}
      tone="warning"
      title={`No puedes eliminar «${category.name}»`}
      description="La categoría tiene gastos o presupuestos asociados. Elimínalos o muévelos a otra categoría primero."
    >
      <Button variant="outline" nativeButton={false} render={<Link href={`/expenses?category=${category.id}`} />}>
        Ver sus gastos
      </Button>
      <DialogClose render={<Button type="button" />}>Entendido</DialogClose>
    </MessageDialog>
  );
}
