"use client";

import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useSyncExternalStore,
  type ReactNode,
} from "react";

import {
  parseSession,
  readRawSession,
  saveSession,
  subscribeToSession,
  type Session,
} from "./session-storage";

type SessionContextValue = {
  session: Session | null;
  isReady: boolean;
  setSession: (session: Session) => void;
};

const SessionContext = createContext<SessionContextValue | null>(null);

const SERVER_SNAPSHOT = null;

function subscribeToReady() {
  return () => {};
}

export function SessionProvider({ children }: { children: ReactNode }) {
  const raw = useSyncExternalStore(subscribeToSession, readRawSession, () => SERVER_SNAPSHOT);
  // En el servidor y en la hidratacion no hay localStorage, asi que la sesion aun no se conoce
  const isReady = useSyncExternalStore(subscribeToReady, () => true, () => false);
  const session = useMemo(() => parseSession(raw), [raw]);
  const setSession = useCallback((next: Session) => saveSession(next), []);

  const value = useMemo(() => ({ session, isReady, setSession }), [session, isReady, setSession]);

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}

export function useSession(): SessionContextValue {
  const context = useContext(SessionContext);
  if (context === null) throw new Error("useSession requiere un SessionProvider");
  return context;
}
