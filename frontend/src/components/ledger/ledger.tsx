import type { LucideIcon } from "lucide-react";
import type { CSSProperties, ReactNode } from "react";

import { cn } from "@/lib/utils";

import { LEDGER_ROW_CLASS } from "./ledger-grid";

export type LedgerRowData = {
  id: number;
  icon: LucideIcon;
  title: string;
  meta: string[];
  tag: string;
  tagColor: string;
  amount: string;
  tone: "negative" | "positive";
  actions?: ReactNode;
};

type LedgerProps = {
  tagHeading: string;
  rows: LedgerRowData[];
};

export function Ledger({ tagHeading, rows }: LedgerProps) {
  return (
    <div role="table">
      <div
        role="row"
        className={cn(
          LEDGER_ROW_CLASS,
          "hidden h-10 border-b text-[11.5px] font-semibold tracking-[0.08em] text-muted-foreground uppercase min-[761px]:grid",
        )}
      >
        <span role="columnheader" className="col-span-2">
          Movimiento
        </span>
        <span role="columnheader">{tagHeading}</span>
        <span role="columnheader" className="text-right">
          Monto
        </span>
        <span role="columnheader" className="sr-only">
          Acciones
        </span>
      </div>
      {rows.map((row) => (
        <LedgerRow key={row.id} row={row} />
      ))}
    </div>
  );
}

function LedgerRow({ row }: { row: LedgerRowData }) {
  const Icon = row.icon;
  const toneClass = row.tone === "positive" ? "text-positive" : "text-destructive";

  return (
    <div
      role="row"
      className={cn(
        LEDGER_ROW_CLASS,
        "gap-y-1.5 border-b border-dashed py-3 transition-colors last:border-b-0 hover:bg-muted/55 min-[761px]:h-[66px] min-[761px]:py-0",
      )}
    >
      <span
        role="cell"
        className={cn("row-span-2 grid size-[38px] place-items-center rounded-[10px] border min-[761px]:row-span-1", toneClass)}
      >
        <Icon aria-hidden className="size-[18px]" />
      </span>
      <div role="cell" className="grid min-w-0">
        <div className="truncate font-medium">{row.title}</div>
        <div className="mt-0.5 flex items-center gap-1.5 text-[12.5px] whitespace-nowrap text-muted-foreground">
          {row.meta.map((part, index) => (
            <span key={part} className="flex items-center gap-1.5">
              {index > 0 && <span aria-hidden className="size-[3px] rounded-full bg-current opacity-60" />}
              {part}
            </span>
          ))}
        </div>
      </div>
      <span
        role="cell"
        style={{ "--tag-color": row.tagColor } as CSSProperties}
        className="col-start-2 row-start-2 inline-flex h-[22px] items-center gap-[7px] justify-self-start rounded-full border pr-[11px] pl-[9px] text-xs font-medium whitespace-nowrap min-[761px]:col-auto min-[761px]:row-auto min-[761px]:h-[26px] min-[761px]:text-[12.5px]"
      >
        <i aria-hidden className="size-2 rounded-full bg-(--tag-color)" />
        {row.tag}
      </span>
      <span
        role="cell"
        className={cn(
          "col-start-3 row-start-1 text-right text-[15px] font-semibold tracking-[-0.01em] tabular-nums min-[761px]:col-auto min-[761px]:row-auto",
          toneClass,
        )}
      >
        {row.amount}
      </span>
      {/* El mockup oculta las acciones en movil pero sin ellas no hay forma de editar ni eliminar desde el telefono */}
      <div
        role="cell"
        className="col-start-3 row-start-2 -mr-2 flex justify-end gap-0.5 min-[761px]:col-auto min-[761px]:row-auto min-[761px]:mr-0"
      >
        {row.actions}
      </div>
    </div>
  );
}
