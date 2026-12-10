import { Pencil } from "lucide-react";
import type { ComponentProps } from "react";

import { Button } from "@/components/ui/button";

type EditRecordButtonProps = ComponentProps<typeof Button> & {
  recordLabel: string;
};

// Recibe y reenvia las props porque DialogTrigger lo usa como elemento de render
export function EditRecordButton({ recordLabel, ...props }: EditRecordButtonProps) {
  return (
    <Button variant="ghost" size="icon" aria-label={`Editar ${recordLabel}`} title="Editar" {...props}>
      <Pencil />
    </Button>
  );
}
