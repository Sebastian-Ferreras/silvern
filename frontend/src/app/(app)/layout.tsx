import type { ReactNode } from "react";

import { AppSidebar } from "@/components/layout/app-sidebar";
import { MobileHeader } from "@/components/layout/mobile-header";
import { MobileTabBar } from "@/components/layout/mobile-tab-bar";
import { PageFooter } from "@/components/layout/page-footer";
import { Toaster } from "@/components/ui/sonner";
import { SessionGuard } from "@/lib/auth/session-guard";
import { QueryProvider } from "@/lib/query/query-provider";

export default function AppLayout({ children }: { children: ReactNode }) {
  return (
    <SessionGuard>
      <QueryProvider>
        <div className="grid min-h-screen grid-cols-1 pb-[72px] min-[761px]:grid-cols-[248px_1fr] min-[761px]:pb-0">
          <AppSidebar />
          <div className="flex min-w-0 flex-col">
            <MobileHeader />
            <main className="mx-auto grid w-full max-w-[1240px] flex-1 content-start gap-4 px-4 py-6 min-[761px]:gap-5 min-[761px]:px-[clamp(32px,4.5vw,72px)] min-[761px]:pt-[101px] min-[761px]:pb-12">
              {children}
            </main>
            <PageFooter />
          </div>
          <MobileTabBar />
        </div>
        <Toaster />
      </QueryProvider>
    </SessionGuard>
  );
}
