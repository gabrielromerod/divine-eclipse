import { useEffect, useMemo, useReducer } from 'react';
import { Coins, Crown, LogOut, Timer } from './ui/icons';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import AltarBoard from './altar/AltarBoard';
import AltarOverlay from './altar/AltarOverlay';
import D3BalanceBars from './charts/D3BalanceBars';
import D3EarningsLine from './charts/D3EarningsLine';
import { DEMO, DEMO_PLAYERS, altarReducer, carrying, contractRemaining, createInitialState, gameClock } from '../game/altarEngine';
import { USDC, formatUsdc } from '../utils/money';
import { trackEvent } from '../utils/analytics';

const FEED_TONES = { good: 'text-[#14F195]', bad: 'text-[#F87171]', neutral: 'text-slate-300' };

export default function AltarDemo() {
  const [state, dispatch] = useReducer(altarReducer, undefined, createInitialState);
  const playing = state.phase === 'playing';
  const canCapture = playing && state.altarOwner !== 'you' && state.ticksPaid < DEMO.maxTicks;
  const canHit = playing && state.step >= state.attackReadyAt;
  const holding = carrying(state);

  useEffect(() => {
    if (!playing) return undefined;
    const id = setInterval(() => {
      dispatch({ type: 'tick', captureRoll: Math.random(), capturePick: Math.random(), hitRoll: Math.random(), hitPick: Math.random() });
    }, DEMO.stepMs);
    return () => clearInterval(id);
  }, [playing]);

  const finished = state.phase === 'ended';
  const finalEarnings = state.earnings.you;
  useEffect(() => {
    if (finished) trackEvent('demo_finished', { earned_usdc: finalEarnings / USDC });
  }, [finished, finalEarnings]);

  const bars = useMemo(
    () =>
      DEMO_PLAYERS.map((p) => ({
        id: p.id,
        label: p.name,
        value: state.earnings[p.id] / USDC,
        color: p.color,
        active: !(p.id === 'you' && state.phase === 'abandoned'),
      })),
    [state.earnings, state.phase]
  );
  const history = useMemo(() => state.history.map((u) => u / USDC), [state.history]);

  const start = () => {
    trackEvent('demo_start');
    dispatch({ type: 'start' });
  };
  const capture = () => {
    if (canCapture) trackEvent('demo_capture_altar');
    dispatch({ type: 'capture' });
  };
  const abandon = () => {
    trackEvent('demo_abandon', { forfeited_usdc: state.earnings.you / USDC });
    dispatch({ type: 'abandon' });
  };

  const owner = DEMO_PLAYERS.find((p) => p.id === state.altarOwner);

  return (
    <Section id="demo" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading
        eyebrow="Demo jugable · sin wallet"
        title="Mantén el altar. Asegura el botín."
        subtitle="Una simulación de 30 segundos con las reglas reales del contrato Altar de la Fe. Los centavos salen del pozo, no de tus rivales."
      />

      <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
        <div className="lg:col-span-3 stone-card rounded-2xl overflow-hidden">
          <div className="flex items-center justify-between gap-3 px-4 py-3 border-b border-[#232A36] bg-black/30">
            <div>
              <div className="text-[10px] uppercase tracking-widest text-slate-500">Tus ganancias</div>
              <div className="font-mono-num text-2xl font-bold text-[#FACC15] leading-none">{formatUsdc(state.earnings.you)} <span className="text-xs text-slate-400">USDC</span></div>
            </div>
            <div className="flex items-center gap-1.5 font-mono-num text-xl font-bold">
              <Timer size={18} className="text-slate-400" /> {gameClock(state.step)}<span className="text-xs text-slate-500">/ 3:00</span>
            </div>
            <div className="text-right">
              <div className="text-[10px] uppercase tracking-widest text-slate-500">Altar</div>
              <div className="text-sm font-bold" style={{ color: owner?.color ?? '#94A3B8' }}>{owner ? (owner.id === 'you' ? 'Es tuyo' : owner.name) : 'Libre'}</div>
            </div>
          </div>

          <div className="relative">
            <AltarBoard
              state={state}
              canCapture={canCapture}
              canHit={canHit}
              onCapture={capture}
              onHit={(targetId) => dispatch({ type: 'attack', targetId })}
              onPickLoot={(lootId) => dispatch({ type: 'pickLoot', lootId })}
              onSecure={() => dispatch({ type: 'secureLoot' })}
            />
            <AltarOverlay state={state} onStart={start} />
          </div>

          <div className="flex flex-wrap gap-3 p-4 border-t border-[#232A36]">
            <button onClick={capture} disabled={!canCapture} className="btn-gold flex-1 py-3 text-sm">
              <Crown size={16} /> {state.altarOwner === 'you' ? 'Defendiendo el altar' : 'Tomar el altar'}
            </button>
            <button onClick={() => dispatch({ type: 'secureLoot' })} disabled={!holding} className="btn-ghost flex-1 py-3 text-sm">
              <Coins size={16} /> Asegurar botín
            </button>
            <button
              onClick={abandon}
              disabled={!playing}
              className="flex-1 inline-flex items-center justify-center gap-2 py-3 px-4 rounded border border-[#B91C1C] text-[#F87171] hover:bg-[#B91C1C]/15 font-semibold text-sm cursor-pointer disabled:opacity-40 disabled:cursor-not-allowed transition"
            >
              <LogOut size={16} /> Abandonar
            </button>
          </div>
        </div>

        <aside className="lg:col-span-2 flex flex-col gap-6">
          <div className="stone-card rounded-2xl p-5">
            <div className="flex items-center justify-between mb-1">
              <h3 className="text-base font-bold">Ganancias en vivo</h3>
              <span className="text-[11px] font-mono-num text-[#14F195]">MagicBlock</span>
            </div>
            <p className="text-xs text-slate-400 mb-3">En el juego real cada acreditación se registra al instante, sin gas en pleno combate.</p>
            <D3BalanceBars data={bars} minMax={0.4} />
          </div>
          <div className="stone-card rounded-2xl p-5">
            <div className="flex items-baseline justify-between mb-2">
              <h3 className="text-base font-bold">Presupuesto del contrato</h3>
              <span className="font-mono-num text-sm text-[#FFE49B]">{formatUsdc(contractRemaining(state))} / 0.40</span>
            </div>
            <div className="h-2 rounded-full bg-[#1E2530] overflow-hidden mb-2">
              <div className="h-full bg-gradient-to-r from-[#CA8A04] to-[#FDE047] transition-[width] duration-500" style={{ width: `${(contractRemaining(state) / (DEMO.maxTicks * DEMO.tickUnits)) * 100}%` }} />
            </div>
            <p className="text-xs text-slate-400">{state.ticksPaid} de {DEMO.maxTicks} ticks pagados. Lo que nadie cobra vuelve al presupuesto.</p>
            <div className="mt-3">
              <D3EarningsLine history={history} totalTicks={DEMO.contractSteps} baseline={0} pad={0.05} />
            </div>
          </div>
          <div className="stone-card rounded-2xl p-5 flex-1">
            <h3 className="text-base font-bold mb-3">Combate</h3>
            <ul className="space-y-1.5 text-sm min-h-[7.5rem]" aria-live="polite">
              {state.feed.length === 0 && <li className="text-slate-500">Empieza para ver la acción.</li>}
              {state.feed.map((entry) => (
                <li key={entry.id} className={`fade-in ${FEED_TONES[entry.tone]}`}>{entry.text}</li>
              ))}
            </ul>
          </div>
        </aside>
      </div>
    </Section>
  );
}
