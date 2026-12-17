import { useEffect, useState } from 'react';
import { Menu, Sun, X } from './ui/icons';
import { GAME } from '../data/gameData';
import { trackEvent } from '../utils/analytics';

const LINKS = [
  { href: '#partida', label: 'La partida' },
  { href: '#demo', label: 'Demo' },
  { href: '#campeones', label: 'Campeones' },
  { href: '#arena', label: 'Arena' },
  { href: '#tesoro', label: 'Tesoro' },
  { href: '#faq', label: 'Preguntas' },
];

export default function Navbar() {
  const [scrolled, setScrolled] = useState(false);
  const [menuOpen, setMenuOpen] = useState(false);

  useEffect(() => {
    const onScroll = () => setScrolled(window.scrollY > 40);
    onScroll();
    window.addEventListener('scroll', onScroll, { passive: true });
    return () => window.removeEventListener('scroll', onScroll);
  }, []);

  const onLink = (href) => {
    trackEvent('nav_click', { target: href });
    setMenuOpen(false);
  };

  const solid = scrolled || menuOpen;

  return (
    <header className={`fixed top-0 inset-x-0 z-50 border-b transition-colors duration-300 ${solid ? 'bg-[#090B0E]/90 backdrop-blur-md border-[#232A36]' : 'bg-transparent border-transparent'}`}>
      <nav className="max-w-7xl mx-auto px-4 md:px-6 h-16 flex items-center justify-between gap-4" aria-label="Principal">
        <a href="#inicio" className="flex items-center gap-2 font-myth font-black text-sm sm:text-base tracking-wider sm:tracking-widest text-[#EAB308] whitespace-nowrap">
          <Sun size={20} /> {GAME.name.toUpperCase()}
        </a>

        <ul className="hidden lg:flex items-center gap-7 text-sm uppercase tracking-wider text-slate-300">
          {LINKS.map((l) => (
            <li key={l.href}>
              <a href={l.href} onClick={() => onLink(l.href)} className="hover:text-[#EAB308] transition">{l.label}</a>
            </li>
          ))}
        </ul>

        <div className="flex items-center gap-3">
          <span className="hidden xl:inline text-[11px] px-2.5 py-1 rounded-full border border-[#14F195]/40 text-[#14F195] font-mono-num">Solana + MagicBlock</span>
          <a href="#demo" onClick={() => trackEvent('cta_navbar_demo')} className="btn-gold whitespace-nowrap py-2 px-4 text-xs sm:py-2.5 sm:px-5 sm:text-sm">
            Jugar demo
          </a>
          <button
            onClick={() => setMenuOpen((open) => !open)}
            aria-label={menuOpen ? 'Cerrar menú' : 'Abrir menú'}
            aria-expanded={menuOpen}
            className="lg:hidden p-2 text-slate-200 cursor-pointer"
          >
            {menuOpen ? <X size={22} /> : <Menu size={22} />}
          </button>
        </div>
      </nav>

      {menuOpen && (
        <ul className="lg:hidden border-t border-[#232A36] px-4 py-4 space-y-1 fade-in">
          {LINKS.map((l) => (
            <li key={l.href}>
              <a href={l.href} onClick={() => onLink(l.href)} className="block py-2.5 uppercase tracking-wider text-slate-200">{l.label}</a>
            </li>
          ))}
        </ul>
      )}
    </header>
  );
}
