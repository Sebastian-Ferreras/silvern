"use client";

import { usePathname, useRouter, useSearchParams } from "next/navigation";

import { formatMonthYear } from "@/lib/format";
import { useCurrentMonth, type YearMonth } from "@/lib/use-current-month";

export const MIN_BUDGET_YEAR = 2000;
export const MAX_BUDGET_YEAR = 2100;

const FIRST_MONTH = 1;
const LAST_MONTH = 12;

function readInteger(value: string | null): number | null {
  return value !== null && /^\d+$/.test(value) ? Number(value) : null;
}

function readMonth(params: Pick<URLSearchParams, "get">): YearMonth | null {
  const year = readInteger(params.get("year"));
  const month = readInteger(params.get("month"));
  if (year === null || month === null) return null;
  if (year < MIN_BUDGET_YEAR || year > MAX_BUDGET_YEAR || month < FIRST_MONTH || month > LAST_MONTH) return null;
  return { year, month };
}

function shiftMonth({ year, month }: YearMonth, offset: number): YearMonth {
  const date = new Date(year, month - 1 + offset, 1);
  return { year: date.getFullYear(), month: date.getMonth() + 1 };
}

export function useBudgetMonth() {
  const params = useSearchParams();
  const router = useRouter();
  const pathname = usePathname();
  const currentMonth = useCurrentMonth();
  const period = readMonth(params) ?? currentMonth;

  function goTo(offset: number) {
    if (!period) return;
    const next = shiftMonth(period, offset);
    router.replace(`${pathname}?year=${next.year}&month=${next.month}`, { scroll: false });
  }

  return {
    period,
    label: period ? formatMonthYear(new Date(period.year, period.month - 1, 1)) : "",
    canGoPrevious: period !== null && shiftMonth(period, -1).year >= MIN_BUDGET_YEAR,
    canGoNext: period !== null && shiftMonth(period, 1).year <= MAX_BUDGET_YEAR,
    goToPrevious: () => goTo(-1),
    goToNext: () => goTo(1),
  };
}
