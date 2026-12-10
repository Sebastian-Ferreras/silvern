import { Check, CircleAlert, TriangleAlert, type LucideIcon } from "lucide-react";

import type { BudgetStatus } from "@/lib/budget-usage";

export const BUDGET_STATUS_BADGES: Record<BudgetStatus, { icon: LucideIcon; className: string }> = {
  ok: { icon: Check, className: "bg-positive-soft text-positive" },
  warning: { icon: TriangleAlert, className: "bg-warning-soft text-warning" },
  over: { icon: CircleAlert, className: "bg-destructive-soft text-destructive" },
};

export const BUDGET_STATUS_FILL_CLASSES: Record<BudgetStatus, string> = {
  ok: "bg-(--meter-ok)",
  warning: "bg-(--meter-warning)",
  over: "bg-(--meter-over)",
};
