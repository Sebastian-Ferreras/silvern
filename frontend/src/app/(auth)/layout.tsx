import Image from "next/image";
import { CheckCircle2 } from "lucide-react";
import type { ReactNode } from "react";

const BRAND_POINTS = [
  "Gastos e ingresos en un solo lugar",
  "Presupuestos por categoría cada mes",
  "Un resumen claro de tu balance",
];

export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <div className="grid min-h-screen grid-cols-1 min-[1061px]:grid-cols-[11fr_9fr]">
      <aside className="relative hidden flex-col justify-center overflow-hidden bg-(--brand-ink) px-18 py-14 text-[#E6EAF2] min-[1061px]:flex">
        <Image
          src="/brand/symbol-mono-white.svg"
          alt=""
          width={520}
          height={520}
          priority
          className="pointer-events-none absolute -right-40 -bottom-40 w-[520px] opacity-[0.07]"
        />
        <div>
          <h2 className="max-w-[520px] text-[clamp(36px,3.4vw,52px)] leading-[1.08] font-semibold tracking-[-0.04em]">
            Tu dinero,
            <br />
            en su <em className="text-(--brand-emerald) not-italic">lugar.</em>
          </h2>
          <ul className="mt-[34px] grid gap-4 text-[17px] text-[#9AA6BA]">
            {BRAND_POINTS.map((point) => (
              <li key={point} className="flex items-center gap-2.5">
                <CheckCircle2 aria-hidden className="size-[22px] text-(--brand-emerald)" />
                {point}
              </li>
            ))}
          </ul>
        </div>
      </aside>
      <main className="grid place-items-center bg-background px-4 py-6 sm:px-8 sm:py-10">
        <div className="w-full max-w-[460px]">{children}</div>
      </main>
    </div>
  );
}
