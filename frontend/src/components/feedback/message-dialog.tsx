import type { LucideIcon } from "lucide-react";
import type { ReactNode } from "react";

import { Dialog, DialogDescription, DialogTitle } from "@/components/ui/dialog";
import { cn } from "@/lib/utils";

import { DialogShell } from "./dialog-shell";

const TONE_CLASSES = {
  negative: "bg-destructive-soft text-destructive",
  warning: "bg-warning-soft text-warning",
} as const;

export type MessageDialogProps = {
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
      <DialogShell>
        <div className="flex gap-4 px-6 pt-[22px] pb-4">
          <span className={cn("grid size-10 flex-none place-items-center rounded-full", TONE_CLASSES[tone])}>
            <Icon aria-hidden className="size-5" />
          </span>
          <div>
            <DialogTitle className="text-[17px] leading-normal font-semibold tracking-[-0.01em]">{title}</DialogTitle>
            <DialogDescription className="mt-1 text-[13.5px]">{description}</DialogDescription>
          </div>
        </div>
        <div className="flex flex-wrap justify-end gap-2 px-6 pt-1 pb-[22px]">{children}</div>
      </DialogShell>
    </Dialog>
  );
}
