import { useEffect, useState } from "react";

export type YearMonth = { year: number; month: number };

export function useCurrentMonth(): YearMonth | null {
  // La fecha actual no se puede leer al renderizar porque el prerender la congelaria en el build
  const [current, setCurrent] = useState<YearMonth | null>(null);
  useEffect(() => {
    const today = new Date();
    // eslint-disable-next-line react-hooks/set-state-in-effect
    setCurrent({ year: today.getFullYear(), month: today.getMonth() + 1 });
  }, []);
  return current;
}
