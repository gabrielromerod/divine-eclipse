import { useState } from 'react';
import Modal from './ui/Modal';

/** Reproduce `public/media/trailers/trailer.mp4`. Si aún no existe, invita a probar la demo. */
export default function TrailerModal({ onClose }) {
  const [missing, setMissing] = useState(false);

  return (
    <Modal label="Tráiler del juego" onClose={onClose} maxWidth="max-w-4xl">
      {missing ? (
        <div className="text-center py-10">
          <h3 className="text-2xl font-bold text-gold mb-3">El tráiler llega pronto</h3>
          <p className="text-slate-400 mb-6">Mientras tanto, juega una partida de demostración de 30 segundos.</p>
          <a href="#demo" onClick={onClose} className="btn-gold">Probar la demo</a>
        </div>
      ) : (
        <video
          src="/media/trailers/trailer.mp4"
          controls
          autoPlay
          playsInline
          onError={() => setMissing(true)}
          className="w-full rounded-lg bg-black aspect-video"
        />
      )}
    </Modal>
  );
}
