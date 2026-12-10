"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import type { ReactElement } from "react";
import { Controller, useForm, useWatch, type FieldPath } from "react-hook-form";
import { toast } from "sonner";

import { FormDialog } from "@/components/feedback/form-dialog";
import { DateField } from "@/components/form/date-field";
import { DescriptionField } from "@/components/form/description-field";
import { FieldErrorSlot } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { handleSaveError } from "@/components/form/handle-save-error";
import { MoneyField } from "@/components/form/money-field";
import { RecordFormDialog, type RecordFormSession } from "@/components/form/record-form-dialog";
import { Label } from "@/components/ui/label";
import { Segmented } from "@/components/ui/segmented";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { useAllCategories } from "@/features/categories/use-all-categories";
import { toAmountInput } from "@/lib/amount";

import type { Expense } from "./api";
import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";
import { EXPENSE_DESCRIPTION_MAX_LENGTH, expenseSchema, isPaymentMethod, type ExpenseValues } from "./schemas";
import { useSaveExpense } from "./use-expense-mutations";

const FIELD_NAMES: FieldPath<ExpenseValues>[] = ["amount", "date", "categoryId", "paymentMethod", "description"];
const SAVE_ERROR_TITLE = "No pudimos guardar el gasto";
const PAYMENT_OPTIONS = Object.entries(PAYMENT_METHODS).map(([value, { label, icon }]) => ({
  value: value as PaymentMethod,
  label,
  icon,
}));

type ExpenseFormDialogProps = {
  trigger: ReactElement;
  expense?: Expense;
  onNotFound?: () => void;
};

export function ExpenseFormDialog({ trigger, expense, onNotFound }: ExpenseFormDialogProps) {
  return (
    <RecordFormDialog
      trigger={trigger}
      onNotFound={onNotFound}
      renderForm={(session) => <ExpenseForm expense={expense} {...session} />}
    />
  );
}

type ExpenseFormProps = RecordFormSession & { expense?: Expense };

function ExpenseForm({ expense, today, onSaved, onNotFound }: ExpenseFormProps) {
  const { mutateAsync } = useSaveExpense(expense);
  const { data: categories = [] } = useAllCategories();
  const {
    register,
    handleSubmit,
    setError,
    control,
    formState: { errors, isSubmitting },
  } = useForm<ExpenseValues>({
    resolver: zodResolver(expenseSchema),
    defaultValues: {
      amount: expense ? toAmountInput(expense.amount) : "",
      date: expense?.date ?? today,
      categoryId: expense ? String(expense.categoryId) : "",
      paymentMethod: expense?.paymentMethod ?? "",
      description: expense?.description ?? "",
    },
  });

  async function onSubmit(values: ExpenseValues) {
    try {
      await mutateAsync(values);
    } catch (error) {
      handleSaveError(error, { title: SAVE_ERROR_TITLE, fieldNames: FIELD_NAMES, setError, onNotFound });
      return;
    }

    toast.success("Gasto guardado", {
      description: expense ? "Actualizamos los datos del gasto" : "Ya aparece en tu lista de gastos",
    });
    onSaved();
  }

  const descriptionLength = useWatch({ control, name: "description" }).length;
  const categoryItems = categories.map((category) => ({ value: String(category.id), label: category.name }));

  return (
    <FormDialog
      wide
      title={expense ? "Editar gasto" : "Nuevo gasto"}
      description={expense ? "Cambia los datos y guarda." : "Registra un gasto con su categoría y método de pago."}
      submitLabel="Guardar gasto"
      isSubmitting={isSubmitting}
      onSubmit={handleSubmit(onSubmit)}
    >
      <div className="grid gap-4 min-[480px]:grid-cols-2">
        <MoneyField
          id="expense-amount"
          label="Monto"
          autoFocus
          error={errors.amount?.message}
          registration={register("amount")}
        />
        <DateField id="expense-date" label="Fecha" error={errors.date?.message} registration={register("date")} />
      </div>

      <div className="grid gap-1.5">
        <Label id="expense-category-label" className="text-[13px] font-medium">
          Categoría
        </Label>
        <Controller
          control={control}
          name="categoryId"
          render={({ field }) => (
            <Select
              items={categoryItems}
              value={field.value || null}
              onValueChange={(value) => field.onChange(value ?? "")}
            >
              <SelectTrigger
                aria-labelledby="expense-category-label"
                aria-invalid={errors.categoryId ? true : undefined}
                aria-describedby={errors.categoryId ? "expense-category-error" : undefined}
                className={`${FIELD_INPUT_CLASS} w-full`}
              >
                <SelectValue placeholder="Elige una categoría" />
              </SelectTrigger>
              <SelectContent alignItemWithTrigger={false}>
                {categoryItems.map((item) => (
                  <SelectItem key={item.value} value={item.value}>
                    {item.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          )}
        />
        <FieldErrorSlot id="expense-category-error" message={errors.categoryId?.message} />
      </div>

      <div className="grid gap-1.5">
        <Label id="expense-method-label" className="text-[13px] font-medium">
          Método de pago
        </Label>
        <Controller
          control={control}
          name="paymentMethod"
          render={({ field }) => (
            <Segmented
              name="expense-method"
              options={PAYMENT_OPTIONS}
              value={isPaymentMethod(field.value) ? field.value : null}
              onChange={field.onChange}
              invalid={Boolean(errors.paymentMethod)}
              aria-labelledby="expense-method-label"
              aria-describedby={errors.paymentMethod ? "expense-method-error" : undefined}
            />
          )}
        />
        <FieldErrorSlot id="expense-method-error" message={errors.paymentMethod?.message} />
      </div>

      <DescriptionField
        id="expense-description"
        placeholder="¿En qué lo gastaste?"
        length={descriptionLength}
        maxLength={EXPENSE_DESCRIPTION_MAX_LENGTH}
        error={errors.description?.message}
        registration={register("description")}
      />
    </FormDialog>
  );
}
