"use client";

import type { ReactNode } from "react";

import { FieldError } from "@/components/form/field-error";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import type { DateRangeFilters } from "@/lib/filters/use-url-filters";
import { cn } from "@/lib/utils";

import { FILTER_CONTROL_CLASS, FILTER_LABEL_CLASS, type FilterLayout } from "./filter-styles";

const DATE_FIELD_WIDTH: Record<FilterLayout, string> = { bar: "w-[150px]", stack: "w-full" };

type DateRangeFieldsProps = {
  range: DateRangeFilters;
  hasInvalidRange: boolean;
  onChange: (patch: Partial<DateRangeFilters>) => void;
  layout: FilterLayout;
  idPrefix: string;
  // Los campos propios del modulo van antes del error para que este quede al final de la barra
  children?: ReactNode;
};

export function DateRangeFields({ range, hasInvalidRange, onChange, layout, idPrefix, children }: DateRangeFieldsProps) {
  const rangeErrorId = `${idPrefix}-range-error`;
  const dateProps = {
    "aria-invalid": hasInvalidRange,
    "aria-describedby": hasInvalidRange ? rangeErrorId : undefined,
    className: FILTER_CONTROL_CLASS,
  };

  return (
    <>
      <div className={cn("grid gap-1", DATE_FIELD_WIDTH[layout])}>
        <Label htmlFor={`${idPrefix}-from`} className={FILTER_LABEL_CLASS}>
          Desde
        </Label>
        <Input
          id={`${idPrefix}-from`}
          type="date"
          value={range.from}
          onChange={(event) => onChange({ from: event.target.value })}
          {...dateProps}
        />
      </div>
      <div className={cn("grid gap-1", DATE_FIELD_WIDTH[layout])}>
        <Label htmlFor={`${idPrefix}-to`} className={FILTER_LABEL_CLASS}>
          Hasta
        </Label>
        <Input
          id={`${idPrefix}-to`}
          type="date"
          value={range.to}
          onChange={(event) => onChange({ to: event.target.value })}
          {...dateProps}
        />
      </div>
      {children}
      {hasInvalidRange && (
        <div className="w-full">
          <FieldError id={rangeErrorId} message="La fecha inicial no puede ser posterior a la fecha final" />
        </div>
      )}
    </>
  );
}
