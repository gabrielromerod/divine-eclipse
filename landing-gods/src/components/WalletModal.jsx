import { useState } from 'react';
import { CircleCheck, Lock } from './ui/icons';
import Modal from './ui/Modal';
import { ARMOR, TICKET, armorDurability } from '../data/gameData';
import { USDC, formatUsdc } from '../utils/money';
import { trackEvent } from '../utils/analytics';

const WALLETS = ['Phantom', 'Solflare'];

/** Simulación del flujo de entrada: wallet → ticket fijo → armadura opcional. No toca wallets reales. */
export default function WalletModal({ onClose }) {
  const [wallet, setWallet] = useState(null);
  const [stake, setStake] = useState(0);
  const [confirmed, setConfirmed] = useState(false);
  const total = TICKET + Math.round(stake * USDC);

  const confirm = () => {
    trackEvent('entry_simulated', { wallet, armor_usdc: stake });
    setConfirmed(true);
  };

  return (
    <Modal label="Simular entrada a una partida" onClose={onClose}>
      {confirmed ? (
        <div className="text-center py-4">
          <CircleCheck size={44} className="mx-auto text-[#14F195] mb-3" />
          <h3 className="text-2xl font-bold mb-2">Entrada simulada</h3>
          <p className="text-slate-300 mb-1">
            Pagarías <span className="font-mono-num text-[#FACC15]">{formatUsdc(total)} USDC</span> de prueba desde {wallet}.
          </p>
          <p className="text-sm text-slate-400 mb-6">En el juego real, el ticket queda en custodia del programa en Solana Devnet. Esta demo no movió nada.</p>
          <button onClick={onClose} className="btn-gold">Entendido</button>
        </div>
      ) : (
        <>
          <h3 className="text-2xl font-bold text-gold mb-1">Simula tu entrada</h3>
          <p className="text-xs text-slate-500 mb-6">USDC de prueba en Devnet, sin valor. No se conecta ninguna wallet real.</p>

          <p className="text-sm font-semibold mb-2">1. Elige tu wallet de Solana</p>
          <div className="grid grid-cols-2 gap-2 mb-6">
            {WALLETS.map((w) => (
              <button
                key={w}
                onClick={() => setWallet(w)}
                aria-pressed={wallet === w}
                className={`py-3 rounded-lg border font-semibold cursor-pointer transition ${wallet === w ? 'border-[#EAB308] text-[#EAB308] bg-[#EAB308]/10' : 'border-[#232A36] text-slate-300 hover:border-slate-500'}`}
              >
                {w}
              </button>
            ))}
          </div>

          <p className="text-sm font-semibold mb-1">2. Ticket</p>
          <p className="flex items-center gap-2 text-sm text-slate-300 mb-5"><Lock size={14} className="text-[#EAB308]" /> {formatUsdc(TICKET)} USDC fijos para todos los jugadores.</p>

          <div className="flex justify-between text-sm font-semibold mb-1">
            <label htmlFor="entry-armor">3. Armadura (opcional)</label>
            <span className="font-mono-num text-[#14F195]">{stake.toFixed(1)} USDC</span>
          </div>
          <input id="entry-armor" type="range" min="0" max={ARMOR.maxStake} step="0.5" value={stake} onChange={(e) => setStake(Number(e.target.value))} className="w-full accent-[#EAB308] cursor-pointer" />
          <p className="text-xs text-slate-400 mt-1 mb-6">Durabilidad: {armorDurability(Math.round(stake * USDC))} (sin apostar, 100). Lo que no se rompa te vuelve al final.</p>

          <button disabled={!wallet} onClick={confirm} className="btn-gold w-full">
            {wallet ? `Entrar con ${formatUsdc(total)} USDC` : 'Elige una wallet'}
          </button>
        </>
      )}
    </Modal>
  );
}
