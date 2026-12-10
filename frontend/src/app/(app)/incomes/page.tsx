import { Suspense } from "react";

import { PageHeader } from "@/components/layout/page-header";
import { IncomeLedger } from "@/features/incomes/income-ledger";

export default function IncomesPage() {
  return (
    <>
      <PageHeader title="Ingresos" />
      {/* useSearchParams exige un limite de Suspense en las paginas estaticas */}
      <Suspense>
        <IncomeLedger />
      </Suspense>
    </>
  );
}
