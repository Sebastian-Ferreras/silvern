import { useId } from "react";

import { UsageRing } from "@/components/charts/usage-ring";
import { EYEBROW_CLASS } from "@/components/eyebrow";
import { Card } from "@/components/ui/card";
import { getBudgetUsage } from "@/lib/budget-usage";
import { formatMoney } from "@/lib/format";
import { cn } from "@/lib/utils";

import { DASHBOARD_CARD_CLASS } from "./dashboard-card";

export const BUDGET_BODY_CLASS = "mt-4 flex items-center gap-[22px]";
export const BUDGET_RING_CLASS = "size-28 min-[761px]:size-[132px]";

type BudgetTotalCardProps = {
  spent: number;
  limit: number;
};

export function BudgetTotalCard({ spent, limit }: BudgetTotalCardProps) {
  const titleId = useId();
  const available = limit - spent;
  const { percent, status } = getBudgetUsage(spent, limit);

  return (
    <Card as="section" className={DASHBOARD_CARD_CLASS} aria-labelledby={titleId}>
      <h2 id={titleId} className={EYEBROW_CLASS}>
        Presupuesto total
      </h2>
      <div className={BUDGET_BODY_CLASS}>
        <UsageRing percent={percent} tone={status} className={BUDGET_RING_CLASS}>
          <b className="text-2xl leading-[1.1] font-semibold tracking-[-0.03em] tabular-nums">{percent} %</b>
          <span className="text-xs text-muted-foreground">usado</span>
        </UsageRing>
        <dl className="grid min-w-0 flex-1 gap-2.5 text-[13px]">
          <div className="flex justify-between gap-2">
            <dt className="text-muted-foreground">Gastado</dt>
            <dd className="font-semibold tabular-nums">{formatMoney(spent)}</dd>
          </div>
          <div className="flex justify-between gap-2">
            <dt className="text-muted-foreground">Límite</dt>
            <dd className="font-semibold tabular-nums">{formatMoney(limit)}</dd>
          </div>
          <div className="flex justify-between gap-2 border-t pt-2.5">
            <dt className="text-muted-foreground">Disponible</dt>
            <dd className={cn("font-semibold tabular-nums", available < 0 ? "text-destructive" : "text-positive")}>
              {formatMoney(available, available < 0 ? "-" : undefined)}
            </dd>
          </div>
        </dl>
      </div>
    </Card>
  );
}
