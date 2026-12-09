"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { AlertCircle, Clock, Eye, EyeOff, Loader2, WifiOff, type LucideIcon } from "lucide-react";
import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { useForm } from "react-hook-form";

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { apiClient } from "@/lib/api/client";
import { fieldError, isNetworkError, readApiFailure } from "@/lib/api/problem";
import { useSession } from "@/lib/auth/session-provider";
import { cn } from "@/lib/utils";

import { loginSchema, type LoginValues } from "./schemas";

type FormNotice = {
  tone: "error" | "warning";
  icon: LucideIcon;
  title: string;
  description?: string;
};

const INVALID_CREDENTIALS_NOTICE: FormNotice = {
  tone: "error",
  icon: AlertCircle,
  title: "Correo electrónico o contraseña incorrectos",
  description: "Revisa los datos e inténtalo de nuevo.",
};

const OFFLINE_NOTICE: FormNotice = {
  tone: "error",
  icon: WifiOff,
  title: "No pudimos conectar con el servidor",
  description: "Revisa tu conexión e inténtalo de nuevo.",
};

const RATE_LIMITED_NOTICE: FormNotice = {
  tone: "warning",
  icon: Clock,
  title: "Demasiados intentos",
  description: "Superaste el número de intentos permitidos. Inténtalo de nuevo más tarde.",
};

const UNEXPECTED_NOTICE: FormNotice = {
  tone: "error",
  icon: AlertCircle,
  title: "Ocurrió un error inesperado",
};

function errorNotice(title: string): FormNotice {
  return { tone: "error", icon: AlertCircle, title };
}

const INPUT_CLASS =
  "h-[38px] rounded-md bg-card px-3 text-sm focus-visible:ring-ring/25 aria-invalid:ring-destructive/15 dark:bg-card";

const HOME_PATH = "/";

export function LoginForm() {
  const router = useRouter();
  const { setSession } = useSession();
  const [notice, setNotice] = useState<FormNotice | null>(null);
  const [showPassword, setShowPassword] = useState(false);

  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<LoginValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { email: "", password: "" },
  });

  async function onSubmit(values: LoginValues) {
    setNotice(null);

    let result;
    try {
      result = await apiClient.POST("/api/auth/login", { body: values });
    } catch (error) {
      setNotice(isNetworkError(error) ? OFFLINE_NOTICE : UNEXPECTED_NOTICE);
      return;
    }

    const { data, error, response } = result;
    if (response.ok && data?.token && data.expiresAt && data.user) {
      setSession({
        token: data.token,
        expiresAt: data.expiresAt,
        user: { id: data.user.id ?? 0, name: data.user.name ?? "", email: data.user.email ?? "" },
      });
      router.replace(HOME_PATH);
      return;
    }

    const failure = readApiFailure(response.status, error);
    switch (failure.kind) {
      case "unauthorized":
        setNotice(INVALID_CREDENTIALS_NOTICE);
        break;
      case "rate-limited":
        setNotice(RATE_LIMITED_NOTICE);
        break;
      case "validation": {
        const emailMessage = fieldError(failure.fieldErrors, "email");
        const passwordMessage = fieldError(failure.fieldErrors, "password");
        if (emailMessage) setError("email", { message: emailMessage });
        if (passwordMessage) setError("password", { message: passwordMessage });
        if (!emailMessage && !passwordMessage) setNotice(errorNotice(failure.message));
        break;
      }
      default:
        setNotice(failure.kind === "network" ? OFFLINE_NOTICE : errorNotice(failure.message));
    }
  }

  const isWarning = notice?.tone === "warning";

  return (
    <div className="grid gap-6 rounded-xl border bg-card px-5 pt-7 pb-6 shadow-lg sm:px-9 sm:pt-9 sm:pb-8">
      <div className="grid gap-[18px]">
        <Image
          src="/brand/symbol.svg"
          alt="Silvern"
          width={64}
          height={64}
          priority
          className="h-16 w-auto justify-self-center dark:hidden"
        />
        <Image
          src="/brand/symbol-dark-bg.svg"
          alt="Silvern"
          width={64}
          height={64}
          priority
          className="hidden h-16 w-auto justify-self-center dark:block"
        />
        <h1 className="text-[26px] leading-tight font-semibold tracking-[-0.03em]">Inicia sesión</h1>
      </div>

      {notice && (
        <Alert
          className={cn(
            "gap-x-3 rounded-md px-3.5 py-2.5",
            isWarning
              ? "border-warning/30 bg-warning-soft text-warning"
              : "border-destructive/30 bg-destructive-soft text-destructive",
          )}
        >
          <notice.icon className="mt-px size-[18px]" />
          <AlertTitle className="text-[13.5px] font-semibold">{notice.title}</AlertTitle>
          {notice.description && (
            <AlertDescription className="text-[13px] leading-[1.4] text-muted-foreground">
              {notice.description}
            </AlertDescription>
          )}
        </Alert>
      )}

      <form onSubmit={handleSubmit(onSubmit)} noValidate className="grid gap-2">
        <div className="grid grid-rows-[auto_auto_18px] gap-1.5">
          <Label htmlFor="email" className="text-[13px] font-medium">
            Correo electrónico
          </Label>
          <Input
            id="email"
            type="email"
            autoComplete="email"
            placeholder="ejemplo@correo.com"
            className={INPUT_CLASS}
            aria-invalid={errors.email ? true : undefined}
            aria-describedby={errors.email ? "email-error" : undefined}
            {...register("email")}
          />
          <FieldError id="email-error" message={errors.email?.message} />
        </div>

        <div className="grid grid-rows-[auto_auto_18px] gap-1.5">
          <Label htmlFor="password" className="text-[13px] font-medium">
            Contraseña
          </Label>
          <div className="relative">
            <Input
              id="password"
              type={showPassword ? "text" : "password"}
              autoComplete="current-password"
              placeholder="Tu contraseña"
              className={cn(INPUT_CLASS, "pr-10")}
              aria-invalid={errors.password ? true : undefined}
              aria-describedby={errors.password ? "password-error" : undefined}
              {...register("password")}
            />
            <button
              type="button"
              onClick={() => setShowPassword((visible) => !visible)}
              aria-label={showPassword ? "Ocultar contraseña" : "Mostrar contraseña"}
              className="absolute inset-y-0 right-0 flex w-10 items-center justify-center text-muted-foreground hover:text-foreground"
            >
              {showPassword ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
            </button>
          </div>
          <FieldError id="password-error" message={errors.password?.message} />
        </div>

        <Button
          type="submit"
          disabled={isSubmitting}
          className="mt-1.5 h-[46px] w-full rounded-md px-[22px] text-[15px] shadow-sm hover:bg-primary-hover"
        >
          {isSubmitting ? (
            <>
              <Loader2 className="animate-spin" />
              Entrando…
            </>
          ) : (
            "Iniciar sesión"
          )}
        </Button>
      </form>

      <p className="text-center text-[13.5px] text-muted-foreground">
        ¿No tienes cuenta?{" "}
        <Link
          href="/register"
          className="font-medium text-accent-foreground underline decoration-transparent underline-offset-[3px] transition-colors hover:decoration-current dark:text-positive"
        >
          Crea una
        </Link>
      </p>
    </div>
  );
}

function FieldError({ id, message }: { id: string; message?: string }) {
  if (!message) return null;
  return (
    <p id={id} className="flex items-start gap-1.5 text-[12.5px] text-destructive">
      <AlertCircle aria-hidden className="mt-px size-3.5 shrink-0" />
      {message}
    </p>
  );
}
