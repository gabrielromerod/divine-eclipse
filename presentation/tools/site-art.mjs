/** Spot-check the artwork in one reusable browser tab. Run the Pages preview first. */
import { strict as assert } from "node:assert";
import { createRequire } from "node:module";
import { mkdirSync, writeFileSync } from "node:fs";
import { resolve } from "node:path";
import { fileURLToPath } from "node:url";

const root = fileURLToPath(new URL("../", import.meta.url));
const require = createRequire(resolve(root, ".work/site/checks.cjs"));
const { chromium } = require("playwright");
const { PNG } = require("pngjs");
const output = resolve(root, "output/playwright/site");
mkdirSync(output, { recursive: true });
const base = "http://127.0.0.1:8484/";
const sizes = process.argv.slice(2);
if (!sizes.length) sizes.push("320x568", "390x844", "568x320", "844x390", "768x1024", "1024x768", "1440x900");
const review = [];
const linear = Array.from({ length: 256 }, (_, i) => {
  const v = i / 255;
  return v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4;
});
function luminance(rgb, i = 0) {
  return linear[rgb[i]] * 0.2126 + linear[rgb[i + 1]] * 0.7152 + linear[rgb[i + 2]] * 0.0722;
}

async function inspect(page, size, selector, label) {
  await page.locator(selector).evaluate(async section => {
    await document.fonts.ready;
    await Promise.all([...section.querySelectorAll("img")].map(image => image.decode()));
    await new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)));
  });
  const lines = await page.locator(selector).evaluate(section => {
    const walker = document.createTreeWalker(section, NodeFilter.SHOW_TEXT);
    const lines = [];
    const bar = Math.max(document.querySelector(".mast").getBoundingClientRect().bottom, 0);
    for (let node = walker.nextNode(); node; node = walker.nextNode()) {
      const text = node.textContent.trim();
      if (!text || node.parentElement.closest(".inscription,svg,noscript,.visually-hidden")) continue;
      const style = getComputedStyle(node.parentElement);
      if (!style.color.startsWith("rgb(")) continue;
      const rgb = style.color.match(/\d+/g).map(Number);
      const large = parseFloat(style.fontSize) >= (Number(style.fontWeight) >= 700 ? 18.667 : 24);
      const range = document.createRange();
      range.selectNodeContents(node);
      for (const box of range.getClientRects()) {
        if (!box.width || box.bottom <= bar || box.top >= innerHeight) continue;
        lines.push({ text: text.slice(0, 48), rgb, limit: large ? 3 : 4.5,
          x0: Math.max(0, Math.floor(box.left)), x1: Math.min(innerWidth, Math.ceil(box.right)),
          y0: Math.max(Math.ceil(bar), Math.floor(box.top)), y1: Math.min(innerHeight, Math.ceil(box.bottom)) });
      }
    }
    return lines;
  });
  const picture = await page.screenshot({ path: resolve(output, "art-" + size + "-" + label + ".png") });
  const hide = await page.addStyleTag({ content: "*{-webkit-text-fill-color:transparent!important;text-shadow:none!important}" });
  const back = PNG.sync.read(await page.screenshot());
  await hide.evaluate(style => style.remove());
  const { data: front, width } = PNG.sync.read(picture);
  // Compare full-strength cores of glyphs against the actual background beneath them.
  const measurements = [];
  for (const { text, rgb, limit, x0, x1, y0, y1 } of lines) {
    const foreground = luminance(rgb);
    let minimum = Infinity, pixels = 0;
    for (let y = y0; y < y1; y++) for (let x = x0; x < x1; x++) {
      const i = (y * width + x) * 4;
      let delta = 0, fill = 0;
      for (let c = 0; c < 3; c++) {
        delta = Math.max(delta, Math.abs(front[i + c] - back.data[i + c]));
        fill = Math.max(fill, Math.abs(front[i + c] - rgb[c]));
      }
      if (delta < 18 || fill > 24) continue;
      const bg = luminance(back.data, i);
      minimum = Math.min(minimum, (Math.max(foreground, bg) + .05) / (Math.min(foreground, bg) + .05));
      pixels++;
    }
    if (pixels > 8) measurements.push({ text, limit, minimum: +minimum.toFixed(3), pixels });
  }
  assert(measurements.length > 0, "No solid text detected in " + selector);
  review.push({ size, label, measurements });
}

const browser = await chromium.launch({ channel: "chrome" });
try {
  const page = await browser.newPage({ reducedMotion: "reduce", deviceScaleFactor: 1 });
  await page.goto(base);
  const portraits = ["Anubis", "Inti", "Raijin", "Zeus"];
  for (const size of sizes) {
    const [width, height] = size.split("x").map(Number);
    await page.setViewportSize({ width, height });
    await page.evaluate(() => scrollTo(0, 0));
    for (const name of portraits) {
      if (await page.locator(".chosen strong").textContent() !== name) {
        await page.locator(".pager button").last().evaluate(el => el.click());
        await page.waitForFunction(name => document.querySelector(".chosen strong").textContent === name, name);
      }
      await inspect(page, size, ".hero", name);
      assert.equal(await page.locator("#chapters [aria-current]").count(), 0, "Stale chapter at the top after resizing");
    }
    if ([390, 768, 1440].includes(width)) {
      for (const [selector, label] of [[".story-film", "film"], ["#olympus .horizon", "Olympus"],
        ["#nile .horizon", "Nile"], ["#andes .horizon", "Andes"], ["#japan .horizon", "Japan"]]) {
        await page.locator(selector).evaluate(el => el.scrollIntoView({ block: "center" }));
        await inspect(page, size, selector, label);
      }
    }
    console.log("Art", size);
  }
  await page.goto(base + "evidence.html");
  for (const size of sizes) {
    const [width, height] = size.split("x").map(Number);
    await page.setViewportSize({ width, height });
    await inspect(page, size, ".report", "Athena");
  }
} finally {
  await browser.close();
}
writeFileSync(resolve(output, "art-contrast.json"), JSON.stringify(review, null, 2));
const lines = review.flatMap(({ size, label, measurements }) => measurements.map(m => ({ size, label, ...m })));
console.log(sizes.length, "viewports,", review.length, "screens,", lines.length, "sampled lines");
for (const limit of [3, 4.5]) console.log("Minimum at", limit, lines.filter(l => l.limit === limit).sort((a, b) => a.minimum - b.minimum)[0]);
const failures = lines.filter(l => l.minimum < l.limit);
if (failures.length) {
  console.log(failures);
  process.exitCode = 1;
}
