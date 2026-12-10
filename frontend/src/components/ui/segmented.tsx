import type { LucideIcon } from "lucide-react";

import { cn } from "@/lib/utils";

export type SegmentedOption<T extends string> = { value: T; label: string; icon?: LucideIcon };

type SegmentedProps<T extends string> = {
  name: string;
  options: SegmentedOption<T>[];
  value: T | null;
  onChange: (value: T) => void;
  invalid?: boolean;
  "aria-labelledby"?: string;
  "aria-describedby"?: string;
};

// Radios nativos ocultos: dan el teclado y la lectura de pantalla sin codigo extra
export function Segmented<T extends string>({
  name,
  options,
  value,
  onChange,
  invalid,
  ...aria
}: SegmentedProps<T>) {
  return (
    <div
      role="radiogroup"
      aria-invalid={invalid ? true : undefined}
      className={cn(
        "grid auto-cols-fr grid-flow-col gap-1 rounded-md bg-muted p-1",
        invalid && "outline outline-1 outline-destructive",
      )}
      {...aria}
    >
      {options.map(({ value: optionValue, label, icon: Icon }) => (
        <label
          key={optionValue}
          className="flex h-[30px] cursor-pointer items-center justify-center gap-1.5 rounded-sm text-[13px] font-medium text-muted-foreground transition-colors has-checked:bg-card has-checked:text-foreground has-checked:shadow-sm has-focus-visible:ring-3 has-focus-visible:ring-ring/50"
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
        </label>
      ))}
    </div>
  );
}
