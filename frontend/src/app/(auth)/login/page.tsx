import type { Metadata } from "next";
import { Suspense } from "react";

import { PageEnter } from "@/components/layout/page-enter";
import { LoginForm } from "@/features/auth/login-form";

export const metadata: Metadata = { title: "Iniciar sesión" };

export default function LoginPage() {
  return (
    <Suspense>
      {/* El formulario lee la URL y llega despues del resto de la pagina, por eso se anima al aparecer y no al navegar */}
      <PageEnter>
        <LoginForm />
      </PageEnter>
    </Suspense>
  );
}
