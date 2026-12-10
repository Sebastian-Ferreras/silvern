import { Plus, type LucideIcon } from "lucide-react";
import Link from "next/link";
import { useId, type ReactNode } from "react";

import { Card } from "@/components/ui/card";
import { cn } from "@/lib/utils";

export type KpiTone = "positive" | "negative" | "neutral";

const TONE_CLASSES: Record<KpiTone, string> = {
  positive: "text-positive",
  negative: "text-destructive",
  neutral: "",
};

const CHIP_CLASSES: Record<KpiTone, string> = {
  positive: "text-positive",
  negative: "text-destructive",
  neutral: "text-(--brand-steel) dark:text-[#CBD2DE]",
};

const ACTION_CLASSES: Record<KpiTone, string> = {
  positive: "text-positive hover:bg-positive",
  negative: "text-destructive hover:bg-destructive",
  neutral: "text-foreground hover:bg-foreground",
};

export const KPI_GRID_CLASS = "grid grid-cols-1 gap-2.5 min-[761px]:grid-cols-3 min-[761px]:gap-4";
export const KPI_CARD_CLASS =
  "@container relative isolate grid gap-3 overflow-hidden px-[18px] py-4 min-[761px]:min-h-[156px] min-[761px]:px-6 min-[761px]:pt-[22px] min-[761px]:pb-6";

type KpiCardProps = {
  label: string;
  value: string;
  tone: KpiTone;
  icon: LucideIcon;
  decoration: LucideIcon;
  footer?: ReactNode;
  action?: { href: string; label: string };
};

export function KpiCard({ label, value, tone, icon: Icon, decoration: Decoration, footer, action }: KpiCardProps) {
  const labelId = useId();

  return (
    <Card as="section" className={KPI_CARD_CLASS} aria-labelledby={labelId}>
      <div className="flex items-center justify-between">
        <span id={labelId} className="text-[13px] font-medium">
          {label}
        </span>
        <Icon aria-hidden className={cn("size-[22px]", CHIP_CLASSES[tone])} />
      </div>
      <div
        className={cn(
          "text-2xl leading-[1.1] font-semibold tracking-[-0.03em] tabular-nums min-[761px]:text-[28px]",
          TONE_CLASSES[tone],
        )}
      >
        {value}
      </div>
      <div className="flex min-h-[30px] items-center gap-1.5 text-[12.5px] text-muted-foreground">
        {footer}
        {action && (
          <Link
            href={action.href}
            title={action.label}
            className={cn(
              "ml-auto inline-flex h-[30px] flex-none items-center gap-1.5 rounded-full border border-current bg-card px-[13px] text-[12.5px] leading-none font-semibold whitespace-nowrap transition-colors hover:text-card @max-[250px]:w-[30px] @max-[250px]:justify-center @max-[250px]:px-0",
              ACTION_CLASSES[tone],
            )}
          >
            <Plus aria-hidden strokeWidth={2.25} className="size-3.5" />
            {/* En tarjetas angostas queda solo el signo para no partir el texto */}
            <span className="@max-[250px]:sr-only">{action.label}</span>
          </Link>
        )}
      </div>
      <Decoration
        aria-hidden
        strokeWidth={1.5}
        className="pointer-events-none absolute -right-3.5 -bottom-5 -z-10 size-[88px] -rotate-12 text-(--brand-steel) opacity-[.12] blur-[.6px] min-[761px]:-right-[18px] min-[761px]:-bottom-6 min-[761px]:size-[104px] dark:text-[#CBD2DE] dark:opacity-[.08]"
      />
    </Card>
  );
}
