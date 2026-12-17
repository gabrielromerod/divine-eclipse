import { useCallback, useEffect, useState } from 'react';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import SpriteAnimation from './SpriteAnimation';
import { ABILITY_ANIMS, CHAMPIONS, CLASSES, CLASS_MAX, PANTHEONS, pantheonByKey } from '../data/gameData';
import manifest from '../data/animManifest.json';
import { trackEvent } from '../utils/analytics';

const STAT_ROWS = [
  { key: 'hp', label: 'Vida', unit: '' },
  { key: 'damage', label: 'Daño básico', unit: '' },
  { key: 'speed', label: 'Velocidad', unit: ' m/s' },
  { key: 'range', label: 'Alcance', unit: ' m' },
];

function StatBar({ label, value, max, unit, color }) {
  return (
    <div>
      <div className="flex justify-between text-xs mb-1">
        <span className="text-slate-400 uppercase tracking-wider">{label}</span>
        <span className="font-mono-num text-slate-200">{value.toLocaleString('en-US')}{unit}</span>
      </div>
      <div className="h-1.5 rounded-full bg-[#1E2530] overflow-hidden">
        <div className="h-full rounded-full transition-[width] duration-700" style={{ width: `${(value / max) * 100}%`, background: color }} />
      </div>
    </div>
  );
}

