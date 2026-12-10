import { z } from "zod";

import { amountSchema } from "@/lib/amount";

import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";

export const EXPENSE_DESCRIPTION_MAX_LENGTH = 200;

export function isPaymentMethod(value: string): value is PaymentMethod {
  return value in PAYMENT_METHODS;
}

export const expenseSchema = z.object({
  amount: amountSchema("monto"),
  date: z.string().min(1, "La fecha es obligatoria"),
  categoryId: z.string().min(1, "La categoría es obligatoria"),
  paymentMethod: z.string().refine((value) => value in PAYMENT_METHODS, "El método de pago es obligatorio"),
  description: z
    .string()
    .max(EXPENSE_DESCRIPTION_MAX_LENGTH, `La descripción no puede superar los ${EXPENSE_DESCRIPTION_MAX_LENGTH} caracteres`),
});

export type ExpenseValues = z.infer<typeof expenseSchema>;
