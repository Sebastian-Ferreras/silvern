export const NO_DESCRIPTION_LABEL = "Sin descripción";

export type CountLabel = { one: string; other: string };

export function formatCount(count: number, label: CountLabel): string {
  return `${count} ${count === 1 ? label.one : label.other}`;
}

const MONTH_LABELS = ["ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic"] as const;
const MINUS_SIGN = "−";

export function formatMoney(amount: number, sign?: "-" | "+"): string {
  const digits = Math.abs(amount).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const prefix = sign === "+" ? "+" : sign === "-" ? MINUS_SIGN : "";
  return `${prefix}$${digits}`;
}

// Se lee aaaa-mm-dd por partes porque new Date("aaaa-mm-dd") es UTC y corre el dia en zonas horarias negativas
export function parseLocalDate(isoDate: string): Date {
  const [year, month, day] = isoDate.split("-").map(Number);
  return new Date(year, month - 1, day);
}

export function formatShortDate(isoDate: string): string {
  const date = parseLocalDate(isoDate);
  return `${String(date.getDate()).padStart(2, "0")} ${MONTH_LABELS[date.getMonth()]}`;
}

export function toIsoDate(date: Date): string {
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");
  return `${date.getFullYear()}-${month}-${day}`;
}

export const MONTH_NAMES = [
  "Enero",
  "Febrero",
  "Marzo",
  "Abril",
  "Mayo",
  "Junio",
  "Julio",
  "Agosto",
  "Septiembre",
  "Octubre",
  "Noviembre",
  "Diciembre",
] as const;

export function formatMonthName(month: number): string {
  return MONTH_NAMES[month - 1].toLocaleLowerCase("es");
}

export function formatMonthYear(date: Date): string {
  return `${MONTH_NAMES[date.getMonth()]} ${date.getFullYear()}`;
}

const DATE_RANGE_LABEL = "Fechas";

// Un rango cuenta como mes completo si va del primer al ultimo dia del mismo mes
export function getDateRangeLabel({ from, to }: { from: string; to: string }): string {
  if (!from || !to) return DATE_RANGE_LABEL;

  const start = parseLocalDate(from);
  const end = parseLocalDate(to);
  const firstDay = new Date(start.getFullYear(), start.getMonth(), 1);
  const lastDay = new Date(start.getFullYear(), start.getMonth() + 1, 0);

  return from === toIsoDate(firstDay) && to === toIsoDate(lastDay) && end.getMonth() === start.getMonth()
    ? formatMonthYear(start)
    : DATE_RANGE_LABEL;
}
