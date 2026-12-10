"use client";

import { Moon, Sun } from "lucide-react";

import { cn } from "@/lib/utils";
import { useToggleTheme } from "./use-toggle-theme";

// La etiqueta y el icono cambian con la clase dark para no depender de montar en el cliente
export function ThemeIconButton({ className }: { className?: string }) {
  const toggleTheme = useToggleTheme();

  return (
    <button
      type="button"
      onClick={toggleTheme}
      className={cn(
        "grid size-[34px] place-items-center rounded-md border border-input bg-card text-muted-foreground transition-colors hover:bg-secondary",
        className,
      )}
    >
      <Moon aria-hidden className="size-4 dark:hidden" />
      <Sun aria-hidden className="hidden size-4 dark:block" />
      <span className="sr-only dark:hidden">Cambiar a tema oscuro</span>
      <span className="sr-only hidden dark:inline">Cambiar a tema claro</span>
    </button>
  );
}
