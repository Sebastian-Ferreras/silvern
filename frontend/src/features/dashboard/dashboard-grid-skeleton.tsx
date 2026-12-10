import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { cn } from "@/lib/utils";

import { BUDGET_BODY_CLASS, BUDGET_RING_CLASS } from "./budget-total-card";
import { DASHBOARD_CARD_CLASS, DASHBOARD_GRID_CLASS, DASHBOARD_SIDE_CLASS } from "./dashboard-card";
import { CATEGORY_LIST_CLASS } from "./category-spending-card";
import { CATEGORY_ROW_CLASS } from "./category-spending-row";

const ROW_COUNT = 5;
const BUDGET_STAT_COUNT = 3;
const LABEL_BASE_WIDTH = 30;
const LABEL_WIDTH_STEP = 6;
const FADE_STEP = 0.12;

export function DashboardGridSkeleton() {
  return (
    <div className={DASHBOARD_GRID_CLASS} aria-busy="true">
      <Card className={DASHBOARD_CARD_CLASS}>
        <Skeleton className="h-3 w-[30%]" />
        <Skeleton className="mt-2.5 h-6 w-[45%]" />
        <Skeleton className="mt-5 mb-2 h-2.5 rounded-full" />
        <div className={CATEGORY_LIST_CLASS}>
          {Array.from({ length: ROW_COUNT }, (_, index) => {
            const step = index + 1;
            return (
              <div key={index} className={CATEGORY_ROW_CLASS}>
                <Skeleton className="size-2.5 rounded-full" />
                <div>
                  <Skeleton className="h-3" style={{ width: `${LABEL_BASE_WIDTH + step * LABEL_WIDTH_STEP}%` }} />
                  <Skeleton className="mt-2.5 h-1.5 rounded-full" style={{ opacity: 1 - step * FADE_STEP }} />
                </div>
                <Skeleton className="h-3 w-9 justify-self-end" />
              </div>
            );
          })}
        </div>
      </Card>
      <div className={DASHBOARD_SIDE_CLASS}>
        <Card className={DASHBOARD_CARD_CLASS}>
          <Skeleton className="h-3 w-[45%]" />
          <div className={BUDGET_BODY_CLASS}>
            <Skeleton className={cn(BUDGET_RING_CLASS, "flex-none rounded-full")} />
            <div className="grid flex-1 gap-3">
              {Array.from({ length: BUDGET_STAT_COUNT }, (_, index) => (
                <Skeleton key={index} className="h-3" />
              ))}
            </div>
          </div>
        </Card>
      </div>
    </div>
  );
}
