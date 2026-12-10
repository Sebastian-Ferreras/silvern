"use client";

import { Wallet } from "lucide-react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { Ledger } from "@/components/ledger/ledger";
import { LedgerSkeleton } from "@/components/ledger/ledger-skeleton";
import { Pager } from "@/components/ledger/pager";
import { useListPage } from "@/components/ledger/use-list-page";
import { Card } from "@/components/ui/card";
import { formatMoney, formatShortDate, NO_DESCRIPTION_LABEL } from "@/lib/format";
import { getTextTint } from "@/lib/tints";

import { INCOMES_PAGE_SIZE, type Income } from "./api";
import { useIncomes } from "./use-incomes";

function toLedgerRow(income: Income) {
  return {
    id: income.id,
    icon: Wallet,
    title: income.description || NO_DESCRIPTION_LABEL,
    meta: [formatShortDate(income.date)],
    tag: income.source,
    tagColor: getTextTint(income.source),
    amount: formatMoney(income.amount, "+"),
    tone: "positive" as const,
  };
}

export function IncomeLedger() {
  const { page, setPage, fixEmptyPage } = useListPage(null);
  const { data, isPending, isError, refetch } = useIncomes(page);
  fixEmptyPage(data);

  if (isPending) {
    return (
      <Card className="overflow-hidden">
        <LedgerSkeleton rows={INCOMES_PAGE_SIZE} />
      </Card>
    );
  }

  if (isError) {
    return (
      <Card className="overflow-hidden">
        <ErrorState what="tus ingresos" onRetry={() => void refetch()} />
      </Card>
    );
  }

  if (data.totalCount === 0) {
    return (
      <Card>
        <EmptyState
          icon={Wallet}
          title="Todavía no registras ingresos"
          description="Anota tu salario u otras entradas para que el balance del mes tenga sentido."
        />
      </Card>
    );
  }

  return (
    <Card className="overflow-hidden">
      <Ledger tagHeading="Fuente" rows={data.items.map(toLedgerRow)} />
      <Pager
        page={data.page}
        pageSize={INCOMES_PAGE_SIZE}
        totalCount={data.totalCount}
        totalPages={data.totalPages}
        onPageChange={setPage}
      />
    </Card>
  );
}
