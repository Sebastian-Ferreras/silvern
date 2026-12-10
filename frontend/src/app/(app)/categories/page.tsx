import { PageHeader } from "@/components/layout/page-header";
import { CategoryGrid } from "@/features/categories/category-grid";
import { CategoryRules } from "@/features/categories/category-rules";

export default function CategoriesPage() {
  return (
    <>
      <PageHeader title="Categorías" />
      <CategoryRules />
      <CategoryGrid />
    </>
  );
}
