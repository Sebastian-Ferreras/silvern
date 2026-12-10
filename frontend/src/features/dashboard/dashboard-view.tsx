"use client";

import { ChartPie, Receipt, Scale, TrendingDown, TrendingUp, Wallet } from "lucide-react";

import { ErrorState } from "@/components/feedback/error-state";
import { MonthPicker } from "@/components/month-picker";
import { Card } from "@/components/ui/card";
import type { MonthlySummary } from "@/features/summary/api";
import { useMonthlySummary } from "@/features/summary/use-monthly-summary";
import { formatMoney } from "@/lib/format";
import { useMonthParam } from "@/lib/use-month-param";

import { BalanceFoot } from "./balance-foot";
import { DashboardSkeleton } from "./dashboard-skeleton";
import { KPI_GRID_CLASS, KpiCard, type KpiTone } from "./kpi-card";

const BALANCE_SIGNS: Record<KpiTone, "+" | "-" | undefined> = { positive: "+", negative: "-", neutral: undefined };

export function DashboardView() {
  const month = useMonthParam();
  const summary = useMonthlySummary(month.period);

  return (
    <>
      {summary.isPending && <DashboardSkeleton />}
      {summary.data && <DashboardTotals summary={summary.data} />}
      <div className="flex flex-wrap items-center justify-between gap-3 min-[761px]:mt-2">
        {month.period && (
          <MonthPicker
            label={month.label}
            onPrevious={month.goToPrevious}
            onNext={month.goToNext}
            canGoPrevious={month.canGoPrevious}
            canGoNext={month.canGoNext}
          />
        )}
      </div>
      {summary.isError && (
        <Card>
          <ErrorState what="el resumen del mes" onRetry={() => void summary.refetch()} />
        </Card>
      )}
    </>
  );
}

function getBalanceTone(balance: number): KpiTone {
  if (balance > 0) return "positive";
  return balance < 0 ? "negative" : "neutral";
}

function DashboardTotals({ summary }: { summary: MonthlySummary }) {
  const { totalIncomes, totalExpenses, balance } = summary;
  const balanceTone = getBalanceTone(balance);

  return (
    <div className={KPI_GRID_CLASS}>
      <KpiCard
        label="Ingresos"
        value={formatMoney(totalIncomes)}
        tone="positive"
        icon={TrendingUp}
        decoration={Wallet}
      />
      <KpiCard
        label="Gastos"
        value={formatMoney(totalExpenses)}
        tone="negative"
        icon={TrendingDown}
        decoration={Receipt}
      />
      <KpiCard
        label="Balance"
        value={formatMoney(balance, BALANCE_SIGNS[balanceTone])}
        tone={balanceTone}
        icon={Scale}
        decoration={ChartPie}
        footer={<BalanceFoot incomes={totalIncomes} balance={balance} />}
      />
    </div>
  );
}
