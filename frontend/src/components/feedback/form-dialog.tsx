import { Loader2 } from "lucide-react";
import type { FormEventHandler, ReactNode } from "react";

import { Button } from "@/components/ui/button";
import { DialogClose, DialogContent, DialogDescription, DialogTitle } from "@/components/ui/dialog";

type FormDialogProps = {
  title: string;
  description: string;
  submitLabel: string;
  isSubmitting: boolean;
  onSubmit: FormEventHandler<HTMLFormElement>;
  children: ReactNode;
};

export function FormDialog({ title, description, submitLabel, isSubmitting, onSubmit, children }: FormDialogProps) {
  return (
    <DialogContent
      showCloseButton={false}
      className="max-w-[calc(100%-2rem)] gap-0 rounded-xl p-0 shadow-lg ring-0 border sm:max-w-[440px]"
    >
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
    </DialogContent>
  );
}
