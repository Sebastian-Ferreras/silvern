import { Check, Lock, Tag } from "lucide-react";

const RULES = [
  { icon: Tag, text: "Cada gasto y cada presupuesto pertenece a una categoría." },
  { icon: Check, text: "No puedes tener dos categorías con el mismo nombre." },
  { icon: Lock, text: "Una categoría con gastos o presupuestos no se puede eliminar, pero sí renombrar." },
];

export function CategoryRules() {
  return (
    <section className="mt-1 rounded-xl border bg-card px-[18px] py-[18px] text-card-foreground shadow-sm min-[761px]:px-6 min-[761px]:py-[22px]">
      <h2 className="text-xs font-semibold tracking-[0.08em] text-muted-foreground uppercase">Cómo funcionan</h2>
      <ul className="mt-3.5 grid gap-3 min-[761px]:grid-cols-3 min-[761px]:gap-5">
        {RULES.map(({ icon: Icon, text }) => (
          <li key={text} className="flex items-start gap-2.5 text-[13px] text-muted-foreground">
            <Icon aria-hidden className="mt-0.5 size-4 flex-none text-(--brand-steel) dark:text-[#CBD2DE]" />
            <span>{text}</span>
          </li>
        ))}
      </ul>
    </section>
  );
}
