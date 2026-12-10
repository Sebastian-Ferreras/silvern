"use client";

import { LayoutDashboard, LogOut, type LucideIcon } from "lucide-react";
import Image from "next/image";
import Link from "next/link";
import { usePathname } from "next/navigation";

import { ThemeToggle } from "@/components/theme/theme-toggle";
import { useSession } from "@/lib/auth/session-provider";
import { cn } from "@/lib/utils";

type NavItem = { href: string; label: string; icon: LucideIcon };
type NavGroup = { label: string; items: NavItem[] };

const NAV_GROUPS: NavGroup[] = [
  { label: "General", items: [{ href: "/", label: "Panel", icon: LayoutDashboard }] },
];

function getInitials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0].toUpperCase())
    .join("");
}

export function SidebarContent({ onNavigate }: { onNavigate?: () => void }) {
  const pathname = usePathname();
  const { session, logout } = useSession();
  const user = session?.user;

  return (
    <div className="flex h-full flex-col bg-sidebar px-3.5 py-5 text-sidebar-foreground">
      <div className="px-2.5 pt-1.5 pb-[26px]">
        <Image
          src="/brand/logo-horizontal-dark-bg.svg"
          alt="Silvern"
          width={122}
          height={40}
          priority
          className="h-10 w-auto"
        />
      </div>

      <nav className="grid gap-0.5">
        {NAV_GROUPS.map((group) => (
          <div key={group.label} className="grid gap-0.5">
            <div className="px-3 pt-3.5 pb-1.5 text-[11px] font-medium tracking-[0.08em] text-sidebar-muted uppercase">
              {group.label}
            </div>
            {group.items.map((item) => {
              const isActive = item.href === "/" ? pathname === "/" : pathname.startsWith(item.href);
              return (
                <Link
                  key={item.href}
                  href={item.href}
                  onClick={onNavigate}
                  aria-current={isActive ? "page" : undefined}
                  className={cn(
                    "relative flex h-[38px] items-center gap-[11px] rounded-lg px-3 text-sm font-medium",
                    isActive ? "bg-sidebar-accent text-sidebar-accent-foreground" : "hover:bg-sidebar-accent/60",
                  )}
                >
                  {isActive && (
                    <span
                      aria-hidden
                      className="absolute inset-y-[9px] -left-3.5 w-[3px] rounded-r-[3px] bg-sidebar-primary"
                    />
                  )}
                  <item.icon aria-hidden className={cn("size-[18px]", isActive ? "text-sidebar-primary" : "opacity-80")} />
                  {item.label}
                </Link>
              );
            })}
          </div>
        ))}
      </nav>

      <ThemeToggle className="mt-auto mb-3" />

      <div className="flex items-center gap-2.5 border-t border-sidebar-border px-1.5 pt-3.5">
        <div
          aria-hidden
          className="grid size-[34px] flex-none place-items-center rounded-full bg-[#1F3A35] text-[12.5px] font-semibold text-[#6EE7B7]"
        >
          {user ? getInitials(user.name) : ""}
        </div>
        <div className="min-w-0 flex-1">
          <b className="block truncate text-[13px] font-medium text-white">{user?.name}</b>
          <span className="block truncate text-xs text-sidebar-muted">{user?.email}</span>
        </div>
        <button
          type="button"
          onClick={logout}
          aria-label="Cerrar sesión"
          title="Cerrar sesión"
          className="grid size-8 flex-none place-items-center rounded-lg text-sidebar-muted hover:bg-sidebar-accent/60"
        >
          <LogOut aria-hidden className="size-[18px]" />
        </button>
      </div>
    </div>
  );
}

export function AppSidebar() {
  return (
    <aside className="sticky top-0 hidden h-screen border-r border-sidebar-border min-[761px]:block">
      <SidebarContent />
    </aside>
  );
}
