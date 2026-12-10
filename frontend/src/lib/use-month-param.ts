"use client";

import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { useEffect, useRef } from "react";

import { formatMonthYear } from "@/lib/format";
import { getMonthHref } from "@/lib/routes";
import { useCurrentMonth, type YearMonth } from "@/lib/use-current-month";

export const MIN_PERIOD_YEAR = 2000;
export const MAX_PERIOD_YEAR = 2100;

const FIRST_MONTH = 1;
const LAST_MONTH = 12;

function readInteger(value: string | null): number | null {
  return value !== null && /^\d+$/.test(value) ? Number(value) : null;
}

function readMonth(params: Pick<URLSearchParams, "get">): YearMonth | null {
  const year = readInteger(params.get("year"));
  const month = readInteger(params.get("month"));
  if (year === null || month === null) return null;
  if (year < MIN_PERIOD_YEAR || year > MAX_PERIOD_YEAR || month < FIRST_MONTH || month > LAST_MONTH) return null;
  return { year, month };
}

function shiftMonth({ year, month }: YearMonth, offset: number): YearMonth {
  const date = new Date(year, month - 1 + offset, 1);
  return { year: date.getFullYear(), month: date.getMonth() + 1 };
}

export function useMonthParam() {
  const params = useSearchParams();
  const router = useRouter();
  const pathname = usePathname();
  const currentMonth = useCurrentMonth();
  const period = readMonth(params) ?? currentMonth;

  // La URL tarda en reflejar un cambio, y dos clics seguidos partirian del mismo mes y perderian el primero
  const latestPeriod = useRef(period);
  useEffect(() => {
    latestPeriod.current = period;
  }, [period]);

  function goTo(offset: number) {
    if (!latestPeriod.current) return;
    const next = shiftMonth(latestPeriod.current, offset);
    latestPeriod.current = next;
    router.replace(getMonthHref(pathname, next), { scroll: false });
  }

  return {
    period,
    label: period ? formatMonthYear(new Date(period.year, period.month - 1, 1)) : "",
    canGoPrevious: period !== null && shiftMonth(period, -1).year >= MIN_PERIOD_YEAR,
    canGoNext: period !== null && shiftMonth(period, 1).year <= MAX_PERIOD_YEAR,
    goToPrevious: () => goTo(-1),
    goToNext: () => goTo(1),
  };
}
