import { getCategoryTint } from "@/features/categories/category-tint";
import type { CategorySummary } from "@/features/summary/api";
import { FULL_PERCENT, getBudgetUsage, type BudgetStatus } from "@/lib/budget-usage";
import { formatMoney } from "@/lib/format";
import { cn } from "@/lib/utils";

const PERCENT_CLASSES: Record<BudgetStatus, string> = {
  ok: "",
  warning: "text-warning",
  over: "text-destructive",
};

export const CATEGORY_ROW_CLASS =
  "grid grid-cols-[10px_minmax(0,1fr)_56px] items-center gap-2.5 border-b border-dashed last:border-b-0 min-[761px]:grid-cols-[10px_minmax(0,1fr)_72px] min-[761px]:gap-3.5";

type CategorySpendingRowProps = {
  category: CategorySummary;
  topSpent: number;
};

function getUsage({ spent, limit }: CategorySummary, topSpent: number) {
  if (limit === null) {
    // Sin limite la barra se mide contra la categoria que mas gasto para comparar entre ellas
    const width = topSpent > 0 ? (spent / topSpent) * FULL_PERCENT : 0;
    return { width, label: "Sin límite", status: null };
  }

  const { percent, status } = getBudgetUsage(spent, limit);
  return { width: Math.min(percent, FULL_PERCENT), label: `${percent} %`, status };
}

export function CategorySpendingRow({ category, topSpent }: CategorySpendingRowProps) {
  const tint = getCategoryTint(category.categoryId);
  const { width, label, status } = getUsage(category, topSpent);

  return (
    <li className={CATEGORY_ROW_CLASS}>
      <span aria-hidden className="size-2.5 rounded-full" style={{ background: tint }} />
      <div className="min-w-0">
        <div className="flex items-baseline justify-between gap-3">
          <span className="truncate font-medium">{category.categoryName}</span>
          <span className="text-[13px] whitespace-nowrap text-muted-foreground tabular-nums">
            <b className="font-semibold text-foreground">{formatMoney(category.spent)}</b>
            {category.limit !== null && ` / ${formatMoney(category.limit)}`}
          </span>
        </div>
        <div aria-hidden className="mt-2 h-1.5 overflow-hidden rounded-full bg-(--meter-track)">
          <div
            className={cn("h-full rounded-full", status === "over" && "bg-(--meter-over)")}
            style={{ width: `${width}%`, background: status === "over" ? undefined : tint }}
          />
        </div>
      </div>
      <span
        className={cn(
          "justify-self-end text-[12.5px] font-semibold text-muted-foreground tabular-nums",
          status && PERCENT_CLASSES[status],
        )}
      >
        {label}
      </span>
    </li>
  );
}
