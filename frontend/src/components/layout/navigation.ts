import { LayoutDashboard, Receipt, Tag, Target, Wallet, type LucideIcon } from "lucide-react";

export type NavItem = { href: string; label: string; icon: LucideIcon };
export type NavGroup = { label: string; items: NavItem[] };

const HOME_PATH = "/";

export const NAV_GROUPS: NavGroup[] = [
  { label: "General", items: [{ href: HOME_PATH, label: "Panel", icon: LayoutDashboard }] },
  {
    label: "Movimientos",
    items: [
      { href: "/expenses", label: "Gastos", icon: Receipt },
      { href: "/incomes", label: "Ingresos", icon: Wallet },
    ],
  },
  {
    label: "Organización",
    items: [
      { href: "/categories", label: "Categorías", icon: Tag },
      { href: "/budgets", label: "Presupuestos", icon: Target },
    ],
  },
];

export const NAV_ITEMS: NavItem[] = NAV_GROUPS.flatMap((group) => group.items);

export function isActivePath(pathname: string, href: string): boolean {
  return href === HOME_PATH ? pathname === HOME_PATH : pathname.startsWith(href);
}
