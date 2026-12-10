import { Pencil, Tag } from "lucide-react";
import type { CSSProperties } from "react";

import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

import type { Category } from "./api";
import { CategoryDeleteButton } from "./category-delete-button";
import { CategoryFormDialog } from "./category-form-dialog";
import { getCategoryTint } from "./category-tint";

export function CategoryTile({ category }: { category: Category }) {
  return (
    <Card
      as="article"
      padded
      style={{ "--tint": getCategoryTint(category.id) } as CSSProperties}
      className="grid content-start gap-1.5 transition-[border-color,box-shadow] hover:border-[color-mix(in_srgb,var(--tint)_45%,var(--border))] hover:shadow-md"
    >
      <div className="mb-2 flex items-start justify-between">
        <span className="grid size-10 place-items-center rounded-xl border text-(--tint)">
          <Tag aria-hidden className="size-[19px]" />
        </span>
        <div className="flex">
          <CategoryFormDialog
            category={category}
            trigger={
              <Button variant="ghost" size="icon" aria-label={`Editar ${category.name}`} title="Editar">
                <Pencil />
              </Button>
            }
          />
          <CategoryDeleteButton category={category} />
        </div>
      </div>
      <h2 className="text-base font-semibold tracking-[-0.01em]">{category.name}</h2>
    </Card>
  );
}
