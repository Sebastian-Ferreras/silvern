import { PageHeader } from "@/components/layout/page-header";
import { IncomeLedger } from "@/features/incomes/income-ledger";

export default function IncomesPage() {
  return (
    <>
      <PageHeader title="Ingresos" />
      <IncomeLedger />
    </>
  );
}
