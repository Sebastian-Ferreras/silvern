import { ArrowLeftRight, Banknote, CreditCard, type LucideIcon } from "lucide-react";

import type { components } from "@/lib/api/schema";

export type PaymentMethod = components["schemas"]["PaymentMethod"];

export const PAYMENT_METHODS: Record<PaymentMethod, { label: string; icon: LucideIcon }> = {
  Card: { label: "Tarjeta", icon: CreditCard },
  Cash: { label: "Efectivo", icon: Banknote },
  Transfer: { label: "Transferencia", icon: ArrowLeftRight },
};
