"use client";

import { ChartPie, Receipt, Scale, TrendingDown, TrendingUp, Wallet } from "lucide-react";

import { ErrorState } from "@/components/feedback/error-state";
import { MonthPicker } from "@/components/month-picker";
import { Card } from "@/components/ui/card";
import type { MonthlySummary } from "@/features/summary/api";
import { useMonthlySummary } from "@/features/summary/use-monthly-summary";
import { formatCount, formatMoney, formatMonthName } from "@/lib/format";
import { EXPENSES_PATH, INCOMES_PATH } from "@/lib/routes";
import { useMonthParam } from "@/lib/use-month-param";

import { BalanceFoot } from "./balance-foot";
import { CategorySpendingCard } from "./category-spending-card";
import { DASHBOARD_GRID_CLASS } from "./dashboard-card";
import { DashboardEmpty } from "./dashboard-empty";
import { DashboardGridSkeleton } from "./dashboard-grid-skeleton";
import { DashboardSide } from "./dashboard-side";
import { DashboardSkeleton } from "./dashboard-skeleton";
import { KPI_GRID_CLASS, KpiCard, type KpiTone } from "./kpi-card";
import { useMonthCounts, type MonthCounts } from "./use-month-counts";

const INCOME_COUNT_LABEL = { one: "ingreso registrado", other: "ingresos registrados" };
const EXPENSE_COUNT_LABEL = { one: "gasto registrado", other: "gastos registrados" };

const BALANCE_SIGNS: Record<KpiTone, "+" | "-" | undefined> = { positive: "+", negative: "-", neutral: undefined };

export function DashboardView() {
  const month = useMonthParam();
  const summary = useMonthlySummary(month.period);
  const counts = useMonthCounts(month.period);
  const hasMovements = summary.data && (summary.data.totalIncomes > 0 || summary.data.totalExpenses > 0);

  return (
    <>
      {summary.isPending && <DashboardSkeleton />}
      {summary.data && <DashboardTotals summary={summary.data} counts={counts} />}
      <div className="min-[761px]:mt-2">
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
      {summary.isPending && <DashboardGridSkeleton />}
      {summary.data && !hasMovements && month.period && <DashboardEmpty monthName={formatMonthName(month.period.month)} />}
      {hasMovements && summary.data.categories.length > 0 && month.period && (
        <div className={DASHBOARD_GRID_CLASS}>
          <CategorySpendingCard categories={summary.data.categories} />
          <DashboardSide categories={summary.data.categories} period={month.period} />
        </div>
      )}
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

function DashboardTotals({ summary, counts }: { summary: MonthlySummary; counts: MonthCounts }) {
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
        footer={counts.incomes !== undefined && formatCount(counts.incomes, INCOME_COUNT_LABEL)}
        action={{ href: INCOMES_PATH, label: "Nuevo ingreso" }}
      />
      <KpiCard
        label="Gastos"
        value={formatMoney(totalExpenses)}
        tone="negative"
        icon={TrendingDown}
        decoration={Receipt}
        footer={counts.expenses !== undefined && formatCount(counts.expenses, EXPENSE_COUNT_LABEL)}
        action={{ href: EXPENSES_PATH, label: "Nuevo gasto" }}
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
