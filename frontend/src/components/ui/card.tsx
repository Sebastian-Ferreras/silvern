import type { ComponentProps, ElementType } from "react";

import { cn } from "@/lib/utils";

type CardProps = ComponentProps<"div"> & {
  as?: ElementType;
  padded?: boolean;
};

export function Card({ as: Component = "div", padded = false, className, ...props }: CardProps) {
  return (
    <Component
      className={cn(
        "rounded-xl border bg-card text-card-foreground shadow-sm",
        padded && "p-4 min-[761px]:p-5",
        className,
      )}
      {...props}
    />
  );
}
