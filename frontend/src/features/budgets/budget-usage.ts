import type { UsageTone } from "@/components/charts/usage-ring";

export type BudgetStatus = UsageTone;

export type BudgetUsage = { percent: number; status: BudgetStatus };

export const WARNING_PERCENT = 80;
export const FULL_PERCENT = 100;

export const BUDGET_STATUS_LABELS: Record<BudgetStatus, string> = {
  ok: "En orden",
  warning: "Al límite",
  over: "Excedido",
};

// Gastar justo el limite cuenta como al limite y no como excedido
export function getBudgetUsage(spent: number, limit: number): BudgetUsage {
  const percent = Math.round((spent / limit) * FULL_PERCENT);
  if (spent > limit) return { percent, status: "over" };
  return { percent, status: percent >= WARNING_PERCENT ? "warning" : "ok" };
}
