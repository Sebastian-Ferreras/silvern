"use client";

import { Receipt } from "lucide-react";
import { useState } from "react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { Ledger } from "@/components/ledger/ledger";
import { LedgerSkeleton } from "@/components/ledger/ledger-skeleton";
import { Pager } from "@/components/ledger/pager";
import { Card } from "@/components/ui/card";
import { getCategoryTint } from "@/features/categories/category-tint";
import { formatMoney, formatShortDate } from "@/lib/format";

import { EXPENSES_PAGE_SIZE, type Expense } from "./api";
import { PAYMENT_METHODS } from "./payment-methods";
import { useExpenses } from "./use-expenses";

const NO_DESCRIPTION_LABEL = "Sin descripción";

function toLedgerRow(expense: Expense) {
  const method = PAYMENT_METHODS[expense.paymentMethod];

  return {
    id: expense.id,
    icon: method.icon,
    title: expense.description || NO_DESCRIPTION_LABEL,
    meta: [formatShortDate(expense.date), method.label],
    tag: expense.categoryName,
    tagColor: getCategoryTint(expense.categoryId),
    amount: formatMoney(expense.amount, "-"),
    tone: "negative" as const,
  };
}

export function ExpenseLedger() {
  const [page, setPage] = useState(1);
  const { data, isPending, isError, refetch } = useExpenses(page);

  if (isPending) {
    return (
      <Card className="overflow-hidden">
        <LedgerSkeleton rows={EXPENSES_PAGE_SIZE} />
      </Card>
    );
  }

  if (isError) {
    return (
      <Card>
        <ErrorState what="tus gastos" onRetry={() => void refetch()} />
      </Card>
    );
  }

  if (data.totalCount === 0) {
    return (
      <Card>
        <EmptyState
          icon={Receipt}
          title="Todavía no registras gastos"
          description="Anota tu primer gasto para empezar a ver en qué se va tu dinero."
        />
      </Card>
    );
  }

  return (
    <Card className="overflow-hidden">
      <Ledger tagHeading="Categoría" rows={data.items.map(toLedgerRow)} />
      <Pager
        page={data.page}
        pageSize={EXPENSES_PAGE_SIZE}
        totalCount={data.totalCount}
        totalPages={data.totalPages}
        onPageChange={setPage}
      />
    </Card>
  );
}
