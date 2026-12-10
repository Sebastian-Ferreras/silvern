import { z } from "zod";

export const AMOUNT_MAX_DECIMALS = 2;

export function parseAmount(value: string): number {
  return Number(value.replace(/,/g, "").trim());
}

function countDecimals(value: string): number {
  return value.replace(/,/g, "").trim().split(".")[1]?.length ?? 0;
}

export function toAmountInput(amount: number): string {
  return amount.toFixed(AMOUNT_MAX_DECIMALS);
}

// La etiqueta va en minusculas y sin articulo porque se inserta en cada mensaje
export function amountSchema(label: string) {
  return z
    .string()
    .trim()
    .min(1, `El ${label} es obligatorio`)
    .refine((value) => Number.isFinite(parseAmount(value)), `Ingresa un ${label} válido`)
    .refine((value) => parseAmount(value) > 0, `El ${label} debe ser mayor que cero`)
    .refine(
      (value) => countDecimals(value) <= AMOUNT_MAX_DECIMALS,
      `El ${label} admite hasta ${AMOUNT_MAX_DECIMALS} decimales`,
    );
}
