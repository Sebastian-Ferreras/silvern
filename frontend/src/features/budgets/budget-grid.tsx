"use client";

import { Target } from "lucide-react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { MonthPicker } from "@/components/month-picker";
import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { formatMonthName } from "@/lib/format";

import { BUDGET_CARD_CLASS, BudgetCard } from "./budget-card";
import { useBudgetMonth } from "./use-budget-month";
import { useBudgetOverview, type BudgetOverview } from "./use-budget-overview";

const SKELETON_CARDS = 6;
const GRID_CLASS = "grid grid-cols-1 gap-4 min-[761px]:grid-cols-[repeat(auto-fill,minmax(260px,1fr))]";

export function BudgetGrid() {
  const month = useBudgetMonth();
  const overview = useBudgetOverview(month.period);

  return (
    <>
      <div className="mt-2 flex flex-wrap items-center justify-between gap-3">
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
      <BudgetGridContent overview={overview} monthName={month.period ? formatMonthName(month.period.month) : ""} />
    </>
  );
}

function BudgetGridContent({ overview, monthName }: { overview: BudgetOverview; monthName: string }) {
  if (overview.status === "pending") {
    return (
      <div className={GRID_CLASS} aria-busy="true">
        {Array.from({ length: SKELETON_CARDS }, (_, index) => (
          <Card key={index} className={BUDGET_CARD_CLASS}>
            <Skeleton className="h-3.5 w-[45%]" />
            <div className="flex items-center gap-[18px]">
              <Skeleton className="size-[84px] rounded-full" />
              <div className="grid flex-1 gap-2">
                <Skeleton className="h-2.5 w-1/2" />
                <Skeleton className="h-5 w-4/5" />
              </div>
            </div>
            <Skeleton className="h-3" style={{ opacity: 1 - (index + 1) * 0.1 }} />
          </Card>
        ))}
      </div>
    );
  }

  if (overview.status === "error") {
    return (
      <Card>
        <ErrorState what="tus presupuestos" onRetry={overview.retry} />
      </Card>
    );
  }

  if (overview.budgets.length === 0) {
    return (
      <Card>
        <EmptyState
          icon={Target}
          title={`No hay presupuestos en ${monthName}`}
          description="Ponle un límite a tus categorías y aquí verás cuánto llevas gastado de cada una."
        />
      </Card>
    );
  }

  return (
    <div className={GRID_CLASS}>
      {overview.budgets.map((budget) => (
        <BudgetCard key={budget.id} budget={budget} />
      ))}
    </div>
  );
}
