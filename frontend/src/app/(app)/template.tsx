import type { ReactNode } from "react";

import { PAGE_ENTER_CLASS } from "@/components/layout/page-enter-class";
import { cn } from "@/lib/utils";

// Next vuelve a montar el template en cada cambio de ruta y eso dispara la animacion de entrada
export default function AppTemplate({ children }: { children: ReactNode }) {
  return <div className={cn("grid content-start gap-4 min-[761px]:gap-5", PAGE_ENTER_CLASS)}>{children}</div>;
}
