import { Plus, Target } from "lucide-react";
import Link from "next/link";

import { EmptyState } from "@/components/feedback/empty-state";
import { buttonVariants } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import type { CategorySummary } from "@/features/summary/api";
import { formatMonthName } from "@/lib/format";
import { BUDGETS_PATH, getMonthHref } from "@/lib/routes";
import type { YearMonth } from "@/lib/use-current-month";

import { BudgetTotalCard } from "./budget-total-card";
import { OverBudgetCard, type OverBudgetCategory } from "./over-budget-card";

type DashboardSideProps = {
  categories: CategorySummary[];
  period: YearMonth;
};

function hasLimit(category: CategorySummary): category is OverBudgetCategory {
  return category.limit !== null;
}

export function DashboardSide({ categories, period }: DashboardSideProps) {
  const budgeted = categories.filter(hasLimit);
  const budgetsHref = getMonthHref(BUDGETS_PATH, period);

  return (
    <div className="grid gap-4 min-[761px]:max-[1100px]:grid-cols-[repeat(auto-fit,minmax(300px,1fr))]">
      {budgeted.length === 0 ? (
        <Card>
          <EmptyState
            icon={Target}
            title="Sin presupuestos este mes"
            description="Ponle un límite a tus categorías para saber cuándo te acercas o te pasas."
            actions={
              <Link href={budgetsHref} className={buttonVariants()}>
                <Plus data-icon="inline-start" />
                Crear presupuesto
              </Link>
            }
          />
        </Card>
      ) : (
        <>
          <BudgetTotalCard
            spent={budgeted.reduce((total, category) => total + category.spent, 0)}
            limit={budgeted.reduce((total, category) => total + category.limit, 0)}
          />
          <OverBudgetCard
            categories={budgeted.filter((category) => category.spent > category.limit)}
            monthName={formatMonthName(period.month)}
            budgetsHref={budgetsHref}
          />
        </>
      )}
    </div>
  );
}
