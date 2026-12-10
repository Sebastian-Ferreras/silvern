"use client";

import { SearchX, Target } from "lucide-react";
import { useState } from "react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { NotFoundDialog } from "@/components/feedback/not-found-dialog";
import { MonthPicker } from "@/components/month-picker";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { formatMonthName } from "@/lib/format";
import type { YearMonth } from "@/lib/use-current-month";
import { useMonthParam } from "@/lib/use-month-param";

import { BUDGET_CARD_CLASS, BudgetCard } from "./budget-card";
import {
  ALL_BUDGET_STATUSES,
  BudgetStatusFilter,
  matchesBudgetStatus,
  type BudgetStatusFilterValue,
} from "./budget-status-filter";
import { BudgetNoLimitCard } from "./budget-no-limit-card";
import { BudgetSummaryBar, BudgetSummaryBarSkeleton } from "./budget-summary-bar";
import { NewBudgetButton } from "./new-budget-button";
import { useBudgetOverview, type BudgetOverview } from "./use-budget-overview";

const SKELETON_CARDS = 6;
const GRID_CLASS = "grid grid-cols-1 gap-4 min-[761px]:grid-cols-[repeat(auto-fill,minmax(260px,1fr))]";

export function BudgetGrid() {
  const month = useMonthParam();
  const overview = useBudgetOverview(month.period);
  // El filtro recuerda el mes en que se eligio y en otro mes vuelve a Todos
  const periodKey = month.period ? `${month.period.year}-${month.period.month}` : "";
  const [chosenFilter, setChosenFilter] = useState<{ periodKey: string; value: BudgetStatusFilterValue }>({
    periodKey,
    value: ALL_BUDGET_STATUSES,
  });
  const statusFilter = chosenFilter.periodKey === periodKey ? chosenFilter.value : ALL_BUDGET_STATUSES;
  const setStatusFilter = (value: BudgetStatusFilterValue) => setChosenFilter({ periodKey, value });
  const [notFoundOpen, setNotFoundOpen] = useState(false);
  const monthName = month.period ? formatMonthName(month.period.month) : "";
  const budgets = overview.status === "ready" ? overview.budgets : null;
  const unbudgetedCount = overview.status === "ready" ? overview.unbudgeted.length : 0;

  return (
    <>
      {overview.status === "pending" && <BudgetSummaryBarSkeleton />}
      {budgets && budgets.length > 0 && <BudgetSummaryBar budgets={budgets} monthName={monthName} />}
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
        <BudgetStatusFilter
          value={statusFilter}
          onChange={setStatusFilter}
          budgets={budgets}
          unbudgetedCount={unbudgetedCount}
        />
      </div>
      <BudgetGridContent
        overview={overview}
        period={month.period}
        monthName={monthName}
        statusFilter={statusFilter}
        onShowAll={() => setStatusFilter(ALL_BUDGET_STATUSES)}
        onNotFound={() => setNotFoundOpen(true)}
      />
      {/* El aviso vive aqui y no en la tarjeta porque al refrescar la lista la tarjeta eliminada se desmonta */}
      <NotFoundDialog
        open={notFoundOpen}
        onOpenChange={setNotFoundOpen}
        title="Este presupuesto ya no existe"
        description="Puede que lo hayas eliminado desde otra pestaña. Actualizamos la lista para que veas lo más reciente."
      />
    </>
  );
}

type BudgetGridContentProps = {
  overview: BudgetOverview;
  period: YearMonth | null;
  monthName: string;
  statusFilter: BudgetStatusFilterValue;
  onShowAll: () => void;
  onNotFound: () => void;
};

function BudgetGridContent({
  overview,
  period,
  monthName,
  statusFilter,
  onShowAll,
  onNotFound,
}: BudgetGridContentProps) {
  if (overview.status === "pending" || !period) {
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

  if (overview.budgets.length === 0 && overview.unbudgeted.length === 0) {
    return (
      <Card>
        <EmptyState
          icon={Target}
          title={`No hay presupuestos en ${monthName}`}
          description="Ponle un límite a tus categorías y aquí verás cuánto llevas gastado de cada una."
          actions={<NewBudgetButton label="Crear presupuesto" />}
        />
      </Card>
    );
  }

  const visibleBudgets = overview.budgets.filter((budget) => matchesBudgetStatus(budget, statusFilter));
  // Una categoria sin limite no tiene estado y solo se ve en Todos
  const visibleUnbudgeted = statusFilter === ALL_BUDGET_STATUSES ? overview.unbudgeted : [];
  if (visibleBudgets.length === 0 && visibleUnbudgeted.length === 0) {
    return (
      <Card>
        <EmptyState
          icon={SearchX}
          tone="neutral"
          title="No hay presupuestos con ese estado"
          description="Elige otro estado o vuelve a ver todos tus presupuestos."
          actions={
            <Button variant="outline" onClick={onShowAll}>
              Ver todos
            </Button>
          }
        />
      </Card>
    );
  }

  return (
    <div className={GRID_CLASS}>
      {visibleBudgets.map((budget) => (
        <BudgetCard key={budget.id} budget={budget} onNotFound={onNotFound} />
      ))}
      {visibleUnbudgeted.map((category) => (
        <BudgetNoLimitCard key={category.categoryId} category={category} period={period} />
      ))}
    </div>
  );
}
