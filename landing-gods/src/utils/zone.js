import { SAFE_ZONE } from '../data/gameData';

/**
 * Radio (m) y daño (% de vida máx. por segundo) de la zona segura en un minuto dado.
 * Entre hitos los valores bajan de forma gradual (interpolación lineal), como indican los docs.
 * Antes del minuto 5 no hay zona: devuelve null.
 */
export function zoneAt(minute) {
  if (minute < SAFE_ZONE[0].minute) return null;
  const last = SAFE_ZONE[SAFE_ZONE.length - 1];
  if (minute >= last.minute) return { radius: last.radius, damage: last.damage };
  const nextIndex = SAFE_ZONE.findIndex((z) => z.minute > minute);
  const a = SAFE_ZONE[nextIndex - 1];
  const b = SAFE_ZONE[nextIndex];
  const t = (minute - a.minute) / (b.minute - a.minute);
  return {
    radius: a.radius + (b.radius - a.radius) * t,
    damage: a.damage + (b.damage - a.damage) * t,
  };
}

export const formatMinute = (minute) => {
  const total = Math.round(minute * 60);
  return `${Math.floor(total / 60)}:${String(total % 60).padStart(2, '0')}`;
};
