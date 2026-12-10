import { PageHeader } from "@/components/layout/page-header";
import { ExpenseLedger } from "@/features/expenses/expense-ledger";

export default function ExpensesPage() {
  return (
    <>
      <PageHeader title="Gastos" />
      <ExpenseLedger />
    </>
  );
}
