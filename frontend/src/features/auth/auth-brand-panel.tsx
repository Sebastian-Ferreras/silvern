"use client";

import { CheckCircle2 } from "lucide-react";
import Image from "next/image";
import { usePathname } from "next/navigation";
import type { ReactNode } from "react";

type BrandContent = {
  title: ReactNode;
  points: string[];
};

const LOGIN_CONTENT: BrandContent = {
  title: (
    <>
      Tu dinero,
      <br />
      en su <em className="text-(--brand-emerald) not-italic">lugar.</em>
    </>
  ),
  points: [
    "Gastos e ingresos en un solo lugar",
    "Presupuestos por categoría cada mes",
    "Un resumen claro de tu balance",
  ],
};

const REGISTER_CONTENT: BrandContent = {
  title: (
    <>
      Empieza a ver
      <br />
      tu mes <em className="text-(--brand-emerald) not-italic">con claridad.</em>
    </>
  ),
  points: [
    "Crear tu cuenta toma menos de un minuto",
    "Tus datos solo los ves tú",
    "Tu contraseña se guarda cifrada",
  ],
};

export function AuthBrandPanel() {
  const pathname = usePathname();
  const { title, points } = pathname.startsWith("/register") ? REGISTER_CONTENT : LOGIN_CONTENT;

  return (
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
          {title}
        </h2>
        <ul className="mt-[34px] grid gap-4 text-[17px] text-[#9AA6BA]">
          {points.map((point) => (
            <li key={point} className="flex items-center gap-2.5">
              <CheckCircle2 aria-hidden className="size-[22px] text-(--brand-emerald)" />
              {point}
            </li>
          ))}
        </ul>
      </div>
    </aside>
  );
}
