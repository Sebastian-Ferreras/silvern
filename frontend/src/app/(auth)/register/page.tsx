import type { Metadata } from "next";
import { PageEnter } from "@/components/layout/page-enter";
import { RegisterForm } from "@/features/auth/register-form";

export const metadata: Metadata = { title: "Crear cuenta" };

export default function RegisterPage() {
  return (
    <PageEnter>
      <RegisterForm />
    </PageEnter>
  );
}
