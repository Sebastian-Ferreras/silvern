import { Check, CircleAlert, TriangleAlert, type LucideIcon } from "lucide-react";
import type { ReactNode } from "react";

import { UsageRing } from "@/components/charts/usage-ring";
import { EditRecordButton } from "@/components/ledger/edit-record-button";
import { Card } from "@/components/ui/card";
import { getCategoryTint } from "@/features/categories/category-tint";
import { BUDGET_STATUS_LABELS, getBudgetUsage, type BudgetStatus } from "@/lib/budget-usage";
import { formatMoney } from "@/lib/format";
import { cn } from "@/lib/utils";

import { BudgetDeleteButton } from "./budget-delete-button";
import { BudgetFormDialog } from "./budget-form-dialog";
import type { BudgetOverviewItem } from "./use-budget-overview";

const STATUS_BADGES: Record<BudgetStatus, { icon: LucideIcon; className: string }> = {
  ok: { icon: Check, className: "bg-positive-soft text-positive" },
  warning: { icon: TriangleAlert, className: "bg-warning-soft text-warning" },
  over: { icon: CircleAlert, className: "bg-destructive-soft text-destructive" },
};

export const BUDGET_CARD_CLASS = "grid gap-4 rounded-xl px-[22px] py-5";
export const BUDGET_BADGE_CLASS =
  "inline-flex h-[22px] items-center gap-[5px] rounded-full px-2 text-xs font-medium whitespace-nowrap";

type BudgetCardHeadingProps = {
  categoryId: number;
  categoryName: string;
  children: ReactNode;
};

export function BudgetCardHeading({ categoryId, categoryName, children }: BudgetCardHeadingProps) {
  return (
    <div className="flex min-h-8 items-center gap-2.5">
      <span aria-hidden className="size-2.5 flex-none rounded-full" style={{ background: getCategoryTint(categoryId) }} />
      <h2 className="min-w-0 flex-1 truncate font-medium">{categoryName}</h2>
      {children}
    </div>
  );
}

type BudgetCardProps = {
  budget: BudgetOverviewItem;
  onNotFound: () => void;
};

export function BudgetCard({ budget, onNotFound }: BudgetCardProps) {
  const { percent, status } = getBudgetUsage(budget.spent, budget.limit);
  const remaining = budget.limit - budget.spent;
  const badge = STATUS_BADGES[status];

  return (
    <Card as="article" className={cn(BUDGET_CARD_CLASS, "group")} aria-label={budget.categoryName}>
      <BudgetCardHeading categoryId={budget.categoryId} categoryName={budget.categoryName}>
        {/* focus-within las muestra tambien a quien llega con el teclado */}
        <div className="flex transition-opacity min-[761px]:opacity-0 min-[761px]:group-focus-within:opacity-100 min-[761px]:group-hover:opacity-100">
          <BudgetFormDialog
            budget={budget}
            onNotFound={onNotFound}
            trigger={<EditRecordButton recordLabel={`presupuesto de ${budget.categoryName}`} />}
          />
          <BudgetDeleteButton budget={budget} onNotFound={onNotFound} />
        </div>
      </BudgetCardHeading>
      <div className="flex items-center gap-[18px]">
        <UsageRing percent={percent} tone={status} strokeWidth={12} className="size-[84px]">
          <b className="text-[17px] font-semibold tracking-[-0.03em] tabular-nums">{percent} %</b>
        </UsageRing>
        <div className="grid min-w-0 gap-0.5">
          <small className="text-xs text-muted-foreground">{remaining < 0 ? "Excedido por" : "Disponible"}</small>
          <b className={cn("text-[21px] font-semibold tracking-[-0.03em] tabular-nums", remaining < 0 && "text-destructive")}>
            {formatMoney(Math.abs(remaining))}
          </b>
        </div>
      </div>
      <div className="flex items-center justify-between gap-2 border-t border-dashed pt-3.5 text-[12.5px] text-muted-foreground">
        <span>
          <b className="font-semibold text-foreground tabular-nums">{formatMoney(budget.spent)}</b> de{" "}
          <span className="tabular-nums">{formatMoney(budget.limit)}</span>
        </span>
        <span className={cn(BUDGET_BADGE_CLASS, badge.className)}>
          <badge.icon aria-hidden className="size-[13px]" />
          {BUDGET_STATUS_LABELS[status]}
        </span>
      </div>
    </Card>
  );
}
