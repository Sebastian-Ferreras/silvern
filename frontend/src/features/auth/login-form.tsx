"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { AlertCircle, CheckCircle2, Loader2 } from "lucide-react";
import Image from "next/image";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useState } from "react";
import { useForm } from "react-hook-form";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { apiClient } from "@/lib/api/client";
import { fieldError, isNetworkError, readApiFailure } from "@/lib/api/problem";
import { useSession } from "@/lib/auth/session-provider";
import { AUTH_INPUT_CLASS, FieldError, PasswordInput } from "./auth-field";
import {
  errorNotice,
  FormNoticeAlert,
  OFFLINE_NOTICE,
  RATE_LIMITED_NOTICE,
  UNEXPECTED_NOTICE,
  type FormNotice,
} from "./form-notice";
import { loginSchema, type LoginValues } from "./schemas";

const INVALID_CREDENTIALS_NOTICE: FormNotice = {
  tone: "error",
  icon: AlertCircle,
  title: "Correo electrónico o contraseña incorrectos",
  description: "Revisa los datos e inténtalo de nuevo.",
};

const ACCOUNT_CREATED_NOTICE: FormNotice = {
  tone: "success",
  icon: CheckCircle2,
  title: "Cuenta creada",
  description: "Inicia sesión con tu correo y tu contraseña.",
};

const HOME_PATH = "/";

const REGISTERED_FLAG = "1";

export function LoginForm() {
  const router = useRouter();
  const accountCreated = useSearchParams().get("registered") === REGISTERED_FLAG;
  const { setSession } = useSession();
  const [notice, setNotice] = useState<FormNotice | null>(
    accountCreated ? ACCOUNT_CREATED_NOTICE : null,
  );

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
        setNotice(errorNotice(failure.message));
    }
  }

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

      {notice && <FormNoticeAlert notice={notice} />}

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
            className={AUTH_INPUT_CLASS}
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
          <PasswordInput
            id="password"
            autoComplete="current-password"
            placeholder="Tu contraseña"
            aria-invalid={errors.password ? true : undefined}
            aria-describedby={errors.password ? "password-error" : undefined}
            {...register("password")}
          />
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
