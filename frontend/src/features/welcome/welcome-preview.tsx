import { CircleAlert, Scale, TrendingDown, TrendingUp, type LucideIcon } from "lucide-react";

import { BUDGET_STATUS_BADGES, BUDGET_STATUS_FILL_CLASSES } from "@/components/budget-status";
import { Badge } from "@/components/ui/badge";
import { Card } from "@/components/ui/card";
import { FULL_PERCENT, getBudgetUsage } from "@/lib/budget-usage";
import { formatMoney } from "@/lib/format";
import { cn } from "@/lib/utils";

// Datos ficticios de muestra iguales a los del mockup de presentacion
const SAMPLE_INCOMES = 60500;
const SAMPLE_EXPENSES = 41220;
const SAMPLE_BALANCE = SAMPLE_INCOMES - SAMPLE_EXPENSES;
const SAVING_DECIMALS = 1;

const SAMPLE_CATEGORIES = [
  { name: "Alimentación", spent: 9840, limit: 12000 },
  { name: "Transporte", spent: 4620, limit: 4000 },
  { name: "Ocio", spent: 3450, limit: 3000 },
];

const SAMPLE_OVER = SAMPLE_CATEGORIES[1];

type PreviewKpiProps = { label: string; value: string; icon: LucideIcon; positiveIcon?: boolean; positiveValue?: boolean };

function PreviewKpi({ label, value, icon: Icon, positiveIcon = false, positiveValue = false }: PreviewKpiProps) {
  return (
    <Card className="grid gap-1.5 px-3.5 py-3">
      <div className="flex items-center justify-between">
        <span className="text-xs font-medium text-muted-foreground">{label}</span>
        <span
          className={cn(
            "grid size-7 place-items-center rounded-lg",
            positiveIcon ? "bg-positive-soft text-positive" : "bg-muted text-(--brand-steel)",
          )}
        >
          <Icon className="size-4" />
        </span>
      </div>
      <b className={cn("text-[19px] leading-[1.1] font-semibold tracking-[-0.03em] tabular-nums", positiveValue && "text-positive")}>
        {value}
      </b>
    </Card>
  );
}

export function WelcomePreview() {
  const savingRate = ((SAMPLE_BALANCE / SAMPLE_INCOMES) * FULL_PERCENT).toFixed(SAVING_DECIMALS);

  return (
    <div role="img" aria-label="Vista previa del resumen del mes" className="relative rounded-[20px] bg-(--brand-ink) p-[22px] shadow-lg">
      <span className="pointer-events-none absolute -right-[30px] -bottom-[30px] -z-10 size-[220px] rounded-full bg-[radial-gradient(circle,rgb(16_185_129/0.28),transparent_70%)]" />
      <div className="mb-4 flex gap-1.5">
        {[0, 1, 2].map((dot) => (
          <i key={dot} className="size-2.5 rounded-full bg-[#26324A]" />
        ))}
      </div>
      <div className="grid gap-3 rounded-xl bg-background p-[18px]">
        <div className="flex items-center justify-between gap-2">
          <b className="text-[15px] font-semibold">Resumen del mes</b>
          <Badge className="bg-positive-soft text-positive">
            <TrendingUp className="size-[13px]" />
            Ahorras {savingRate} %
          </Badge>
        </div>
        <div className="grid gap-2.5 min-[641px]:grid-cols-3">
          <PreviewKpi label="Ingresos" value={formatMoney(SAMPLE_INCOMES)} icon={TrendingUp} positiveIcon />
          <PreviewKpi label="Gastos" value={formatMoney(SAMPLE_EXPENSES)} icon={TrendingDown} />
          <PreviewKpi label="Balance" value={formatMoney(SAMPLE_BALANCE, "+")} icon={Scale} positiveValue />
        </div>
        <Card>
          {SAMPLE_CATEGORIES.map((category) => {
            const { percent, status } = getBudgetUsage(category.spent, category.limit);
            const badge = BUDGET_STATUS_BADGES[status];
            return (
              <div key={category.name} className="grid grid-cols-[1fr_auto] gap-x-4 gap-y-2 border-b px-3.5 py-2.5 last:border-b-0">
                <span className="font-medium">{category.name}</span>
                <Badge className={badge.className}>
                  <badge.icon className="size-[13px]" />
                  {percent} %
                </Badge>
                <div className="col-span-full h-2 overflow-hidden rounded-full bg-(--meter-track)">
                  <i
                    className={cn("block h-full rounded-full", BUDGET_STATUS_FILL_CLASSES[status])}
                    style={{ width: `${Math.min(percent, FULL_PERCENT)}%` }}
                  />
                </div>
              </div>
            );
          })}
        </Card>
      </div>
      <Card className="absolute -bottom-[26px] left-3 w-[250px] px-3.5 py-3 shadow-lg min-[1061px]:-left-9">
        <div className="flex items-center gap-2.5">
          <span className="grid size-8 flex-none place-items-center rounded-[9px] bg-destructive-soft text-destructive">
            <CircleAlert className="size-4" />
          </span>
          <div>
            <div className="text-[13px] font-semibold">{SAMPLE_OVER.name} excedido</div>
            <div className="text-xs text-muted-foreground tabular-nums">
              {formatMoney(SAMPLE_OVER.spent)} de {formatMoney(SAMPLE_OVER.limit)}
            </div>
          </div>
        </div>
      </Card>
    </div>
  );
}
