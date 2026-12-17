/**
 * Optimiza los renders del repo del juego (../divine-eclipse/art/renders) para la web.
 * Genera WebP en public/media y el manifiesto de animaciones src/data/animManifest.json.
 *
 * Uso (desde landing-gods/):  node scripts/prepare-assets.mjs
 * Requiere `sharp` (npm i -D sharp). Las fuentes originales NO se modifican.
 */
import sharp from 'sharp';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const RENDERS = path.resolve(ROOT, '..', 'divine-eclipse', 'art', 'renders');
const OUT = path.join(ROOT, 'public', 'media');

const GODS = [
  ['Zeus', 'zeus'], ['Poseidon', 'poseidon'], ['Ares', 'ares'], ['Athena', 'athena'],
  ['Ra', 'ra'], ['Horus', 'horus'], ['Neith', 'neith'], ['Anubis', 'anubis'],
  ['Tsukuyomi', 'tsukuyomi'], ['Raijin', 'raijin'], ['Susanoo', 'susanoo'], ['Amaterasu', 'amaterasu'],
  ['Inti', 'inti'], ['Viracocha', 'viracocha'], ['Supay', 'supay'], ['Pachamama', 'pachamama'],
];
const ANIMS = ['Idle', 'BasicAttack', 'H1', 'H2', 'Ultimate'];
const CELL = 208;

const ensure = (dir) => fs.mkdirSync(dir, { recursive: true });
const src = (...p) => path.join(RENDERS, ...p);
let written = 0;
let bytes = 0;

async function save(pipeline, rel, quality) {
  const out = path.join(OUT, rel);
  ensure(path.dirname(out));
  const info = await pipeline.webp({ quality, effort: 5 }).toFile(out);
  written += 1;
  bytes += info.size;
}

async function resized(file, rel, width, quality = 74) {
  await save(sharp(file).resize({ width, withoutEnlargement: true }), rel, quality);
}

const jobs = [];

// Escenas grandes
jobs.push(() => resized(src('Practice', 'Map', 'Isometric.png'), 'scenes/hero-map.webp', 1920, 72));
jobs.push(() => resized(src('Practice', 'Map', 'EclipseSky.png'), 'scenes/eclipse-sky.webp', 1600, 70));
jobs.push(() => resized(src('Practice', 'Map', 'TopDown.png'), 'scenes/arena-topdown.webp', 1100, 76));
for (const r of ['Greek', 'Egyptian', 'Japanese', 'Inca']) {
  jobs.push(() => resized(src('Practice', 'Map', `${r}Isometric.png`), `regions/${r.toLowerCase()}.webp`, 1400, 74));
}

// Galería de capturas
const shots = [
  ['Arena/Gameplay.png', 'gallery/sanctuary.webp', 1280],
  ['Practice/Populated/Inca78.png', 'gallery/boss-fight.webp', 1280],
  ['Practice/HUD/local.png', 'gallery/hud-practice.webp', 870],
  ['Practice/HUD/combat-dark.png', 'gallery/hud-combat.webp', 870],
  ['Practice/HUD/eclipse.png', 'gallery/hud-eclipse.webp', 870],
  ['Practice/Events/Eclipse_Claim_100.png', 'gallery/relic-captured.webp', 1100],
];
for (const [from, to, w] of shots) jobs.push(() => resized(src(...from.split('/')), to, w, 76));
for (const m of ['113m', '53m', '33m', '16m', '4m']) {
  jobs.push(() => resized(src('Practice', 'Events', `Edge_${m}.png`), `zone/edge-${m}.webp`, 960, 74));
}

// Campeones: retratos, figuras, íconos de habilidades
jobs.push(async () => {
  const portraits = src('Roster', 'Portraits.png');
  const bodies = src('Roster', 'ByPantheon.png');
  const pm = await sharp(portraits).metadata();
  const bm = await sharp(bodies).metadata();
  const pw = pm.width / 4;
  const ph = pm.height / 4;
  const bw = bm.width / 4;
  const bh = bm.height / 4;
  for (let i = 0; i < GODS.length; i += 1) {
    const slug = GODS[i][1];
    const col = i % 4;
    const row = Math.floor(i / 4);
    await save(
      sharp(portraits).extract({ left: Math.round(col * pw), top: Math.round(row * ph), width: Math.round(pw), height: Math.round(ph) }).resize(256),
      `gods/${slug}/portrait.webp`,
      82
    );
    await save(
      sharp(bodies).extract({ left: Math.round(col * bw), top: Math.round(row * bh), width: Math.round(bw), height: Math.round(bh) }).resize({ height: 560 }),
      `gods/${slug}/figure.webp`,
      82
    );
  }
});

for (const [folder, slug] of GODS) {
  jobs.push(async () => {
    const sheet = src('UI', `${folder}.png`);
    const m = await sharp(sheet).metadata();
    const size = m.height;
    for (let k = 0; k < 4; k += 1) {
      await save(sharp(sheet).extract({ left: k * size, top: 0, width: size, height: size }).resize(160), `gods/${slug}/ability-${k}.webp`, 84);
    }
  });
}

// Hojas de animación (8 columnas de 208 px) + manifiesto
const manifest = {};
for (const [folder, slug] of GODS) {
  manifest[slug] = {};
  for (const anim of ANIMS) {
    jobs.push(async () => {
      const file = src(folder, 'Motion', `${anim}.png`);
      const frames = fs.readdirSync(src(folder, 'Motion', anim)).filter((f) => f.endsWith('.png')).length;
      const meta = await sharp(file).metadata();
      manifest[slug][anim] = { frames, cols: Math.round(meta.width / CELL), cell: CELL };
      await save(sharp(file), `gods/${slug}/${anim.toLowerCase()}.webp`, 66);
    });
  }
}

for (const job of jobs) await job();

ensure(path.join(ROOT, 'src', 'data'));
fs.writeFileSync(path.join(ROOT, 'src', 'data', 'animManifest.json'), `${JSON.stringify(manifest, null, 2)}\n`);
console.log(`OK: ${written} imágenes, ${(bytes / 1048576).toFixed(1)} MB`);
