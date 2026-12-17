import { useEffect, useMemo, useState } from 'react';
import { Pause, Play } from './ui/icons';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import D3SafeZone from './charts/D3SafeZone';
import { ARENA, MATCH_ACTS, ZONE_SHOTS } from '../data/gameData';
import { formatMinute, zoneAt } from '../utils/zone';
import { trackEvent } from '../utils/analytics';

const MAX_MINUTE = 15;
const PLAY_SECONDS = 14; // duración de la reproducción automática, de 0:00 a 15:00

/** Radio en unidades del viewBox (100) para un radio en metros: el campo ocupa el 94.8% de la imagen. */
const toViewBox = (meters) => (meters / ARENA.size) * (1 - 2 * ARENA.border) * 100;

const REGION_LABELS = [
  { text: 'OLIMPO', x: 50, y: 7 },
  { text: 'SANTUARIOS', x: 88, y: 50, rotate: 90 },
  { text: 'IMPERIO INCA', x: 50, y: 94 },
  { text: 'DESIERTO', x: 12, y: 50, rotate: -90 },
];

const actIndexFor = (minute) => {
  if (minute === 0) return 0;
  if (minute < 5) return 1;
  if (minute < 12) return 2;
  if (minute < 15) return 3;
  return 4;
};

const nearestShot = (radius) => ZONE_SHOTS.reduce((best, r) => (Math.abs(r - radius) < Math.abs(best - radius) ? r : best), ZONE_SHOTS[0]);

function ZoneMap({ minute }) {
  const zone = zoneAt(minute);
  const radius = zone ? toViewBox(zone.radius) : null;
  const relicVisible = minute >= 12;

  return (
    <div className="relative aspect-square w-full max-w-[560px] mx-auto rounded-2xl overflow-hidden border border-[#232A36] shadow-2xl">
      <img src="/media/scenes/arena-topdown.webp" alt="Vista cenital de la arena con sus cuatro regiones" className="absolute inset-0 w-full h-full object-cover" />
      <svg viewBox="0 0 100 100" className="absolute inset-0 w-full h-full" aria-hidden="true">
        <defs>
          <mask id="zone-hole">
            <rect width="100" height="100" fill="white" />
            {radius !== null && <circle cx="50" cy="50" r={radius} fill="black" style={{ transition: 'r 0.25s linear' }} />}
          </mask>
        </defs>
        {radius !== null && <rect width="100" height="100" fill="rgba(6,8,14,0.74)" mask="url(#zone-hole)" />}
        {radius !== null && (
          <circle cx="50" cy="50" r={radius} fill="none" stroke="#FFE49B" strokeWidth="0.7" style={{ filter: 'drop-shadow(0 0 1.2px #FFB433)', transition: 'r 0.25s linear' }} />
        )}
        {relicVisible && (
          <g>
            <circle cx="50" cy="50" r="2.6" fill="none" stroke="#14F195" strokeWidth="0.6" className="pulse-ring" />
            <circle cx="50" cy="50" r="1.4" fill="#14F195" style={{ filter: 'drop-shadow(0 0 1.5px #14F195)' }} />
          </g>
        )}
        {REGION_LABELS.map((l) => (
          <text
            key={l.text}
            x={l.x}
            y={l.y}
            textAnchor="middle"
            fontSize="2.6"
            letterSpacing="0.5"
            fontFamily="Cinzel, serif"
            fontWeight="700"
            fill="#F8FAFC"
            stroke="rgba(0,0,0,0.65)"
            strokeWidth="0.5"
            paintOrder="stroke"
            transform={l.rotate ? `rotate(${l.rotate} ${l.x} ${l.y})` : undefined}
          >
            {l.text}
          </text>
        ))}
      </svg>
      {!zone && (
        <p className="absolute bottom-3 inset-x-3 text-center text-xs bg-black/70 rounded-full px-3 py-1.5 text-slate-200">
          Aún no hay zona: el Eclipse empieza a cerrarse en el minuto 5.
        </p>
      )}
    </div>
  );
}

