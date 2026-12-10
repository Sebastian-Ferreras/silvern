export const TINTS = ["#2563EB", "#10B981", "#F59E0B", "#8B5CF6", "#14B8A6", "#EC4899", "#64748B"] as const;

// Un texto libre no tiene id y se deriva el color de sus letras para que la misma fuente siempre se vea igual
export function getTextTint(text: string): string {
  const normalized = text.trim().toLocaleLowerCase("es");
  let hash = 0;
  for (const char of normalized) {
    hash = (hash * 31 + char.charCodeAt(0)) >>> 0;
  }
  return TINTS[hash % TINTS.length];
}
