import { useEffect, useRef } from 'react';
import manifest from '../data/animManifest.json';

const FPS = 30; // las animaciones se muestrearon a 30 cuadros por segundo

/**
 * Reproduce una hoja de sprites (8 columnas) generada por scripts/prepare-assets.mjs.
 * El tamaño lo da `className` (por ejemplo `w-full aspect-square`): las posiciones son
 * porcentajes, así que escala sin recalcular. Si `loop` es falso, llama a `onEnd` al terminar
 * y se queda en el último cuadro. Con `prefers-reduced-motion` solo muestra el primer cuadro.
 */
export default function SpriteAnimation({ slug, anim, loop = true, onEnd, className = '', label }) {
  const ref = useRef(null);
  const onEndRef = useRef(onEnd);
  const info = manifest[slug]?.[anim];

  useEffect(() => {
    onEndRef.current = onEnd;
  }, [onEnd]);

  useEffect(() => {
    const element = ref.current;
    if (!element || !info) return undefined;
    const rows = Math.ceil(info.frames / info.cols);
    const show = (index) => {
      const col = index % info.cols;
      const row = Math.floor(index / info.cols);
      const x = info.cols > 1 ? (col / (info.cols - 1)) * 100 : 0;
      const y = rows > 1 ? (row / (rows - 1)) * 100 : 0;
      element.style.backgroundPosition = `${x}% ${y}%`;
    };
    show(0);
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return undefined;

    let raf;
    let start;
    const frame = (time) => {
      start ??= time;
      const index = Math.floor(((time - start) / 1000) * FPS);
      if (!loop && index >= info.frames) {
        show(info.frames - 1);
        onEndRef.current?.();
        return;
      }
      show(index % info.frames);
      raf = requestAnimationFrame(frame);
    };
    raf = requestAnimationFrame(frame);
    return () => cancelAnimationFrame(raf);
  }, [info, loop, slug, anim]);

  if (!info) return null;
  const rows = Math.ceil(info.frames / info.cols);
  return (
    <div
      ref={ref}
      role="img"
      aria-label={label}
      className={className}
      style={{
        backgroundImage: `url(/media/gods/${slug}/${anim.toLowerCase()}.webp)`,
        backgroundSize: `${info.cols * 100}% ${rows * 100}%`,
        backgroundRepeat: 'no-repeat',
      }}
    />
  );
}
