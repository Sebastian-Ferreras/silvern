"use client";

import { Trash2 } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

import { ConfirmDialog } from "@/components/feedback/confirm-dialog";
import { Button } from "@/components/ui/button";
import { isConflict, isNetworkError, OFFLINE_MESSAGE } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";

import type { Category } from "./api";
import { CategoryBlockedDialog } from "./category-blocked-dialog";
import { useDeleteCategory } from "./use-category-mutations";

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
        if (error instanceof ApiRequestError && isConflict(error.failure)) {
          setBlockedOpen(true);
          return;
        }
        toast.error("No pudimos eliminar la categoría", {
          description: error instanceof ApiRequestError ? error.message : isNetworkError(error) ? OFFLINE_MESSAGE : undefined,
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
