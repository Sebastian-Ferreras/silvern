import type { UseFormRegisterReturn } from "react-hook-form";

import { FieldErrorSlot } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

type DateFieldProps = {
  id: string;
  label: string;
  error?: string;
  registration: UseFormRegisterReturn;
};

export function DateField({ id, label, error, registration }: DateFieldProps) {
  const errorId = `${id}-error`;

  return (
    <div className="grid gap-1.5">
      <Label htmlFor={id} className="text-[13px] font-medium">
        {label}
      </Label>
      <Input
        id={id}
        type="date"
        className={FIELD_INPUT_CLASS}
        aria-invalid={error ? true : undefined}
        aria-describedby={error ? errorId : undefined}
        {...registration}
      />
      <FieldErrorSlot id={errorId} message={error} />
    </div>
  );
}
