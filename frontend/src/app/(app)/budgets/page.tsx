import type { Metadata } from "next";
import { Suspense } from "react";

import { PageHeader } from "@/components/layout/page-header";
import { BudgetGrid } from "@/features/budgets/budget-grid";
import { NewBudgetButton } from "@/features/budgets/new-budget-button";

export const metadata: Metadata = { title: "Presupuestos" };

export default function BudgetsPage() {
  return (
    <>
      <PageHeader
        title="Presupuestos"
        actions={
          <Suspense>
            <NewBudgetButton collapseOnMobile />
          </Suspense>
        }
      />
      {/* useSearchParams exige un limite de Suspense en las paginas estaticas */}
      <Suspense>
        <BudgetGrid />
      </Suspense>
    </>
  );
}
