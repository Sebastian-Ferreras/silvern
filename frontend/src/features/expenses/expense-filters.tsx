"use client";

import { FilterBar } from "@/components/filters/filter-bar";

import type { ExpenseFilters } from "./api";
import { ExpenseFilterFields } from "./expense-filter-fields";

const COUNT_LABEL = { one: "gasto", other: "gastos" };

type ExpenseFilterBarProps = {
  filters: ExpenseFilters;
  activeCount: number;
  hasInvalidRange: boolean;
  totalCount?: number;
  onChange: (patch: Partial<ExpenseFilters>) => void;
  onClear: () => void;
};

export function ExpenseFilterBar({ filters, activeCount, hasInvalidRange, totalCount, onChange, onClear }: ExpenseFilterBarProps) {
  return (
    <FilterBar
      range={filters}
      activeCount={activeCount}
      totalCount={totalCount}
      countLabel={COUNT_LABEL}
      onClear={onClear}
      renderFields={(layout, idPrefix) => (
        <ExpenseFilterFields
          filters={filters}
          hasInvalidRange={hasInvalidRange}
          onChange={onChange}
          layout={layout}
          idPrefix={idPrefix}
        />
      )}
    />
  );
}
