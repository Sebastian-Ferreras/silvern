import { Plus } from "lucide-react";
import type { ComponentProps } from "react";

import { Button } from "@/components/ui/button";

type NewRecordButtonProps = ComponentProps<typeof Button> & {
  label: string;
  collapseOnMobile?: boolean;
};

// Recibe y reenvia las props porque DialogTrigger lo usa como elemento de render
export function NewRecordButton({ label, collapseOnMobile = false, ...props }: NewRecordButtonProps) {
  return (
    <Button {...props}>
      <Plus data-icon="inline-start" />
      <span className={collapseOnMobile ? "sr-only min-[761px]:not-sr-only" : undefined}>{label}</span>
    </Button>
  );
}
