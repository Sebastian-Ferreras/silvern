import { Tag } from "lucide-react";
import type { CSSProperties } from "react";

import type { Category } from "./api";
import { getCategoryTint } from "./category-tint";

export function CategoryTile({ category }: { category: Category }) {
  return (
    <article
      style={{ "--tint": getCategoryTint(category.id) } as CSSProperties}
      className="grid content-start gap-1.5 rounded-xl border bg-card p-4 text-card-foreground shadow-sm transition-[border-color,box-shadow] hover:border-[color-mix(in_srgb,var(--tint)_45%,var(--border))] hover:shadow-md min-[761px]:p-5"
    >
      <span className="mb-2 grid size-10 place-items-center rounded-xl border text-(--tint)">
        <Tag aria-hidden className="size-[19px]" />
      </span>
      <h2 className="text-base font-semibold tracking-[-0.01em]">{category.name}</h2>
    </article>
  );
}
