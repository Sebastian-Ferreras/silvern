import { WelcomeView } from "@/features/welcome/welcome-view";
import { GuestGuard } from "@/lib/auth/guest-guard";

export default function WelcomePage() {
  return (
    <GuestGuard>
      <WelcomeView />
    </GuestGuard>
  );
}
