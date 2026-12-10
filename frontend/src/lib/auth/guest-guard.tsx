"use client";

import { useRouter } from "next/navigation";
import { useEffect, type ReactNode } from "react";

import { HOME_PATH } from "@/lib/routes";

import { useSession } from "./session-provider";

export function GuestGuard({ children }: { children: ReactNode }) {
  const router = useRouter();
  const { session, isReady } = useSession();

  useEffect(() => {
    if (isReady && session !== null) router.replace(HOME_PATH);
  }, [isReady, session, router]);

  if (isReady && session !== null) return null;

  return <>{children}</>;
}
