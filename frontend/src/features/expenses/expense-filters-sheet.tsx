"use client";

import { X } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Sheet, SheetContent, SheetDescription, SheetFooter, SheetHeader, SheetTitle } from "@/components/ui/sheet";

import { ExpenseFilterFields, type ExpenseFilterFieldsProps } from "./expense-filter-fields";

type ExpenseFiltersSheetProps = ExpenseFilterFieldsProps & {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  activeCount: number;
  onClear: () => void;
};

export function ExpenseFiltersSheet({ open, onOpenChange, activeCount, onClear, ...fieldProps }: ExpenseFiltersSheetProps) {
  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent side="bottom" className="max-h-[90dvh] overflow-y-auto rounded-t-xl">
        <SheetHeader>
          <SheetTitle>Filtros</SheetTitle>
          <SheetDescription>Los cambios se aplican al instante.</SheetDescription>
        </SheetHeader>
        <div className="grid gap-3.5 px-4">
          <ExpenseFilterFields {...fieldProps} layout="stack" idPrefix="sheet-filter" />
        </div>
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
