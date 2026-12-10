"use client";

import { useRouter } from "next/navigation";
import { useEffect, type ReactNode } from "react";

import { useSession } from "./session-provider";

export function SessionGuard({ children }: { children: ReactNode }) {
  const router = useRouter();
  const { session, isReady } = useSession();

  useEffect(() => {
    if (isReady && session === null) router.replace("/login");
  }, [isReady, session, router]);

  // Antes de conocer la sesion se pinta la estructura estatica, porque Next 16 exige que el segmento se renderice en el servidor
  if (isReady && session === null) return null;

  return <>{children}</>;
}
