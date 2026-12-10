"use client";

import { FieldError } from "@/components/form/field-error";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { useAllCategories } from "@/features/categories/use-all-categories";
import { cn } from "@/lib/utils";

import type { ExpenseFilters } from "./api";
import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";

const ALL_VALUE = "all";
const CONTROL_CLASS = "h-[34px] w-full rounded-md bg-card text-[13px] dark:bg-card";
const LABEL_CLASS = "text-xs text-muted-foreground";

export type ExpenseFilterFieldsProps = {
  filters: ExpenseFilters;
  hasInvalidRange: boolean;
  onChange: (patch: Partial<ExpenseFilters>) => void;
};

type FieldsLayout = "bar" | "stack";

const FIELD_WIDTH: Record<FieldsLayout, { from: string; to: string; category: string; method: string }> = {
  bar: { from: "w-[150px]", to: "w-[150px]", category: "w-[180px]", method: "w-[170px]" },
  stack: { from: "w-full", to: "w-full", category: "w-full", method: "w-full" },
};

// El prefijo evita ids repetidos porque la barra y la hoja de filtros pueden estar montadas a la vez
export function ExpenseFilterFields({
  filters,
  hasInvalidRange,
  onChange,
  layout,
  idPrefix,
}: ExpenseFilterFieldsProps & { layout: FieldsLayout; idPrefix: string }) {
  const { data: categories = [] } = useAllCategories();
  const width = FIELD_WIDTH[layout];
  const rangeErrorId = `${idPrefix}-range-error`;

  const categoryItems = [
    { value: ALL_VALUE, label: "Todas" },
    ...categories.map((category) => ({ value: String(category.id), label: category.name })),
  ];
  const methodItems = [
    { value: ALL_VALUE, label: "Todos" },
    ...Object.entries(PAYMENT_METHODS).map(([value, method]) => ({ value, label: method.label })),
  ];

  return (
    <>
      <div className={cn("grid gap-1", width.from)}>
        <Label htmlFor={`${idPrefix}-from`} className={LABEL_CLASS}>
          Desde
        </Label>
        <Input
          id={`${idPrefix}-from`}
          type="date"
          value={filters.from}
          aria-invalid={hasInvalidRange}
          aria-describedby={hasInvalidRange ? rangeErrorId : undefined}
          onChange={(event) => onChange({ from: event.target.value })}
          className={CONTROL_CLASS}
        />
      </div>
      <div className={cn("grid gap-1", width.to)}>
        <Label htmlFor={`${idPrefix}-to`} className={LABEL_CLASS}>
          Hasta
        </Label>
        <Input
          id={`${idPrefix}-to`}
          type="date"
          value={filters.to}
          aria-invalid={hasInvalidRange}
          aria-describedby={hasInvalidRange ? rangeErrorId : undefined}
          onChange={(event) => onChange({ to: event.target.value })}
          className={CONTROL_CLASS}
        />
      </div>
      <div className={cn("grid gap-1", width.category)}>
        <Label id={`${idPrefix}-category-label`} className={LABEL_CLASS}>
          Categoría
        </Label>
        <Select
          items={categoryItems}
          value={filters.categoryId === null ? ALL_VALUE : String(filters.categoryId)}
          onValueChange={(value) => onChange({ categoryId: value === ALL_VALUE ? null : Number(value) })}
        >
          <SelectTrigger aria-labelledby={`${idPrefix}-category-label`} className={cn(CONTROL_CLASS, "justify-between")}>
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
        <Label id={`${idPrefix}-method-label`} className={LABEL_CLASS}>
          Método de pago
        </Label>
        <Select
          items={methodItems}
          value={filters.method ?? ALL_VALUE}
          onValueChange={(value) => onChange({ method: value === ALL_VALUE ? null : (value as PaymentMethod) })}
        >
          <SelectTrigger aria-labelledby={`${idPrefix}-method-label`} className={cn(CONTROL_CLASS, "justify-between")}>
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
      {hasInvalidRange && (
        <div className="w-full">
          <FieldError id={rangeErrorId} message="La fecha inicial no puede ser posterior a la fecha final" />
        </div>
      )}
    </>
  );
}
