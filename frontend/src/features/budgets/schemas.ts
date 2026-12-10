import { z } from "zod";

import { amountSchema } from "@/lib/amount";
import { MAX_PERIOD_YEAR, MIN_PERIOD_YEAR } from "@/lib/use-month-param";

function isBudgetYear(value: string): boolean {
  return /^\d+$/.test(value) && Number(value) >= MIN_PERIOD_YEAR && Number(value) <= MAX_PERIOD_YEAR;
}

export const budgetSchema = z.object({
  categoryId: z.string().min(1, "La categoría es obligatoria"),
  month: z.string().min(1, "El mes es obligatorio"),
  year: z
    .string()
    .trim()
    .min(1, "El año es obligatorio")
    .refine(isBudgetYear, `El año debe estar entre ${MIN_PERIOD_YEAR} y ${MAX_PERIOD_YEAR}`),
  limitAmount: amountSchema("límite"),
});

export type BudgetValues = z.infer<typeof budgetSchema>;
