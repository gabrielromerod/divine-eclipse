import { useEffect, useRef, useState } from 'react';

/**
 * Indica si un elemento está visible en pantalla.
 * Con `once: true` deja de observar tras la primera aparición (para animaciones de entrada).
 */
export function useInView({ once = false, threshold = 0.15 } = {}) {
  const ref = useRef(null);
  const [inView, setInView] = useState(false);

  useEffect(() => {
    const element = ref.current;
    if (!element) return undefined;

    const observer = new IntersectionObserver(
      ([entry]) => {
        setInView(entry.isIntersecting);
        if (entry.isIntersecting && once) observer.disconnect();
      },
      { threshold }
    );
    observer.observe(element);
    return () => observer.disconnect();
  }, [once, threshold]);

  return [ref, inView];
}
