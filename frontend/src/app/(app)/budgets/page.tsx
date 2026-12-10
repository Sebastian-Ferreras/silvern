import { Suspense } from "react";

import { PageHeader } from "@/components/layout/page-header";
import { BudgetGrid } from "@/features/budgets/budget-grid";

export default function BudgetsPage() {
  return (
    <>
      <PageHeader title="Presupuestos" />
      {/* useSearchParams exige un limite de Suspense en las paginas estaticas */}
      <Suspense>
        <BudgetGrid />
      </Suspense>
    </>
  );
}
