import { Suspense } from "react";

import { PageHeader } from "@/components/layout/page-header";
import { IncomeLedger } from "@/features/incomes/income-ledger";
import { NewIncomeButton } from "@/features/incomes/new-income-button";

export default function IncomesPage() {
  return (
    <>
      <PageHeader title="Ingresos" actions={<NewIncomeButton collapseOnMobile />} />
      {/* useSearchParams exige un limite de Suspense en las paginas estaticas */}
      <Suspense>
        <IncomeLedger />
      </Suspense>
    </>
  );
}
