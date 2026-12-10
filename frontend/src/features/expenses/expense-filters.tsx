"use client";

import { X } from "lucide-react";

import { FieldError } from "@/components/form/field-error";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { useAllCategories } from "@/features/categories/use-all-categories";
import { cn } from "@/lib/utils";

import type { ExpenseFilters } from "./api";
import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";

const ALL_VALUE = "all";
const RANGE_ERROR_ID = "expense-filters-range-error";
const CONTROL_CLASS = "h-[34px] w-full rounded-md bg-card text-[13px] dark:bg-card";
const LABEL_CLASS = "text-xs text-muted-foreground";

type ExpenseFiltersProps = {
  filters: ExpenseFilters;
  activeCount: number;
  hasInvalidRange: boolean;
  onChange: (patch: Partial<ExpenseFilters>) => void;
  onClear: () => void;
};

export function ExpenseFilterBar({ filters, activeCount, hasInvalidRange, onChange, onClear }: ExpenseFiltersProps) {
  const { data: categories = [] } = useAllCategories();

  const categoryItems = [
    { value: ALL_VALUE, label: "Todas" },
    ...categories.map((category) => ({ value: String(category.id), label: category.name })),
  ];
  const methodItems = [
    { value: ALL_VALUE, label: "Todos" },
    ...Object.entries(PAYMENT_METHODS).map(([value, method]) => ({ value, label: method.label })),
  ];

  return (
    <div className="hidden flex-wrap items-end gap-2.5 border-b px-4 py-3.5 min-[761px]:flex">
      <div className="grid w-[150px] gap-1">
        <Label htmlFor="filter-from" className={LABEL_CLASS}>
          Desde
        </Label>
        <Input
          id="filter-from"
          type="date"
          value={filters.from}
          aria-invalid={hasInvalidRange}
          aria-describedby={hasInvalidRange ? RANGE_ERROR_ID : undefined}
          onChange={(event) => onChange({ from: event.target.value })}
          className={CONTROL_CLASS}
        />
      </div>
      <div className="grid w-[150px] gap-1">
        <Label htmlFor="filter-to" className={LABEL_CLASS}>
          Hasta
        </Label>
        <Input
          id="filter-to"
          type="date"
          value={filters.to}
          aria-invalid={hasInvalidRange}
          aria-describedby={hasInvalidRange ? RANGE_ERROR_ID : undefined}
          onChange={(event) => onChange({ to: event.target.value })}
          className={CONTROL_CLASS}
        />
      </div>
      <div className="grid w-[180px] gap-1">
        <Label id="filter-category-label" className={LABEL_CLASS}>
          Categoría
        </Label>
        <Select
          items={categoryItems}
          value={filters.categoryId === null ? ALL_VALUE : String(filters.categoryId)}
          onValueChange={(value) => onChange({ categoryId: value === ALL_VALUE ? null : Number(value) })}
        >
          <SelectTrigger aria-labelledby="filter-category-label" className={cn(CONTROL_CLASS, "justify-between")}>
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
      <div className="grid w-[170px] gap-1">
        <Label id="filter-method-label" className={LABEL_CLASS}>
          Método de pago
        </Label>
        <Select
          items={methodItems}
          value={filters.method ?? ALL_VALUE}
          onValueChange={(value) => onChange({ method: value === ALL_VALUE ? null : (value as PaymentMethod) })}
        >
          <SelectTrigger aria-labelledby="filter-method-label" className={cn(CONTROL_CLASS, "justify-between")}>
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
      {hasInvalidRange && (
        <div className="w-full">
          <FieldError id={RANGE_ERROR_ID} message="La fecha inicial no puede ser posterior a la fecha final" />
        </div>
      )}
    </div>
  );
}
