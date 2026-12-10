import type { Metadata } from "next";
import { Suspense } from "react";

import { PageHeader } from "@/components/layout/page-header";
import { DashboardView } from "@/features/dashboard/dashboard-view";

export const metadata: Metadata = { title: "Panel" };

export default function Home() {
  return (
    <>
      <PageHeader title="Resumen del mes" />
      {/* useSearchParams exige un limite de Suspense en las paginas estaticas */}
      <Suspense>
        <DashboardView />
      </Suspense>
    </>
  );
}
