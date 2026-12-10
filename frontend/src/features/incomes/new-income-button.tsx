import { NewRecordButton } from "@/components/ledger/new-record-button";

import { IncomeFormDialog } from "./income-form-dialog";

export function NewIncomeButton({ collapseOnMobile = false, label = "Nuevo ingreso" }: { collapseOnMobile?: boolean; label?: string }) {
  return <IncomeFormDialog trigger={<NewRecordButton label={label} collapseOnMobile={collapseOnMobile} />} />;
}
