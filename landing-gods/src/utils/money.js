/**
 * USDC en unidades base enteras (1 USDC = 1,000,000 unidades), igual que el juego real.
 * Nunca se usa aritmética de punto flotante para repartir dinero.
 */
export const USDC = 1_000_000;

/** `50000` -> `"0.05"` */
export function formatUsdc(units, decimals = 2) {
  const sign = units < 0 ? '-' : '';
  const abs = Math.abs(units);
  const whole = Math.floor(abs / USDC);
  const frac = String(abs % USDC).padStart(6, '0').slice(0, decimals);
  return `${sign}${whole}${decimals > 0 ? `.${frac}` : ''}`;
}

/**
 * Reparte `total` unidades entre `parts` receptores con el método del mayor resto.
 * Todos reciben igual, y las unidades sobrantes van de una en una al principio del orden
 * estable de la partida. La suma siempre es exactamente `total`.
 */
export function splitEvenly(total, parts) {
  const base = Math.floor(total / parts);
  let remainder = total - base * parts;
  return Array.from({ length: parts }, () => {
    const extra = remainder > 0 ? 1 : 0;
    remainder -= extra;
    return base + extra;
  });
}

/** Reparto por porcentajes enteros (suman 100) con mayor resto. Devuelve unidades. */
export function splitByPercent(total, percents) {
  const exact = percents.map((p) => (total * p) / 100);
  const floors = exact.map(Math.floor);
  let leftover = total - floors.reduce((a, b) => a + b, 0);
  const order = exact
    .map((value, index) => ({ index, rest: value - floors[index] }))
    .sort((a, b) => b.rest - a.rest || a.index - b.index);
  for (const { index } of order) {
    if (leftover <= 0) break;
    floors[index] += 1;
    leftover -= 1;
  }
  return floors;
}
