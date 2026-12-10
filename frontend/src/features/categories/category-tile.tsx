import { Pencil, Tag } from "lucide-react";
import type { CSSProperties } from "react";

import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { formatCount, formatMoney } from "@/lib/format";

import type { Category } from "./api";
import { CategoryDeleteButton } from "./category-delete-button";
import { CategoryFormDialog } from "./category-form-dialog";
import { getCategoryTint } from "./category-tint";

const EXPENSE_COUNT_LABEL = { one: "gasto", other: "gastos" };
import type { CategoryStatsState } from "./use-category-stats";

export function CategoryTile({ category, stats }: { category: Category; stats: CategoryStatsState }) {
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
      <CategoryTileStats state={stats} />
    </Card>
  );
}

function CategoryTileStats({ state }: { state: CategoryStatsState }) {
  if (state.status === "pending") {
    return (
      <>
        <Skeleton className="h-3.5 w-3/4" />
        <Skeleton className="mt-2.5 h-1.5" />
      </>
    );
  }
  if (state.status === "error") return <p className="text-[13px] text-muted-foreground">No se pudo cargar el gasto</p>;

  const { count, spent, sharePercent } = state.stats;
  return (
    <>
      <div className="grid gap-0.5 text-[13px] text-muted-foreground min-[761px]:flex min-[761px]:items-center min-[761px]:gap-[7px]">
        <span className="tabular-nums">
          {formatCount(count, EXPENSE_COUNT_LABEL)}
        </span>
        <span aria-hidden className="hidden size-[3px] rounded-full bg-current opacity-60 min-[761px]:block" />
        <span className="tabular-nums">{formatMoney(spent)}</span>
      </div>
      <div className="mt-2.5 flex items-center gap-2.5 text-xs font-semibold text-muted-foreground" title="Parte del gasto del mes">
        <div className="h-1.5 flex-1 overflow-hidden rounded-full bg-(--meter-track)">
          <div className="h-full rounded-full bg-(--tint)" style={{ width: `${sharePercent}%` }} />
        </div>
        <span className="tabular-nums">{sharePercent} %</span>
      </div>
    </>
  );
}
