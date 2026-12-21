/** Capture the site's own typesetting and eclipse mark for link previews and browser icons. */
import { createRequire } from "node:module";
import { fileURLToPath } from "node:url";
import { resolve } from "node:path";

const root = fileURLToPath(new URL("../", import.meta.url));
const assets = resolve(root, "site/assets");
const { chromium } = createRequire(resolve(root, ".work/site/checks.cjs"))("playwright");
const browser = await chromium.launch({ channel: "chrome" });
try {
  const page = await browser.newPage({ viewport: { width: 1200, height: 630 }, reducedMotion: "reduce" });
  await page.goto("http://127.0.0.1:8484/");
  await page.addStyleTag({ content: `
    body > :not(main), main > :not(.hero), .hero .actions, .hero-foot { display: none; }
    .hero-body { min-block-size: 630px; grid-template-rows: 1fr; padding-block: 0; }
    .inscription { font-size: 7.15rem; }
    .question { margin-block: 2.3rem 0; font-size: 2rem; }
    .subtitle { font-size: 1.02rem; }
  ` });
  await page.evaluate(async () => {
    await document.fonts.ready;
    await document.querySelector(".key-art img").decode();
  });
  await page.screenshot({ path: resolve(assets, "social.jpg"), type: "jpeg", quality: 93 });
  for (const [name, size] of [["favicon", 48], ["touch-icon", 180]]) {
    const touch = name === "touch-icon";
    await page.setViewportSize({ width: size, height: size });
    await page.setContent(`<!doctype html><html lang="en"><title>Divine Eclipse</title>
      <body style="margin:0;display:grid;place-items:center;height:100vh;background:${touch ? "#090a0d" : "transparent"}">
        <img src="assets/eclipse.svg" alt="Divine Eclipse" width="${touch ? 144 : size}">
      </body></html>`);
    await page.evaluate(() => document.images[0].decode());
    await page.screenshot({ path: resolve(assets, name + ".png"), omitBackground: !touch });
  }
} finally {
  await browser.close();
}
