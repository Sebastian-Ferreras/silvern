import type { Metadata } from "next";
import { WelcomeView } from "@/features/welcome/welcome-view";
import { GuestGuard } from "@/lib/auth/guest-guard";

export const metadata: Metadata = { title: "Presentación" };

export default function WelcomePage() {
  return (
    <GuestGuard>
      <WelcomeView />
    </GuestGuard>
  );
}
