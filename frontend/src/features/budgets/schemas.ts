import { z } from "zod";

import { amountSchema } from "@/lib/amount";

import { MAX_BUDGET_YEAR, MIN_BUDGET_YEAR } from "./use-budget-month";

function isBudgetYear(value: string): boolean {
  return /^\d+$/.test(value) && Number(value) >= MIN_BUDGET_YEAR && Number(value) <= MAX_BUDGET_YEAR;
}

export const budgetSchema = z.object({
  categoryId: z.string().min(1, "La categoría es obligatoria"),
  month: z.string().min(1, "El mes es obligatorio"),
  year: z
    .string()
    .trim()
    .min(1, "El año es obligatorio")
    .refine(isBudgetYear, `El año debe estar entre ${MIN_BUDGET_YEAR} y ${MAX_BUDGET_YEAR}`),
  limitAmount: amountSchema("límite"),
});

export type BudgetValues = z.infer<typeof budgetSchema>;
