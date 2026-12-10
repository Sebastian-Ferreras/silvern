import { CircleAlert, TrendingUp } from "lucide-react";

import { BUDGET_BADGE_CLASS } from "@/features/budgets/budget-card";
import { FULL_PERCENT } from "@/lib/budget-usage";
import { cn } from "@/lib/utils";

const RATE_DECIMALS = 1;

type BalanceFootProps = {
  incomes: number;
  balance: number;
};

export function BalanceFoot({ incomes, balance }: BalanceFootProps) {
  if (balance < 0) {
    return (
      <span className={cn(BUDGET_BADGE_CLASS, "bg-destructive-soft text-destructive")}>
        <CircleAlert aria-hidden className="size-[13px]" />
        Gastaste más de lo que entró
      </span>
    );
  }

  if (incomes <= 0) return "Sin ingresos este mes";

  const freeRate = ((balance / incomes) * FULL_PERCENT).toFixed(RATE_DECIMALS);
  return (
    <>
      <span className={cn(BUDGET_BADGE_CLASS, "bg-positive-soft text-positive")}>
        <TrendingUp aria-hidden className="size-[13px]" />
        {freeRate} %
      </span>
      de tus ingresos queda libre
    </>
  );
}
