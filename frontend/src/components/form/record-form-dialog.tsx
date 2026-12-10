"use client";

import { Fragment, useState, type ReactElement, type ReactNode } from "react";

import { Dialog, DialogTrigger } from "@/components/ui/dialog";
import { toIsoDate } from "@/lib/format";

export type RecordFormSession = {
  today: string;
  onSaved: () => void;
  onNotFound: () => void;
};

type RecordFormDialogProps = {
  trigger: ReactElement;
  onNotFound?: () => void;
  renderForm: (session: RecordFormSession) => ReactNode;
};

export function RecordFormDialog({ trigger, onNotFound, renderForm }: RecordFormDialogProps) {
  const [open, setOpen] = useState(false);
  // Cada apertura monta un formulario nuevo para que no conserve lo escrito antes
  // La fecha de hoy se toma al abrir porque new Date() no puede evaluarse durante el prerender
  const [session, setSession] = useState<{ key: number; today: string } | null>(null);

  function handleOpenChange(next: boolean) {
    if (next) setSession((current) => ({ key: (current?.key ?? 0) + 1, today: toIsoDate(new Date()) }));
    setOpen(next);
  }

  return (
    <Dialog open={open} onOpenChange={handleOpenChange}>
      <DialogTrigger render={trigger} />
      {session && (
        <Fragment key={session.key}>
          {renderForm({
            today: session.today,
            onSaved: () => setOpen(false),
            onNotFound: () => {
              setOpen(false);
              onNotFound?.();
            },
          })}
        </Fragment>
      )}
    </Dialog>
  );
}
