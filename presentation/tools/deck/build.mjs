/** Divine Eclipse. Build from the presentation directory with the bundled runtime. */
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import fs from 'node:fs/promises';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { story, team, trailer, repo, program, install, ticket, rollup, base, payout, secondTicket, refund, evidence } from './story.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '../..');
const draftRoot = path.join(root, '.work/deck');
const { SKILL_DIR, RUNTIME_NODE_MODULES, RUNTIME_PYTHON } = process.env;
assert(SKILL_DIR && RUNTIME_NODE_MODULES && RUNTIME_PYTHON, 'See deck/README.md for the runtime.');
const runtime = createRequire(path.join(RUNTIME_NODE_MODULES, '../resolve.cjs'));
const loadTool = module => import(pathToFileURL(path.join(SKILL_DIR, 'container_tools', module)));
const { Presentation, PresentationFile } = await import(pathToFileURL(runtime.resolve('@oai/artifact-tool')));
const sharp = runtime('sharp');
const JSZip = runtime('jszip');
const { defineLayoutSlot, fillLayoutSlot } = await loadTool('native_layout_slots.mjs');
const { makeSpeakerNotesParagraphs, finalizePresentation } = await loadTool('artifact_tool_utils.mjs');
const python = process.env.DECK_PYTHON || path.join(root, '.work/env/bin/python');
const release = path.join(root, 'deck/divine-eclipse.pptx');
const project = path.resolve(root, '..');
const evidenceRoot = path.resolve(process.env.DECK_EVIDENCE_DIR || path.join(project, 'docs'), '..');
const version = process.argv[2] || 'review-' + Date.now();
assert(/^[a-z0-9-]+$/i.test(version), 'Use one new revision name, e.g. review-01');
const work = path.join(draftRoot, version);
const stage = path.join(work, 'stage');
const output = path.join(work, 'validated');
await fs.mkdir(draftRoot, { recursive: true });
await fs.mkdir(work);
await fs.mkdir(stage);
await fs.mkdir(output);
const name = 'divine-eclipse';
const presentationPath = path.join(output, name + '.pptx');
const candidatePath = path.join(stage, 'candidate.pptx');
const rawPath = path.join(stage, 'source.pptx');

const display = 'Cinzel', body = 'Source Sans 3';
const fontPolicy = {
  basis: 'user_request', families: [body, display],
  requestQuote: 'a display face with carved or inscribed character and a refined text face (free licenses)',
};
const requirements = {
  explicitTotalSlideCount: 12, maxTotalSlideCount: 12,
  requiredNativeTableOwnerSlides: [], requiredNativeChartOwnerSlides: [], fontPolicy,
};
const ink = {
  paper: '#FAF1DC', stone: '#C6C1B5', dark: '#090A0D', obsidian: '#141619',
  gold: '#DAB471', bronze: '#B18B54', olympus: '#93CEF3', nile: '#F6C673',
  andes: '#90CA97', japan: '#FF8566', moon: '#DEE4FA',
};
const W = 1280, H = 720;
const rect = (left, top, width, height) => ({ left, top, width, height });
const full = rect(0, 0, W, H);
const presentation = Presentation.create({ slideSize: { width: W, height: H } });
presentation.theme.defaultFont = body;
presentation.theme.colorScheme = {
  name: 'War of the Pantheons',
  themeColors: {
    accent1: ink.gold, accent2: ink.olympus, accent3: ink.nile,
    accent4: ink.andes, accent5: ink.japan, accent6: ink.moon,
    bg1: ink.dark, bg2: ink.obsidian, tx1: ink.paper, tx2: ink.stone,
    dk1: ink.dark, dk2: ink.obsidian, lt1: ink.paper, lt2: ink.stone,
    hlink: ink.gold, folHlink: ink.gold,
  },
};
const master = presentation.masters.add('Divine Eclipse');
const cleanLine = { style: 'solid', fill: 'none', width: 0 };
const style = (size, opts = {}) => ({
  typeface: opts.face || body, fontSize: size + 'pt', color: opts.color || ink.paper,
  alignment: opts.align || 'left', verticalAlignment: 'top', autoFit: 'none',
  wrap: 'none', insets: 0, lineSpacing: opts.leading || 1, bold: opts.bold || false,
});
const layouts = new Map();
const slides = [];
function page(layoutName, titleBox, titleSize = 36, opts = {}) {
  if (!layouts.has(layoutName)) {
    const layout = presentation.layouts.add(layoutName);
    layout.setParentLayoutId(master.id);
    const title = defineLayoutSlot(layout, {
      name: 'Title', type: 'title', index: 0, position: titleBox,
      style: style(titleSize, { face: display, ...opts }),
    });
    layouts.set(layoutName, { layout, title, titleSize, titleBox, opts });
  }
  const spec = layouts.get(layoutName);
  const slide = presentation.slides.add({ layoutId: spec.layout.id });
  slide.background.fill = ink.dark;
  const page = {
    slide, spec, index: slides.length + 1, credits: [], media: [], items: [],
    title(value) {
      assert(!value.endsWith('.'), 'A custom heading has terminal punctuation');
      const slot = fillLayoutSlot(slide, spec.title, value);
      if (spec.opts.leading) slot.text.lineSpacing = spec.opts.leading;
      this.items.push({ role: 'Title', text: value, size: spec.titleSize, ...spec.titleBox });
    },
    text(role, value, box, size, options = {}) {
      assert(value && !(role === 'Subtitle' && value.endsWith('.')));
      const element = slide.shapes.add({ name: role, geometry: 'textbox', fill: 'none',
        line: cleanLine, position: box });
      element.text = value.split('\n').map(line => ({
        spaceBefore: 0, spaceAfter: 0, marginLeft: 0, indent: 0,
        runs: [{
          run: line,
          ...(options.url ? { link: { uri: options.url, isExternal: true } } : {}),
          style: {
            ...(options.track ? { characterSpacing: options.track } : {}),
            ...(options.url ? { underline: 'sng' } : {}),
          },
        }],
      }));
      element.text.style = style(size, options);
      this.items.push({ role, text: value, size, ...box, ...(options.url ? { url: options.url } : {}) });
    },
    label(role, value, box, options = {}) {
      this.text(role, value, box, options.size || 14, { color: ink.gold, track: 175, ...options });
    },
    link(value, url, box) {
      this.text('Link to ' + value, value, box, 18, { color: ink.gold, url });
    },
  };
  slides.push(page);
  return page;
}

