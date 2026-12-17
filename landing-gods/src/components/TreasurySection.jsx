import { useMemo, useState } from 'react';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import D3PotDonut from './charts/D3PotDonut';
import { CONTRACTS, POT_MODES, POT_SPLIT, PRIZE_SPLIT, TICKET } from '../data/gameData';
import { formatUsdc, splitByPercent } from '../utils/money';
import { trackEvent } from '../utils/analytics';

export default function TreasurySection() {
  const [modeKey, setModeKey] = useState('mvp');
  const [activeKey, setActiveKey] = useState('contracts');
  const mode = POT_MODES.find((m) => m.key === modeKey);

  const pot = TICKET * mode.players;
  const amounts = useMemo(() => splitByPercent(pot, POT_SPLIT.map((s) => s.percent)), [pot]);
  const slices = useMemo(() => POT_SPLIT.map((s, i) => ({ ...s, units: amounts[i] })), [amounts]);
  const active = slices.find((s) => s.key === activeKey);
  const ascension = slices.find((s) => s.key === 'ascension');
  const prizes = splitByPercent(ascension.units, PRIZE_SPLIT.map((p) => p.percent));

  return (
    <Section id="tesoro" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading
        eyebrow="El Tesoro Divino"
        title="Todos pagan 2.00 USDC. El pozo se juega en vivo."
        subtitle="Cada ticket entra a un pozo compartido que queda en custodia de un programa en Solana. El pozo se reparte en cuatro partes que se ganan peleando."
      />

      <div className="flex justify-center mb-10">
        <div role="tablist" aria-label="Tamaño de la partida" className="inline-flex rounded-full border border-[#232A36] bg-[#0B0E14] p-1">
          {POT_MODES.map((m) => (
            <button
              key={m.key}
              role="tab"
              aria-selected={m.key === modeKey}
              onClick={() => {
                setModeKey(m.key);
                trackEvent('pot_mode', { mode: m.key });
              }}
              className={`px-4 sm:px-6 py-2 rounded-full text-sm font-semibold cursor-pointer transition ${m.key === modeKey ? 'bg-[#EAB308] text-black' : 'text-slate-300 hover:text-white'}`}
            >
              {m.label}
            </button>
          ))}
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-10 items-center">
        <div>
          <D3PotDonut slices={slices} activeKey={activeKey} onSelect={setActiveKey} centerValue={`${formatUsdc(pot)}`} centerLabel={`USDC · ${mode.players} × 2.00`} />
        </div>

        <div>
          <ul className="space-y-3">
            {slices.map((s) => {
              const selected = s.key === activeKey;
              return (
                <li key={s.key}>
                  <button
                    onClick={() => setActiveKey(s.key)}
                    onMouseEnter={() => setActiveKey(s.key)}
                    aria-pressed={selected}
                    className={`w-full text-left rounded-xl border px-5 py-4 cursor-pointer transition ${selected ? 'bg-white/[0.04]' : 'border-[#232A36] hover:border-white/20'}`}
                    style={selected ? { borderColor: s.color } : undefined}
                  >
                    <div className="flex items-center justify-between gap-3">
                      <span className="flex items-center gap-3 font-bold">
                        <span className="w-3 h-3 rounded-full" style={{ background: s.color }} /> {s.label}
                      </span>
                      <span className="font-mono-num text-sm text-slate-300">{s.percent}% · <strong className="text-white">{formatUsdc(s.units)}</strong> USDC</span>
                    </div>
                    {selected && <p className="text-sm text-slate-400 mt-2 fade-in">{s.desc}</p>}
                  </button>
                </li>
              );
            })}
          </ul>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mt-14">
        <div className="stone-card rounded-2xl p-6">
          <h3 className="text-xl font-bold mb-1">Premios finales</h3>
          <p className="text-sm text-slate-400 mb-5">Salen de Ascensión Divina ({formatUsdc(ascension.units)} USDC). Se suman a lo que ya ganaste en el camino.</p>
          <ul className="space-y-3">
            {PRIZE_SPLIT.map((p, i) => (
              <li key={p.place}>
                <div className="flex justify-between text-sm mb-1">
                  <span className="font-myth font-bold">{p.place} lugar</span>
                  <span className="font-mono-num text-[#FFE49B]">{formatUsdc(prizes[i])} USDC</span>
                </div>
                <div className="h-2 rounded-full bg-[#1E2530] overflow-hidden">
                  <div className="h-full rounded-full bg-gradient-to-r from-[#CA8A04] to-[#FDE047] transition-[width] duration-500" style={{ width: `${p.percent}%` }} />
                </div>
              </li>
            ))}
          </ul>
        </div>

        <div className="stone-card rounded-2xl p-6">
          <h3 className="text-xl font-bold mb-1">Contratos Divinos</h3>
          <p className="text-sm text-slate-400 mb-4">Aparece uno cada 90 s y dura 180 s. Máximo 3 activos a la vez. {active.key === 'contracts' ? 'Todo sale del 50% de contratos.' : ''}</p>
          <ul className="divide-y divide-[#232A36]">
            {CONTRACTS.map((c) => (
              <li key={c.name} className="flex items-start justify-between gap-4 py-2.5">
                <div>
                  <p className="font-semibold text-sm">{c.name}</p>
                  <p className="text-xs text-slate-400">{c.rule}</p>
                </div>
                <span className="font-mono-num text-sm text-[#14F195] whitespace-nowrap">{c.reward.toFixed(2)}</span>
              </li>
            ))}
          </ul>
        </div>
      </div>

      <p className="text-center text-xs text-slate-500 mt-8">
        Al cerrar la partida el pozo queda exactamente en cero: premios, contratos, botín, reembolsos y reserva suman lo mismo que los tickets.
      </p>
    </Section>
  );
}
