const CATEGORY_TINTS = ["#2563EB", "#10B981", "#F59E0B", "#8B5CF6", "#14B8A6", "#EC4899", "#64748B"] as const;

export function getCategoryTint(categoryId: number): string {
  return CATEGORY_TINTS[categoryId % CATEGORY_TINTS.length];
}
