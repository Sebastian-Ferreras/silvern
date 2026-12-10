"use client";

import { Moon, Sun } from "lucide-react";

import { cn } from "@/lib/utils";
import { useToggleTheme } from "./use-toggle-theme";

// La etiqueta y el icono cambian con la clase dark para no depender de montar en el cliente
export function ThemeToggle({ className }: { className?: string }) {
  const toggleTheme = useToggleTheme();

  return (
    <button
      type="button"
      onClick={toggleTheme}
      className={cn(
        "flex h-[38px] w-full items-center gap-[11px] rounded-lg px-3 text-left text-sm font-medium hover:bg-sidebar-accent",
        className,
      )}
    >
      <Moon aria-hidden className="size-[18px] opacity-80 dark:hidden" />
      <Sun aria-hidden className="hidden size-[18px] opacity-80 dark:block" />
      <span className="dark:hidden">Tema oscuro</span>
      <span className="hidden dark:inline">Tema claro</span>
    </button>
  );
}
