import type { ReactNode } from "react";

import { DialogContent } from "@/components/ui/dialog";

export function DialogShell({ children }: { children: ReactNode }) {
  return (
    <DialogContent
      showCloseButton={false}
      className="max-w-[calc(100%-2rem)] gap-0 rounded-xl border p-0 shadow-lg ring-0 sm:max-w-[440px]"
    >
      {children}
    </DialogContent>
  );
}
