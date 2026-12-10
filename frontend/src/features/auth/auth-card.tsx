import Image from "next/image";
import type { ReactNode } from "react";

export function AuthCard({ title, children }: { title: string; children: ReactNode }) {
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
        <h1 className="text-[26px] leading-tight font-semibold tracking-[-0.03em]">{title}</h1>
      </div>
      {children}
    </div>
  );
}
