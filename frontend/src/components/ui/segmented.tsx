import type { LucideIcon } from "lucide-react";

import { cn } from "@/lib/utils";

export type SegmentedOption<T extends string> = {
  value: T;
  label: string;
  icon?: LucideIcon;
  count?: number;
};

type SegmentedVariant = "block" | "pill";

type SegmentedProps<T extends string> = {
  name: string;
  options: SegmentedOption<T>[];
  value: T | null;
  onChange: (value: T) => void;
  variant?: SegmentedVariant;
  invalid?: boolean;
  "aria-label"?: string;
  "aria-labelledby"?: string;
  "aria-describedby"?: string;
};

// En movil las pildoras no caben y contain evita que ensanchen la pagina; se desplazan dentro del grupo
const GROUP_CLASSES: Record<SegmentedVariant, string> = {
  block: "grid auto-cols-fr grid-flow-col gap-1 rounded-md bg-muted p-1",
  pill: "flex w-full gap-0.5 overflow-x-auto rounded-full border bg-card p-[3px] [scrollbar-width:none] contain-inline-size min-[761px]:inline-flex min-[761px]:w-auto min-[761px]:contain-none",
};

const OPTION_CLASSES: Record<SegmentedVariant, string> = {
  block: "justify-center rounded-sm has-checked:bg-card has-checked:text-foreground has-checked:shadow-sm",
  pill: "flex-none rounded-full px-3.5 whitespace-nowrap has-checked:bg-foreground has-checked:text-card",
};

// Radios nativos ocultos: dan el teclado y la lectura de pantalla sin codigo extra
export function Segmented<T extends string>({
  name,
  options,
  value,
  onChange,
  variant = "block",
  invalid,
  ...aria
}: SegmentedProps<T>) {
  return (
    <div
      role="radiogroup"
      aria-invalid={invalid ? true : undefined}
      className={cn(GROUP_CLASSES[variant], invalid && "outline outline-1 outline-destructive")}
      {...aria}
    >
      {options.map(({ value: optionValue, label, icon: Icon, count }) => (
        <label
          key={optionValue}
          className={cn(
            "flex h-[30px] cursor-pointer items-center gap-1.5 text-[13px] font-medium text-muted-foreground transition-colors has-focus-visible:ring-3 has-focus-visible:ring-ring/50",
            OPTION_CLASSES[variant],
          )}
        >
          <input
            type="radio"
            name={name}
            value={optionValue}
            checked={value === optionValue}
            onChange={() => onChange(optionValue)}
            className="sr-only"
          />
          {Icon && <Icon aria-hidden className="size-4" />}
          {label}
          {count !== undefined && <span className="text-xs tabular-nums opacity-70">{count}</span>}
        </label>
      ))}
    </div>
  );
}