// Keep the original screenshots byte for byte. Only cinematic art may be cropped.
// The mask-free native pictures permit independent editing in PowerPoint.
let embedded;
async function still(pg, key, alt, box = full, { capture, center, source, note } = {}) {
  const input = capture ? path.resolve(capture.startsWith('blitz/') ? evidenceRoot : project,
                                      'art/evidence/online', capture + '.jpg')
                        : path.resolve(root, '.work/posters', key + '.png');
  let bytes;
  const local = process.env.DECK_USE_PACKAGE !== '1' && await fs.access(input).then(() => true, () => false);
  if (local && capture) {
    bytes = await fs.readFile(input);
  } else if (local) {
    const photo = sharp(await fs.readFile(input));
    const { width, height } = await photo.metadata();
    const ratio = box.width / box.height;
    if (center !== undefined) {
      const targetWidth = Math.min(width, Math.round(height * ratio));
      const targetHeight = Math.min(height, Math.round(width / ratio));
      const left = Math.max(0, Math.min(width - targetWidth, Math.round(center * width - targetWidth / 2)));
      photo.extract({ left, top: Math.round((height - targetHeight) / 2), width: targetWidth, height: targetHeight });
    }
    bytes = await photo.jpeg({ quality: 95, chromaSubsampling: '4:4:4', mozjpeg: true }).toBuffer();
  } else {
    // Every released picture doubles as its own source in a clean checkout.
    embedded ??= await JSZip.loadAsync(await fs.readFile(release));
    const previous = await embedded.file('ppt/slides/slide' + pg.index + '.xml').async('string');
    const relationships = await embedded.file('ppt/slides/_rels/slide' + pg.index + '.xml.rels').async('string');
    const picture = [...previous.matchAll(/<p:pic>[\s\S]*?<\/p:pic>/g)].find(m => m[0].includes('descr="' + alt + '"'));
    assert(picture, 'Supply the original before changing this picture in ' + key);
    const id = picture[0].match(/r:embed="([^"]+)"/)[1];
    const rel = [...relationships.matchAll(/<Relationship [^>]+\/>/g)].find(m => m[0].includes('Id="' + id + '"'));
    const part = rel[0].match(/Target="\/([^"]+)"/)[1];
    bytes = await embedded.file(part).async('nodebuffer');
  }
  const { width, height } = await sharp(bytes).metadata();
  assert(Math.abs(width / height - box.width / box.height) < 0.003, 'Unexpected aspect ratio for ' + key);
  pg.slide.images.add({ blob: bytes, contentType: 'image/jpeg', alt, fit: 'contain', position: box });
  if (!capture && source) pg.credits.push(note || 'Divine Eclipse key art, ' + source + '.');
  else if (note) pg.credits.push(note);
  pg.media.push({ key, alt, capture, ...box, sourceWidth: width, sourceHeight: height });
}

