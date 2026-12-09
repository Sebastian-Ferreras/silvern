import type { ReactNode } from "react";

import { AuthBrandPanel } from "@/features/auth/auth-brand-panel";

export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <div className="grid min-h-screen grid-cols-1 min-[1061px]:grid-cols-[11fr_9fr]">
      <AuthBrandPanel />
      <main className="grid place-items-center bg-background px-4 py-6 sm:px-8 sm:py-10">
        <div className="w-full max-w-[460px]">{children}</div>
      </main>
    </div>
  );
}
