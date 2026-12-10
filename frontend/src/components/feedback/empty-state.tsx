import type { LucideIcon } from "lucide-react";
import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

const TONE_CLASSES = {
  default: "bg-accent text-accent-foreground",
  negative: "bg-destructive-soft text-destructive",
  neutral: "bg-muted text-muted-foreground",
} as const;

type EmptyStateProps = {
  icon: LucideIcon;
  title: string;
  description: string;
  tone?: keyof typeof TONE_CLASSES;
  actions?: ReactNode;
};

export function EmptyState({ icon: Icon, title, description, tone = "default", actions }: EmptyStateProps) {
  return (
    <div className="grid justify-items-center gap-2.5 px-6 py-14 text-center">
      <div className={cn("mb-1 grid size-14 place-items-center rounded-2xl", TONE_CLASSES[tone])}>
        <Icon className="size-6" aria-hidden />
      </div>
      <h2 className="text-base font-semibold">{title}</h2>
      <p className="max-w-[380px] text-muted-foreground">{description}</p>
      {actions ? <div className="mt-2 flex flex-wrap justify-center gap-2">{actions}</div> : null}
    </div>
  );
}
