import { Skeleton } from "@/components/ui/skeleton";
import { cn } from "@/lib/utils";

import { LEDGER_ROW_CLASS } from "./ledger-grid";

export function LedgerSkeleton({ rows }: { rows: number }) {
  return (
    <div aria-busy="true">
      <div className={cn(LEDGER_ROW_CLASS, "hidden h-10 border-b min-[761px]:grid")}>
        <Skeleton className="col-span-2 h-2.5 w-20" />
        <Skeleton className="h-2.5 w-16" />
        <Skeleton className="ml-auto h-2.5 w-11" />
      </div>
      {Array.from({ length: rows }, (_, index) => (
        <div
          key={index}
          style={{ opacity: 1 - index * 0.07 }}
          className={cn(LEDGER_ROW_CLASS, "h-[66px] border-b border-dashed last:border-b-0")}
        >
          <Skeleton className="size-[38px] rounded-[10px]" />
          <div className="grid min-w-0 gap-[7px]">
            <Skeleton className="h-3" style={{ width: `${40 + (index % 3) * 12}%` }} />
            <Skeleton className="h-2.5 w-[28%]" />
          </div>
          <Skeleton className="hidden h-6 w-[110px] rounded-full min-[761px]:block" />
          <Skeleton className="ml-auto h-3 w-[84px]" />
        </div>
      ))}
    </div>
  );
}
