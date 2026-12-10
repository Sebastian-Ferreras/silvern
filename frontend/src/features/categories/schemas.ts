import { z } from "zod";

export const CATEGORY_NAME_MAX_LENGTH = 50;

export const categorySchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, "El nombre es obligatorio")
    .max(CATEGORY_NAME_MAX_LENGTH, `El nombre no puede superar los ${CATEGORY_NAME_MAX_LENGTH} caracteres`),
});

export type CategoryValues = z.infer<typeof categorySchema>;
