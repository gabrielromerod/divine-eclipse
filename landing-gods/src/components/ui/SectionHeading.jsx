import IncaDivider from './IncaDivider';

export default function SectionHeading({ eyebrow, title, subtitle }) {
  return (
    <header className="mb-14 text-center mx-auto max-w-3xl">
      {eyebrow && (
        <p className="font-mono-num text-xs tracking-[0.35em] uppercase text-[#EAB308] mb-4">{eyebrow}</p>
      )}
      <h2 className="text-3xl md:text-5xl font-black leading-tight">{title}</h2>
      <IncaDivider className="mx-auto my-5" />
      {subtitle && <p className="text-slate-400 text-base md:text-lg">{subtitle}</p>}
    </header>
  );
}
