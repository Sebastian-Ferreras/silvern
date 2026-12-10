"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import type { ReactElement } from "react";
import { useForm, useWatch, type FieldPath } from "react-hook-form";
import { toast } from "sonner";

import { FormDialog } from "@/components/feedback/form-dialog";
import { DateField } from "@/components/form/date-field";
import { DescriptionField } from "@/components/form/description-field";
import { FieldError } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { handleSaveError } from "@/components/form/handle-save-error";
import { MoneyField } from "@/components/form/money-field";
import { RecordFormDialog, type RecordFormSession } from "@/components/form/record-form-dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { parseAmount, toAmountInput } from "@/lib/amount";
import { formatMoney } from "@/lib/format";

import type { Income } from "./api";
import { INCOME_DESCRIPTION_MAX_LENGTH, INCOME_SOURCE_MAX_LENGTH, incomeSchema, type IncomeValues } from "./schemas";
import { useSaveIncome } from "./use-income-mutations";

const FIELD_NAMES: FieldPath<IncomeValues>[] = ["amount", "date", "source", "description"];
const SAVE_ERROR_TITLE = "No pudimos guardar el ingreso";

type IncomeFormDialogProps = {
  trigger: ReactElement;
  income?: Income;
  onNotFound?: () => void;
};

export function IncomeFormDialog({ trigger, income, onNotFound }: IncomeFormDialogProps) {
  return (
    <RecordFormDialog
      trigger={trigger}
      onNotFound={onNotFound}
      renderForm={(session) => <IncomeForm income={income} {...session} />}
    />
  );
}

type IncomeFormProps = RecordFormSession & { income?: Income };

function IncomeForm({ income, today, onSaved, onNotFound }: IncomeFormProps) {
  const { mutateAsync } = useSaveIncome(income);
  const {
    register,
    handleSubmit,
    setError,
    control,
    formState: { errors, isSubmitting },
  } = useForm<IncomeValues>({
    resolver: zodResolver(incomeSchema),
    defaultValues: {
      amount: income ? toAmountInput(income.amount) : "",
      date: income?.date ?? today,
      source: income?.source ?? "",
      description: income?.description ?? "",
    },
  });

  async function onSubmit(values: IncomeValues) {
    try {
      await mutateAsync(values);
    } catch (error) {
      handleSaveError(error, { title: SAVE_ERROR_TITLE, fieldNames: FIELD_NAMES, setError, onNotFound });
      return;
    }

    toast.success("Ingreso guardado", {
      description: `${values.source.trim()} · ${formatMoney(parseAmount(values.amount), "+")}`,
    });
    onSaved();
  }

  const descriptionLength = useWatch({ control, name: "description" }).length;

  return (
    <FormDialog
      wide
      title={income ? "Editar ingreso" : "Nuevo ingreso"}
      description={income ? "Cambia los datos y guarda." : "Registra un ingreso y de dónde viene."}
      submitLabel="Guardar ingreso"
      isSubmitting={isSubmitting}
      onSubmit={handleSubmit(onSubmit)}
    >
      <div className="grid gap-4 min-[480px]:grid-cols-2">
        <MoneyField
          id="income-amount"
          label="Monto"
          autoFocus
          error={errors.amount?.message}
          registration={register("amount")}
        />
        <DateField id="income-date" label="Fecha" error={errors.date?.message} registration={register("date")} />
      </div>

      <div className="grid gap-1.5">
        <Label htmlFor="income-source" className="text-[13px] font-medium">
          Fuente
        </Label>
        <Input
          id="income-source"
          autoComplete="off"
          placeholder="Salario, freelance, venta…"
          className={FIELD_INPUT_CLASS}
          aria-invalid={errors.source ? true : undefined}
          aria-describedby={errors.source ? "income-source-error" : "income-source-hint"}
          {...register("source")}
        />
        {errors.source ? (
          <FieldError id="income-source-error" message={errors.source.message} />
        ) : (
          <p id="income-source-hint" className="text-xs text-muted-foreground">
            Hasta {INCOME_SOURCE_MAX_LENGTH} caracteres
          </p>
        )}
      </div>

      <DescriptionField
        id="income-description"
        placeholder="Un detalle para recordarlo"
        length={descriptionLength}
        maxLength={INCOME_DESCRIPTION_MAX_LENGTH}
        error={errors.description?.message}
        registration={register("description")}
      />
    </FormDialog>
  );
}
