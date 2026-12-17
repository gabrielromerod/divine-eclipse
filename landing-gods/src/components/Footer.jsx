import { Sun } from './ui/icons';
import { GAME } from '../data/gameData';

export default function Footer() {
  return (
    <footer className="border-t border-[#232A36] bg-[#06080B]">
      <div className="max-w-7xl mx-auto px-4 md:px-6 py-12">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-6 mb-8">
          <div className="flex items-center gap-2 font-myth font-black tracking-widest text-[#EAB308]">
            <Sun size={20} /> {GAME.name.toUpperCase()}
          </div>
          <nav className="flex flex-wrap gap-x-6 gap-y-2 text-sm text-slate-400" aria-label="Pie de página">
            <a href="#partida" className="hover:text-white">La partida</a>
            <a href="#campeones" className="hover:text-white">Campeones</a>
            <a href="#faq" className="hover:text-white">Preguntas</a>
            <a href={GAME.repoUrl} target="_blank" rel="noreferrer" className="hover:text-white">Repositorio</a>
          </nav>
        </div>

        <div className="rounded-xl border border-[#B91C1C]/60 bg-[#B91C1C]/10 p-5 flex gap-4 items-start">
          <span className="shrink-0 px-2 py-1 rounded bg-[#B91C1C] text-white text-sm font-black">+18</span>
          <div className="text-sm text-slate-300">
            <p className="font-semibold text-slate-100 mb-1">Esta edición usa USDC de prueba en Solana Devnet, sin valor monetario.</p>
            <p className="text-slate-400">
              El juego apunta a usar fondos reales en el futuro. Entonces será solo para mayores de 18 años, jugar implicará riesgo de perder tu entrada y se distribuirá de forma directa en la web, no por Google Play.
            </p>
          </div>
        </div>

        <p className="text-xs text-slate-500 mt-8 text-center">
          © {new Date().getFullYear()} {GAME.name} · {GAME.event} · Código bajo licencia MIT. Los colores y adornos son una convención del juego y no pretenden ser reconstrucciones históricas.
        </p>
      </div>
    </footer>
  );
}
