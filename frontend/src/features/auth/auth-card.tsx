import Image from "next/image";
import type { ReactNode } from "react";

import { ThemeIconButton } from "@/components/theme/theme-icon-button";

export function AuthCard({ title, children }: { title: string; children: ReactNode }) {
  return (
    <div className="relative grid gap-6 rounded-xl border bg-card px-5 pt-7 pb-6 shadow-lg min-[481px]:px-9 min-[481px]:pt-9 min-[481px]:pb-8">
      <ThemeIconButton className="absolute top-[43px] right-5 min-[481px]:top-[51px] min-[481px]:right-9" />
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
        <h1 className="text-[26px] leading-tight font-semibold tracking-[-0.03em]">{title}</h1>
      </div>
      {children}
    </div>
  );
}
