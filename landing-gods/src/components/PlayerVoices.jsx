import { CircleCheck, Quote } from './ui/icons';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import { PLAYER_VOICES } from '../data/gameData';

export default function PlayerVoices() {
  return (
    <Section id="jugadores" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading
        eyebrow="Hablamos con jugadores"
        title="Lo pidieron. Lo diseñamos."
        subtitle="Esto nos dijeron los jugadores antes de cerrar las reglas, y cómo lo resolvimos."
      />
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        {PLAYER_VOICES.map((v) => (
          <article key={v.profile} className="stone-card rounded-2xl p-6 flex flex-col">
            <Quote size={28} className="text-[#EAB308]/60 mb-3" />
            <p className="text-slate-200 italic mb-4 flex-1">“{v.quote}”</p>
            <p className="text-xs font-mono-num uppercase tracking-wider text-slate-500 mb-4">— {v.profile}</p>
            <div className="pt-4 border-t border-[#232A36] flex gap-3">
              <CircleCheck size={18} className="text-[#14F195] shrink-0 mt-0.5" />
              <p className="text-sm text-slate-300">{v.solution}</p>
            </div>
          </article>
        ))}
      </div>
    </Section>
  );
}
