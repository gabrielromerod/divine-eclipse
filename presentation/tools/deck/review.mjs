/** Compare independent PowerPoint and PDF renders, then make two contact sheets. */
import path from 'node:path';
import { createRequire } from 'node:module';
import assert from 'node:assert/strict';
const sharp = createRequire(path.join(process.env.RUNTIME_NODE_MODULES, '__runtime__.cjs'))('sharp');
const work = process.argv[2];
const sheets = { pptx: [], pdf: [] };
const width = 512, height = 288, gap = 6;
for (let i = 0; i < 12; ++i) {
  const images = [];
  for (const [label, layers] of Object.entries(sheets)) {
    const id = String(i + 1).padStart(label === 'pdf' ? 2 : 1, '0');
    const file = path.join(work, label, 'slide-' + id + '.png');
    const image = sharp(file).removeAlpha();
    const info = await image.metadata();
    assert.equal(info.width, 1280);
    assert.equal(info.height, 720);
    images.push(await image.clone().raw().toBuffer());
    layers.push({
      input: await image.resize(width, height).png().toBuffer(),
      top: Math.floor(i / 3) * (height + gap),
      left: (i % 3) * (width + gap),
    });
  }
  const [pptx, pdf] = images;
  let difference = 0;
  for (let j = 0; j < pptx.length; ++j) difference += Math.abs(pptx[j] - pdf[j]);
  const mean = difference / pptx.length;
  console.log('Slide', i + 1, 'mean RGB difference', mean.toFixed(2));
  assert(mean < 7, 'Inspect this page for missing or displaced content.');
}
for (const [label, layers] of Object.entries(sheets)) {
  await sharp({ create: {
    width: width * 3 + gap * 2, height: height * 4 + gap * 3,
    channels: 3, background: '#202329',
  } }).composite(layers).jpeg({ quality: 94, chromaSubsampling: '4:4:4' })
    .toFile(path.join(work, label + '-sheet.jpg'));
}
