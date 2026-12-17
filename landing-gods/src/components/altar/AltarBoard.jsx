import { ALTAR, DEMO, DEMO_PLAYERS, SANCTUARY, carrying } from '../../game/altarEngine';
import { formatUsdc } from '../../utils/money';

const VIEW_W = 400;
const VIEW_H = 300;
const R = 21;

const onActivate = (handler) => (event) => {
  if (event.key === 'Enter' || event.key === ' ') {
    event.preventDefault();
    handler();
  }
};

/** Posición del jugador: junto al altar si lo controla, en su base si no. */
function positionOf(player, state) {
  if (state.altarOwner !== player.id) return player.home;
  return {
    x: ALTAR.x + (player.home.x - ALTAR.x) * 0.3,
    y: ALTAR.y + (player.home.y - ALTAR.y) * 0.3,
  };
}

function Chest({ x, y, active, onClick, label }) {
  return (
    <g
      transform={`translate(${x},${y})`}
      role="button"
      tabIndex={0}
      aria-label={label}
      onClick={onClick}
      onKeyDown={onActivate(onClick)}
      className="cursor-pointer outline-none"
    >
      <circle r="22" fill="#FACC15" opacity={active ? 0.25 : 0.12} className={active ? 'pulse-ring' : ''} />
      <rect x="-11" y="-6" width="22" height="14" rx="2" fill="#92400E" stroke="#FACC15" strokeWidth="1.5" />
      <path d="M-11 -6 Q0 -16 11 -6Z" fill="#B45309" stroke="#FACC15" strokeWidth="1.5" />
      <rect x="-2" y="-3" width="4" height="6" fill="#FACC15" />
    </g>
  );
}

