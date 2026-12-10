import type { Metadata } from "next";
import { Suspense } from "react";

import { PageHeader } from "@/components/layout/page-header";
import { ExpenseLedger } from "@/features/expenses/expense-ledger";
import { NewExpenseButton } from "@/features/expenses/new-expense-button";

export const metadata: Metadata = { title: "Gastos" };

export default function ExpensesPage() {
  return (
    <>
      <PageHeader title="Gastos" actions={<NewExpenseButton collapseOnMobile />} />
      {/* useSearchParams exige un limite de Suspense en las paginas estaticas */}
      <Suspense>
        <ExpenseLedger />
      </Suspense>
    </>
  );
}
