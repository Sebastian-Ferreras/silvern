import { cn } from "@/lib/utils";

function getInitials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0].toUpperCase())
    .join("");
}

export function UserAvatar({ name, className }: { name: string; className?: string }) {
  return (
    <span
      aria-hidden
      className={cn(
        "grid size-[34px] flex-none place-items-center rounded-full bg-[#1F3A35] text-[12.5px] font-semibold text-[#6EE7B7]",
        className,
      )}
    >
      {getInitials(name)}
    </span>
  );
}
