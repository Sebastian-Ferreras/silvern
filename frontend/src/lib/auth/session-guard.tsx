"use client";

import { useRouter } from "next/navigation";
import { useEffect, type ReactNode } from "react";

import { useSession } from "./session-provider";
import { expireSession, takeLoginPath } from "./session-storage";

const MAX_TIMER_MS = 2 ** 31 - 1;

export function SessionGuard({ children }: { children: ReactNode }) {
  const router = useRouter();
  const { session, isReady } = useSession();

  useEffect(() => {
    if (isReady && session === null) router.replace(takeLoginPath());
  }, [isReady, session, router]);

  useEffect(() => {
    if (session === null) return;
    // setTimeout admite como maximo 2^31-1 ms y un valor mayor se dispara de inmediato
    const remaining = new Date(session.expiresAt).getTime() - Date.now();
    if (remaining <= 0 || Number.isNaN(remaining)) {
      expireSession();
      return;
    }
    const timer = window.setTimeout(expireSession, Math.min(remaining, MAX_TIMER_MS));
    return () => window.clearTimeout(timer);
  }, [session]);

  // Antes de conocer la sesion se pinta la estructura estatica, porque Next 16 exige que el segmento se renderice en el servidor
  if (isReady && session === null) return null;

  return <>{children}</>;
}
