import type { ReactNode } from "react";

// Next vuelve a montar el template en cada cambio de ruta y eso dispara la animacion de entrada
export default function AppTemplate({ children }: { children: ReactNode }) {
  return (
    <div className="grid content-start gap-4 duration-200 ease-out animate-in fade-in slide-in-from-bottom-2 motion-reduce:animate-none min-[761px]:gap-5">
      {children}
    </div>
  );
}
