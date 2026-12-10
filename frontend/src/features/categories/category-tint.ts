import { TINTS } from "@/lib/tints";

export function getCategoryTint(categoryId: number): string {
  return TINTS[categoryId % TINTS.length];
}
