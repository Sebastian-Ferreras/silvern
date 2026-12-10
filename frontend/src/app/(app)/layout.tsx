import type { ReactNode } from "react";

import { AppSidebar } from "@/components/layout/app-sidebar";
import { MobileHeader } from "@/components/layout/mobile-header";

export default function AppLayout({ children }: { children: ReactNode }) {
  return (
    <div className="grid min-h-screen grid-cols-1 min-[761px]:grid-cols-[248px_1fr]">
      <AppSidebar />
      <div className="flex min-w-0 flex-col">
        <MobileHeader />
        {children}
      </div>
    </div>
  );
}
