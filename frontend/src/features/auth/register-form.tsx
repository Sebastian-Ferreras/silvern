"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { Loader2 } from "lucide-react";
import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { useForm } from "react-hook-form";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { apiClient } from "@/lib/api/client";
import { fieldError, isNetworkError, readApiFailure } from "@/lib/api/problem";

import { AUTH_INPUT_CLASS, FieldError, PasswordInput } from "./auth-field";
import {
  errorNotice,
  FormNoticeAlert,
  OFFLINE_NOTICE,
  RATE_LIMITED_NOTICE,
  UNEXPECTED_NOTICE,
  type FormNotice,
} from "./form-notice";
import { registerSchema, type RegisterValues } from "./schemas";

const HTTP_CONFLICT = 409;
const EMAIL_TAKEN_MESSAGE = "Ya existe una cuenta con ese correo electrónico";
const LOGIN_AFTER_REGISTER_PATH = "/login?registered=1";

export function RegisterForm() {
  const router = useRouter();
  const [notice, setNotice] = useState<FormNotice | null>(null);
  const [emailTaken, setEmailTaken] = useState(false);

  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<RegisterValues>({
    resolver: zodResolver(registerSchema),
    mode: "onTouched",
    defaultValues: { name: "", email: "", password: "", confirmPassword: "" },
  });

  async function onSubmit({ name, email, password }: RegisterValues) {
    setNotice(null);
    setEmailTaken(false);

    let result;
    try {
      result = await apiClient.POST("/api/auth/register", { body: { name, email, password } });
    } catch (error) {
      setNotice(isNetworkError(error) ? OFFLINE_NOTICE : UNEXPECTED_NOTICE);
      return;
    }

    const { error, response } = result;
    if (response.ok) {
      router.replace(LOGIN_AFTER_REGISTER_PATH);
      return;
    }

    if (response.status === HTTP_CONFLICT) {
      setEmailTaken(true);
      setError("email", { message: EMAIL_TAKEN_MESSAGE });
      return;
    }

    const failure = readApiFailure(response.status, error);
    switch (failure.kind) {
      case "rate-limited":
        setNotice(RATE_LIMITED_NOTICE);
        break;
      case "validation": {
        const messages = {
          name: fieldError(failure.fieldErrors, "name"),
          email: fieldError(failure.fieldErrors, "email"),
          password: fieldError(failure.fieldErrors, "password"),
        } as const;
        let hasFieldError = false;
        for (const [field, message] of Object.entries(messages)) {
          if (!message) continue;
          hasFieldError = true;
          setError(field as keyof typeof messages, { message });
        }
        if (!hasFieldError) setNotice(errorNotice(failure.message));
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
        <h1 className="text-[26px] leading-tight font-semibold tracking-[-0.03em]">Crea tu cuenta</h1>
      </div>

      {notice && <FormNoticeAlert notice={notice} />}

      <form onSubmit={handleSubmit(onSubmit)} noValidate className="grid gap-2">
        <div className="grid grid-rows-[auto_auto_18px] gap-1.5">
          <Label htmlFor="name" className="text-[13px] font-medium">
            Nombre
          </Label>
          <Input
            id="name"
            autoComplete="name"
            placeholder="¿Cómo te llamas?"
            className={AUTH_INPUT_CLASS}
            aria-invalid={errors.name ? true : undefined}
            aria-describedby={errors.name ? "name-error" : undefined}
            {...register("name")}
          />
          <FieldError id="name-error" message={errors.name?.message} />
        </div>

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
            {...register("email", { onChange: () => setEmailTaken(false) })}
          />
          <FieldError id="email-error" message={errors.email?.message}>
            {emailTaken && (
              <Link
                href="/login"
                className="ml-1 font-medium underline underline-offset-[3px] hover:no-underline"
              >
                Inicia sesión
              </Link>
            )}
          </FieldError>
        </div>

        <div className="grid grid-rows-[auto_auto_18px] gap-1.5">
          <Label htmlFor="password" className="text-[13px] font-medium">
            Contraseña
          </Label>
          <PasswordInput
            id="password"
            autoComplete="new-password"
            placeholder="Crea una contraseña"
            aria-invalid={errors.password ? true : undefined}
            aria-describedby={errors.password ? "password-error" : undefined}
            {...register("password")}
          />
          <FieldError id="password-error" message={errors.password?.message} />
        </div>

        <div className="grid grid-rows-[auto_auto_18px] gap-1.5">
          <Label htmlFor="confirmPassword" className="text-[13px] font-medium">
            Confirmar contraseña
          </Label>
          <PasswordInput
            id="confirmPassword"
            autoComplete="new-password"
            placeholder="Repite la contraseña"
            aria-invalid={errors.confirmPassword ? true : undefined}
            aria-describedby={errors.confirmPassword ? "confirmPassword-error" : undefined}
            {...register("confirmPassword")}
          />
          <FieldError id="confirmPassword-error" message={errors.confirmPassword?.message} />
        </div>

        <Button
          type="submit"
          disabled={isSubmitting}
          className="mt-1.5 h-[46px] w-full rounded-md px-[22px] text-[15px] shadow-sm hover:bg-primary-hover"
        >
          {isSubmitting ? (
            <>
              <Loader2 className="animate-spin" />
              Creando cuenta…
            </>
          ) : (
            "Crear cuenta"
          )}
        </Button>
      </form>

      <p className="text-center text-[13.5px] text-muted-foreground">
        ¿Ya tienes cuenta?{" "}
        <Link
          href="/login"
          className="font-medium text-accent-foreground underline decoration-transparent underline-offset-[3px] transition-colors hover:decoration-current dark:text-positive"
        >
          Inicia sesión
        </Link>
      </p>
    </div>
  );
}
