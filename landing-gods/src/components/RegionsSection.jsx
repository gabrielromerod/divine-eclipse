import { useState } from 'react';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import { REGIONS, pantheonByKey } from '../data/gameData';
import { trackEvent } from '../utils/analytics';

export default function RegionsSection() {
  const [key, setKey] = useState('inca');
  const region = REGIONS.find((r) => r.key === key);
  const pantheon = pantheonByKey(region.pantheon);

  return (
    <Section id="arena" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading
        eyebrow="La arena · 160 × 160 m"
        title="Cuatro regiones, un santuario en el centro"
        subtitle="Cada región tiene su propio terreno y su propio peligro. El centro es neutral y lleva a las cuatro."
      />

      <div role="tablist" aria-label="Regiones de la arena" className="flex flex-wrap justify-center gap-2 mb-8">
        {REGIONS.map((r) => {
          const p = pantheonByKey(r.pantheon);
          const selected = r.key === key;
          return (
            <button
              key={r.key}
              role="tab"
              aria-selected={selected}
              onClick={() => {
                setKey(r.key);
                trackEvent('region_select', { region: r.key });
              }}
              className={`px-5 py-2.5 rounded-lg border font-myth font-bold tracking-wider text-sm cursor-pointer transition ${selected ? 'text-black' : 'border-[#232A36] text-slate-300 hover:border-white/30'}`}
              style={selected ? { background: p.accent, borderColor: p.accent } : undefined}
            >
              {r.name} <span className={`font-sans font-normal text-xs ${selected ? 'text-black/70' : 'text-slate-500'}`}>· {r.side}</span>
            </button>
          );
        })}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-5 gap-6 items-stretch">
        <figure key={key} className="lg:col-span-3 rounded-2xl overflow-hidden border border-[#232A36] fade-in shadow-2xl">
          <img src={`/media/regions/${key}.webp`} alt={`Vista isométrica de la región ${region.name}`} width="1400" height="700" loading="lazy" className="w-full h-full object-cover min-h-[220px]" />
        </figure>

        <div key={`${key}-info`} className="lg:col-span-2 stone-card rounded-2xl p-6 md:p-7 fade-in" style={{ borderTop: `3px solid ${pantheon.accent}` }}>
          <p className="font-mono-num text-xs tracking-widest uppercase mb-1" style={{ color: pantheon.accent }}>Inspirada en {region.site}</p>
          <h3 className="text-2xl font-bold mb-3">{region.name}</h3>
          <p className="text-sm text-slate-300 mb-5">{region.look}</p>
          <dl className="space-y-4 text-sm">
            <div>
              <dt className="text-xs uppercase tracking-wider text-slate-500 mb-0.5">Terreno</dt>
              <dd className="text-slate-300">{region.rule}</dd>
            </div>
            <div>
              <dt className="text-xs uppercase tracking-wider text-slate-500 mb-0.5">Evento regional</dt>
              <dd className="text-slate-300">{region.event}</dd>
            </div>
            <div>
              <dt className="text-xs uppercase tracking-wider text-slate-500 mb-0.5">Bendición del jefe (90 s)</dt>
              <dd style={{ color: pantheon.accent }}>{region.blessing}</dd>
            </div>
          </dl>
        </div>
      </div>

      <p className="text-center text-sm text-slate-500 mt-6 max-w-3xl mx-auto">
        Cada región tiene campamentos de criaturas míticas y un jefe junto a su monumento. Los monstruos dan experiencia, nunca USDC.
      </p>
    </Section>
  );
}
