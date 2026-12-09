"use client";

import { AlertCircle, Eye, EyeOff } from "lucide-react";
import { useState, type ComponentProps, type ReactNode } from "react";

import { Input } from "@/components/ui/input";
import { cn } from "@/lib/utils";

export const AUTH_INPUT_CLASS =
  "h-[38px] rounded-md bg-card px-3 text-sm focus-visible:ring-ring/25 aria-invalid:ring-destructive/15 dark:bg-card";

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

export function PasswordInput({ className, ...props }: Omit<ComponentProps<typeof Input>, "type">) {
  const [visible, setVisible] = useState(false);

  return (
    <div className="relative">
      <Input type={visible ? "text" : "password"} className={cn(AUTH_INPUT_CLASS, "pr-10", className)} {...props} />
      <button
        type="button"
        onClick={() => setVisible((current) => !current)}
        aria-label={visible ? "Ocultar contraseña" : "Mostrar contraseña"}
        className="absolute inset-y-0 right-0 flex w-10 items-center justify-center text-muted-foreground hover:text-foreground"
      >
        {visible ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
      </button>
    </div>
  );
}
