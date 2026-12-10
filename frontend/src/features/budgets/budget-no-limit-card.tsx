import { NewRecordButton } from "@/components/ledger/new-record-button";
import { Badge } from "@/components/ui/badge";
import { Card } from "@/components/ui/card";
import { formatMoney } from "@/lib/format";
import type { YearMonth } from "@/lib/use-current-month";
import { cn } from "@/lib/utils";

import { BUDGET_CARD_CLASS, BudgetCardHeading } from "./budget-card";
import { BudgetFormDialog } from "./budget-form-dialog";
import type { UnbudgetedCategory } from "./use-budget-overview";

type BudgetNoLimitCardProps = {
  category: UnbudgetedCategory;
  period: YearMonth;
};

export function BudgetNoLimitCard({ category, period }: BudgetNoLimitCardProps) {
  return (
    <Card
      as="article"
      className={cn(BUDGET_CARD_CLASS, "content-between border-dashed bg-transparent shadow-none")}
      aria-label={category.categoryName}
    >
      <BudgetCardHeading categoryId={category.categoryId} categoryName={category.categoryName}>
        <Badge className="border text-muted-foreground">Sin límite</Badge>
      </BudgetCardHeading>
      <p className="text-[13px] text-muted-foreground">
        Llevas <b className="font-semibold text-foreground tabular-nums">{formatMoney(category.spent)}</b> gastado este
        mes sin un tope definido.
      </p>
      <BudgetFormDialog
        period={period}
        categoryId={category.categoryId}
        trigger={
          <NewRecordButton label="Fijar límite" variant="outline" className="h-8 justify-self-start px-3 text-[13px]" />
        }
      />
    </Card>
  );
}
