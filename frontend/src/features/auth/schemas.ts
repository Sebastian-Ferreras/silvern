import { z } from "zod";

const NAME_MIN_LENGTH = 2;
const NAME_MAX_LENGTH = 100;
const EMAIL_MAX_LENGTH = 254;
const PASSWORD_MIN_LENGTH = 8;
const PASSWORD_MAX_BYTES = 72;
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export const loginSchema = z.object({
  email: z.string().trim().min(1, "El correo es obligatorio"),
  password: z.string().min(1, "La contraseña es obligatoria"),
});

export type LoginValues = z.infer<typeof loginSchema>;

function missingPasswordRules(password: string): string[] {
  const missing: string[] = [];
  if (password.length < PASSWORD_MIN_LENGTH) missing.push(`${PASSWORD_MIN_LENGTH} caracteres`);
  if (!/\p{L}/u.test(password)) missing.push("una letra");
  if (!/\d/.test(password)) missing.push("un número");
  return missing;
}

function joinRules(rules: string[]): string {
  if (rules.length < 2) return rules.join("");
  return `${rules.slice(0, -1).join(", ")} y ${rules[rules.length - 1]}`;
}

export const registerSchema = z
  .object({
    name: z
      .string()
      .trim()
      .min(1, "El nombre es obligatorio")
      .refine((value) => value.length === 0 || (value.length >= NAME_MIN_LENGTH && value.length <= NAME_MAX_LENGTH), {
        message: `El nombre debe tener entre ${NAME_MIN_LENGTH} y ${NAME_MAX_LENGTH} caracteres`,
      }),
    email: z
      .string()
      .trim()
      .min(1, "El correo electrónico es obligatorio")
      .refine((value) => value.length === 0 || value.length <= EMAIL_MAX_LENGTH, {
        message: `El correo electrónico no puede superar los ${EMAIL_MAX_LENGTH} caracteres`,
      })
      .refine((value) => value.length === 0 || EMAIL_PATTERN.test(value), {
        message: "El correo electrónico no tiene un formato válido",
      }),
    password: z
      .string()
      .min(1, "La contraseña es obligatoria")
      .superRefine((value, context) => {
        if (value.length === 0) return;
        const missing = missingPasswordRules(value);
        if (missing.length > 0) {
          context.addIssue({
            code: "custom",
            message: `La contraseña debe tener al menos ${joinRules(missing)}`,
          });
        } else if (new TextEncoder().encode(value).length > PASSWORD_MAX_BYTES) {
          context.addIssue({ code: "custom", message: "La contraseña es demasiado larga" });
        }
      }),
    confirmPassword: z.string().min(1, "Confirma tu contraseña"),
  })
  .refine((values) => values.password === values.confirmPassword, {
    path: ["confirmPassword"],
    message: "Las contraseñas no coinciden",
  });

export type RegisterValues = z.infer<typeof registerSchema>;
