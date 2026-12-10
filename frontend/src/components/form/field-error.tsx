import { AlertCircle } from "lucide-react";
import type { ReactNode } from "react";

export function FieldError({ id, message, children }: { id: string; message?: string; children?: ReactNode }) {
  if (!message) return null;
  return (
    <p id={id} className="flex items-start gap-1.5 text-[12.5px] text-destructive">
      <AlertCircle aria-hidden className="mt-px size-3.5 shrink-0" />
      <span>
        {message}
        {children}
      </span>
    </p>
  );
}
