import type { ReactNode } from "react";

import { PAGE_FADE_CLASS } from "@/components/layout/page-enter-class";
import { AuthBrandPanel } from "@/features/auth/auth-brand-panel";
import { cn } from "@/lib/utils";

// El layout solo se monta al llegar desde fuera de login y registro, asi que su fundido no se repite al pasar entre ellos
export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <div className={cn("grid min-h-screen grid-cols-1 min-[1061px]:grid-cols-[11fr_9fr]", PAGE_FADE_CLASS)}>
      <AuthBrandPanel />
      <main className="grid place-items-center bg-background px-4 py-6 sm:px-8 sm:py-10">
        <div className="w-full max-w-[460px]">{children}</div>
      </main>
    </div>
  );
}
