import type { ReactNode } from "react";

import { PAGE_ENTER_CLASS } from "@/components/layout/page-enter";

// Next vuelve a montar el template al pasar entre login y registro y eso dispara la animacion de entrada
export default function AuthTemplate({ children }: { children: ReactNode }) {
  return <div className={PAGE_ENTER_CLASS}>{children}</div>;
}
