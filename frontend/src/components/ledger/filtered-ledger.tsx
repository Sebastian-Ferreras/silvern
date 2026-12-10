"use client";

import { CalendarX, SearchX, X } from "lucide-react";
import type { ReactNode } from "react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

import { Ledger, type LedgerRowData } from "./ledger";
import { LedgerSkeleton } from "./ledger-skeleton";
import { Pager } from "./pager";

type LedgerPage<T> = {
  items: T[];
  page: number;
  totalCount: number;
  totalPages: number;
};

type FilteredLedgerProps<T> = {
  filterBar: ReactNode;
  data: LedgerPage<T> | undefined;
  isPending: boolean;
  isError: boolean;
  hasInvalidRange: boolean;
  activeCount: number;
  pageSize: number;
  tagHeading: string;
  toRow: (item: T) => LedgerRowData;
  errorWhat: string;
  // Sin registros y sin filtros la tarjeta no lleva barra y el estado vacio invita a registrar el primero
  emptyState: ReactNode;
  noResults: { title: string; description: string };
  onRetry: () => void;
  onClear: () => void;
  onPageChange: (page: number) => void;
};

export function FilteredLedger<T>({
  filterBar,
  data,
  isPending,
  isError,
  hasInvalidRange,
  activeCount,
  pageSize,
  tagHeading,
  toRow,
  errorWhat,
  emptyState,
  noResults,
  onRetry,
  onClear,
  onPageChange,
}: FilteredLedgerProps<T>) {
  if (!hasInvalidRange && !isPending && !isError && data?.totalCount === 0 && activeCount === 0) {
    return <Card>{emptyState}</Card>;
  }

  return (
    <Card className="overflow-hidden">
      {filterBar}
      {hasInvalidRange ? (
        <EmptyState
          icon={CalendarX}
          tone="neutral"
          title="Revisa el rango de fechas"
          description="La fecha inicial no puede ser posterior a la fecha final."
        />
      ) : isPending ? (
        <LedgerSkeleton rows={pageSize} />
      ) : isError || !data ? (
        <ErrorState what={errorWhat} onRetry={onRetry} />
      ) : data.totalCount === 0 ? (
        <EmptyState
          icon={SearchX}
          tone="neutral"
          title={noResults.title}
          description={noResults.description}
          actions={
            <Button variant="outline" onClick={onClear}>
              <X data-icon="inline-start" />
              Limpiar filtros
            </Button>
          }
        />
      ) : (
        <>
          <Ledger tagHeading={tagHeading} rows={data.items.map(toRow)} />
          <Pager
            page={data.page}
            pageSize={pageSize}
            totalCount={data.totalCount}
            totalPages={data.totalPages}
            onPageChange={onPageChange}
          />
        </>
      )}
    </Card>
  );
}
