import Image from "next/image";
import Link from "next/link";

import { PAGE_ENTER_CLASS } from "@/components/layout/page-enter-class";
import { buttonVariants } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { LOGIN_PATH } from "@/lib/auth/session-storage";
import { REGISTER_PATH } from "@/lib/routes";
import { cn } from "@/lib/utils";

import { WELCOME_FEATURES, WELCOME_STEPS } from "./welcome-content";
import { WelcomeCta } from "./welcome-cta";
import { WelcomePreview } from "./welcome-preview";

const NAV_BUTTON_CLASS = "h-[38px] rounded-md px-3 text-sm min-[761px]:px-4";
const LOGO_CLASS = "h-8 w-auto min-[761px]:h-10";
const SECTION_CLASS = "mx-auto max-w-[1180px] px-4 min-[761px]:px-8";
const SECTION_TITLE_CLASS = "text-[26px] font-semibold tracking-[-0.03em] min-[761px]:text-[32px]";

export function WelcomeView() {
  return (
    // isolate deja el brillo de la vista previa sobre el fondo de la pagina y no detras de el
    <div className={cn("isolate flex-1 overflow-x-clip bg-background", PAGE_ENTER_CLASS)}>
      <nav className={cn(SECTION_CLASS, "flex items-center justify-between gap-2 py-[22px]")}>
        <Image src="/brand/logo-horizontal.svg" alt="Silvern" width={122} height={40} priority className={cn(LOGO_CLASS, "dark:hidden")} />
        <Image
          src="/brand/logo-horizontal-dark-bg.svg"
          alt="Silvern"
          width={122}
          height={40}
          priority
          className={cn(LOGO_CLASS, "hidden dark:block")}
        />
        <div className="flex items-center gap-1 min-[761px]:gap-2">
          <Link href={REGISTER_PATH} className={cn(buttonVariants({ variant: "ghost" }), NAV_BUTTON_CLASS)}>
            Crear cuenta
          </Link>
          <Link href={LOGIN_PATH} className={cn(buttonVariants(), NAV_BUTTON_CLASS, "shadow-sm")}>
            Iniciar sesión
          </Link>
        </div>
      </nav>

      <header
        className={cn(
          SECTION_CLASS,
          "grid items-center gap-14 pt-10 pb-14 min-[761px]:pt-14 min-[761px]:pb-10 min-[1061px]:grid-cols-[1fr_1.05fr]",
        )}
      >
        <div>
          <h1 className="mb-[18px] text-[40px] leading-[1.02] font-semibold tracking-[-0.045em] min-[761px]:text-[54px]">
            Tus finanzas,
            <br />
            claras y <em className="text-(--brand-emerald) not-italic">en orden.</em>
          </h1>
          <p className="max-w-[480px] text-[17px] leading-[1.6] text-muted-foreground">
            Registra tus gastos e ingresos, ponle un límite a cada categoría y mira cada mes cuánto entra, cuánto sale y
            dónde te pasaste.
          </p>
          <div className="mt-[30px] flex items-center gap-2.5">
            <WelcomeCta />
          </div>
        </div>
        <WelcomePreview />
      </header>

      <section className={cn(SECTION_CLASS, "py-14")}>
        <h2 className={SECTION_TITLE_CLASS}>Todo lo que necesitas, nada más</h2>
        <p className="mt-2 max-w-[560px] text-base text-muted-foreground">
          Cuatro herramientas que trabajan juntas para que sepas en qué se va tu dinero.
        </p>
        <div className="mt-8 grid gap-4 min-[641px]:grid-cols-2 min-[1061px]:grid-cols-4">
          {WELCOME_FEATURES.map(({ icon: Icon, title, description }) => (
            <Card key={title} as="article" className="grid content-start gap-2.5 p-[22px]">
              <div className="mb-1.5 grid size-[42px] place-items-center rounded-xl bg-accent text-accent-foreground">
                <Icon aria-hidden className="size-[22px]" />
              </div>
              <h3 className="text-base font-semibold">{title}</h3>
              <p className="text-[13.5px] text-muted-foreground">{description}</p>
            </Card>
          ))}
        </div>
      </section>

      <section className={cn(SECTION_CLASS, "pt-2 pb-14")}>
        <h2 className={SECTION_TITLE_CLASS}>Empieza en tres pasos</h2>
        <ol className="mt-8 grid gap-4 min-[761px]:grid-cols-3">
          {WELCOME_STEPS.map(({ number, title, description }) => (
            <li key={number} className="grid gap-2 rounded-xl border border-dashed border-input p-[22px]">
              <b className="font-mono text-xs text-positive">{number}</b>
              <h3 className="text-base font-semibold">{title}</h3>
              <p className="text-[13.5px] text-muted-foreground">{description}</p>
            </li>
          ))}
        </ol>
      </section>

      <div className="relative mx-4 mt-2 mb-16 flex flex-col items-start gap-6 overflow-hidden rounded-[22px] bg-(--brand-ink) px-6 py-9 text-[#E6EAF2] min-[761px]:flex-row min-[761px]:items-center min-[761px]:justify-between min-[761px]:px-12 min-[761px]:py-11 min-[1181px]:mx-auto min-[1181px]:max-w-[1116px]">
        <Image
          src="/brand/symbol-dark-bg.svg"
          alt=""
          width={240}
          height={240}
          className="pointer-events-none absolute -top-[60px] right-[260px] w-[240px] opacity-[0.08]"
        />
        <div>
          <h2 className="text-[24px] font-semibold tracking-[-0.03em] min-[761px]:text-[28px]">Toma el control de tu mes</h2>
          <p className="mt-1.5 text-[#9AA6BA]">Crear tu cuenta toma menos de un minuto.</p>
        </div>
        <WelcomeCta />
      </div>
    </div>
  );
}