export default function ChampionSelector() {
  const [slug, setSlug] = useState('inti');
  const [abilityIdx, setAbilityIdx] = useState(1);
  const [anim, setAnim] = useState('Idle');

  const champion = CHAMPIONS.find((c) => c.slug === slug);
  const pantheon = pantheonByKey(champion.pantheon);
  const stats = CLASSES[champion.role];
  const ability = champion.abilities[abilityIdx];
  const roster = CHAMPIONS.filter((c) => c.pantheon === champion.pantheon);

  // Precarga las hojas del campeón elegido para que las habilidades arranquen sin parpadeo.
  useEffect(() => {
    Object.keys(manifest[slug]).forEach((name) => {
      const img = new Image();
      img.src = `/media/gods/${slug}/${name.toLowerCase()}.webp`;
    });
  }, [slug]);

  const selectChampion = (next) => {
    setSlug(next);
    setAbilityIdx(1);
    setAnim('Idle');
    trackEvent('champion_select', { champion: next });
  };

  const selectPantheon = (key) => {
    const first = CHAMPIONS.find((c) => c.pantheon === key);
    selectChampion(first.slug);
  };

  const playAbility = (index) => {
    setAbilityIdx(index);
    setAnim('Idle');
    // Reinicia en el siguiente cuadro para poder repetir la misma habilidad.
    requestAnimationFrame(() => setAnim(ABILITY_ANIMS[index]));
    trackEvent('ability_preview', { champion: slug, ability: ability.slot, index });
  };

  const backToIdle = useCallback(() => setAnim('Idle'), []);

  return (
    <Section id="campeones" className="relative py-24 overflow-hidden">
      <div
        aria-hidden="true"
        className="absolute inset-0 pointer-events-none transition-[background] duration-700"
        style={{ background: `radial-gradient(ellipse at 28% 45%, ${pantheon.accent}26 0%, transparent 62%)` }}
      />
      <div className="relative max-w-7xl mx-auto px-4 md:px-6">
        <SectionHeading eyebrow="16 campeones" title="Reconoce a un dios por su silueta" subtitle="Cada panteón tiene un mago, un tanque, un asesino y un soporte. Toca una habilidad para verla en movimiento." />

        <div role="tablist" aria-label="Panteones" className="flex flex-wrap justify-center gap-2 mb-10">
          {PANTHEONS.map((p) => {
            const selected = p.key === champion.pantheon;
            return (
              <button
                key={p.key}
                role="tab"
                aria-selected={selected}
                onClick={() => selectPantheon(p.key)}
                className={`px-5 md:px-7 py-2.5 font-myth font-bold tracking-widest uppercase text-sm border-b-2 transition cursor-pointer ${selected ? 'text-white' : 'text-slate-500 border-transparent hover:text-slate-300'}`}
                style={selected ? { borderColor: p.accent } : undefined}
              >
                {p.name}
              </button>
            );
          })}
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-2 gap-10 items-center">
          <div key={slug} className="relative fade-in mx-auto w-full max-w-[520px]">
            <img
              src={`/media/gods/${slug}/figure.webp`}
              alt={`${champion.name}, ${champion.title}`}
              width="494"
              height="560"
              className="w-full h-auto rounded-2xl border border-[#232A36] shadow-2xl"
            />
            <div className="absolute -bottom-5 -right-2 sm:-right-6 w-[46%] max-w-[210px] rounded-xl overflow-hidden border-2 shadow-2xl bg-[#0B0E14]" style={{ borderColor: pantheon.accent }}>
              <SpriteAnimation
                slug={slug}
                anim={anim}
                loop={anim === 'Idle'}
                onEnd={backToIdle}
                label={`${champion.name} en movimiento`}
                className="w-full aspect-square"
              />
              <span className="absolute top-1.5 left-2 text-[10px] font-mono-num uppercase tracking-wider text-slate-200 bg-black/60 rounded px-1.5 py-0.5">
                {anim === 'Idle' ? 'En reposo' : ability.name}
              </span>
            </div>
          </div>

          <div key={`${slug}-info`} className="fade-in">
            <p className="font-mono-num text-xs tracking-widest uppercase mb-2" style={{ color: pantheon.accent }}>Panteón {pantheon.name}</p>
            <h3 className="text-5xl md:text-6xl font-black mb-1" style={{ color: pantheon.accent }}>{champion.name}</h3>
            <p className="font-myth text-lg text-slate-300 mb-4">{champion.title}</p>
            <div className="flex flex-wrap gap-2 mb-4">
              <span className="px-3 py-1 rounded border border-[#232A36] bg-black/40 text-xs uppercase tracking-wider">{champion.role}</span>
              {champion.mvp && <span className="px-3 py-1 rounded border border-[#14F195]/50 bg-[#14F195]/10 text-[#14F195] text-xs uppercase tracking-wider">Campeón del MVP</span>}
            </div>
            <p className="text-slate-300 mb-6">{champion.look}</p>

            <div className="grid grid-cols-2 gap-x-6 gap-y-3 mb-7">
              {STAT_ROWS.map((row) => (
                <StatBar key={row.key} label={row.label} value={stats[row.key]} max={CLASS_MAX[row.key]} unit={row.unit} color={pantheon.accent} />
              ))}
            </div>

            <p className="text-xs uppercase tracking-widest text-slate-500 mb-2">Habilidades</p>
            <div className="flex gap-2 mb-3">
              {champion.abilities.map((a, i) => (
                <button
                  key={a.name}
                  onClick={() => playAbility(i)}
                  aria-pressed={i === abilityIdx}
                  aria-label={`${a.slot}: ${a.name}`}
                  className="relative w-16 h-16 rounded-lg overflow-hidden border-2 cursor-pointer transition hover:scale-105"
                  style={{ borderColor: i === abilityIdx ? pantheon.accent : '#232A36' }}
                >
                  <img src={`/media/gods/${slug}/ability-${i}.webp`} alt="" width="64" height="64" className="w-full h-full object-cover" />
                </button>
              ))}
            </div>
            <div className="stone-card rounded-lg p-4 min-h-[104px]" aria-live="polite">
              <div className="flex justify-between items-baseline gap-3 mb-1">
                <p className="text-xs uppercase tracking-wider" style={{ color: pantheon.accent }}>{ability.slot}</p>
                <p className="font-mono-num text-xs text-slate-400">Recarga {ability.cooldown}</p>
              </div>
              <p className="font-bold mb-1">{ability.name}</p>
              <p className="text-sm text-slate-400">{ability.desc}</p>
            </div>
            <p className="text-xs text-slate-500 mt-3">
              {champion.mvp ? 'Valores aprobados para el MVP.' : 'Valores provisionales de la práctica local; el balance final está pendiente.'} En una partida subes a nivel 5 y la definitiva se desbloquea en el nivel 4 (450 XP).
            </p>
          </div>
        </div>

        <div className="mt-20 flex flex-wrap justify-center gap-3" role="listbox" aria-label={`Campeones del panteón ${pantheon.name}`}>
          {roster.map((c) => {
            const selected = c.slug === slug;
            return (
              <button
                key={c.slug}
                role="option"
                aria-selected={selected}
                onClick={() => selectChampion(c.slug)}
                className={`group flex flex-col items-center gap-2 cursor-pointer transition ${selected ? '' : 'opacity-60 hover:opacity-100'}`}
              >
                <img
                  src={`/media/gods/${c.slug}/portrait.webp`}
                  alt=""
                  width="88"
                  height="88"
                  loading="lazy"
                  className="w-16 h-16 md:w-20 md:h-20 rounded-full border-2 transition group-hover:scale-105"
                  style={{ borderColor: selected ? pantheon.accent : '#232A36', boxShadow: selected ? `0 0 22px ${pantheon.accent}66` : 'none' }}
                />
                <span className="font-myth text-xs font-bold tracking-wider" style={{ color: selected ? pantheon.accent : '#94A3B8' }}>{c.name}</span>
              </button>
            );
          })}
        </div>
      </div>
    </Section>
  );
}