export default function MatchTimeline() {
  const [minute, setMinute] = useState(0);
  const [playing, setPlaying] = useState(false);

  const actIndex = actIndexFor(minute);
  const act = MATCH_ACTS[actIndex];
  const zone = zoneAt(minute);
  const shot = useMemo(() => (zone ? nearestShot(zone.radius) : null), [zone]);

  useEffect(() => {
    if (!playing) return undefined;
    const stepMinutes = MAX_MINUTE / (PLAY_SECONDS * 20);
    const id = setInterval(() => {
      setMinute((m) => {
        const next = Math.min(MAX_MINUTE, +(m + stepMinutes).toFixed(3));
        if (next >= MAX_MINUTE) setPlaying(false);
        return next;
      });
    }, 50);
    return () => clearInterval(id);
  }, [playing]);

  const jumpTo = (target, index) => {
    setPlaying(false);
    setMinute(target);
    trackEvent('match_act_select', { act: MATCH_ACTS[index].key });
  };

  const togglePlay = () => {
    if (!playing && minute >= MAX_MINUTE) setMinute(0);
    trackEvent('match_play_toggle', { playing: !playing });
    setPlaying((p) => !p);
  };

  return (
    <Section id="partida" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading
        eyebrow="Una partida de 15 minutos"
        title="El Eclipse cierra la arena"
        subtitle="Mueve el tiempo y mira cómo la zona segura se reduce de 113 m a solo 4 m."
      />

      <ol className="grid grid-cols-1 sm:grid-cols-5 gap-2 mb-10">
        {MATCH_ACTS.map((a, i) => (
          <li key={a.key}>
            <button
              onClick={() => jumpTo(a.minute, i)}
              aria-current={i === actIndex}
              className={`w-full h-full text-left rounded-xl border px-4 py-3 cursor-pointer transition ${
                i === actIndex ? 'border-[#EAB308] bg-[#EAB308]/10' : 'border-[#232A36] bg-[#0B0E14] hover:border-[#EAB308]/50'
              }`}
            >
              <span className="font-mono-num text-[11px] text-[#EAB308]">{String(i + 1).padStart(2, '0')}</span>
              <span className="block font-myth font-bold text-sm leading-tight mt-1">{a.title}</span>
            </button>
          </li>
        ))}
      </ol>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8 items-start">
        <ZoneMap minute={minute} />

        <div className="space-y-5">
          <div className="stone-card rounded-2xl p-6">
            <div className="flex items-center justify-between gap-4 mb-2">
              <h3 className="text-xl md:text-2xl font-bold text-[#EAB308]">{act.title}</h3>
              <span className="font-mono-num text-2xl font-bold">{formatMinute(minute)}</span>
            </div>
            <p className="text-slate-300 min-h-[3.5rem]" aria-live="polite">{act.summary}</p>
            <div className="grid grid-cols-2 gap-3 mt-4">
              <div className="rounded-lg bg-black/40 border border-[#232A36] p-3">
                <div className="text-xs text-slate-400">Zona segura</div>
                <div className="font-mono-num text-2xl font-bold text-[#FFE49B]">{zone ? `${zone.radius.toFixed(0)} m` : '—'}</div>
              </div>
              <div className="rounded-lg bg-black/40 border border-[#232A36] p-3">
                <div className="text-xs text-slate-400">Daño fuera por segundo</div>
                <div className="font-mono-num text-2xl font-bold text-[#FCA5A5]">{zone ? `${zone.damage.toFixed(1)}%` : '0%'}</div>
              </div>
            </div>
          </div>

          <div className="stone-card rounded-2xl p-5">
            <div className="flex items-center gap-4">
              <button onClick={togglePlay} aria-label={playing ? 'Pausar' : 'Reproducir la partida'} className="btn-gold !px-4 !py-3 shrink-0">
                {playing ? <Pause size={18} fill="currentColor" /> : <Play size={18} fill="currentColor" />}
              </button>
              <div className="flex-1">
                <label htmlFor="minute-slider" className="sr-only">Minuto de la partida</label>
                <input
                  id="minute-slider"
                  type="range"
                  min="0"
                  max={MAX_MINUTE}
                  step="0.1"
                  value={minute}
                  onChange={(e) => {
                    setPlaying(false);
                    setMinute(Number(e.target.value));
                  }}
                  onPointerUp={() => trackEvent('match_slider', { minute })}
                  className="w-full accent-[#EAB308] cursor-pointer"
                />
                <div className="flex justify-between text-[11px] font-mono-num text-slate-500 mt-1">
                  <span>0:00</span><span>5:00 combate</span><span>12:00 reliquia</span><span>15:00</span>
                </div>
              </div>
            </div>
            <D3SafeZone minute={minute} />
          </div>

          {shot && (
            <figure className="rounded-2xl overflow-hidden border border-[#232A36] relative">
              <img src={`/media/zone/edge-${shot}m.webp`} alt={`El borde de la zona segura con radio de ${shot} metros, visto en el juego`} loading="lazy" className="w-full aspect-[16/7] object-cover" />
              <figcaption className="absolute bottom-0 inset-x-0 bg-gradient-to-t from-black/85 to-transparent px-4 py-3 text-xs text-slate-200">
                El borde en el juego: la línea brillante marca hasta dónde llega la zona segura ({shot} m).
              </figcaption>
            </figure>
          )}
        </div>
      </div>
    </Section>
  );
}
