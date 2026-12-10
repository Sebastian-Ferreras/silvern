import { Lock } from "lucide-react";
import Link from "next/link";

import { MessageDialog } from "@/components/feedback/message-dialog";
import { Button, buttonVariants } from "@/components/ui/button";
import { DialogClose } from "@/components/ui/dialog";
import { BUDGETS_PATH, EXPENSES_PATH } from "@/lib/routes";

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
      <Link href={`${EXPENSES_PATH}?category=${category.id}`} className={buttonVariants({ variant: "outline" })}>
        Ver sus gastos
      </Link>
      <Link href={BUDGETS_PATH} className={buttonVariants({ variant: "outline" })}>
        Ver presupuestos
      </Link>
      <DialogClose render={<Button type="button" />}>Entendido</DialogClose>
    </MessageDialog>
  );
}
