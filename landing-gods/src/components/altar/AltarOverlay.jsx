import { Coins, Crown, LogOut, Play, Swords } from '../ui/icons';
import { DEMO, DEMO_PLAYERS, rankOf } from '../../game/altarEngine';
import { TICKET } from '../../data/gameData';
import { formatUsdc } from '../../utils/money';

const HOW_TO = [
  { icon: Crown, text: 'Toca el altar. Cada 15 s de juego que lo mantengas, ganas 0.05 USDC.' },
  { icon: Coins, text: 'Recoge cofres de 0.10 USDC y llévalos al santuario. Si te golpean antes, los sueltas.' },
  { icon: Swords, text: 'Toca al rival que tenga el altar para sacarlo de ahí.' },
  { icon: LogOut, text: 'Si abandonas, pierdes todo lo ganado y se reparte entre los demás.' },
];

function Shell({ children }) {
  return (
    <div className="absolute inset-0 z-10 flex items-center justify-center bg-[#090B0E]/88 backdrop-blur-[2px] p-4 fade-in overflow-y-auto">
      <div className="w-full max-w-md text-center">{children}</div>
    </div>
  );
}

export default function AltarOverlay({ state, onStart }) {
  if (state.phase === 'idle') {
    return (
      <Shell>
        <p className="font-mono-num text-xs tracking-[0.25em] text-[#14F195] mb-2">CONTRATO · ALTAR DE LA FE</p>
        <h3 className="text-2xl md:text-3xl font-black mb-1">
          <span className="text-gold">0.40 USDC</span> en juego
        </h3>
        <p className="text-xs text-slate-400 mb-5">Juegas con Inti contra Zeus, Ra y Amaterasu. Dura 3 min de juego (30 s reales).</p>
        <ul className="space-y-2.5 text-left mb-6">
          {HOW_TO.map(({ icon: Icon, text }) => (
            <li key={text} className="flex items-start gap-3 text-sm text-slate-200">
              <Icon size={18} className="text-[#EAB308] shrink-0 mt-0.5" /> {text}
            </li>
          ))}
        </ul>
        <button onClick={onStart} className="btn-gold"><Play size={18} fill="currentColor" /> Empezar</button>
      </Shell>
    );
  }

  if (state.phase === 'ended') {
    const mine = state.earnings.you;
    const rank = rankOf(state.earnings);
    const leader = DEMO_PLAYERS.find((p) => p.id === Object.entries(state.earnings).sort((a, b) => b[1] - a[1])[0][0]);
    return (
      <Shell>
        <p className="font-mono-num text-xs tracking-[0.25em] text-[#14F195] mb-2">CONTRATO CERRADO</p>
        <h3 className="text-3xl md:text-4xl font-black mb-1">
          Ganaste <span className="text-gold">{formatUsdc(mine)}</span> USDC
        </h3>
        <p className="text-sm text-slate-300 mb-1">
          {rank === 1 ? '¡Terminaste primero!' : `Terminaste #${rank} de 4. Lideró ${leader.name}.`}
        </p>
        <p className="text-xs text-slate-400 mb-1">{state.ticksPaid} de {DEMO.maxTicks} ticks pagados · {state.lootSecured} cofres asegurados.</p>
        <p className="text-xs text-slate-500 mb-6">Tu ticket fue {formatUsdc(TICKET)} USDC. En la partida real aún quedan Eclipse Final y premios por ganar.</p>
        <div className="flex flex-wrap justify-center gap-3">
          <button onClick={onStart} className="btn-gold">Revancha</button>
          <a href="#tesoro" className="btn-ghost">Ver el pozo</a>
        </div>
      </Shell>
    );
  }

  if (state.phase === 'abandoned') {
    const { total, shares } = state.forfeit;
    return (
      <Shell>
        <LogOut size={38} className="mx-auto text-[#EF4444] mb-2" />
        <h3 className="text-2xl md:text-3xl font-black mb-2">Abandonaste</h3>
        {total > 0 ? (
          <>
            <p className="text-slate-300 mb-3">
              Perdiste <span className="font-mono-num text-[#EF4444]">{formatUsdc(total)}</span> USDC. Se repartieron en partes iguales entre los 3 que se quedaron:
            </p>
            <p className="font-mono-num text-sm text-[#14F195] bg-black/40 rounded-lg px-3 py-2 mb-3">
              {shares.map((s) => s.units.toLocaleString('en-US')).join(' / ')} unidades
            </p>
            <p className="text-xs text-slate-500 mb-6">El sobrante de 1 unidad va al primero en el orden de la partida (método del mayor resto). El pozo sigue sumando exactamente lo mismo.</p>
          </>
        ) : (
          <p className="text-sm text-slate-300 mb-6">Aún no habías ganado nada, así que no perdiste botín. Pero el ticket de 2.00 USDC no se reembolsa.</p>
        )}
        <button onClick={onStart} className="btn-gold">Intentar de nuevo</button>
      </Shell>
    );
  }

  return null;
}
