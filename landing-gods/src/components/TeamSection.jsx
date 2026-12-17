import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import { GAME, TEAM } from '../data/gameData';

export default function TeamSection() {
  return (
    <Section id="equipo" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading eyebrow="Equipo" title="Hecho para Solana Blitz v11" subtitle="Cuatro personas, una semana, online." />
      <ul className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
        {TEAM.map((m) => (
          <li key={m.name} className="stone-card rounded-2xl p-6">
            <p className="font-myth font-bold text-lg leading-snug mb-4">{m.name}</p>
            <div className="flex gap-4 text-sm">
              <a href={m.linkedin} target="_blank" rel="noreferrer" className="text-[#EAB308] hover:underline">LinkedIn</a>
              <a href={m.github} target="_blank" rel="noreferrer" className="text-[#EAB308] hover:underline">GitHub</a>
            </div>
          </li>
        ))}
      </ul>
      <p className="text-center mt-8">
        <a href={GAME.repoUrl} target="_blank" rel="noreferrer" className="btn-ghost">Ver el repositorio</a>
      </p>
    </Section>
  );
}
