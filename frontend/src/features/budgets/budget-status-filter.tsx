import { Segmented, type SegmentedOption } from "@/components/ui/segmented";
import { getBudgetUsage, type BudgetStatus } from "@/lib/budget-usage";

import type { BudgetOverviewItem } from "./use-budget-overview";

export type BudgetStatusFilterValue = "all" | BudgetStatus;

export const ALL_BUDGET_STATUSES: BudgetStatusFilterValue = "all";

const FILTER_LABELS: Record<BudgetStatusFilterValue, string> = {
  all: "Todos",
  ok: "En orden",
  warning: "Al límite",
  over: "Excedidos",
};

const FILTER_ORDER: BudgetStatusFilterValue[] = ["all", "ok", "warning", "over"];

export function matchesBudgetStatus(budget: BudgetOverviewItem, filter: BudgetStatusFilterValue): boolean {
  return filter === ALL_BUDGET_STATUSES || getBudgetUsage(budget.spent, budget.limit).status === filter;
}

type BudgetStatusFilterProps = {
  value: BudgetStatusFilterValue;
  onChange: (value: BudgetStatusFilterValue) => void;
  budgets: BudgetOverviewItem[] | null;
  unbudgetedCount: number;
};

// Sin datos todavia se muestran las opciones sin conteo para que la barra no salte al cargar
// Todos cuenta tambien las categorias sin limite porque solo se ven en esa opcion
export function BudgetStatusFilter({ value, onChange, budgets, unbudgetedCount }: BudgetStatusFilterProps) {
  const options: SegmentedOption<BudgetStatusFilterValue>[] = FILTER_ORDER.map((filter) => {
    const count = budgets?.filter((budget) => matchesBudgetStatus(budget, filter)).length;
    return {
      value: filter,
      label: FILTER_LABELS[filter],
      count: count !== undefined && filter === ALL_BUDGET_STATUSES ? count + unbudgetedCount : count,
    };
  });

  return (
    <Segmented
      name="budget-status"
      variant="pill"
      aria-label="Filtrar por estado"
      options={options}
      value={value}
      onChange={onChange}
    />
  );
}
