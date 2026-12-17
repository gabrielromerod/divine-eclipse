import { ARENA, CHAMPIONS, PANTHEONS } from '../data/gameData';

const STATS = [
  { value: CHAMPIONS.length, label: 'Campeones' },
  { value: PANTHEONS.length, label: 'Panteones' },
  { value: `${ARENA.size} m`, label: 'Arena cuadrada' },
  { value: '15 min', label: 'Por partida' },
  { value: '2.00', label: 'USDC por ticket' },
];

export default function StatStrip() {
  return (
    <div className="border-y border-[#232A36] bg-[#0B0E14]">
      <dl className="max-w-7xl mx-auto px-4 md:px-6 py-8 grid grid-cols-2 md:grid-cols-5 gap-6 text-center">
        {STATS.map((s) => (
          <div key={s.label}>
            <dd className="font-myth text-3xl md:text-4xl font-black text-gold">{s.value}</dd>
            <dt className="text-xs uppercase tracking-widest text-slate-400 mt-1">{s.label}</dt>
          </div>
        ))}
      </dl>
    </div>
  );
}
