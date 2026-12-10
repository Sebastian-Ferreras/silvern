import type { UseFormRegisterReturn } from "react-hook-form";

import { FieldError, FieldErrorSlot } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

type MoneyFieldProps = {
  id: string;
  label: string;
  error?: string;
  hint?: string;
  autoFocus?: boolean;
  registration: UseFormRegisterReturn;
};

export function MoneyField({ id, label, error, hint, autoFocus, registration }: MoneyFieldProps) {
  const errorId = `${id}-error`;
  const hintId = `${id}-hint`;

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
          aria-describedby={error ? errorId : hint ? hintId : undefined}
          {...registration}
        />
      </div>
      {!hint ? (
        <FieldErrorSlot id={errorId} message={error} />
      ) : error ? (
        <FieldError id={errorId} message={error} />
      ) : (
        <p id={hintId} className="text-xs text-muted-foreground">
          {hint}
        </p>
      )}
    </div>
  );
}