// One truce, told in two unaltered frames. The image intentionally occupies
// exactly the same area on both slides so the player can follow the HUD.
async function arenaFrame({ key, capture, alt, title, opening, ending, caption }) {
  const pg = page('At the altar', rect(50, 215, 338, 70), 34);
  await still(pg, key, alt, rect(396, 84, 848, 530), { capture: 'trio/' + capture });
  pg.title(title);
  pg.text('Choice', opening, rect(52, 311, 330, 93), 19.5);
  pg.text('Consequence', ending, rect(52, 418, 330, 125), 19.5, { color: ink.stone });
  pg.text('Capture mode', caption, rect(396, 630, 850, 38), 15.5, { color: ink.stone });
}

// The background images on slides 1, 2, 9, 11 and 12 have intentionally reserved
// negative space at the left for all typography. No game UI lies behind type.
{
  const pg = page('Eclipse', rect(66, 179, 430, 188), 70, { leading: 0.76 });
  await still(pg, 'pact', 'Amaterasu and Athena face each other beneath the edge of an eclipse.', full,
    { source: 'Athena and Amaterasu under the eclipse' });
  pg.label('Event', 'SOLANA BLITZ V11', rect(71, 61, 400, 39));
  pg.title('DIVINE\nECLIPSE');
  pg.label('Subtitle', 'WAR OF THE PANTHEONS', rect(71, 373, 376, 44), { size: 17.5, track: 295 });
  pg.text('Athena’s question', '“Would you trust the god\nwho has to kill you?”', rect(70, 530, 391, 109), 22);
}
{
  const pg = page('Athena', rect(64, 194, 530, 84), 37);
  await still(pg, 'poster-athena', 'Athena raises her shield against the darkened sun.', full,
    { source: 'Athena with shield and spear' });
  pg.title('Why spare a rival?');
  pg.text('The dilemma', 'Four players fight to be the last\nsurvivor in a mobile battle royale.', rect(69, 306, 487, 91), 22, { color: ink.stone });
  pg.text('The truce', '“A truce. Until dawn.”', rect(69, 456, 470, 61), 26);
  pg.label('Speaker', 'ATHENA', rect(70, 523, 276, 38));
}
await arenaFrame({
  key: 'offer', capture: 'AllianceTerms-Web',
  alt: 'The game offers Amaterasu and Athena 50 percent each. Amaterasu can decline or agree.',
  title: 'The offer',
  opening: 'You have 30 seconds\nto agree on a split.',
  ending: 'You must both reach the\nsame altar to collect.',
  caption: 'WebGL simulation m3 with Amaterasu as the player and Athena as a bot',
});
await arenaFrame({
  key: 'duel', capture: 'Duel-Web',
  alt: 'Athena faces Amaterasu near the altar. Amaterasu has 0.45 test USDC in provisional credits.',
  title: 'Rivals again',
  opening: 'Each goddess earns\n0.40 test USDC.',
  ending: 'Fall in combat and keep\nyour share. Quit and the\nothers split it.',
  caption: 'In simulation m3, Amaterasu’s balance rose from 0.05 to 0.45 test USDC.',
});
{
  const pg = page('The roster', rect(28, 17, 1224, 68), 36, { align: 'center' });
  pg.title('Four pantheons, sixteen gods');
  pg.text('Match clock', 'The safe zone starts shrinking at minute five. At minute twelve, the final relic appears.',
    rect(30, 89, 1220, 41), 17.5, { color: ink.stone, align: 'center' });
  pg.credits.push('Divine Eclipse character art for Zeus, Neith, Pachamama and Raijin.');
  const cast = [
    ['Zeus', 'Greek mage', ink.olympus, 0.565],
    ['Neith', 'Egyptian assassin', ink.nile, 0.605],
    ['Pachamama', 'Inca support', ink.andes, 0.608],
    ['Raijin', 'Japanese tank', ink.japan, 0.43],
  ];
  for (const [i, [god, role, color, center]] of cast.entries()) {
    const x = i * W / 4;
    await still(pg, god.toLowerCase() + '-full', god + ', ' + role + ' in the game roster.',
      rect(x, 149, 320, 418), { center });
    pg.text(god + ' name', god, rect(x, 590, 320, 56), 25, { face: display, align: 'center' });
    pg.text(god + ' role', role, rect(x, 648, 320, 44), 17, { color, align: 'center' });
  }
}
{
  const pg = page('Wallet', rect(49, 34, 1182, 80), 36, { align: 'center' });
  pg.title('A truce on Solana Devnet');
  await still(pg, 'entry', 'Zeus reviews a 2.00 test USDC ticket in WebGL before signing in Phantom.',
    rect(48, 154, 576, 324), { capture: 'blitz/browser/W01Entry4' });
  await still(pg, 'allies', 'Zeus earns a provisional 0.40 test USDC after meeting Ra at the Andean altar.',
    rect(656, 154, 576, 324), { capture: 'blitz/browser/W01Allies' });
  pg.label('Entry', 'PHANTOM SIGN-IN AND PAYMENT', rect(48, 523, 567, 34));
  pg.text('Payment', 'The WebGL player signed in, then paid\n2.00 test USDC to enter as Zeus.', rect(48, 571, 565, 94), 20);
  pg.label('Contract', 'THE ALLIANCE WITH RA', rect(656, 523, 560, 34));
  pg.text('Credit', 'Zeus met Ra at the altar and earned\n0.40 test USDC without signing again.', rect(656, 571, 574, 94), 20);
}
{
  const pg = page('The ledger', rect(571, 32, 670, 84), 36);
  await still(pg, 'anubis-full', 'Anubis weighs the terms of the alliance on his scales.',
    rect(0, 0, 506, 720), { center: 0.335, source: 'Anubis and his scales' });
  pg.title('From combat to payout');
  const tiers = [
    ['UNITY AND THE SERVER', 'Unity sends player inputs. The server runs\ncombat at 30 updates per second.'],
    ['MAGICBLOCK EPHEMERAL ROLLUP', 'The rollup recorded 53 economic events\nand 14 checkpoints, one every 30 seconds.'],
    ['SOLANA DEVNET', 'The program checked the returned ledger\nand paid all four wallets in one transaction.'],
  ];
  for (const [i, [label, detail]] of tiers.entries()) {
    const y = [139, 283, 481][i];
    pg.label('Stage ' + (i + 1), label, rect(576, y, 656, 34));
    pg.text(label.toLowerCase(), detail, rect(576, y + 36, 655, 83), 20, { color: ink.stone });
  }
  pg.link('Rollup receipt', rollup, rect(576, 407, 213, 42));
  pg.link('Solana confirmation', base, rect(812, 407, 260, 42));
  pg.link('Program account', program, rect(576, 606, 213, 42));
  pg.link('Deployment receipt', install, rect(812, 606, 260, 42));
}
{
  const pg = page('The result', rect(44, 21, 774, 81), 36);
  await still(pg, 'standings', 'Ra wins the funded Devnet match. Zeus places second and receives 1.394999 test USDC.',
    rect(48, 116, 576, 324), { capture: 'blitz/browser/W01ResultsFinal' });
  await still(pg, 'refund', 'The WebGL cancellation screen confirms the return of the full 2.00 test USDC ticket.',
    rect(656, 116, 576, 324), { capture: 'blitz/browser/W02Refund' });
  pg.title('Devnet results');
  pg.label('Completed room', 'W01   ·   FOUR PAYOUTS', rect(48, 470, 570, 32));
  pg.text('Match result', 'One player and three bots paid 8.00 test USDC\nin total. Ra, a bot, won 3.544997. The player\nplaced second as Zeus and received 1.394999.', rect(48, 513, 576, 101), 18.5);
  pg.link('W01 ticket', ticket, rect(48, 630, 150, 42));
  pg.link('Payout receipt', payout, rect(219, 630, 218, 42));
  pg.label('Cancelled room', 'W02   ·   ONE REFUND', rect(656, 470, 570, 32));
  pg.text('Cancellation', 'The room closed before combat. The payer got\n2.00 test USDC back. The test SOL fee still applied.\nQuit during play and you forfeit your earnings.', rect(656, 513, 576, 101), 18.5);
  pg.link('W02 ticket', secondTicket, rect(656, 630, 150, 42));
  pg.link('Refund receipt', refund, rect(827, 630, 218, 42));
  pg.text('Link to all match evidence', 'View all match evidence', rect(880, 44, 352, 43), 18, { color: ink.gold, align: 'right', url: evidence });
}
{
  const pg = page('The reserve', rect(65, 110, 557, 81), 36);
  await still(pg, 'poster-inti', 'Inti wears a gold sun crown, backlit by the eclipse.', full, { source: 'Inti' });
  pg.title('Proposed reserve');
  pg.text('Ticket share for operations', '10%', rect(64, 221, 405, 193), 109, { color: ink.gold });
  pg.text('Operating model', 'Each 2.00 test USDC ticket would\ncontribute 0.20 to operating costs.', rect(70, 431, 480, 100), 20);
  pg.text('Test funds', 'Test tokens have no monetary value.', rect(70, 566, 505, 53), 17.5, { color: ink.stone });
}
{
  const pg = page('Playtest', rect(50, 571, 472, 84), 34);
  await still(pg, 'realm6', 'Champions face each other around the final relic in the Unity opening film.',
    rect(0, 0, W, 482), { center: 0.5, note: 'Divine Eclipse opening cinematic, Unity arena scene, frame 1772.' });
  pg.title('The next playtest');
  pg.text('Next checks', 'Invite four human players. Count how many truces\nthey agree to and how many they keep.', rect(551, 566, 690, 112), 20, { color: ink.stone });
}
{
  const pg = page('The team', rect(65, 119, 543, 83), 37);
  await still(pg, 'poster-zeus', 'Zeus holds a bolt of lightning above his head.', full, { source: 'Zeus' });
  pg.title('Our team');
  for (const [i, member] of team.entries()) {
    pg.text('Team member ' + (i + 1), member, rect(70, 246 + i * 61, 548, 55), 19.5);
  }
  pg.link('View the project on GitHub', repo, rect(70, 552, 485, 53));
}
{
  const pg = page('Dawn', rect(59, 252, 550, 90), 42);
  await still(pg, 'dawn', 'Amaterasu emerges from the first sunlight with her mirror raised.', full, { source: 'Amaterasu at dawn' });
  pg.label('First speaker', 'ATHENA', rect(69, 82, 416, 36));
  pg.text('Recognition', '“You kept your word.”', rect(69, 122, 430, 58), 23);
  pg.label('Second speaker', 'AMATERASU', rect(69, 211, 416, 38));
  pg.title('“I am the dawn.”');
  pg.link('Watch The Pact', trailer, rect(69, 485, 393, 46));
  pg.text('Running time', '2 min 45 sec with English captions', rect(69, 544, 415, 52), 16.5, { color: ink.stone });
}

