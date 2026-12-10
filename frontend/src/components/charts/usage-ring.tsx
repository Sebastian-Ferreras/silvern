import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

export type UsageTone = "ok" | "warning" | "over";

const RADIUS = 52;
const CIRCUMFERENCE = 2 * Math.PI * RADIUS;
const FULL_PERCENT = 100;

const TONE_STROKES: Record<UsageTone, string> = {
  ok: "stroke-(--meter-ok)",
  warning: "stroke-(--meter-warning)",
  over: "stroke-(--meter-over)",
};

type UsageRingProps = {
  percent: number;
  tone: UsageTone;
  strokeWidth?: number;
  className?: string;
  children?: ReactNode;
};

export function UsageRing({ percent, tone, strokeWidth = 11, className, children }: UsageRingProps) {
  // Un uso por encima del limite llena el anillo y el exceso se comunica con el color
  const filled = Math.min(Math.max(percent, 0), FULL_PERCENT) / FULL_PERCENT;

  return (
    <div className={cn("relative flex-none", className)}>
      <svg viewBox="0 0 120 120" aria-hidden className="size-full -rotate-90 fill-none" style={{ strokeWidth }}>
        <circle cx="60" cy="60" r={RADIUS} className="stroke-(--meter-track)" />
        <circle
          cx="60"
          cy="60"
          r={RADIUS}
          strokeLinecap="round"
          strokeDasharray={CIRCUMFERENCE}
          strokeDashoffset={CIRCUMFERENCE * (1 - filled)}
          className={TONE_STROKES[tone]}
        />
      </svg>
      {children && <div className="absolute inset-0 grid place-content-center text-center">{children}</div>}
    </div>
  );
}
