import { Plus } from "lucide-react";

import { Button } from "@/components/ui/button";

import { IncomeFormDialog } from "./income-form-dialog";

export function NewIncomeButton({ collapseOnMobile = false, label = "Nuevo ingreso" }: { collapseOnMobile?: boolean; label?: string }) {
  return (
    <IncomeFormDialog
      trigger={
        <Button>
          <Plus data-icon="inline-start" />
          <span className={collapseOnMobile ? "sr-only min-[761px]:not-sr-only" : undefined}>{label}</span>
        </Button>
      }
    />
  );
}
