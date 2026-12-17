import Section from './ui/Section';
import IncaDivider from './ui/IncaDivider';
import { GAME } from '../data/gameData';

export default function FinalCTA({ onSimulate }) {
  return (
    <Section id="jugar" className="relative py-32 overflow-hidden">
      <img src="/media/scenes/eclipse-sky.webp" alt="" loading="lazy" className="absolute inset-0 w-full h-full object-cover opacity-40" />
      <div aria-hidden="true" className="absolute inset-0 bg-gradient-to-b from-[#090B0E] via-transparent to-[#090B0E]" />
      <div className="relative max-w-3xl mx-auto px-4 text-center">
        <h2 className="text-4xl md:text-6xl font-black leading-tight mb-4">
          {GAME.closing.split('. ')[0]}. <span className="text-gold">Sobrevive al eclipse.</span>
        </h2>
        <IncaDivider className="mx-auto mb-6" />
        <p className="text-slate-200 text-lg mb-10">Prueba la demo, mira cómo se juega el pozo o simula tu entrada a una partida.</p>
        <div className="flex flex-wrap justify-center gap-4">
          <a href="#demo" className="btn-gold text-lg">Jugar la demo</a>
          <button onClick={() => onSimulate('final_cta')} className="btn-ghost text-lg">Simular mi entrada</button>
        </div>
      </div>
    </Section>
  );
}
