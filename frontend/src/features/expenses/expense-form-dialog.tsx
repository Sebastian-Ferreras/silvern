"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { SearchX } from "lucide-react";
import { useState, type ReactElement } from "react";
import { Controller, useForm, useWatch, type FieldPath } from "react-hook-form";
import { toast } from "sonner";

import { FormDialog } from "@/components/feedback/form-dialog";
import { MessageDialog } from "@/components/feedback/message-dialog";
import { FieldError } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { Button } from "@/components/ui/button";
import { Dialog, DialogClose, DialogTrigger } from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Segmented } from "@/components/ui/segmented";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import { useAllCategories } from "@/features/categories/use-all-categories";
import { fieldError, isNetworkError, isNotFound, OFFLINE_MESSAGE } from "@/lib/api/problem";
import { toIsoDate } from "@/lib/format";

import type { Expense } from "./api";
import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";
import { EXPENSE_DESCRIPTION_MAX_LENGTH, expenseSchema, isPaymentMethod, type ExpenseValues } from "./schemas";
import { ExpenseRequestError, useSaveExpense } from "./use-expense-mutations";

const FIELD_NAMES: FieldPath<ExpenseValues>[] = ["amount", "date", "categoryId", "paymentMethod", "description"];
const PAYMENT_OPTIONS = Object.entries(PAYMENT_METHODS).map(([value, { label, icon }]) => ({
  value: value as PaymentMethod,
  label,
  icon,
}));

type ExpenseFormDialogProps = {
  trigger: ReactElement;
  expense?: Expense;
};

export function ExpenseFormDialog({ trigger, expense }: ExpenseFormDialogProps) {
  const [open, setOpen] = useState(false);
  const [notFoundOpen, setNotFoundOpen] = useState(false);
  // Cada apertura monta un formulario nuevo para que no conserve lo escrito antes
  // La fecha de hoy se toma al abrir porque new Date() no puede evaluarse durante el prerender
  const [session, setSession] = useState<{ key: number; today: string } | null>(null);

  function handleOpenChange(next: boolean) {
    if (next) setSession((current) => ({ key: (current?.key ?? 0) + 1, today: toIsoDate(new Date()) }));
    setOpen(next);
  }

  return (
    <>
      <Dialog open={open} onOpenChange={handleOpenChange}>
        <DialogTrigger render={trigger} />
        {session && (
          <ExpenseForm
            key={session.key}
            expense={expense}
            today={session.today}
            onSaved={() => setOpen(false)}
            onNotFound={() => {
              setOpen(false);
              setNotFoundOpen(true);
            }}
          />
        )}
      </Dialog>
      <MessageDialog
        open={notFoundOpen}
        onOpenChange={setNotFoundOpen}
        icon={SearchX}
        tone="warning"
        title="Este gasto ya no existe"
        description="Puede que lo hayas eliminado desde otra pestaña. Actualizamos la lista para que veas lo más reciente."
      >
        <DialogClose render={<Button type="button" />}>Entendido</DialogClose>
      </MessageDialog>
    </>
  );
}

type ExpenseFormProps = {
  expense?: Expense;
  today: string;
  onSaved: () => void;
  onNotFound: () => void;
};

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
      amount: expense ? String(expense.amount) : "",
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
      if (!(error instanceof ExpenseRequestError)) {
        toast.error("No pudimos guardar el gasto", {
          description: isNetworkError(error) ? OFFLINE_MESSAGE : undefined,
        });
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
        if (matched.length === 0) toast.error("No pudimos guardar el gasto", { description: failure.message });
      } else {
        toast.error("No pudimos guardar el gasto", { description: failure.message });
      }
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
        <div className="grid gap-1.5">
          <Label htmlFor="expense-amount" className="text-[13px] font-medium">
            Monto
          </Label>
          <div className="relative">
            <span aria-hidden className="absolute top-1/2 left-3 -translate-y-1/2 text-sm text-muted-foreground">
              $
            </span>
            <Input
              id="expense-amount"
              inputMode="decimal"
              autoComplete="off"
              autoFocus
              placeholder="0.00"
              className={`${FIELD_INPUT_CLASS} pl-7`}
              aria-invalid={errors.amount ? true : undefined}
              aria-describedby={errors.amount ? "expense-amount-error" : undefined}
              {...register("amount")}
            />
          </div>
          <FieldError id="expense-amount-error" message={errors.amount?.message} />
        </div>
        <div className="grid gap-1.5">
          <Label htmlFor="expense-date" className="text-[13px] font-medium">
            Fecha
          </Label>
          <Input
            id="expense-date"
            type="date"
            className={FIELD_INPUT_CLASS}
            aria-invalid={errors.date ? true : undefined}
            aria-describedby={errors.date ? "expense-date-error" : undefined}
            {...register("date")}
          />
          <FieldError id="expense-date-error" message={errors.date?.message} />
        </div>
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
        <FieldError id="expense-category-error" message={errors.categoryId?.message} />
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
        <FieldError id="expense-method-error" message={errors.paymentMethod?.message} />
      </div>

      <div className="grid gap-1.5">
        <Label htmlFor="expense-description" className="text-[13px] font-medium">
          Descripción <span className="font-normal text-muted-foreground">(opcional)</span>
        </Label>
        <Textarea
          id="expense-description"
          placeholder="¿En qué lo gastaste?"
          className="h-[76px] bg-card px-3 text-sm dark:bg-card"
          aria-invalid={errors.description ? true : undefined}
          aria-describedby={errors.description ? "expense-description-error" : undefined}
          {...register("description")}
        />
        {errors.description ? (
          <FieldError id="expense-description-error" message={errors.description.message} />
        ) : (
          <p className="text-right text-xs text-muted-foreground">
            {descriptionLength}/{EXPENSE_DESCRIPTION_MAX_LENGTH}
          </p>
        )}
      </div>
    </FormDialog>
  );
}
