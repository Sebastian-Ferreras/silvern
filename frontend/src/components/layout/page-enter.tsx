import type { ReactNode } from "react";

import { PAGE_ENTER_CLASS } from "./page-enter-class";

export function PageEnter({ children }: { children: ReactNode }) {
  return <div className={PAGE_ENTER_CLASS}>{children}</div>;
}
