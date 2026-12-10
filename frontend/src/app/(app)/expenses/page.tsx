import { Suspense } from "react";

import { PageHeader } from "@/components/layout/page-header";
import { ExpenseLedger } from "@/features/expenses/expense-ledger";

export default function ExpensesPage() {
  return (
    <>
      <PageHeader title="Gastos" />
      {/* useSearchParams exige un limite de Suspense en las paginas estaticas */}
      <Suspense>
        <ExpenseLedger />
      </Suspense>
    </>
  );
}
