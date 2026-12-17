import { Plus } from './ui/icons';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import { FAQ } from '../data/gameData';
import { trackEvent } from '../utils/analytics';

export default function FAQSection() {
  return (
    <Section id="faq" className="max-w-3xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading eyebrow="Preguntas frecuentes" title="Todo claro antes de entrar" />
      <div className="space-y-3">
        {FAQ.map((item) => (
          <details
            key={item.q}
            className="group stone-card rounded-xl px-5 open:border-[#EAB308]/50"
            onToggle={(e) => e.currentTarget.open && trackEvent('faq_open', { question: item.q })}
          >
            <summary className="flex items-center justify-between gap-4 py-4 cursor-pointer list-none font-semibold [&::-webkit-details-marker]:hidden">
              {item.q}
              <Plus size={18} className="shrink-0 text-[#EAB308] transition group-open:rotate-45" />
            </summary>
            <p className="pb-5 text-slate-400 text-sm leading-relaxed">{item.a}</p>
          </details>
        ))}
      </div>
    </Section>
  );
}
