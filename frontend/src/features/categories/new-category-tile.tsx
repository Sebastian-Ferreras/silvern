import { Plus } from "lucide-react";

import { CategoryFormDialog } from "./category-form-dialog";

export function NewCategoryTile() {
  return (
    <CategoryFormDialog
      trigger={
        <button
          type="button"
          className="grid content-center justify-items-center gap-1 rounded-xl border border-dashed bg-transparent p-4 text-center text-muted-foreground transition-colors hover:border-ring hover:text-foreground min-[761px]:p-5"
        >
          <Plus aria-hidden className="size-6" />
          <b className="text-sm font-semibold text-foreground">Nueva categoría</b>
          <span className="text-[12.5px]">Agrupa tus gastos como prefieras</span>
        </button>
      }
    />
  );
}
