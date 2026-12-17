/**
 * Motor de la demo "Altar de la Fe". Reducer puro: la aleatoriedad llega en las acciones,
 * así el estado es reproducible y seguro con React StrictMode.
 *
 * Reglas tomadas de docs/07-economy.md:
 *  - El altar paga 0.05 USDC por cada 15 s de control, hasta 8 pagos por contrato (0.40 USDC).
 *    El dinero sale de la reserva del contrato, no se le quita a otros jugadores.
 *  - El botín (0.10 USDC) debe llevarse a un santuario para asegurarse. Si el portador
 *    recibe daño antes, el botín cae al mapa.
 *  - Abandonar pierde todo lo acreditado y se reparte en partes iguales (mayor resto) entre
 *    los demás. El ticket no se reembolsa.
 *  - Todo en unidades base enteras (1 USDC = 1,000,000).
 */
import { splitEvenly } from '../utils/money';

export const DEMO = {
  tickUnits: 50_000, // 0.05 USDC por tick
  maxTicks: 8,
  stepMs: 500, // un paso real = 3 s de juego
  gameSecondsPerStep: 3,
  tickEverySteps: 5, // 15 s de juego
  contractSteps: 60, // el contrato expira a los 180 s de juego
  lootUnits: 100_000, // 0.10 USDC
  lootSpawnSteps: [6, 20, 34],
  lootSpots: [
    { x: 92, y: 232 },
    { x: 318, y: 210 },
    { x: 205, y: 262 },
  ],
  youShieldSteps: 4,
  rivalCaptureFree: 0.22,
  rivalCaptureOwned: 0.07,
  rivalHit: 0.05,
  attackCooldown: 3,
};

export const DEMO_PLAYERS = [
  { id: 'you', name: 'Tú', god: 'Inti', slug: 'inti', color: '#FFB433', home: { x: 76, y: 232 } },
  { id: 'zeus', name: 'Zeus', god: 'Zeus', slug: 'zeus', color: '#6FA0FF', home: { x: 76, y: 70 } },
  { id: 'ra', name: 'Ra', god: 'Ra', slug: 'ra', color: '#2BC2CE', home: { x: 324, y: 70 } },
  { id: 'amaterasu', name: 'Amaterasu', god: 'Amaterasu', slug: 'amaterasu', color: '#F0657C', home: { x: 324, y: 232 } },
];

export const ALTAR = { x: 200, y: 150 };
export const SANCTUARY = { x: 54, y: 262 };

const RIVALS = DEMO_PLAYERS.filter((p) => p.id !== 'you');
const pick = (list, roll) => list[Math.min(list.length - 1, Math.floor(roll * list.length))];
const nameOf = (id) => DEMO_PLAYERS.find((p) => p.id === id).name;

export function createInitialState() {
  return {
    phase: 'idle', // idle | playing | ended | abandoned
    step: 0,
    earnings: Object.fromEntries(DEMO_PLAYERS.map((p) => [p.id, 0])),
    history: [0],
    altarOwner: null,
    holdSteps: 0,
    ticksPaid: 0,
    youShieldUntil: 0,
    attackReadyAt: 0,
    loot: [], // { id, spot, state: 'ground' | 'carried' }
    nextLoot: 0,
    lootSecured: 0,
    feed: [],
    floaters: [],
    nextId: 1,
    forfeit: null, // { total, shares: [{id, units}] }
  };
}

const addFeed = (state, text, tone = 'neutral') => ({
  ...state,
  feed: [{ id: state.nextId, text, tone }, ...state.feed].slice(0, 5),
  nextId: state.nextId + 1,
});

const addFloater = (state, text, color, at) => ({
  ...state,
  floaters: [...state.floaters, { id: state.nextId, text, color, ...at }].slice(-8),
  nextId: state.nextId + 1,
});

export const contractRemaining = (state) => (DEMO.maxTicks - state.ticksPaid) * DEMO.tickUnits;
export const carrying = (state) => state.loot.some((l) => l.state === 'carried');

function payAltarTick(state) {
  if (!state.altarOwner || state.ticksPaid >= DEMO.maxTicks) return state;
  const holdSteps = state.holdSteps + 1;
  if (holdSteps < DEMO.tickEverySteps) return { ...state, holdSteps };
  const owner = state.altarOwner;
  const earnings = { ...state.earnings, [owner]: state.earnings[owner] + DEMO.tickUnits };
  let next = { ...state, earnings, holdSteps: 0, ticksPaid: state.ticksPaid + 1 };
  if (owner === 'you') {
    next = addFloater(next, '+0.05', '#14F195', ALTAR);
    next = addFeed(next, `Tick ${next.ticksPaid} de ${DEMO.maxTicks}: +0.05 USDC asegurados.`, 'good');
  }
  return next;
}

function spawnLoot(state) {
  if (state.nextLoot >= DEMO.lootSpawnSteps.length || state.step < DEMO.lootSpawnSteps[state.nextLoot]) return state;
  const loot = { id: state.nextId, spot: state.nextLoot, state: 'ground' };
  return addFeed({ ...state, loot: [...state.loot, loot], nextLoot: state.nextLoot + 1, nextId: state.nextId + 1 }, 'Apareció un cofre de botín (0.10 USDC).', 'neutral');
}

