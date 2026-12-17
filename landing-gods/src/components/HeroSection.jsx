import { useState } from 'react';
import { ChevronDown, Globe, Play, Smartphone } from './ui/icons';
import TrailerModal from './TrailerModal';
import { GAME, MVP_ROSTER, championBySlug, pantheonByKey } from '../data/gameData';
import { trackEvent } from '../utils/analytics';

export default function HeroSection() {
  const [trailerOpen, setTrailerOpen] = useState(false);

  const openTrailer = () => {
    trackEvent('cta_watch_trailer');
    setTrailerOpen(true);
  };

  return (
    <section id="inicio" className="relative min-h-[100svh] flex items-center overflow-hidden">
      <img
        src="/media/scenes/hero-map.webp"
        alt="La arena de Divine Eclipse flotando junto a un eclipse solar"
        fetchPriority="high"
        className="hero-zoom absolute inset-0 w-full h-full object-cover object-[68%_center] md:object-center"
      />
      <div aria-hidden="true" className="absolute inset-0 bg-[linear-gradient(90deg,#090B0E_0%,rgba(9,11,14,0.88)_32%,rgba(9,11,14,0.15)_72%)] max-md:bg-[#090B0E]/70" />
      <div aria-hidden="true" className="absolute inset-x-0 bottom-0 h-48 bg-gradient-to-t from-[#090B0E] to-transparent" />

      <div className="relative max-w-7xl mx-auto w-full px-4 md:px-6 pt-28 pb-36">
        <div className="max-w-2xl fade-in">
          <p className="font-mono-num text-xs tracking-[0.3em] uppercase text-[#14F195] mb-5">{GAME.event}</p>
          <h1 className="text-5xl sm:text-6xl md:text-8xl font-black leading-[0.95] text-gold drop-shadow-[0_4px_30px_rgba(234,179,8,0.25)]">
            {GAME.name.toUpperCase()}
          </h1>
          <p className="font-myth text-xl md:text-2xl tracking-[0.25em] uppercase text-slate-200 mt-3 mb-6">{GAME.subtitle}</p>
          <p className="text-slate-200 text-lg md:text-xl mb-3 max-w-xl">{GAME.tagline}</p>
          <p className="text-slate-400 text-base mb-9 max-w-xl">
            Battle royale móvil de cuatro mitologías. Cada jugador aporta 2.00 USDC a un pozo compartido y lo que ganas durante la pelea, lo ves subir en vivo.
          </p>

          <div className="flex flex-wrap gap-4 mb-9">
            <a href="#demo" onClick={() => trackEvent('cta_hero_demo')} className="btn-gold text-base">
              <Play size={18} fill="currentColor" /> Jugar la demo
            </a>
            <button onClick={openTrailer} className="btn-ghost text-base">Ver tráiler</button>
          </div>

          <ul className="flex flex-wrap items-center gap-x-6 gap-y-3 text-sm text-slate-300">
            <li className="flex items-center gap-2"><Smartphone size={16} className="text-[#EAB308]" /> Android e iOS</li>
            <li className="flex items-center gap-2"><Globe size={16} className="text-[#EAB308]" /> Unity + Solana</li>
            <li className="flex items-center gap-2"><span className="w-2 h-2 rounded-full bg-[#14F195]" /> USDC de prueba (Devnet)</li>
          </ul>
        </div>
      </div>

      <div className="absolute bottom-16 inset-x-0 hidden md:block">
        <div className="max-w-7xl mx-auto px-6 flex items-center gap-4">
          <p className="text-xs uppercase tracking-[0.25em] text-slate-400 mr-2">Los 4 campeones del MVP</p>
          {MVP_ROSTER.map((slug) => {
            const champ = championBySlug(slug);
            const color = pantheonByKey(champ.pantheon).accent;
            return (
              <a key={slug} href="#campeones" onClick={() => trackEvent('hero_champion', { champion: slug })} className="group flex items-center gap-2" aria-label={`Ver a ${champ.name}`}>
                <img src={`/media/gods/${slug}/portrait.webp`} alt="" width="48" height="48" className="w-12 h-12 rounded-full border-2 transition group-hover:scale-110" style={{ borderColor: color }} />
                <span className="font-myth text-sm font-bold tracking-wider text-slate-200 group-hover:text-white">{champ.name}</span>
              </a>
            );
          })}
        </div>
      </div>

      <a href="#partida" aria-label="Bajar a cómo es una partida" className="absolute bottom-5 left-1/2 -translate-x-1/2 text-[#EAB308]/80 bounce-soft">
        <ChevronDown size={32} />
      </a>

      {trailerOpen && <TrailerModal onClose={() => setTrailerOpen(false)} />}
    </section>
  );
}
