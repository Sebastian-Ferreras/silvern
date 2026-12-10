import { ChevronRight } from "lucide-react";
import Link from "next/link";
import { useId } from "react";

import { EYEBROW_CLASS } from "@/components/eyebrow";
import { buttonVariants } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { getCategoryTint } from "@/features/categories/category-tint";
import type { CategorySummary } from "@/features/summary/api";
import { formatCount, formatMoney } from "@/lib/format";
import { EXPENSES_PATH } from "@/lib/routes";
import { cn } from "@/lib/utils";

import { CategorySpendingRow } from "./category-spending-row";
import { DASHBOARD_CARD_CLASS } from "./dashboard-card";

export const CATEGORY_LIST_CLASS = "-mb-2 grid auto-rows-[64px]";

const CATEGORY_COUNT_LABEL = { one: "categoría", other: "categorías" };

type CategorySpendingCardProps = {
  categories: CategorySummary[];
};

export function CategorySpendingCard({ categories }: CategorySpendingCardProps) {
  const titleId = useId();
  const total = categories.reduce((sum, category) => sum + category.spent, 0);
  const topSpent = Math.max(0, ...categories.map((category) => category.spent));

  return (
    <Card as="section" className={DASHBOARD_CARD_CLASS} aria-labelledby={titleId}>
      <div className="flex items-start justify-between gap-3">
        <div>
          <h2 id={titleId} className={EYEBROW_CLASS}>
            Gasto por categoría
          </h2>
          <div className="mt-1.5 text-2xl font-semibold tracking-[-0.03em] tabular-nums">
            {formatMoney(total)}{" "}
            <span className="mt-0.5 block text-[13px] font-normal tracking-normal text-muted-foreground min-[761px]:mt-0 min-[761px]:inline">
              en {formatCount(categories.length, CATEGORY_COUNT_LABEL)}
            </span>
          </div>
        </div>
        <Link href={EXPENSES_PATH} className={cn(buttonVariants({ variant: "ghost" }), "px-3 text-[13px]")}>
          Ver gastos
          <ChevronRight aria-hidden />
        </Link>
      </div>
      <div aria-hidden className="mt-[18px] mb-2 flex h-2.5 gap-[3px]">
        {categories.map((category) => (
          <i
            key={category.categoryId}
            className="block min-w-1 rounded-full"
            style={{ flex: category.spent, background: getCategoryTint(category.categoryId) }}
          />
        ))}
      </div>
      <ul className={CATEGORY_LIST_CLASS}>
        {categories.map((category) => (
          <CategorySpendingRow key={category.categoryId} category={category} topSpent={topSpent} />
        ))}
      </ul>
    </Card>
  );
}
