/**
 * Capa ligera de tracking de eventos.
 * Guarda los últimos 50 eventos en sessionStorage (útil para la demo)
 * y queda lista para reemplazar por PostHog / GA4.
 */
export function trackEvent(eventName, payload = {}) {
  const entry = {
    event: eventName,
    timestamp: new Date().toISOString(),
    ...payload,
  };
  try {
    const history = JSON.parse(sessionStorage.getItem('tracking_events') || '[]');
    history.push(entry);
    sessionStorage.setItem('tracking_events', JSON.stringify(history.slice(-50)));
  } catch {
    // sessionStorage no disponible: se ignora, el tracking nunca debe romper la UI.
  }
  console.info('[ANALYTICS]', entry);
}
