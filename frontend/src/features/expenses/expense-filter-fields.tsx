"use client";

import { DateRangeFields } from "@/components/filters/date-range-fields";
import { FILTER_CONTROL_CLASS, FILTER_LABEL_CLASS, type FilterLayout } from "@/components/filters/filter-styles";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { useAllCategories } from "@/features/categories/use-all-categories";
import { cn } from "@/lib/utils";

import type { ExpenseFilters } from "./api";
import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";

const ALL_VALUE = "all";

const SELECT_WIDTH: Record<FilterLayout, { category: string; method: string }> = {
  bar: { category: "w-[180px]", method: "w-[170px]" },
  stack: { category: "w-full", method: "w-full" },
};

type ExpenseFilterFieldsProps = {
  filters: ExpenseFilters;
  hasInvalidRange: boolean;
  onChange: (patch: Partial<ExpenseFilters>) => void;
  layout: FilterLayout;
  idPrefix: string;
};

export function ExpenseFilterFields({ filters, hasInvalidRange, onChange, layout, idPrefix }: ExpenseFilterFieldsProps) {
  const { data: categories = [] } = useAllCategories();
  const width = SELECT_WIDTH[layout];

  const categoryItems = [
    { value: ALL_VALUE, label: "Todas" },
    ...categories.map((category) => ({ value: String(category.id), label: category.name })),
  ];
  const methodItems = [
    { value: ALL_VALUE, label: "Todos" },
    ...Object.entries(PAYMENT_METHODS).map(([value, method]) => ({ value, label: method.label })),
  ];

  return (
    <DateRangeFields range={filters} hasInvalidRange={hasInvalidRange} onChange={onChange} layout={layout} idPrefix={idPrefix}>
      <div className={cn("grid gap-1", width.category)}>
        <Label id={`${idPrefix}-category-label`} className={FILTER_LABEL_CLASS}>
          Categoría
        </Label>
        <Select
          items={categoryItems}
          value={filters.categoryId === null ? ALL_VALUE : String(filters.categoryId)}
          onValueChange={(value) => onChange({ categoryId: value === ALL_VALUE ? null : Number(value) })}
        >
          <SelectTrigger aria-labelledby={`${idPrefix}-category-label`} className={cn(FILTER_CONTROL_CLASS, "justify-between")}>
            <SelectValue />
          </SelectTrigger>
          <SelectContent alignItemWithTrigger={false}>
            {categoryItems.map((item) => (
              <SelectItem key={item.value} value={item.value}>
                {item.label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      </div>
      <div className={cn("grid gap-1", width.method)}>
        <Label id={`${idPrefix}-method-label`} className={FILTER_LABEL_CLASS}>
          Método de pago
        </Label>
        <Select
          items={methodItems}
          value={filters.method ?? ALL_VALUE}
          onValueChange={(value) => onChange({ method: value === ALL_VALUE ? null : (value as PaymentMethod) })}
        >
          <SelectTrigger aria-labelledby={`${idPrefix}-method-label`} className={cn(FILTER_CONTROL_CLASS, "justify-between")}>
            <SelectValue />
          </SelectTrigger>
          <SelectContent alignItemWithTrigger={false}>
            {methodItems.map((item) => (
              <SelectItem key={item.value} value={item.value}>
                {item.label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      </div>
    </DateRangeFields>
  );
}
