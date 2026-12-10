"use client";

import { X } from "lucide-react";
import type { ReactNode } from "react";

import { Button } from "@/components/ui/button";
import { Sheet, SheetContent, SheetDescription, SheetFooter, SheetHeader, SheetTitle } from "@/components/ui/sheet";

type FiltersSheetProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  activeCount: number;
  onClear: () => void;
  children: ReactNode;
};

export function FiltersSheet({ open, onOpenChange, activeCount, onClear, children }: FiltersSheetProps) {
  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent side="bottom" className="max-h-[90dvh] overflow-y-auto rounded-t-xl">
        <SheetHeader>
          <SheetTitle>Filtros</SheetTitle>
          <SheetDescription>Los cambios se aplican al instante.</SheetDescription>
        </SheetHeader>
        <div className="grid gap-3.5 px-4">{children}</div>
        <SheetFooter>
          {activeCount > 0 && (
            <Button variant="outline" onClick={onClear}>
              <X data-icon="inline-start" />
              Limpiar filtros
            </Button>
          )}
          <Button onClick={() => onOpenChange(false)}>Listo</Button>
        </SheetFooter>
      </SheetContent>
    </Sheet>
  );
}
