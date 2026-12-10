import { Loader2 } from "lucide-react";
import type { FormEventHandler, ReactNode } from "react";

import { Button } from "@/components/ui/button";
import { DialogClose, DialogDescription, DialogTitle } from "@/components/ui/dialog";

import { DialogShell } from "./dialog-shell";

type FormDialogProps = {
  title: string;
  description: string;
  submitLabel: string;
  isSubmitting: boolean;
  onSubmit: FormEventHandler<HTMLFormElement>;
  wide?: boolean;
  children: ReactNode;
};

export function FormDialog({ title, description, submitLabel, isSubmitting, onSubmit, wide, children }: FormDialogProps) {
  return (
    <DialogShell wide={wide}>
      <form onSubmit={onSubmit} noValidate>
        <div className="px-6 pt-[22px] pb-1">
          <DialogTitle className="text-[17px] leading-normal font-semibold tracking-[-0.01em]">{title}</DialogTitle>
          <DialogDescription className="mt-1 text-[13.5px]">{description}</DialogDescription>
        </div>
        <div className="grid gap-4 px-6 py-4">{children}</div>
        <div className="flex justify-end gap-2 px-6 pt-1 pb-[22px]">
          <DialogClose render={<Button type="button" variant="outline" />}>Cancelar</DialogClose>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? (
              <>
                <Loader2 className="animate-spin" />
                Guardando…
              </>
            ) : (
              submitLabel
            )}
          </Button>
        </div>
      </form>
    </DialogShell>
  );
}
