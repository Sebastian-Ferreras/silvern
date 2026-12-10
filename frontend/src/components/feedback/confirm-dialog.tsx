import { Loader2, type LucideIcon } from "lucide-react";
import type { ReactNode } from "react";

import { Button } from "@/components/ui/button";
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogTitle } from "@/components/ui/dialog";
import { cn } from "@/lib/utils";

const TONE_CLASSES = {
  negative: "bg-destructive-soft text-destructive",
  warning: "bg-warning-soft text-warning",
} as const;

type MessageDialogProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  icon: LucideIcon;
  tone: keyof typeof TONE_CLASSES;
  title: string;
  description: ReactNode;
  children: ReactNode;
};

export function MessageDialog({ open, onOpenChange, icon: Icon, tone, title, description, children }: MessageDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        showCloseButton={false}
        className="max-w-[calc(100%-2rem)] gap-0 rounded-xl border p-0 shadow-lg ring-0 sm:max-w-[440px]"
      >
        <div className="flex gap-4 px-6 pt-[22px] pb-4">
          <span className={cn("grid size-10 flex-none place-items-center rounded-full", TONE_CLASSES[tone])}>
            <Icon aria-hidden className="size-5" />
          </span>
          <div>
            <DialogTitle className="text-[17px] leading-normal font-semibold tracking-[-0.01em]">{title}</DialogTitle>
            <DialogDescription className="mt-1 text-[13.5px]">{description}</DialogDescription>
          </div>
        </div>
        <div className="flex justify-end gap-2 px-6 pt-1 pb-[22px]">{children}</div>
      </DialogContent>
    </Dialog>
  );
}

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
