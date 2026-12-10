import { PageHeader } from "@/components/layout/page-header";
import { CategoryGrid } from "@/features/categories/category-grid";
import { CategoryRules } from "@/features/categories/category-rules";
import { NewCategoryButton } from "@/features/categories/new-category-button";

export default function CategoriesPage() {
  return (
    <>
      <PageHeader title="Categorías" actions={<NewCategoryButton collapseOnMobile />} />
      <CategoryRules />
      <CategoryGrid />
    </>
  );
}
