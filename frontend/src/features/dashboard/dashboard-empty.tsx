import { Calendar, Plus } from "lucide-react";
import Link from "next/link";

import { EmptyState } from "@/components/feedback/empty-state";
import { buttonVariants } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { EXPENSES_PATH, INCOMES_PATH } from "@/lib/routes";

export function DashboardEmpty({ monthName }: { monthName: string }) {
  return (
    <Card>
      <EmptyState
        icon={Calendar}
        title={`Todavía no hay movimientos en ${monthName}`}
        description="Cuando registres tu primer gasto o ingreso del mes, aquí verás tu balance y cómo va cada categoría."
        actions={
          <>
            <Link href={INCOMES_PATH} className={buttonVariants({ variant: "outline" })}>
              <Plus data-icon="inline-start" />
              Registrar ingreso
            </Link>
            <Link href={EXPENSES_PATH} className={buttonVariants()}>
              <Plus data-icon="inline-start" />
              Registrar gasto
            </Link>
          </>
        }
      />
    </Card>
  );
}
