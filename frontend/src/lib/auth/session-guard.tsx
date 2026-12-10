"use client";

import { usePathname, useRouter } from "next/navigation";
import { useEffect, useRef, type ReactNode } from "react";

import { HOME_PATH, WELCOME_PATH } from "@/lib/routes";

import { useSession } from "./session-provider";
import { expireSession, LOGIN_PATH, takeLoginPath } from "./session-storage";

const MAX_TIMER_MS = 2 ** 31 - 1;

export function SessionGuard({ children }: { children: ReactNode }) {
  const router = useRouter();
  const pathname = usePathname();
  const { session, isReady } = useSession();
  const hadSession = useRef(false);

  useEffect(() => {
    if (session !== null) hadSession.current = true;
  }, [session]);

  useEffect(() => {
    if (!isReady || session !== null) return;
    const loginPath = takeLoginPath();
    // La presentacion es solo para quien llega al panel sin sesion y no para quien la cerro o la vio vencer
    const isFirstVisit = !hadSession.current && loginPath === LOGIN_PATH && pathname === HOME_PATH;
    router.replace(isFirstVisit ? WELCOME_PATH : loginPath);
  }, [isReady, session, router, pathname]);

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

  if (isReady && session === null) return null;

  // Next 16 exige renderizar el segmento en el servidor y por eso se oculta en vez de omitirse hasta leer la sesion
  return (
    <div className="contents" hidden={!isReady}>
      {children}
    </div>
  );
}
