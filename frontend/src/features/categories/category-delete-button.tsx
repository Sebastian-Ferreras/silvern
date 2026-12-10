"use client";

import { Trash2 } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

import { ConfirmDialog } from "@/components/feedback/confirm-dialog";
import { Button } from "@/components/ui/button";
import { isNetworkError } from "@/lib/api/problem";

import type { Category } from "./api";
import { CategoryBlockedDialog } from "./category-blocked-dialog";
import { CategoryRequestError, useDeleteCategory } from "./use-category-mutations";

const HTTP_CONFLICT = 409;
const OFFLINE_MESSAGE = "No pudimos conectar con el servidor. Revisa tu conexión e inténtalo de nuevo.";

export function CategoryDeleteButton({ category }: { category: Category }) {
  const [confirmOpen, setConfirmOpen] = useState(false);
  const [blockedOpen, setBlockedOpen] = useState(false);
  const { mutate, isPending } = useDeleteCategory(category);

  function confirmDelete() {
    mutate(undefined, {
      onSuccess: () => {
        setConfirmOpen(false);
        toast.success("Categoría eliminada", { description: `«${category.name}» ya no está en tu lista` });
      },
      onError: (error) => {
        setConfirmOpen(false);
        if (error instanceof CategoryRequestError && error.failure.kind === "other" && error.failure.status === HTTP_CONFLICT) {
          setBlockedOpen(true);
          return;
        }
        toast.error("No pudimos eliminar la categoría", {
          description: error instanceof CategoryRequestError ? error.message : isNetworkError(error) ? OFFLINE_MESSAGE : undefined,
        });
      },
    });
  }

  return (
    <>
      <Button
        variant="ghost"
        size="icon"
        aria-label={`Eliminar ${category.name}`}
        title="Eliminar"
        onClick={() => setConfirmOpen(true)}
      >
        <Trash2 />
      </Button>
      <ConfirmDialog
        open={confirmOpen}
        onOpenChange={setConfirmOpen}
        icon={Trash2}
        title={`¿Eliminar «${category.name}»?`}
        description="La categoría desaparecerá de tu lista. Esta acción no se puede deshacer."
        confirmLabel="Eliminar categoría"
        isPending={isPending}
        onConfirm={confirmDelete}
      />
      <CategoryBlockedDialog category={category} open={blockedOpen} onOpenChange={setBlockedOpen} />
    </>
  );
}
