"use client";

import Image from "next/image";

import { Sheet, SheetContent, SheetDescription, SheetTitle, SheetTrigger } from "@/components/ui/sheet";
import { useSession } from "@/lib/auth/session-provider";
import { SidebarAccount } from "./app-sidebar";
import { UserAvatar } from "./user-avatar";

// El mockup solo muestra el avatar y desde el se llega al tema y al cierre de sesion
export function MobileHeader() {
  const { session } = useSession();

  return (
    <header className="sticky top-0 z-10 flex h-14 items-center justify-between bg-sidebar px-4 text-white min-[761px]:hidden">
      <Image
        src="/brand/logo-horizontal-dark-bg.svg"
        alt="Silvern"
        width={79}
        height={26}
        priority
        className="h-[26px] w-auto"
      />
      <Sheet>
        <SheetTrigger aria-label="Abrir menú de la cuenta" className="rounded-full">
          <UserAvatar name={session?.user.name ?? ""} className="size-[30px] text-[11.5px]" />
        </SheetTrigger>
        <SheetContent side="right" showCloseButton={false} className="w-[280px] gap-0 border-sidebar-border bg-sidebar p-0">
          <SheetTitle className="sr-only">Cuenta</SheetTitle>
          <SheetDescription className="sr-only">Tema y cierre de sesión</SheetDescription>
          <div className="flex h-full flex-col bg-sidebar px-3.5 py-5 text-sidebar-foreground">
            <SidebarAccount />
          </div>
        </SheetContent>
      </Sheet>
    </header>
  );
}
