import { ChartPie, Receipt, Target, Wallet, type LucideIcon } from "lucide-react";

type WelcomeFeature = { icon: LucideIcon; title: string; description: string };
type WelcomeStep = { number: string; title: string; description: string };

export const WELCOME_FEATURES: WelcomeFeature[] = [
  {
    icon: Receipt,
    title: "Gastos",
    description: "Monto, fecha, categoría y método de pago. Filtra por fechas, categoría o forma de pago.",
  },
  {
    icon: Wallet,
    title: "Ingresos",
    description: "Anota cada entrada con su fuente: salario, trabajos por encargo, ventas o reembolsos.",
  },
  {
    icon: Target,
    title: "Presupuestos",
    description: "Un límite mensual por categoría y una barra que avisa cuando te acercas o te pasas.",
  },
  {
    icon: ChartPie,
    title: "Resumen del mes",
    description: "Ingresos, gastos y balance en un vistazo, con las categorías que superaron su límite.",
  },
];

export const WELCOME_STEPS: WelcomeStep[] = [
  { number: "01", title: "Crea tu cuenta", description: "Solo nombre, correo y contraseña." },
  { number: "02", title: "Define tus categorías", description: "Alimentación, transporte, vivienda… las que uses tú." },
  { number: "03", title: "Registra y revisa", description: "Anota tus movimientos y mira el resumen al final del mes." },
];
