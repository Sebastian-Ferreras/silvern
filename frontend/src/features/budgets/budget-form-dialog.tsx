"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import type { ReactElement } from "react";
import { Controller, useForm, useWatch, type FieldPath } from "react-hook-form";
import { toast } from "sonner";

import { FormDialog } from "@/components/feedback/form-dialog";
import { FieldErrorSlot } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { handleSaveError } from "@/components/form/handle-save-error";
import { MoneyField } from "@/components/form/money-field";
import { RecordFormDialog, type RecordFormSession } from "@/components/form/record-form-dialog";
import { SelectField } from "@/components/form/select-field";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useAllCategories } from "@/features/categories/use-all-categories";
import { parseAmount, toAmountInput } from "@/lib/amount";
import { isConflict } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";
import { WARNING_PERCENT } from "@/lib/budget-usage";
import { formatMoney, formatMonthName, MONTH_NAMES, parseLocalDate } from "@/lib/format";
import type { YearMonth } from "@/lib/use-current-month";

import type { Budget } from "./api";
import { budgetSchema, type BudgetValues } from "./schemas";
import { useSaveBudget } from "./use-budget-mutations";

const FIELD_NAMES: FieldPath<BudgetValues>[] = ["categoryId", "month", "year", "limitAmount"];
const SAVE_ERROR_TITLE = "No pudimos guardar el presupuesto";
const MONTH_ITEMS = MONTH_NAMES.map((name, index) => ({ value: String(index + 1), label: name }));

type BudgetFormDialogProps = {
  trigger: ReactElement;
  budget?: Budget;
  period?: YearMonth | null;
  categoryId?: number;
  onNotFound?: () => void;
};

export function BudgetFormDialog({ trigger, budget, period, categoryId, onNotFound }: BudgetFormDialogProps) {
  return (
    <RecordFormDialog
      trigger={trigger}
      onNotFound={onNotFound}
      renderForm={(session) => (
        <BudgetForm budget={budget} period={period ?? null} categoryId={categoryId} {...session} />
      )}
    />
  );
}

type BudgetFormProps = RecordFormSession & { budget?: Budget; period: YearMonth | null; categoryId?: number };

function defaultPeriod(budget: Budget | undefined, period: YearMonth | null, today: string): YearMonth {
  if (budget) return { year: budget.year, month: budget.month };
  if (period) return period;
  const date = parseLocalDate(today);
  return { year: date.getFullYear(), month: date.getMonth() + 1 };
}

function BudgetForm({ budget, period, categoryId, today, onSaved, onNotFound }: BudgetFormProps) {
  const { mutateAsync } = useSaveBudget(budget);
  const { data: categories = [] } = useAllCategories();
  const initialPeriod = defaultPeriod(budget, period, today);
  const {
    register,
    handleSubmit,
    setError,
    control,
    formState: { errors, isSubmitting },
  } = useForm<BudgetValues>({
    resolver: zodResolver(budgetSchema),
    defaultValues: {
      categoryId: String(budget?.categoryId ?? categoryId ?? ""),
      month: String(initialPeriod.month),
      year: String(initialPeriod.year),
      limitAmount: budget ? toAmountInput(budget.limit) : "",
    },
  });

  async function onSubmit(values: BudgetValues) {
    try {
      await mutateAsync(values);
    } catch (error) {
      // El 409 avisa que la categoria ya tiene presupuesto en ese mes y por eso va junto a Categoria
      if (error instanceof ApiRequestError && isConflict(error.failure)) {
        setError("categoryId", { message: error.failure.message });
        return;
      }
      handleSaveError(error, { title: SAVE_ERROR_TITLE, fieldNames: FIELD_NAMES, setError, onNotFound });
      return;
    }

    const categoryName = categories.find((category) => String(category.id) === values.categoryId)?.name ?? "";
    toast.success("Presupuesto guardado", {
      description: `${categoryName} · ${formatMoney(parseAmount(values.limitAmount))} en ${formatMonthName(Number(values.month))}`,
    });
    onSaved();
  }

  const categoryItems = categories.map((category) => ({ value: String(category.id), label: category.name }));
  // Al editar se puede cambiar la categoria y el mes, y la descripcion nombra los elegidos y no los guardados
  const [selectedCategoryId, selectedMonth] = useWatch({ control, name: ["categoryId", "month"] });
  const selectedCategoryName =
    categoryItems.find((item) => item.value === selectedCategoryId)?.label ?? budget?.categoryName ?? "";

  return (
    <FormDialog
      wide
      title={budget ? "Editar presupuesto" : "Nuevo presupuesto"}
      description={
        budget
          ? `Ajusta el límite de ${selectedCategoryName} para ${formatMonthName(Number(selectedMonth) || budget.month)}.`
          : "Define cuánto quieres gastar como máximo en una categoría este mes."
      }
      submitLabel="Guardar presupuesto"
      isSubmitting={isSubmitting}
      onSubmit={handleSubmit(onSubmit)}
    >
      <Controller
        control={control}
        name="categoryId"
        render={({ field }) => (
          <SelectField
            id="budget-category"
            label="Categoría"
            placeholder="Elige una categoría"
            items={categoryItems}
            value={field.value}
            onChange={field.onChange}
            error={errors.categoryId?.message}
          />
        )}
      />

      <div className="grid gap-4 min-[480px]:grid-cols-2">
        <Controller
          control={control}
          name="month"
          render={({ field }) => (
            <SelectField
              id="budget-month"
              label="Mes"
              placeholder="Mes"
              items={MONTH_ITEMS}
              value={field.value}
              onChange={field.onChange}
              error={errors.month?.message}
            />
          )}
        />
        <div className="grid gap-1.5">
          <Label htmlFor="budget-year" className="text-[13px] font-medium">
            Año
          </Label>
          <Input
            id="budget-year"
            inputMode="numeric"
            autoComplete="off"
            placeholder="aaaa"
            className={FIELD_INPUT_CLASS}
            aria-invalid={errors.year ? true : undefined}
            aria-describedby={errors.year ? "budget-year-error" : undefined}
            {...register("year")}
          />
          <FieldErrorSlot id="budget-year-error" message={errors.year?.message} />
        </div>
      </div>

      <MoneyField
        id="budget-limit"
        label="Límite"
        autoFocus
        hint={`La barra se pone en alerta al llegar al ${WARNING_PERCENT} % del límite`}
        error={errors.limitAmount?.message}
        registration={register("limitAmount")}
      />
    </FormDialog>
  );
}
