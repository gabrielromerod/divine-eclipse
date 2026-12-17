import { useEffect } from 'react';
import { X } from 'lucide-react';

export default function Modal({ label, onClose, children, maxWidth = 'max-w-md', dismissible = true }) {
  useEffect(() => {
    const previousOverflow = document.body.style.overflow;
    document.body.style.overflow = 'hidden';
    const onKey = (event) => {
      if (event.key === 'Escape' && dismissible) onClose?.();
    };
    window.addEventListener('keydown', onKey);
    return () => {
      document.body.style.overflow = previousOverflow;
      window.removeEventListener('keydown', onKey);
    };
  }, [onClose, dismissible]);

  return (
    <div
      className="fixed inset-0 z-[70] flex items-center justify-center bg-black/80 backdrop-blur-sm p-4 fade-in"
      onClick={dismissible ? onClose : undefined}
    >
      <div
        role="dialog"
        aria-modal="true"
        aria-label={label}
        className={`stone-card relative rounded-2xl p-6 md:p-8 w-full ${maxWidth}`}
        onClick={(event) => event.stopPropagation()}
      >
        {dismissible && (
          <button onClick={onClose} aria-label="Cerrar" className="absolute top-4 right-4 text-slate-400 hover:text-white cursor-pointer">
            <X size={20} />
          </button>
        )}
        {children}
      </div>
    </div>
  );
}
