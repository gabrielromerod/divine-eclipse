import { useEffect } from 'react';
import { useInView } from '../../hooks/useInView';
import { trackEvent } from '../../utils/analytics';

/** Sección con animación de entrada y evento `section_view` la primera vez que se ve. */
export default function Section({ id, className = '', children }) {
  const [ref, inView] = useInView({ once: true, threshold: 0.08 });

  useEffect(() => {
    if (inView) trackEvent('section_view', { section: id });
  }, [inView, id]);

  return (
    <section id={id} ref={ref} className={`reveal ${inView ? 'is-visible' : ''} ${className}`}>
      {children}
    </section>
  );
}
