import { useState } from 'react';
import { Coins, LogOut, Shield, Swords } from './ui/icons';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import D3ArmorCurve from './charts/D3ArmorCurve';
import { ARMOR, armorDurability } from '../data/gameData';
import { USDC, formatUsdc, splitByPercent } from '../utils/money';
import { trackEvent } from '../utils/analytics';

const RULES = [
  { icon: Shield, title: 'Antes del minuto 5 no se mueve dinero', text: 'Los golpes solo gastan la placa gratuita que fabricas con materiales del mapa (hasta 60 de durabilidad).' },
  { icon: Swords, title: 'Romper armadura paga en vivo', text: 'Si rompes una pieza pagada, ganas el 70% de su valor al instante y lo puedes gastar en tu propia armadura.' },
  { icon: Coins, title: 'Ayuda a los que van atrás', text: 'Los contratos personales se asignan primero a quien tiene menos armadura pagada. La Caza de Campeón apunta al que más tiene.' },
  { icon: LogOut, title: 'Abandonar no es escapar', text: 'Recuperas la armadura intacta (hasta tu apuesta original). Lo ganado y el ticket se pierden.' },
];

export default function ArmorSection() {
  const [stake, setStake] = useState(15);
  const units = Math.round(stake * USDC);
  const durability = armorDurability(units);
  const gain = durability - 100;
  const pieceUnits = Math.floor(units / ARMOR.pieces.length);
  const parts = splitByPercent(pieceUnits, ARMOR.breakSplit.map((s) => s.percent));

  return (
    <Section id="armadura" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading
        eyebrow="Juego limpio"
        title="Pagar más ayuda cada vez menos"
        subtitle="Puedes apostar de 0 a 15 USDC como armadura. La durabilidad sube con rendimientos decrecientes, así que la habilidad sigue decidiendo las peleas."
      />

      <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
        <div className="lg:col-span-3 stone-card rounded-2xl p-6 md:p-8">
          <D3ArmorCurve stake={stake} />
          <p className="text-xs text-slate-400 mt-1 mb-5">
            <span className="text-[#EAB308] font-semibold">Línea dorada:</span> la curva del juego. <span className="text-[#F87171] font-semibold">Línea roja punteada:</span> un juego donde la ventaja crece sin freno.
          </p>

          <div className="flex justify-between text-sm mb-2">
            <label htmlFor="armor-slider" className="text-slate-300">Armadura apostada</label>
            <span className="font-mono-num font-bold text-[#14F195]">{stake.toFixed(1)} USDC</span>
          </div>
          <input
            id="armor-slider"
            type="range"
            min="0"
            max={ARMOR.hardCap}
            step="0.5"
            value={stake}
            onChange={(e) => setStake(Number(e.target.value))}
            onPointerUp={() => trackEvent('armor_slider', { usdc: stake })}
            className="w-full accent-[#EAB308] cursor-pointer"
          />
          <p className="text-[11px] text-slate-500 mt-1">Hasta 15 antes de la partida. Se puede llegar a 20 comprando armadura en un santuario con lo que ganes.</p>

          <div className="grid grid-cols-2 gap-3 mt-5">
            <div className="p-3 rounded-lg bg-black/40 border border-[#EAB308]/40">
              <div className="text-xs text-slate-400">Durabilidad total</div>
              <div className="font-mono-num text-3xl font-bold text-[#EAB308]">{durability}</div>
            </div>
            <div className="p-3 rounded-lg bg-black/40 border border-[#232A36]">
              <div className="text-xs text-slate-400">Sobre no apostar nada</div>
              <div className="font-mono-num text-3xl font-bold text-slate-100">+{gain}%</div>
            </div>
          </div>
        </div>

        <div className="lg:col-span-2 stone-card rounded-2xl p-6 md:p-8">
          <h3 className="text-xl font-bold mb-1">Cuando te rompen una pieza</h3>
          <p className="text-sm text-slate-400 mb-5">
            Tienes 3 piezas (cabeza, torso y piernas). Cada una guarda un tercio de tu apuesta: <strong className="text-slate-200">{formatUsdc(pieceUnits)} USDC</strong>.
          </p>
          <ul className="space-y-4">
            {ARMOR.breakSplit.map((s, i) => (
              <li key={s.label}>
                <div className="flex justify-between text-sm mb-1.5">
                  <span>{s.label}</span>
                  <span className="font-mono-num" style={{ color: s.color }}>{s.percent}% · {formatUsdc(parts[i])}</span>
                </div>
                <div className="h-2 rounded-full bg-[#1E2530] overflow-hidden">
                  <div className="h-full rounded-full transition-[width] duration-500" style={{ width: `${s.percent}%`, background: s.color }} />
                </div>
              </li>
            ))}
          </ul>
          <p className="text-xs text-slate-500 mt-5">Con 15 USDC, una pieza vale 5.00: 3.50 para los atacantes, 1.00 para los premios y 0.50 para la reserva.</p>
        </div>
      </div>

      <ul className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5 mt-6">
        {RULES.map(({ icon: Icon, title, text }) => (
          <li key={title} className="stone-card rounded-2xl p-5">
            <Icon size={22} className="text-[#EAB308] mb-3" />
            <h3 className="font-bold text-base mb-1.5">{title}</h3>
            <p className="text-sm text-slate-400 leading-relaxed">{text}</p>
          </li>
        ))}
      </ul>
    </Section>
  );
}
