"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { useState, type ReactElement } from "react";
import { useForm, useWatch } from "react-hook-form";
import { toast } from "sonner";

import { FormDialog } from "@/components/feedback/form-dialog";
import { Dialog, DialogTrigger } from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { AUTH_INPUT_CLASS, FieldError } from "@/features/auth/auth-field";
import { fieldError, isNetworkError } from "@/lib/api/problem";

import type { Category } from "./api";
import { CATEGORY_NAME_MAX_LENGTH, categorySchema, type CategoryValues } from "./schemas";
import { CategoryRequestError, useSaveCategory } from "./use-category-mutations";

const HTTP_CONFLICT = 409;
const NAME_ERROR_ID = "category-name-error";
const OFFLINE_MESSAGE = "No pudimos conectar con el servidor. Revisa tu conexión e inténtalo de nuevo.";

type CategoryFormDialogProps = {
  trigger: ReactElement;
  category?: Category;
};

export function CategoryFormDialog({ trigger, category }: CategoryFormDialogProps) {
  const [open, setOpen] = useState(false);

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <DialogTrigger render={trigger} />
      <CategoryForm category={category} onSaved={() => setOpen(false)} />
    </Dialog>
  );
}

function CategoryForm({ category, onSaved }: { category?: Category; onSaved: () => void }) {
  const { mutateAsync } = useSaveCategory(category);
  const {
    register,
    handleSubmit,
    setError,
    control,
    formState: { errors, isSubmitting },
  } = useForm<CategoryValues>({
    resolver: zodResolver(categorySchema),
    defaultValues: { name: category?.name ?? "" },
  });

  async function onSubmit(values: CategoryValues) {
    try {
      await mutateAsync(values);
    } catch (error) {
      if (!(error instanceof CategoryRequestError)) {
        toast.error("No pudimos guardar la categoría", {
          description: isNetworkError(error) ? OFFLINE_MESSAGE : undefined,
        });
        return;
      }

      const { failure } = error;
      if (failure.kind === "validation") {
        setError("name", { message: fieldError(failure.fieldErrors, "name") ?? failure.message });
      } else if (failure.kind === "other" && failure.status === HTTP_CONFLICT) {
        setError("name", { message: failure.message });
      } else {
        toast.error("No pudimos guardar la categoría", { description: failure.message });
      }
      return;
    }

    const name = values.name.trim();
    if (category) {
      toast.success("Categoría actualizada", { description: `Guardamos «${name}» con su nuevo nombre` });
    } else {
      toast.success("Categoría creada", { description: `Ya puedes usar «${name}» en tus gastos` });
    }
    onSaved();
  }

  const nameLength = useWatch({ control, name: "name" }).length;
  const nameError = errors.name?.message;

  return (
    <FormDialog
      title={category ? "Editar categoría" : "Nueva categoría"}
      description={
        category ? "El cambio se verá en todos sus gastos y presupuestos." : "Dale un nombre corto y fácil de reconocer."
      }
      submitLabel="Guardar categoría"
      isSubmitting={isSubmitting}
      onSubmit={handleSubmit(onSubmit)}
    >
      <div className="grid gap-1.5">
        <Label htmlFor="category-name" className="text-[13px] font-medium">
          Nombre
        </Label>
        <Input
          id="category-name"
          autoComplete="off"
          autoFocus
          placeholder="Por ejemplo: Mascotas"
          className={AUTH_INPUT_CLASS}
          aria-invalid={nameError ? true : undefined}
          aria-describedby={nameError ? NAME_ERROR_ID : undefined}
          {...register("name")}
        />
        {nameError ? (
          <FieldError id={NAME_ERROR_ID} message={nameError} />
        ) : (
          <p className="text-xs text-muted-foreground">
            {nameLength}/{CATEGORY_NAME_MAX_LENGTH} caracteres
          </p>
        )}
      </div>
    </FormDialog>
  );
}
