import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";

import { KPI_CARD_CLASS, KPI_GRID_CLASS } from "./kpi-card";

const KPI_COUNT = 3;

export function DashboardSkeleton() {
  return (
    <div className={KPI_GRID_CLASS} aria-busy="true">
      {Array.from({ length: KPI_COUNT }, (_, index) => (
        <Card key={index} className={KPI_CARD_CLASS}>
          <Skeleton className="h-3 w-2/5" />
          <Skeleton className="h-7 w-[70%]" />
          <Skeleton className="h-2.5 w-1/2" />
        </Card>
      ))}
    </div>
  );
}
