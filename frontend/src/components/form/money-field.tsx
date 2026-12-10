import type { UseFormRegisterReturn } from "react-hook-form";

import { FieldErrorSlot } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

type MoneyFieldProps = {
  id: string;
  label: string;
  error?: string;
  autoFocus?: boolean;
  registration: UseFormRegisterReturn;
};

export function MoneyField({ id, label, error, autoFocus, registration }: MoneyFieldProps) {
  const errorId = `${id}-error`;

  return (
    <div className="grid gap-1.5">
      <Label htmlFor={id} className="text-[13px] font-medium">
        {label}
      </Label>
      <div className="relative">
        <span aria-hidden className="absolute top-1/2 left-3 -translate-y-1/2 text-sm text-muted-foreground">
          $
        </span>
        <Input
          id={id}
          inputMode="decimal"
          autoComplete="off"
          autoFocus={autoFocus}
          placeholder="0.00"
          className={`${FIELD_INPUT_CLASS} pl-7`}
          aria-invalid={error ? true : undefined}
          aria-describedby={error ? errorId : undefined}
          {...registration}
        />
      </div>
      <FieldErrorSlot id={errorId} message={error} />
    </div>
  );
}
