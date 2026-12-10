import { ArrowRight, CircleAlert, CircleCheck } from "lucide-react";
import Link from "next/link";
import { useId } from "react";

import { Card } from "@/components/ui/card";
import { getCategoryTint } from "@/features/categories/category-tint";
import type { CategorySummary } from "@/features/summary/api";
import { formatCount, formatMoney } from "@/lib/format";
import { BUDGETS_PATH } from "@/lib/routes";
import { cn } from "@/lib/utils";

import { DASHBOARD_CARD_CLASS } from "./dashboard-card";

const OVER_COUNT_LABEL = { one: "categoría excedida", other: "categorías excedidas" };
const CARD_TITLE_CLASS = "font-semibold";
const CARD_NOTE_CLASS = "text-[12.5px] text-muted-foreground";

export type OverBudgetCategory = CategorySummary & { limit: number };

type OverBudgetCardProps = {
  categories: OverBudgetCategory[];
  monthName: string;
};

export function OverBudgetCard({ categories, monthName }: OverBudgetCardProps) {
  const titleId = useId();

  if (categories.length === 0) {
    return (
      <Card as="section" className={cn(DASHBOARD_CARD_CLASS, "flex items-center gap-3")} aria-labelledby={titleId}>
        <CircleCheck aria-hidden className="size-5 flex-none text-positive" />
        <div>
          <h2 id={titleId} className={CARD_TITLE_CLASS}>
            Todo en orden
          </h2>
          <p className={CARD_NOTE_CLASS}>Ninguna categoría pasó su límite este mes.</p>
        </div>
      </Card>
    );
  }

  return (
    <Card as="section" className="overflow-hidden" aria-labelledby={titleId}>
      <div className="flex items-center gap-3 bg-destructive-soft px-5 py-[18px]">
        <span className="grid size-9 flex-none place-items-center rounded-[10px] bg-card text-destructive">
          <CircleAlert aria-hidden className="size-[18px]" />
        </span>
        <div>
          <h2 id={titleId} className={CARD_TITLE_CLASS}>
            {formatCount(categories.length, OVER_COUNT_LABEL)}
          </h2>
          <p className={CARD_NOTE_CLASS}>Pasaron su límite de {monthName}</p>
        </div>
      </div>
      <ul className="grid px-5 py-1.5">
        {categories.map((category) => (
          <li
            key={category.categoryId}
            className="flex items-center gap-2.5 border-b border-dashed py-2.5 last:border-b-0"
          >
            <span
              aria-hidden
              className="size-2.5 flex-none rounded-full"
              style={{ background: getCategoryTint(category.categoryId) }}
            />
            <span className="flex-1 font-medium">{category.categoryName}</span>
            <span className="font-semibold text-destructive tabular-nums">
              {formatMoney(category.spent - category.limit, "+")}
            </span>
          </li>
        ))}
      </ul>
      <Link
        href={BUDGETS_PATH}
        className="group flex items-center justify-center gap-1.5 border-t p-3 text-[13px] font-medium text-muted-foreground transition-colors hover:bg-muted hover:text-foreground"
      >
        Ver presupuestos
        <ArrowRight aria-hidden className="size-4 transition-transform group-hover:translate-x-[3px]" />
      </Link>
    </Card>
  );
}
