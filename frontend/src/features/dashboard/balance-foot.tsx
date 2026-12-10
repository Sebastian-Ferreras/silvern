import { CircleAlert, TrendingUp } from "lucide-react";

import { Badge } from "@/components/ui/badge";
import { FULL_PERCENT } from "@/lib/budget-usage";

const RATE_DECIMALS = 1;

type BalanceFootProps = {
  incomes: number;
  balance: number;
};

export function BalanceFoot({ incomes, balance }: BalanceFootProps) {
  if (balance < 0) {
    return (
      <Badge className="bg-destructive-soft text-destructive">
        <CircleAlert aria-hidden className="size-[13px]" />
        Gastaste más de lo que entró
      </Badge>
    );
  }

  if (incomes <= 0) return "Sin ingresos este mes";

  const freeRate = ((balance / incomes) * FULL_PERCENT).toFixed(RATE_DECIMALS);
  return (
    <>
      <Badge className="bg-positive-soft text-positive">
        <TrendingUp aria-hidden className="size-[13px]" />
        {freeRate} %
      </Badge>
      de tus ingresos queda libre
    </>
  );
}
