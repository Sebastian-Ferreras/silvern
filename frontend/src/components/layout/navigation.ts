import { LayoutDashboard, Receipt, Tag, Target, Wallet, type LucideIcon } from "lucide-react";

import { BUDGETS_PATH, CATEGORIES_PATH, EXPENSES_PATH, HOME_PATH, INCOMES_PATH } from "@/lib/routes";

export type NavItem = { href: string; label: string; icon: LucideIcon };
export type NavGroup = { label: string; items: NavItem[] };

export const NAV_GROUPS: NavGroup[] = [
  { label: "General", items: [{ href: HOME_PATH, label: "Panel", icon: LayoutDashboard }] },
  {
    label: "Movimientos",
    items: [
      { href: EXPENSES_PATH, label: "Gastos", icon: Receipt },
      { href: INCOMES_PATH, label: "Ingresos", icon: Wallet },
    ],
  },
  {
    label: "Organización",
    items: [
      { href: CATEGORIES_PATH, label: "Categorías", icon: Tag },
      { href: BUDGETS_PATH, label: "Presupuestos", icon: Target },
    ],
  },
];

export const NAV_ITEMS: NavItem[] = NAV_GROUPS.flatMap((group) => group.items);

export function isActivePath(pathname: string, href: string): boolean {
  return href === HOME_PATH ? pathname === HOME_PATH : pathname.startsWith(href);
}
