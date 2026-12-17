import { useState } from 'react';
import { CircleCheck, CircleDashed, Clock } from './ui/icons';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import { FLOW_STEPS, PROJECT_STATUS } from '../data/gameData';
import { trackEvent } from '../utils/analytics';

const STATE_STYLE = {
  done: { icon: CircleCheck, color: '#14F195', label: 'Listo' },
  partial: { icon: Clock, color: '#EAB308', label: 'En curso' },
  planned: { icon: CircleDashed, color: '#94A3B8', label: 'Planeado' },
};

export default function TechSection() {
  const [active, setActive] = useState(0);
  const step = FLOW_STEPS[active];

  return (
    <Section id="tecnologia" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading
        eyebrow="Por dentro"
        title="Rápido como un juego, seguro como Solana"
        subtitle="Durante la pelea todo ocurre en un rollup de MagicBlock. Al final se hace un solo pago a tu wallet."
      />

      <ol className="grid grid-cols-2 md:grid-cols-6 gap-3 mb-6">
        {FLOW_STEPS.map((s, i) => (
          <li key={s.key} className="relative">
            <button
              onClick={() => {
                setActive(i);
                trackEvent('flow_step', { step: s.key });
              }}
              aria-current={i === active}
              className={`w-full h-full rounded-xl border px-3 py-4 text-left cursor-pointer transition ${i === active ? 'border-[#14F195] bg-[#14F195]/10' : 'border-[#232A36] bg-[#0B0E14] hover:border-[#14F195]/40'}`}
            >
              <span className="font-mono-num text-xs text-[#14F195]">{String(i + 1).padStart(2, '0')}</span>
              <span className="block text-sm font-semibold leading-snug mt-1">{s.title}</span>
            </button>
          </li>
        ))}
      </ol>
      <div className="stone-card rounded-2xl p-6 mb-14 fade-in" key={step.key} aria-live="polite">
        <p className="text-slate-200">{step.desc}</p>
      </div>

      <h3 className="text-center text-2xl font-bold mb-2">Estado del proyecto</h3>
      <p className="text-center text-slate-400 mb-8">Lo que ya funciona y lo que falta, sin adornos.</p>
      <ul className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {PROJECT_STATUS.map((item) => {
          const style = STATE_STYLE[item.state];
          const Icon = style.icon;
          return (
            <li key={item.area} className="stone-card rounded-xl p-5 flex gap-4">
              <Icon size={22} style={{ color: style.color }} className="shrink-0 mt-0.5" />
              <div>
                <div className="flex flex-wrap items-center gap-2 mb-1">
                  <h4 className="font-bold text-sm">{item.area}</h4>
                  <span className="text-[10px] uppercase tracking-wider px-2 py-0.5 rounded-full border" style={{ color: style.color, borderColor: `${style.color}66` }}>{style.label}</span>
                </div>
                <p className="text-sm text-slate-400">{item.note}</p>
              </div>
            </li>
          );
        })}
      </ul>
    </Section>
  );
}
