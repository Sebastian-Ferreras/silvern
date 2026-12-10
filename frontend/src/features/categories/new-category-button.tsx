import { Plus } from "lucide-react";

import { Button } from "@/components/ui/button";

import { CategoryFormDialog } from "./category-form-dialog";

export function NewCategoryButton({ collapseOnMobile = false }: { collapseOnMobile?: boolean }) {
  return (
    <CategoryFormDialog
      trigger={
        <Button>
          <Plus data-icon="inline-start" />
          <span className={collapseOnMobile ? "sr-only min-[761px]:not-sr-only" : undefined}>Nueva categoría</span>
        </Button>
      }
    />
  );
}
