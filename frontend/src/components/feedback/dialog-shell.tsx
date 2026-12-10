import type { ReactNode } from "react";

import { DialogContent } from "@/components/ui/dialog";
import { cn } from "@/lib/utils";

export function DialogShell({ children, wide = false }: { children: ReactNode; wide?: boolean }) {
  return (
    <DialogContent
      showCloseButton={false}
      className={cn(
        "max-w-[calc(100%-2rem)] gap-0 rounded-xl border p-0 shadow-lg ring-0",
        wide ? "sm:max-w-[520px]" : "sm:max-w-[440px]",
      )}
    >
      {children}
    </DialogContent>
  );
}
