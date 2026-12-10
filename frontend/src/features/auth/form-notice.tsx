import { AlertCircle, Clock, Lock, WifiOff, type LucideIcon } from "lucide-react";

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert";
import { cn } from "@/lib/utils";

export type FormNotice = {
  tone: "error" | "warning" | "success" | "info";
  icon: LucideIcon;
  title: string;
  description?: string;
};

export const OFFLINE_NOTICE: FormNotice = {
  tone: "error",
  icon: WifiOff,
  title: "No pudimos conectar con el servidor",
  description: "Revisa tu conexión e inténtalo de nuevo.",
};

export const RATE_LIMITED_NOTICE: FormNotice = {
  tone: "warning",
  icon: Clock,
  title: "Demasiados intentos",
  description: "Superaste el número de intentos permitidos. Inténtalo de nuevo más tarde.",
};

export const UNEXPECTED_NOTICE: FormNotice = {
  tone: "error",
  icon: AlertCircle,
  title: "Ocurrió un error inesperado",
};

export const SESSION_EXPIRED_NOTICE: FormNotice = {
  tone: "info",
  icon: Lock,
  title: "Tu sesión expiró",
  description: "Inicia sesión otra vez para continuar donde estabas.",
};

export function errorNotice(title: string): FormNotice {
  return { tone: "error", icon: AlertCircle, title };
}

const TONE_CLASS: Record<FormNotice["tone"], string> = {
  error: "border-destructive/30 bg-destructive-soft text-destructive",
  warning: "border-warning/30 bg-warning-soft text-warning",
  success: "border-positive/30 bg-positive-soft text-positive",
  info: "border-info/30 bg-info-soft text-info",
};

export function FormNoticeAlert({ notice }: { notice: FormNotice }) {
  return (
    <Alert className={cn("gap-x-3 rounded-md px-3.5 py-2.5", TONE_CLASS[notice.tone])}>
      <notice.icon className="mt-px size-[18px]" />
      <AlertTitle className="text-[13.5px] font-semibold">{notice.title}</AlertTitle>
      {notice.description && (
        <AlertDescription className="text-[13px] leading-[1.4] text-muted-foreground">
          {notice.description}
        </AlertDescription>
      )}
    </Alert>
  );
}
