import { useState } from 'react';
import Modal from './ui/Modal';
import Section from './ui/Section';
import SectionHeading from './ui/SectionHeading';
import { trackEvent } from '../utils/analytics';

const SHOTS = [
  { file: 'sanctuary', title: 'El Santuario del Eclipse', caption: 'El centro neutral donde empiezan los campeones, con su suelo astronómico.', wide: true },
  { file: 'boss-fight', title: 'Un jefe en el Imperio Inca', caption: 'Los jefes avisan su ataque especial con un círculo marcado en el suelo.', wide: true },
  { file: 'hud-practice', title: 'Preparación', caption: 'Vida, XP, cuenta regresiva, minimapa y habilidades Q, E, R y básico.' },
  { file: 'hud-combat', title: 'Combate', caption: 'Después del minuto 5 se acaban las alianzas.' },
  { file: 'hud-eclipse', title: 'Eclipse', caption: 'La zona se cierra y empieza el daño ambiental.' },
  { file: 'relic-captured', title: 'La reliquia del Eclipse Final', caption: 'Captúrala 20 segundos seguidos para asegurar su recompensa.' },
];

export default function GallerySection() {
  const [open, setOpen] = useState(null);

  return (
    <Section id="galeria" className="max-w-7xl mx-auto px-4 md:px-6 py-24">
      <SectionHeading eyebrow="Capturas del juego" title="Así se ve la arena" subtitle="Imágenes reales de la práctica local en Unity." />

      <ul className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
        {SHOTS.map((s) => (
          <li key={s.file} className={s.wide ? 'sm:col-span-2 lg:col-span-1' : ''}>
            <button
              onClick={() => {
                setOpen(s);
                trackEvent('gallery_open', { shot: s.file });
              }}
              className="group relative block w-full rounded-xl overflow-hidden border border-[#232A36] cursor-pointer text-left"
            >
              <img src={`/media/gallery/${s.file}.webp`} alt={s.title} loading="lazy" className="w-full aspect-[16/10] object-cover transition duration-500 group-hover:scale-105" />
              <span className="absolute inset-x-0 bottom-0 bg-gradient-to-t from-black/90 to-transparent px-4 pt-10 pb-3">
                <span className="block font-myth font-bold">{s.title}</span>
              </span>
            </button>
          </li>
        ))}
      </ul>

      {open && (
        <Modal label={open.title} onClose={() => setOpen(null)} maxWidth="max-w-5xl">
          <img src={`/media/gallery/${open.file}.webp`} alt={open.title} className="w-full rounded-lg" />
          <h3 className="text-xl font-bold mt-4">{open.title}</h3>
          <p className="text-slate-400 text-sm">{open.caption}</p>
        </Modal>
      )}
    </Section>
  );
}
