"use client";

import { Menu } from "lucide-react";
import Image from "next/image";
import { useState } from "react";

import { Sheet, SheetContent, SheetDescription, SheetTitle, SheetTrigger } from "@/components/ui/sheet";

import { SidebarContent } from "./app-sidebar";

export function MobileHeader() {
  const [open, setOpen] = useState(false);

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
      <Sheet open={open} onOpenChange={setOpen}>
        <SheetTrigger
          aria-label="Abrir menú"
          className="grid size-9 place-items-center rounded-md hover:bg-sidebar-accent"
        >
          <Menu aria-hidden className="size-5" />
        </SheetTrigger>
        <SheetContent side="right" showCloseButton={false} className="w-[280px] gap-0 border-sidebar-border bg-sidebar p-0">
          <SheetTitle className="sr-only">Menú</SheetTitle>
          <SheetDescription className="sr-only">Navegación principal</SheetDescription>
          <SidebarContent onNavigate={() => setOpen(false)} />
        </SheetContent>
      </Sheet>
    </header>
  );
}
