"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { useState, type ReactElement } from "react";
import { useForm, useWatch, type FieldPath } from "react-hook-form";
import { toast } from "sonner";

import { FormDialog } from "@/components/feedback/form-dialog";
import { DescriptionField } from "@/components/form/description-field";
import { FieldError, FieldErrorSlot } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { MoneyField } from "@/components/form/money-field";
import { Dialog, DialogTrigger } from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { parseAmount, toAmountInput } from "@/lib/amount";
import { fieldError, isNetworkError, isNotFound, OFFLINE_MESSAGE } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";
import { formatMoney, toIsoDate } from "@/lib/format";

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
  const [open, setOpen] = useState(false);
  // Cada apertura monta un formulario nuevo para que no conserve lo escrito antes
  // La fecha de hoy se toma al abrir porque new Date() no puede evaluarse durante el prerender
  const [session, setSession] = useState<{ key: number; today: string } | null>(null);

  function handleOpenChange(next: boolean) {
    if (next) setSession((current) => ({ key: (current?.key ?? 0) + 1, today: toIsoDate(new Date()) }));
    setOpen(next);
  }

  return (
    <Dialog open={open} onOpenChange={handleOpenChange}>
      <DialogTrigger render={trigger} />
      {session && (
        <IncomeForm
          key={session.key}
          income={income}
          today={session.today}
          onSaved={() => setOpen(false)}
          onNotFound={() => {
            setOpen(false);
            onNotFound?.();
          }}
        />
      )}
    </Dialog>
  );
}

type IncomeFormProps = {
  income?: Income;
  today: string;
  onSaved: () => void;
  onNotFound: () => void;
};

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
      if (!(error instanceof ApiRequestError)) {
        toast.error(SAVE_ERROR_TITLE, { description: isNetworkError(error) ? OFFLINE_MESSAGE : undefined });
        return;
      }

      const { failure } = error;
      if (isNotFound(failure)) {
        onNotFound();
        return;
      }

      if (failure.kind === "validation") {
        const matched = FIELD_NAMES.filter((name) => fieldError(failure.fieldErrors, name));
        for (const name of matched) setError(name, { message: fieldError(failure.fieldErrors, name) });
        if (matched.length === 0) toast.error(SAVE_ERROR_TITLE, { description: failure.message });
      } else {
        toast.error(SAVE_ERROR_TITLE, { description: failure.message });
      }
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
        <div className="grid gap-1.5">
          <Label htmlFor="income-date" className="text-[13px] font-medium">
            Fecha
          </Label>
          <Input
            id="income-date"
            type="date"
            className={FIELD_INPUT_CLASS}
            aria-invalid={errors.date ? true : undefined}
            aria-describedby={errors.date ? "income-date-error" : undefined}
            {...register("date")}
          />
          <FieldErrorSlot id="income-date-error" message={errors.date?.message} />
        </div>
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
