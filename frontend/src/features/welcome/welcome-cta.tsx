import { ArrowRight } from "lucide-react";
import Link from "next/link";

import { LOGIN_PATH } from "@/lib/auth/session-storage";

export function WelcomeCta() {
  return (
    <Link
      href={LOGIN_PATH}
      className="inline-flex h-[46px] flex-none items-center gap-2 rounded-md bg-(--brand-emerald) px-[22px] text-[15px] font-medium whitespace-nowrap text-[#04261B] shadow-sm transition-colors hover:bg-[color-mix(in_oklch,var(--brand-emerald),black_8%)]"
    >
      Comenzar
      <ArrowRight aria-hidden className="size-4" />
    </Link>
  );
}
