import { useCallback, useState } from 'react';
import Navbar from './components/Navbar';
import HeroSection from './components/HeroSection';
import StatStrip from './components/StatStrip';
import MatchTimeline from './components/MatchTimeline';
import AltarDemo from './components/AltarDemo';
import ChampionSelector from './components/ChampionSelector';
import RegionsSection from './components/RegionsSection';
import TreasurySection from './components/TreasurySection';
import ArmorSection from './components/ArmorSection';
import GallerySection from './components/GallerySection';
import PlayerVoices from './components/PlayerVoices';
import TechSection from './components/TechSection';
import FAQSection from './components/FAQSection';
import TeamSection from './components/TeamSection';
import FinalCTA from './components/FinalCTA';
import Footer from './components/Footer';
import WalletModal from './components/WalletModal';
import { trackEvent } from './utils/analytics';

export default function App() {
  const [walletOpen, setWalletOpen] = useState(false);

  // `source` indica qué CTA abrió el modal, para medir cuál convierte mejor.
  const openEntry = useCallback((source) => {
    trackEvent('cta_simulate_entry', { source });
    setWalletOpen(true);
  }, []);
  const closeEntry = useCallback(() => setWalletOpen(false), []);

  return (
    <div className="bg-stone-wall min-h-screen">
      <Navbar />
      <main>
        <HeroSection />
        <StatStrip />
        <MatchTimeline />
        <AltarDemo />
        <ChampionSelector />
        <RegionsSection />
        <TreasurySection />
        <ArmorSection />
        <GallerySection />
        <PlayerVoices />
        <TechSection />
        <FAQSection />
        <TeamSection />
        <FinalCTA onSimulate={openEntry} />
      </main>
      <Footer />
      {walletOpen && <WalletModal onClose={closeEntry} />}
    </div>
  );
}