export default function AltarBoard({ state, canCapture, canHit, onCapture, onHit, onPickLoot, onSecure }) {
  const owner = DEMO_PLAYERS.find((p) => p.id === state.altarOwner);
  const ownerColor = owner?.color ?? '#64748B';
  const holding = carrying(state);
  const progress = state.altarOwner ? state.holdSteps / DEMO.tickEverySteps : 0;
  const circumference = 2 * Math.PI * 48;

  return (
    <div className="relative">
      <svg viewBox={`0 0 ${VIEW_W} ${VIEW_H}`} className="w-full h-auto block select-none">
        <defs>
          {DEMO_PLAYERS.map((p) => (
            <clipPath key={p.id} id={`clip-${p.id}`}>
              <circle r={R - 2} />
            </clipPath>
          ))}
        </defs>
        <image href="/media/gallery/sanctuary.webp" width={VIEW_W} height={VIEW_H} preserveAspectRatio="xMidYMid slice" />
        <rect width={VIEW_W} height={VIEW_H} fill="rgba(6,8,14,0.4)" />

        {/* Altar de la Fe con anillo de progreso hacia el próximo tick */}
        <g
          role="button"
          tabIndex={0}
          aria-label="Tomar el altar"
          aria-disabled={!canCapture}
          onClick={onCapture}
          onKeyDown={onActivate(onCapture)}
          className={`outline-none ${canCapture ? 'cursor-pointer' : 'cursor-not-allowed'}`}
        >
          <circle cx={ALTAR.x} cy={ALTAR.y} r="62" fill={ownerColor} opacity="0.22" />
          <circle cx={ALTAR.x} cy={ALTAR.y} r="48" fill="rgba(9,11,14,0.65)" stroke="#2F3846" strokeWidth="2" />
          <circle
            cx={ALTAR.x}
            cy={ALTAR.y}
            r="48"
            fill="none"
            stroke={ownerColor}
            strokeWidth="5"
            strokeLinecap="round"
            strokeDasharray={`${circumference * progress} ${circumference}`}
            transform={`rotate(-90 ${ALTAR.x} ${ALTAR.y})`}
            style={{ transition: 'stroke-dasharray 0.4s linear' }}
          />
          <circle cx={ALTAR.x} cy={ALTAR.y} r="14" fill={ownerColor} style={{ filter: `drop-shadow(0 0 8px ${ownerColor})` }} />
          <text x={ALTAR.x} y={ALTAR.y + 70} textAnchor="middle" fill="#E2E8F0" fontSize="10" letterSpacing="3" fontFamily="Cinzel, serif" stroke="rgba(0,0,0,0.7)" strokeWidth="3" paintOrder="stroke">
            ALTAR DE LA FE
          </text>
        </g>

        {/* Santuario: aquí se asegura el botín */}
        <g
          role="button"
          tabIndex={0}
          aria-label="Asegurar botín en el santuario"
          aria-disabled={!holding}
          onClick={onSecure}
          onKeyDown={onActivate(onSecure)}
          className={`outline-none ${holding ? 'cursor-pointer' : ''}`}
          transform={`translate(${SANCTUARY.x},${SANCTUARY.y})`}
        >
          <circle r="26" fill="rgba(20,241,149,0.12)" stroke="#14F195" strokeWidth="2" strokeDasharray="4 4" className={holding ? 'pulse-ring' : ''} />
          <circle r="26" fill="none" stroke="#14F195" strokeWidth="2" strokeDasharray="4 4" />
          <text y="4" textAnchor="middle" fill="#14F195" fontSize="9" fontWeight="700">SANTUARIO</text>
        </g>

        {state.loot.filter((l) => l.state === 'ground').map((l) => (
          <Chest key={l.id} x={DEMO.lootSpots[l.spot].x} y={DEMO.lootSpots[l.spot].y} active label="Recoger cofre de botín" onClick={() => onPickLoot(l.id)} />
        ))}

        {DEMO_PLAYERS.map((p) => {
          const isYou = p.id === 'you';
          const pos = positionOf(p, state);
          const gone = isYou && state.phase === 'abandoned';
          const hittable = !isYou && canHit && state.altarOwner === p.id;
          return (
            <g
              key={p.id}
              style={{ transform: `translate(${pos.x}px, ${pos.y}px)`, transition: 'transform 0.6s ease', opacity: gone ? 0.25 : 1 }}
              {...(isYou
                ? {}
                : {
                    role: 'button',
                    tabIndex: 0,
                    'aria-label': `Golpear a ${p.name}`,
                    'aria-disabled': !hittable,
                    onClick: () => onHit(p.id),
                    onKeyDown: onActivate(() => onHit(p.id)),
                    className: `outline-none ${hittable ? 'cursor-crosshair' : ''}`,
                  })}
            >
              {hittable && <circle r={R + 7} fill="none" stroke="#EF4444" strokeWidth="2" className="pulse-ring" />}
              <circle r={R} fill="#0B0E14" stroke={p.color} strokeWidth={isYou ? 3 : 2} />
              <image href={`/media/gods/${p.slug}/portrait.webp`} x={-(R - 2)} y={-(R - 2)} width={(R - 2) * 2} height={(R - 2) * 2} clipPath={`url(#clip-${p.id})`} />
              <text y="36" textAnchor="middle" fill={isYou ? '#FACC15' : '#E2E8F0'} fontSize="10" fontWeight={isYou ? 700 : 500} stroke="rgba(0,0,0,0.75)" strokeWidth="3" paintOrder="stroke">
                {isYou ? 'TÚ · INTI' : p.name}
              </text>
              <text y="-29" textAnchor="middle" fill="#F8FAFC" fontSize="10" fontFamily="JetBrains Mono, monospace" stroke="rgba(0,0,0,0.75)" strokeWidth="3" paintOrder="stroke">
                {formatUsdc(state.earnings[p.id])}
              </text>
              {isYou && holding && (
                <g transform="translate(18,-18) scale(0.7)">
                  <rect x="-11" y="-6" width="22" height="14" rx="2" fill="#92400E" stroke="#FACC15" strokeWidth="2" />
                  <path d="M-11 -6 Q0 -16 11 -6Z" fill="#B45309" stroke="#FACC15" strokeWidth="2" />
                </g>
              )}
            </g>
          );
        })}
      </svg>

      {state.floaters.map((f) => (
        <span
          key={f.id}
          className="floater font-mono-num font-bold text-sm md:text-base"
          style={{ left: `${(f.x / VIEW_W) * 100}%`, top: `${(f.y / VIEW_H) * 100 - 10}%`, color: f.color, textShadow: '0 0 8px rgba(0,0,0,0.95)' }}
        >
          {f.text}
        </span>
      ))}
    </div>
  );
}
