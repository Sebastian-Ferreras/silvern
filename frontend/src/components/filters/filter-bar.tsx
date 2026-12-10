"use client";

import { CalendarDays, Filter, X } from "lucide-react";
import { useState, type ReactNode } from "react";

import { Button } from "@/components/ui/button";
import type { DateRangeFilters } from "@/lib/filters/use-url-filters";
import { formatCount, getDateRangeLabel, type CountLabel } from "@/lib/format";

import type { FilterLayout } from "./filter-styles";
import { FiltersSheet } from "./filters-sheet";

type FilterBarProps = {
  range: DateRangeFilters;
  activeCount: number;
  totalCount?: number;
  countLabel: CountLabel;
  onClear: () => void;
  // La barra y la hoja pueden estar montadas a la vez y el prefijo evita ids repetidos
  renderFields: (layout: FilterLayout, idPrefix: string) => ReactNode;
};

export function FilterBar({ range, activeCount, totalCount, countLabel, onClear, renderFields }: FilterBarProps) {
  const [sheetOpen, setSheetOpen] = useState(false);

  return (
    <>
      <div className="hidden flex-wrap items-end gap-2.5 border-b px-4 py-3.5 min-[761px]:flex">
        {renderFields("bar", "filter")}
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
          {getDateRangeLabel(range)}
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
            {formatCount(totalCount, countLabel)}
          </span>
        )}
      </div>
      <FiltersSheet open={sheetOpen} onOpenChange={setSheetOpen} activeCount={activeCount} onClear={onClear}>
        {renderFields("stack", "sheet-filter")}
      </FiltersSheet>
    </>
  );
}
