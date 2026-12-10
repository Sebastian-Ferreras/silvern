"use client";

import { CalendarDays, Filter, X } from "lucide-react";
import { useState } from "react";

import { Button } from "@/components/ui/button";
import { formatMonthYear, parseLocalDate, toIsoDate } from "@/lib/format";

import type { ExpenseFilters } from "./api";
import { ExpenseFilterFields } from "./expense-filter-fields";
import { ExpenseFiltersSheet } from "./expense-filters-sheet";

const DATE_RANGE_LABEL = "Fechas";

type ExpenseFilterBarProps = {
  filters: ExpenseFilters;
  activeCount: number;
  hasInvalidRange: boolean;
  totalCount?: number;
  onChange: (patch: Partial<ExpenseFilters>) => void;
  onClear: () => void;
};

// Un rango cuenta como mes completo si va del primer al ultimo dia del mismo mes
function getDateRangeLabel({ from, to }: ExpenseFilters): string {
  if (!from || !to) return DATE_RANGE_LABEL;

  const start = parseLocalDate(from);
  const end = parseLocalDate(to);
  const firstDay = new Date(start.getFullYear(), start.getMonth(), 1);
  const lastDay = new Date(start.getFullYear(), start.getMonth() + 1, 0);

  return from === toIsoDate(firstDay) && to === toIsoDate(lastDay) && end.getMonth() === start.getMonth()
    ? formatMonthYear(start)
    : DATE_RANGE_LABEL;
}

export function ExpenseFilterBar({ filters, activeCount, hasInvalidRange, totalCount, onChange, onClear }: ExpenseFilterBarProps) {
  const [sheetOpen, setSheetOpen] = useState(false);

  return (
    <>
      <div className="hidden flex-wrap items-end gap-2.5 border-b px-4 py-3.5 min-[761px]:flex">
        <ExpenseFilterFields filters={filters} hasInvalidRange={hasInvalidRange} onChange={onChange} layout="bar" idPrefix="filter" />
        {activeCount > 0 && (
          <>
            <Button variant="ghost" className="h-[34px]" onClick={onClear}>
              <X data-icon="inline-start" />
              Limpiar filtros
            </Button>
            <span className="ml-auto self-center rounded-full bg-secondary px-2 py-[3px] text-xs font-medium text-secondary-foreground">
              {activeCount} {activeCount === 1 ? "filtro activo" : "filtros activos"}
            </span>
          </>
        )}
      </div>
      <div className="flex items-center gap-2 border-b px-3.5 py-3 min-[761px]:hidden">
        <Button variant="outline" size="sm" onClick={() => setSheetOpen(true)}>
          <CalendarDays data-icon="inline-start" />
          {getDateRangeLabel(filters)}
        </Button>
        <Button variant="outline" size="sm" onClick={() => setSheetOpen(true)}>
          <Filter data-icon="inline-start" />
          Filtros
          {activeCount > 0 && (
            <span className="rounded-full bg-secondary px-1.5 text-xs font-medium text-secondary-foreground">{activeCount}</span>
          )}
        </Button>
        {totalCount !== undefined && (
          <span className="ml-auto whitespace-nowrap text-[12.5px] text-muted-foreground">
            {totalCount} {totalCount === 1 ? "gasto" : "gastos"}
          </span>
        )}
      </div>
      <ExpenseFiltersSheet
        open={sheetOpen}
        onOpenChange={setSheetOpen}
        filters={filters}
        hasInvalidRange={hasInvalidRange}
        activeCount={activeCount}
        onChange={onChange}
        onClear={onClear}
      />
    </>
  );
}