function rivalsContest(state, roll, pickRoll) {
  const shielded = state.altarOwner === 'you' && state.step < state.youShieldUntil;
  const chance = state.altarOwner === null ? DEMO.rivalCaptureFree : state.altarOwner === 'you' ? DEMO.rivalCaptureOwned : 0;
  if (shielded || roll >= chance) return state;
  const rival = pick(RIVALS, pickRoll);
  const tone = state.altarOwner === 'you' ? 'bad' : 'neutral';
  const text = state.altarOwner === 'you' ? `${rival.name} te arrebató el altar. Los 0.05 ya cobrados siguen siendo tuyos.` : `${rival.name} tomó el altar.`;
  return addFeed({ ...state, altarOwner: rival.id, holdSteps: 0 }, text, tone);
}

function rivalHitsYou(state, roll, pickRoll) {
  if (roll >= DEMO.rivalHit) return state;
  const rival = pick(RIVALS, pickRoll);
  if (carrying(state)) {
    const loot = state.loot.map((l) => (l.state === 'carried' ? { ...l, state: 'ground' } : l));
    return addFeed({ ...state, loot }, `${rival.name} te golpeó. Soltaste el botín antes de asegurarlo.`, 'bad');
  }
  if (state.altarOwner === 'you') {
    return addFeed({ ...state, altarOwner: null, holdSteps: 0 }, `${rival.name} te golpeó y soltaste el altar.`, 'bad');
  }
  return state;
}

export function altarReducer(state, action) {
  switch (action.type) {
    case 'start':
      return addFeed({ ...createInitialState(), phase: 'playing' }, 'Contrato "Altar de la Fe" activo: 0.40 USDC en juego.', 'good');

    case 'reset':
      return createInitialState();

    case 'capture': {
      if (state.phase !== 'playing' || state.altarOwner === 'you' || state.ticksPaid >= DEMO.maxTicks) return state;
      const next = { ...state, altarOwner: 'you', holdSteps: 0, youShieldUntil: state.step + DEMO.youShieldSteps };
      return addFeed(next, 'Tomaste el altar. Cada 15 s de control pagan 0.05 USDC.', 'good');
    }

    case 'attack': {
      const canHit = state.phase === 'playing' && state.altarOwner && state.altarOwner !== 'you' && state.step >= state.attackReadyAt;
      if (!canHit || action.targetId !== state.altarOwner) return state;
      const next = { ...state, altarOwner: null, holdSteps: 0, attackReadyAt: state.step + DEMO.attackCooldown };
      return addFeed(next, `Golpeaste a ${nameOf(action.targetId)} y soltó el altar. ¡Tómalo!`, 'good');
    }

    case 'pickLoot': {
      if (state.phase !== 'playing' || carrying(state)) return state;
      const target = state.loot.find((l) => l.id === action.lootId && l.state === 'ground');
      if (!target) return state;
      const loot = state.loot.map((l) => (l.id === target.id ? { ...l, state: 'carried' } : l));
      return addFeed({ ...state, loot }, 'Llevas un cofre. Asegúralo en el santuario antes de que te golpeen.', 'neutral');
    }

    case 'secureLoot': {
      if (state.phase !== 'playing' || !carrying(state)) return state;
      const loot = state.loot.filter((l) => l.state !== 'carried');
      const earnings = { ...state.earnings, you: state.earnings.you + DEMO.lootUnits };
      let next = { ...state, loot, earnings, lootSecured: state.lootSecured + 1 };
      next = addFloater(next, '+0.10', '#FACC15', SANCTUARY);
      return addFeed(next, 'Botín asegurado: +0.10 USDC. Ya no se puede perder.', 'good');
    }

    case 'tick': {
      if (state.phase !== 'playing') return state;
      let next = { ...state, step: state.step + 1 };
      next = payAltarTick(next);
      next = spawnLoot(next);
      next = rivalsContest(next, action.captureRoll, action.capturePick);
      next = rivalHitsYou(next, action.hitRoll, action.hitPick);
      next = { ...next, history: [...next.history, next.earnings.you] };
      if (next.step >= DEMO.contractSteps) {
        next = addFeed({ ...next, phase: 'ended' }, 'El contrato expiró. El saldo sin pagar vuelve al presupuesto.', 'good');
      }
      return next;
    }

    case 'abandon': {
      if (state.phase !== 'playing') return state;
      const total = state.earnings.you;
      const parts = splitEvenly(total, RIVALS.length);
      const shares = RIVALS.map((r, i) => ({ id: r.id, units: parts[i] }));
      const earnings = { ...state.earnings, you: 0 };
      shares.forEach((s) => { earnings[s.id] += s.units; });
      const altarOwner = state.altarOwner === 'you' ? null : state.altarOwner;
      const next = { ...state, phase: 'abandoned', earnings, altarOwner, forfeit: { total, shares }, loot: state.loot.filter((l) => l.state !== 'carried') };
      return addFeed(next, 'Abandonaste. Perdiste todo lo acreditado y no hay reembolso del ticket.', 'bad');
    }

    default:
      return state;
  }
}

export function rankOf(earnings, id = 'you') {
  const sorted = Object.entries(earnings).sort((a, b) => b[1] - a[1]);
  return sorted.findIndex(([key]) => key === id) + 1;
}

export const gameClock = (step) => {
  const seconds = step * DEMO.gameSecondsPerStep;
  return `${Math.floor(seconds / 60)}:${String(seconds % 60).padStart(2, '0')}`;
};
