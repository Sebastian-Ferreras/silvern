import { CalendarDays, ChevronLeft, ChevronRight } from "lucide-react";

import { Button } from "@/components/ui/button";

type MonthPickerProps = {
  label: string;
  onPrevious: () => void;
  onNext: () => void;
  canGoPrevious?: boolean;
  canGoNext?: boolean;
};

export function MonthPicker({ label, onPrevious, onNext, canGoPrevious = true, canGoNext = true }: MonthPickerProps) {
  return (
    <div className="flex h-[38px] w-full items-center justify-between gap-0.5 rounded-md border border-input bg-card px-1 min-[761px]:inline-flex min-[761px]:w-auto">
      <Button
        variant="ghost"
        size="icon"
        className="size-[30px] text-muted-foreground"
        aria-label="Mes anterior"
        disabled={!canGoPrevious}
        onClick={onPrevious}
      >
        <ChevronLeft />
      </Button>
      <span className="flex flex-1 items-center justify-center gap-2 px-2 font-medium min-[761px]:min-w-[150px]" aria-live="polite">
        <CalendarDays aria-hidden className="size-4 text-muted-foreground" />
        {label}
      </span>
      <Button
        variant="ghost"
        size="icon"
        className="size-[30px] text-muted-foreground"
        aria-label="Mes siguiente"
        disabled={!canGoNext}
        onClick={onNext}
      >
        <ChevronRight />
      </Button>
    </div>
  );
}
