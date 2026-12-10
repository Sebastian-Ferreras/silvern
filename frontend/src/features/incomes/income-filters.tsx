"use client";

import { DateRangeFields } from "@/components/filters/date-range-fields";
import { FilterBar } from "@/components/filters/filter-bar";

import type { IncomeFilters } from "./api";

const COUNT_LABEL = { one: "ingreso", other: "ingresos" };

type IncomeFilterBarProps = {
  filters: IncomeFilters;
  activeCount: number;
  hasInvalidRange: boolean;
  totalCount?: number;
  onChange: (patch: Partial<IncomeFilters>) => void;
  onClear: () => void;
};

export function IncomeFilterBar({ filters, activeCount, hasInvalidRange, totalCount, onChange, onClear }: IncomeFilterBarProps) {
  return (
    <FilterBar
      range={filters}
      activeCount={activeCount}
      totalCount={totalCount}
      countLabel={COUNT_LABEL}
      onClear={onClear}
      renderFields={(layout, idPrefix) => (
        <DateRangeFields
          range={filters}
          hasInvalidRange={hasInvalidRange}
          onChange={onChange}
          layout={layout}
          idPrefix={idPrefix}
        />
      )}
    />
  );
}
