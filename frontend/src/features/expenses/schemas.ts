import { z } from "zod";

import { PAYMENT_METHODS, type PaymentMethod } from "./payment-methods";

export const EXPENSE_DESCRIPTION_MAX_LENGTH = 200;
const AMOUNT_MAX_DECIMALS = 2;

export function parseAmount(value: string): number {
  return Number(value.replace(/,/g, "").trim());
}

function countDecimals(value: string): number {
  return value.replace(/,/g, "").trim().split(".")[1]?.length ?? 0;
}

export function isPaymentMethod(value: string): value is PaymentMethod {
  return value in PAYMENT_METHODS;
}

export const expenseSchema = z.object({
  amount: z
    .string()
    .trim()
    .min(1, "El monto es obligatorio")
    .refine((value) => Number.isFinite(parseAmount(value)), "Ingresa un monto válido")
    .refine((value) => parseAmount(value) > 0, "El monto debe ser mayor que cero")
    .refine(
      (value) => countDecimals(value) <= AMOUNT_MAX_DECIMALS,
      `El monto admite hasta ${AMOUNT_MAX_DECIMALS} decimales`,
    ),
  date: z.string().min(1, "La fecha es obligatoria"),
  categoryId: z.string().min(1, "La categoría es obligatoria"),
  paymentMethod: z.string().refine((value) => value in PAYMENT_METHODS, "El método de pago es obligatorio"),
  description: z
    .string()
    .max(EXPENSE_DESCRIPTION_MAX_LENGTH, `La descripción no puede superar los ${EXPENSE_DESCRIPTION_MAX_LENGTH} caracteres`),
});

export type ExpenseValues = z.infer<typeof expenseSchema>;
