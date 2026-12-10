import { Plus } from "lucide-react";

import { Button } from "@/components/ui/button";

import { ExpenseFormDialog } from "./expense-form-dialog";

export function NewExpenseButton({ collapseOnMobile = false, label = "Nuevo gasto" }: { collapseOnMobile?: boolean; label?: string }) {
  return (
    <ExpenseFormDialog
      trigger={
        <Button>
          <Plus data-icon="inline-start" />
          <span className={collapseOnMobile ? "sr-only min-[761px]:not-sr-only" : undefined}>{label}</span>
        </Button>
      }
    />
  );
}
