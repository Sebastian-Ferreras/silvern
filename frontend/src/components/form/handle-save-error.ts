import type { FieldPath, FieldValues, UseFormSetError } from "react-hook-form";
import { toast } from "sonner";

import { fieldError, isNetworkError, isNotFound, OFFLINE_MESSAGE } from "@/lib/api/problem";
import { ApiRequestError } from "@/lib/api/request-error";

type SaveErrorOptions<TValues extends FieldValues> = {
  title: string;
  fieldNames: FieldPath<TValues>[];
  setError: UseFormSetError<TValues>;
  onNotFound: () => void;
};

// Los errores de validacion de la API van junto a su campo y el resto llega como aviso
export function handleSaveError<TValues extends FieldValues>(
  error: unknown,
  { title, fieldNames, setError, onNotFound }: SaveErrorOptions<TValues>,
) {
  if (!(error instanceof ApiRequestError)) {
    toast.error(title, { description: isNetworkError(error) ? OFFLINE_MESSAGE : undefined });
    return;
  }

  const { failure } = error;
  if (isNotFound(failure)) {
    onNotFound();
    return;
  }

  if (failure.kind === "validation") {
    const matched = fieldNames.filter((name) => fieldError(failure.fieldErrors, name));
    for (const name of matched) setError(name, { message: fieldError(failure.fieldErrors, name) });
    if (matched.length === 0) toast.error(title, { description: failure.message });
    return;
  }

  toast.error(title, { description: failure.message });
}
