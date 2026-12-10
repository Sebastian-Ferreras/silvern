import { SearchX } from "lucide-react";

import { MessageDialog } from "@/components/feedback/message-dialog";
import { Button } from "@/components/ui/button";
import { DialogClose } from "@/components/ui/dialog";

type NotFoundDialogProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  title: string;
  description: string;
};

export function NotFoundDialog({ open, onOpenChange, title, description }: NotFoundDialogProps) {
  return (
    <MessageDialog open={open} onOpenChange={onOpenChange} icon={SearchX} tone="warning" title={title} description={description}>
      <DialogClose render={<Button type="button" />}>Entendido</DialogClose>
    </MessageDialog>
  );
}
