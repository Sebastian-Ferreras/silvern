import type { components } from "./schema";

type ProblemDetails = components["schemas"]["ProblemDetails"];

export type FieldErrors = Record<string, string>;

export type ApiFailure =
  | { kind: "unauthorized"; message: string }
  | { kind: "rate-limited"; message: string }
  | { kind: "validation"; message: string; fieldErrors: FieldErrors }
  | { kind: "other"; status: number; message: string };

const HTTP_UNAUTHORIZED = 401;
const HTTP_TOO_MANY_REQUESTS = 429;
const HTTP_BAD_REQUEST = 400;
const HTTP_CONFLICT = 409;
const HTTP_NOT_FOUND = 404;
const FALLBACK_MESSAGE = "Ocurrió un error inesperado";

export const OFFLINE_MESSAGE = "No pudimos conectar con el servidor. Revisa tu conexión e inténtalo de nuevo.";

// La API entrega las claves de errors en PascalCase y los formularios usan camelCase
export function readFieldErrors(problem: unknown): FieldErrors {
  const errors = (problem as { errors?: unknown } | null)?.errors;
  if (typeof errors !== "object" || errors === null) return {};

  const result: FieldErrors = {};
  for (const [key, messages] of Object.entries(errors)) {
    const first = Array.isArray(messages) ? messages[0] : messages;
    if (typeof first === "string") result[key.toLowerCase()] = first;
  }
  return result;
}

export function fieldError(errors: FieldErrors, field: string): string | undefined {
  return errors[field.toLowerCase()];
}

export function readApiFailure(status: number, problem: unknown): ApiFailure {
  const details = (problem ?? {}) as ProblemDetails;
  const message = details.detail ?? details.title ?? FALLBACK_MESSAGE;

  if (status === HTTP_UNAUTHORIZED) return { kind: "unauthorized", message };
  if (status === HTTP_TOO_MANY_REQUESTS) return { kind: "rate-limited", message };
  if (status === HTTP_BAD_REQUEST) {
    return { kind: "validation", message, fieldErrors: readFieldErrors(problem) };
  }
  return { kind: "other", status, message };
}

export function isConflict(failure: ApiFailure): boolean {
  return failure.kind === "other" && failure.status === HTTP_CONFLICT;
}

export function isNotFound(failure: ApiFailure): boolean {
  return failure.kind === "other" && failure.status === HTTP_NOT_FOUND;
}

// fetch rechaza con TypeError cuando no hay conexion con el servidor
export function isNetworkError(error: unknown): boolean {
  return error instanceof TypeError;
}
