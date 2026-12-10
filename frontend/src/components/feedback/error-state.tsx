import { RefreshCw, WifiOff } from "lucide-react";

import { EmptyState } from "@/components/feedback/empty-state";
import { Button } from "@/components/ui/button";

type ErrorStateProps = {
  what: string;
  onRetry: () => void;
};

export function ErrorState({ what, onRetry }: ErrorStateProps) {
  return (
    <EmptyState
      icon={WifiOff}
      tone="negative"
      title={`No pudimos cargar ${what}`}
      description="No pudimos conectar con el servidor. Revisa tu conexión e inténtalo de nuevo."
      actions={
        <Button variant="outline" onClick={onRetry}>
          <RefreshCw data-icon="inline-start" />
          Reintentar
        </Button>
      }
    />
  );
}
