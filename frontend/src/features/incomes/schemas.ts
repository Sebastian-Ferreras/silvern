import { z } from "zod";

import { amountSchema } from "@/lib/amount";

export const INCOME_SOURCE_MAX_LENGTH = 100;
export const INCOME_DESCRIPTION_MAX_LENGTH = 200;

export const incomeSchema = z.object({
  amount: amountSchema("monto"),
  date: z.string().min(1, "La fecha es obligatoria"),
  source: z
    .string()
    .trim()
    .min(1, "La fuente es obligatoria")
    .max(INCOME_SOURCE_MAX_LENGTH, `La fuente no puede superar los ${INCOME_SOURCE_MAX_LENGTH} caracteres`),
  description: z
    .string()
    .max(INCOME_DESCRIPTION_MAX_LENGTH, `La descripción no puede superar los ${INCOME_DESCRIPTION_MAX_LENGTH} caracteres`),
});

export type IncomeValues = z.infer<typeof incomeSchema>;