assert.equal(slides.length, story.length);
const manifest = slides.map(({ slide, index, items, media, credits }) => {
  const { cues, sources } = story[index - 1];
  assert.equal(items.filter(x => x.role === 'Title').length, 1);
  const notes = { cues, sources: [...sources, ...credits] };
  slide.speakerNotes.text = makeSpeakerNotesParagraphs(notes);
  return { index, items, media, notes };
});
await fs.writeFile(path.join(work, 'manifest.json'), JSON.stringify(manifest, null, 2));
await (await PresentationFile.exportPptx(presentation)).save(rawPath);
execFileSync(python, ['-B', path.join(here, 'package.py'), rawPath, candidatePath], { stdio: 'inherit' });
const validate = file => path.join(SKILL_DIR, 'container_tools', file);
await finalizePresentation({
  ...requirements, workspaceDir: root, candidatePath, finalPath: presentationPath,
  pythonExecutable: RUNTIME_PYTHON, verifyArtifactToolImport: true,
  integrityValidatorPath: validate('inspect_presentation_package_integrity.py'),
  layoutValidatorPath: validate('inspect_presentation_layout_geometry.py'),
  layoutArgs: ['--expected-slide-size-emu', '12192000,6858000', '--validate-bullet-geometry'],
  receiptPath: path.join(stage, 'validation.json'),
});
console.log('PowerPoint ready for rendering', presentationPath);
