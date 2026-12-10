import { NewRecordButton } from "@/components/ledger/new-record-button";

import { ExpenseFormDialog } from "./expense-form-dialog";

export function NewExpenseButton({ collapseOnMobile = false, label = "Nuevo gasto" }: { collapseOnMobile?: boolean; label?: string }) {
  return <ExpenseFormDialog trigger={<NewRecordButton label={label} collapseOnMobile={collapseOnMobile} />} />;
}
