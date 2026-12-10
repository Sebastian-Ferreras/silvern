export type SessionUser = {
  id: number;
  name: string;
  email: string;
};

export type Session = {
  token: string;
  expiresAt: string;
  user: SessionUser;
};

const STORAGE_KEY = "silvern.session";

const listeners = new Set<() => void>();

function notify() {
  listeners.forEach((listener) => listener());
}

export function readRawSession(): string | null {
  if (typeof window === "undefined") return null;
  return window.localStorage.getItem(STORAGE_KEY);
}

export function parseSession(raw: string | null): Session | null {
  if (raw === null) return null;
  try {
    const value = JSON.parse(raw) as Partial<Session> | null;
    if (!value?.token || !value.expiresAt || !value.user) return null;
    return value as Session;
  } catch {
    return null;
  }
}

export function getStoredSession(): Session | null {
  return parseSession(readRawSession());
}

export function saveSession(session: Session) {
  window.localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
  notify();
}

export function clearSession() {
  window.localStorage.removeItem(STORAGE_KEY);
  notify();
}

export const LOGIN_PATH = "/login";
export const EXPIRED_REASON = "expired";
export const LOGIN_EXPIRED_PATH = `${LOGIN_PATH}?reason=${EXPIRED_REASON}`;

let expiredPending = false;

// La guardia lee la marca al ver la sesion vacia y asi hay una sola navegacion al login
export function expireSession() {
  expiredPending = true;
  clearSession();
}

export function takeLoginPath(): string {
  const path = expiredPending ? LOGIN_EXPIRED_PATH : LOGIN_PATH;
  expiredPending = false;
  return path;
}

// El evento storage solo avisa a las otras ventanas y las propias se notifican a mano
export function subscribeToSession(listener: () => void): () => void {
  listeners.add(listener);
  const onStorage = (event: StorageEvent) => {
    if (event.key === STORAGE_KEY || event.key === null) listener();
  };
  window.addEventListener("storage", onStorage);
  return () => {
    listeners.delete(listener);
    window.removeEventListener("storage", onStorage);
  };
}
