import type { UseFormRegisterReturn } from "react-hook-form";

import { FieldError } from "@/components/form/field-error";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";

type DescriptionFieldProps = {
  id: string;
  placeholder: string;
  length: number;
  maxLength: number;
  error?: string;
  registration: UseFormRegisterReturn;
};

export function DescriptionField({ id, placeholder, length, maxLength, error, registration }: DescriptionFieldProps) {
  const errorId = `${id}-error`;

  return (
    <div className="grid gap-1.5">
      <Label htmlFor={id} className="text-[13px] font-medium">
        Descripción <span className="font-normal text-muted-foreground">(opcional)</span>
      </Label>
      <Textarea
        id={id}
        placeholder={placeholder}
        className="h-[76px] bg-card px-3 text-sm dark:bg-card"
        aria-invalid={error ? true : undefined}
        aria-describedby={error ? errorId : undefined}
        {...registration}
      />
      {error ? (
        <FieldError id={errorId} message={error} />
      ) : (
        <p className="text-right text-xs text-muted-foreground">
          {length}/{maxLength}
        </p>
      )}
    </div>
  );
}
