import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { formatMoney } from "@/lib/format";
import { cn } from "@/lib/utils";

import { getBudgetUsage, type BudgetStatus } from "./budget-usage";
import type { BudgetOverviewItem } from "./use-budget-overview";

const FULL_PERCENT = 100;

const FILL_CLASSES: Record<BudgetStatus, string> = {
  ok: "bg-(--meter-ok)",
  warning: "bg-(--meter-warning)",
  over: "bg-(--meter-over)",
};

const SUMMARY_CLASS =
  "grid items-center gap-4 rounded-xl px-[26px] py-[22px] min-[901px]:grid-cols-[auto_minmax(0,1fr)] min-[901px]:gap-7";

type BudgetSummaryBarProps = {
  budgets: BudgetOverviewItem[];
  monthName: string;
};

export function BudgetSummaryBar({ budgets, monthName }: BudgetSummaryBarProps) {
  const budgeted = budgets.reduce((total, budget) => total + budget.limit, 0);
  const spent = budgets.reduce((total, budget) => total + budget.spent, 0);
  const left = budgeted - spent;
  const { percent, status } = getBudgetUsage(spent, budgeted);

  return (
    <Card as="section" className={SUMMARY_CLASS} aria-label="Resumen de presupuestos">
      <div>
        <div className="mb-1 text-xs font-semibold tracking-[0.08em] text-muted-foreground uppercase">
          Te quedan en {monthName}
        </div>
        <b
          className={cn(
            "block text-[30px] leading-[1.1] font-semibold tracking-[-0.03em] tabular-nums",
            left < 0 && "text-destructive",
          )}
        >
          {formatMoney(left, left < 0 ? "-" : undefined)}
        </b>
        <span className="text-[13px] text-muted-foreground">de {formatMoney(budgeted)} presupuestados</span>
      </div>
      <div className="grid gap-2">
        <div className="h-2.5 overflow-hidden rounded-full bg-(--meter-track)">
          <div
            className={cn("h-full rounded-full", FILL_CLASSES[status])}
            style={{ width: `${Math.min(percent, FULL_PERCENT)}%` }}
          />
        </div>
        <small className="flex justify-between text-[12.5px] text-muted-foreground">
          <span className="tabular-nums">{formatMoney(spent)} gastado</span>
          <span className="tabular-nums">{percent} %</span>
        </small>
      </div>
    </Card>
  );
}

export function BudgetSummaryBarSkeleton() {
  return (
    <Card className={SUMMARY_CLASS} aria-busy="true">
      <div className="grid gap-2.5">
        <Skeleton className="h-3 w-[120px]" />
        <Skeleton className="h-[30px] w-[170px]" />
      </div>
      <Skeleton className="h-2.5 rounded-full" />
    </Card>
  );
}
