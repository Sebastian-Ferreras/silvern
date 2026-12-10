import { ChevronLeft, ChevronRight } from "lucide-react";

import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";

const MAX_PLAIN_PAGES = 7;
const ELLIPSIS = "…";

type PagerProps = {
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  onPageChange: (page: number) => void;
};

type PageItem = number | typeof ELLIPSIS;

function buildPageItems(page: number, totalPages: number): PageItem[] {
  if (totalPages <= MAX_PLAIN_PAGES) return Array.from({ length: totalPages }, (_, index) => index + 1);

  const window = [page - 1, page, page + 1].filter((value) => value > 1 && value < totalPages);
  const items: PageItem[] = [1];
  if (window[0] > 2) items.push(ELLIPSIS);
  items.push(...window);
  if (window[window.length - 1] < totalPages - 1) items.push(ELLIPSIS);
  items.push(totalPages);
  return items;
}

const PAGER_BUTTON_CLASS = "h-8 min-w-8 rounded-full px-2 text-[13px] text-muted-foreground";

export function Pager({ page, pageSize, totalCount, totalPages, onPageChange }: PagerProps) {
  const from = totalCount === 0 ? 0 : (page - 1) * pageSize + 1;
  const to = Math.min(totalCount, page * pageSize);

  return (
    <nav
      aria-label="Paginación"
      className="flex items-center justify-between gap-3 border-t px-3.5 py-3 text-[13px] text-muted-foreground min-[761px]:px-5 min-[761px]:py-3.5"
    >
      <span>
        Mostrando{" "}
        <b className="font-semibold text-foreground tabular-nums">
          {from}–{to}
        </b>{" "}
        de <b className="font-semibold text-foreground tabular-nums">{totalCount}</b>
      </span>
      <div className="flex items-center gap-1">
        <Button
          variant="ghost"
          className={PAGER_BUTTON_CLASS}
          aria-label="Página anterior"
          disabled={page <= 1}
          onClick={() => onPageChange(page - 1)}
        >
          <ChevronLeft />
        </Button>
        {buildPageItems(page, totalPages).map((item, index) =>
          item === ELLIPSIS ? (
            <span key={`gap-${index}`} aria-hidden className="hidden px-1 min-[761px]:inline">
              {ELLIPSIS}
            </span>
          ) : (
            <Button
              key={item}
              variant="ghost"
              aria-label={`Página ${item}`}
              aria-current={item === page ? "page" : undefined}
              onClick={() => onPageChange(item)}
              className={cn(
                PAGER_BUTTON_CLASS,
                item === page ? "bg-primary text-primary-foreground hover:bg-primary/90 hover:text-primary-foreground" : "hidden min-[761px]:inline-flex",
              )}
            >
              {item}
            </Button>
          ),
        )}
        <Button
          variant="ghost"
          className={PAGER_BUTTON_CLASS}
          aria-label="Página siguiente"
          disabled={page >= totalPages}
          onClick={() => onPageChange(page + 1)}
        >
          <ChevronRight />
        </Button>
      </div>
    </nav>
  );
}
