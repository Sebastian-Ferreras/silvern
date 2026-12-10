"use client";

import { Tag } from "lucide-react";

import { EmptyState } from "@/components/feedback/empty-state";
import { ErrorState } from "@/components/feedback/error-state";
import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";

import { CategoryTile } from "./category-tile";
import { NewCategoryButton } from "./new-category-button";
import { NewCategoryTile } from "./new-category-tile";
import { useAllCategories } from "./use-all-categories";
import { useCategoryStats } from "./use-category-stats";

const SKELETON_TILES = 6;
const GRID_CLASS = "grid grid-cols-2 gap-2.5 min-[761px]:grid-cols-[repeat(auto-fill,minmax(230px,1fr))] min-[761px]:gap-4";

export function CategoryGrid() {
  const { data, isPending, isError, refetch } = useAllCategories();
  const stats = useCategoryStats(data ?? []);

  if (isPending) {
    return (
      <div className={GRID_CLASS} aria-busy="true">
        {Array.from({ length: SKELETON_TILES }, (_, index) => (
          <Card key={index} padded style={{ opacity: 1 - (index + 1) * 0.1 }} className="grid content-start gap-1.5">
            <Skeleton className="size-10 rounded-xl" />
            <Skeleton className="mt-1.5 h-3.5" style={{ width: `${45 + index * 5}%` }} />
          </Card>
        ))}
      </div>
    );
  }

  if (isError) {
    return (
      <Card>
        <ErrorState what="tus categorías" onRetry={() => void refetch()} />
      </Card>
    );
  }

  if (data.length === 0) {
    return (
      <Card>
        <EmptyState
          icon={Tag}
          title="Crea tu primera categoría"
          description="Necesitas al menos una categoría para registrar gastos y definir presupuestos."
          actions={<NewCategoryButton />}
        />
      </Card>
    );
  }

  return (
    <div className={GRID_CLASS}>
      {data.map((category) => (
        <CategoryTile key={category.id} category={category} stats={stats.get(category.id) ?? { status: "pending" }} />
      ))}
      <NewCategoryTile />
    </div>
  );
}
