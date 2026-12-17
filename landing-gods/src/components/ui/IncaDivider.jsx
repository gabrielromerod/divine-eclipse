/** Separador con motivo escalonado andino (inspirado en la chakana). */
export default function IncaDivider({ className = '', color = '#EAB308' }) {
  return (
    <svg viewBox="0 0 180 14" width="180" height="14" aria-hidden="true" className={`block ${className}`}>
      <path d="M0 7H62M118 7H180" stroke={color} strokeOpacity="0.45" strokeWidth="1" />
      <path
        d="M66 7V5H70V3H74V1H106V3H110V5H114V7V9H110V11H106V13H74V11H70V9H66Z"
        fill="none"
        stroke={color}
        strokeWidth="1.2"
      />
      <rect x="86" y="4" width="8" height="6" fill={color} />
    </svg>
  );
}
