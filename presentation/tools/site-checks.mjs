/**
 * Local regression checks for the four Pages documents. See site-qa.md.
 * Uses disposable Playwright contexts. No URLs outside the preview are opened.
 */
import { strict as assert } from "node:assert";
import { createRequire } from "node:module";
import { readFileSync, existsSync, mkdirSync, writeFileSync } from "node:fs";
import { resolve } from "node:path";
import { fileURLToPath } from "node:url";

const root = fileURLToPath(new URL("../", import.meta.url));
const require = createRequire(resolve(root, ".work/site/checks.cjs"));
const { chromium, firefox, webkit } = require("playwright");
const axe = require.resolve("axe-core/axe.min.js");
const media = file => resolve(root, "site/media", file);
const output = resolve(root, "output/playwright/site");
const base = "http://127.0.0.1:8484/";
const film = existsSync(media("the-pact.mp4"));
const describedFilm = existsSync(media("the-pact-described.mp4"));
const describedTrack = existsSync(media("the-pact-description-cues.vtt"));
const describedDownload = existsSync(media("the-pact-described.vtt"));
const scenes = ["draft", "rivals", "combat", "altar", "alliance", "relic", "eclipse"];
const options = process.argv.slice(2);
const engines = ["chrome", "webkit", "firefox"];
const selected = options.filter(s => engines.includes(s));
const stats = { date: new Date(), film, describedFilm, describedTrack, describedDownload, engines: {}, failures: [] };
const checks = options.find(s => s.startsWith("--only="))?.slice(7).split(",");
const skipFilm = options.includes("--skip-film");
const run = selected.length ? selected : engines;
const summary = resolve(output, "checks-" + run.join("-") + (checks ? "-partial" : skipFilm ? "-without-film" : "") + ".json");
mkdirSync(output, { recursive: true });
assert(!(skipFilm && options.includes("--require-film")), "Choose one film review mode");
if (options.includes("--require-film")) {
  assert(film, "Missing media/the-pact.mp4");
  assert(describedFilm, "Missing media/the-pact-described.mp4");
  assert(describedTrack, "Missing media/the-pact-description-cues.vtt");
  assert(describedDownload, "Missing media/the-pact-described.vtt");
}

function cues(file, duration) {
  const [header, ...blocks] = readFileSync(media(file), "utf8").trim().split(/\r?\n\r?\n/);
  assert.equal(header, "WEBVTT");
  let previous = "00:00:00.000";
  return blocks.map(block => {
    const [times, ...lines] = block.split(/\r?\n/);
    const [start, end] = times.split(" --> ");
    assert(previous <= start && start < end && end <= duration, "Check cue timing in " + file + " at " + times);
    previous = end;
    return { start, end, text: lines.join(" ").replace(/\s+/g, " ").trim() };
  });
}

function assets() {
  const references = new Set();
  for (const file of ["index.html", "the-pact.html", "described.html", "evidence.html", "style.css", "evidence.css"]) {
    const source = readFileSync(resolve(root, "site", file), "utf8");
    for (const [ref] of source.matchAll(/(?:media|fonts|assets)\/[\w.-]+\.[a-z\d]+/g)) references.add(ref);
    for (const [, hash] of source.matchAll(/href="#([\w-]+)"/g)) {
      assert(source.includes('id="' + hash + '"'), "Missing " + file + "#" + hash);
    }
    for (const [, page, hash] of source.matchAll(/href="([\w-]+\.html)(?:#([\w-]+))?"/g)) {
      const target = readFileSync(resolve(root, "site", page), "utf8");
      if (hash) assert(target.includes('id="' + hash + '"'), "Missing " + page + "#" + hash);
    }
    assert(!/href="[^"]*(?:#run-the-release-on-a-mac|docs\/(?:devnet-evidence|22-diagnosis)\.md)/.test(source));
  }
  for (const scene of scenes) for (const suffix of ["mp4", "vtt", "webp"]) {
    references.add("media/" + scene + "." + suffix);
  }
  if (!film) references.delete("media/the-pact.mp4");
  if (!describedFilm) references.delete("media/the-pact-described.mp4");
  if (!describedTrack) references.delete("media/the-pact-description-cues.vtt");
  if (!describedDownload) references.delete("media/the-pact-described.vtt");
  for (const ref of references) assert(existsSync(resolve(root, "site", ref)), "Missing " + ref);
  const transcript = readFileSync(resolve(root, "site/the-pact.html"), "utf8");
  if (describedDownload && describedTrack) {
    const original = cues("the-pact.vtt", "00:02:45.000");
    const complete = cues("the-pact-described.vtt", "00:04:51.900");
    const descriptions = cues("the-pact-description-cues.vtt", "00:04:51.900");
    const narrated = cue => cue.text.startsWith("<v Description>");
    assert.deepEqual(descriptions, complete.filter(narrated));
    assert.deepEqual(complete.filter(cue => !narrated(cue)).map(cue => cue.text), original.map(cue => cue.text));
    stats.cues = { original: original.length, complete: complete.length, descriptions: descriptions.length };
    assert.deepEqual(stats.cues, { original: 44, complete: 88, descriptions: 44 });
  }
  const captions = readFileSync(media("the-pact.vtt"), "utf8")
    .replace(/^.*-->.*$/gm, "").replace(/\s+/g, " ");
  const script = readFileSync(resolve(root, "video/script.md"), "utf8");
  const spoken = script.split("\n").filter(row => /^\| \d\d \| /.test(row));
  assert.equal(spoken.length, 37);
  for (const row of spoken) {
    const [, , , actor, line] = row.split(" | ");
    assert(transcript.includes("<strong>" + actor + "</strong> " + line), "Spoken line changed " + line);
    assert(captions.includes(line), "Missing English caption " + line);
  }
  const chapters = [...transcript.matchAll(/class="scene-head"(?: data-start="([\d.]+)")?><span>(\d\d):(\d\d)<\/span>/g)]
    .map(([, precise, mm, ss]) => {
      const label = 60 * Number(mm) + Number(ss);
      const start = Number(precise ?? label);
      assert.equal(Math.floor(start), label);
      return start;
    });
  assert.deepEqual(chapters, [0, 15, 29, 37.5, 51.5, 61.5, 75.5, 86, 100, 115, 125, 131, 138, 147]);
  stats.localReferences = references.size;
}
assets();

async function idle(page) {
  await page.evaluate(() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done))));
}
async function linkedPage(page, url) {
  await page.waitForURL("**/" + url);
  const image = page.locator(url.endsWith(".webp") ? "img" : ".brand img");
  await image.first().waitFor({ state: "attached" });
  await image.evaluateAll(images => Promise.all(images.map(img => img.decode())));
  await idle(page);
}
async function scroll(page, selector) {
  await page.locator(selector).first().evaluate(node => node.scrollIntoView({ block: "start" }));
  await idle(page);
}
async function screenshot(page, name) {
  await page.waitForFunction(() => Array.from(document.images).every(image => {
    const r = image.getBoundingClientRect();
    return !r.width || r.top >= innerHeight || r.bottom <= 0 || (image.complete && image.naturalWidth);
  }));
  await page.screenshot({ path: resolve(output, name + ".png"), animations: "disabled" });
}
async function audit(page) {
  if (!await page.evaluate(() => !!window.axe)) await page.addScriptTag({ path: axe });
  const result = await page.evaluate(async () => {
    const tags = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa", "best-practice"];
    const { passes, violations, incomplete } = await window.axe.run(document, {
      runOnly: { type: "tag", values: tags }
    });
    const compact = violations.map(({ id, nodes }) => [id, nodes.slice(0, 4).map(n => n.target)]);
    return { passes: passes.length, manual: incomplete.map(issue => issue.id), violations: compact };
  });
  assert.deepEqual(result.violations, [], "axe " + JSON.stringify(result.violations));
  return result;
}
async function layout(page, checkHero = false) {
  const result = await page.evaluate(() => {
    const overflow = document.documentElement.scrollWidth - document.documentElement.clientWidth;
    const controls = [...document.querySelectorAll('a[href]:not(.skip),button:not([hidden]),summary')];
    const visible = controls.filter(element => element.getBoundingClientRect().width);
    const small = visible.filter(element => {
      const { width, height } = element.getBoundingClientRect();
      return width < 43.99 || height < 43.99;
    });
    const clipped = visible.filter(element => {
      const { left, right } = element.getBoundingClientRect();
      return left < -1 || right > innerWidth + 1;
    });
    const name = element => element.innerText.trim().slice(0, 50) || element.ariaLabel;
    const cta = document.querySelector(".hero [data-film]");
    return {
      overflow, total: visible.length, small: small.map(name), clipped: clipped.map(name),
      heroInView: !cta || cta.getBoundingClientRect().bottom <= innerHeight + 1
    };
  });
  assert.equal(result.overflow, 0, "Horizontal page overflow " + JSON.stringify(result));
  assert.deepEqual(result.small, [], "Small controls " + JSON.stringify(result.small));
  assert.deepEqual(result.clipped, [], "Controls outside viewport " + JSON.stringify(result.clipped));
  if (checkHero) assert(result.heroInView, "Watch trailer falls below the fold");
  return result.total;
}
async function press(page, selector) {
  const control = page.locator(selector).first();
  await control.focus();
  await page.keyboard.press("Enter");
}
async function dismiss(page, selector) {
  await page.keyboard.press("Escape");
  await page.locator("dialog[open]").waitFor({ state: "hidden" });
  assert(await page.locator(selector).first().evaluate(el => document.activeElement === el), "Focus lost on " + selector);
}

for (const key of run) {
  // A stalled system audio device can hold Chrome’s media clock at zero in headless mode.
  const settings = key === "chrome" ? { channel: "chrome", args: ["--disable-audio-output"] } : {};
  const browser = await ({ chrome: chromium, firefox, webkit })[key].launch(settings);
  const record = { version: browser.version(), passed: [] };
  stats.engines[key] = record;

  async function filmSound(page, selector) {
    // The disposable browser must never play audio on the review Mac.
    const silent = key !== "chrome";
    const defaultMuted = await page.locator(selector).evaluate((node, silent) => {
      const video = node.content ? node.content.querySelector("video") : node;
      const wasMuted = video.defaultMuted || video.muted;
      if (silent) {
        video.muted = true;
        if (node.content) video.setAttribute("muted", "");
      }
      return wasMuted;
    }, silent);
    assert.equal(defaultMuted, false, "The production film should start with sound");
    record.audioCheck = silent ? "Muted in test context" : "Headless audio output disabled";
  }

  async function test(name, body, width = 1440, height = 900, config = {}) {
    if (checks && !checks.some(testName => name.startsWith(testName))) return;
    const context = await browser.newContext({
      viewport: { width, height }, deviceScaleFactor: 1, reducedMotion: "reduce", locale: "en-US", ...config
    });
    const page = await context.newPage();
    const label = key + "-" + name;
    const notifications = new Set();
    const requests = new Set();
    page.setDefaultTimeout(11000);
    page.on("pageerror", err => notifications.add(err.message));
    page.on("requestfailed", request => {
      const url = request.url();
      if (url.endsWith(".svg")) notifications.add([request.resourceType(), url, request.failure()?.errorText].join(" "));
    });
    page.on("response", response => {
      if (response.status() < 400) return;
      if (!film && response.url().endsWith("the-pact.mp4")) return;
      if (!describedTrack && response.url().endsWith("the-pact-description-cues.vtt")) return;
      notifications.add(response.status() + " " + response.url());
    });
    page.on("request", request => {
      const url = request.url();
      requests.add(url);
      if (!url.startsWith(base) && !url.startsWith("blob:" + base) && !url.startsWith("data:")) {
        notifications.add("Non-local request " + url);
      }
    });
    const snap = stage => screenshot(page, label + (stage ? "-" + stage : ""));
    let limit;
    try {
      await Promise.race([
        body({ page, snap, requests, record, label }),
        new Promise((_, reject) => {
          limit = setTimeout(() => reject(new Error("Test exceeded 60 seconds")), 60000);
        })
      ]);
      assert.deepEqual(Array.from(notifications), []);
      record.passed.push(name);
      console.log("PASS", label);
    } catch (error) {
      const detail = error.message.slice(0, 450);
      stats.failures.push({ label, detail, frame: error.stack.split("\n").find(v => v.includes("site-checks"))?.split("tools/").pop() });
      console.log("FAIL", label, detail);
      await page.screenshot({ path: resolve(output, "error-" + label + ".png"), timeout: 3000 }).catch(() => {});
    } finally {
      clearTimeout(limit);
      await context.close();
      writeFileSync(summary, JSON.stringify(stats, null, 2));
    }
  }

  const start = async (page, path = "") => {
    await page.goto(base + path);
    await page.evaluate(() => document.fonts.ready);
    await idle(page);
  };

  try {
    // Sample raw browser timings separately from screenshots and accessibility scans.
    if (key === "chrome") await test("timing", async ({ page }) => {
      await page.addInitScript(() => {
        const data = window.lab = { lcp: 0, shifts: 0, events: {}, entries: [], longTasks: [] };
        if (PerformanceObserver.supportedEntryTypes.includes("longtask")) {
          new PerformanceObserver(list => {
            for (const task of list.getEntries()) data.longTasks.push({
              start: Math.round(task.startTime), duration: Math.round(task.duration)
            });
          }).observe({ type: "longtask", buffered: true });
        }
        for (const type of ["largest-contentful-paint", "layout-shift", "event"]) {
          new PerformanceObserver(list => {
            for (const entry of list.getEntries()) {
              if (type === "largest-contentful-paint") data.lcp = Math.round(entry.startTime);
              if (type === "layout-shift" && !entry.hadRecentInput) data.shifts += entry.value;
              if (type === "event" && entry.interactionId) {
                data.events[entry.interactionId] = Math.max(data.events[entry.interactionId] || 0, entry.duration);
                data.entries.push({
                  id: entry.interactionId, type: entry.name, target: entry.target?.closest("a, button")?.innerText.trim().slice(0, 36),
                  start: Math.round(entry.startTime), delay: Math.round(entry.processingStart - entry.startTime),
                  processing: Math.round(entry.processingEnd - entry.processingStart), duration: entry.duration
                });
              }
            }
          }).observe({ type, durationThreshold: 16, buffered: true });
        }
      });
      await start(page);
      await page.waitForFunction(() => window.lab.lcp > 0);
      await page.locator(".hero [data-play]").click();
      await page.keyboard.press("Escape");
      await page.locator('#chapters [href="#pantheons"]').click();
      await page.locator('[data-god="athena"]').click();
      await page.locator('[data-god="zeus"]').click();
      await page.locator('#chapters [href="#wallet"]').click();
      await page.locator('.guide [href="#ticket"]').click();
      await page.locator("#ticket .capture").click();
      await page.keyboard.press("Escape");
      await idle(page);
      record.eventTiming = await page.evaluate(() => window.lab);
    }, 1440, 900, { reducedMotion: "no-preference" });

    const sizes = key === "chrome"
      ? [[320, 568], [375, 667], [390, 844], [430, 932], [568, 320], [844, 390], [768, 1024],
        [1024, 768], [1280, 720], [1440, 900], [1920, 1080], [2560, 1080]]
      : [[320, 568], [390, 844], [844, 390], [768, 1024], [1440, 900]];
    record.layout = {};
    for (const [width, height] of sizes) {
      const size = width + "x" + height;
      const touch = width < 1025;
      const environment = { hasTouch: touch };
      if (key !== "firefox") environment.isMobile = touch;
      await test("described-" + size, async ({ page, snap, requests }) => {
        await start(page, "described.html");
        await layout(page);
        assert.equal(await page.locator("script").count(), 0);
        assert.equal(await page.locator("video[controls][playsinline][preload=none]").count(), 1);
        assert.equal(await page.locator('video track[kind=captions][srclang=en][default]').getAttribute("src"), "media/the-pact-description-cues.vtt");
        assert.equal(await page.locator("nav a[download]").getAttribute("href"), "media/the-pact-described.vtt");
        assert.equal(await page.locator("video").getAttribute("src"), "media/the-pact-described.mp4");
        assert.equal(await page.locator("video").getAttribute("poster"), "media/pact-1200.webp");
        assert(![...requests].some(url => url.endsWith(".mp4")), "The described film was fetched before play");
        await snap("player");
        if (width === 390 || width === 1440) {
          record.describedAudit ??= {};
          record.describedAudit[size] = await audit(page);
        }
      }, width, height, environment);
      await test("evidence-" + size, async ({ page, snap }) => {
        await start(page, "evidence.html");
        await layout(page);
        await snap("intro");
        const featured = key === "chrome" && [390, 1440].includes(width);
        assert((await page.locator(".approvals p").textContent()).includes("only these two Devnet tests, W01 and W02"));
        if (featured) {
          await scroll(page, ".approvals");
          await snap("approvals");
        }
        for (const id of ["w01", "w02", "signin", "m2", "m3", "demo"]) {
          await scroll(page, "#" + id);
          const bounds = await page.locator("#" + id + " h2").boundingBox();
          assert(bounds.y > 0 && bounds.y < height, "Obscured evidence heading " + id);
          if (featured) await snap(id);
        }
        const details = page.locator("#demo details");
        if (touch) await details.locator("summary").tap();
        else await press(page, "#demo summary");
        assert(await details.evaluate(el => el.open));
        await layout(page);
        if (featured) await snap("commands");
        if (width === 390 || width === 1440) {
          record.evidenceAudit ??= {};
          record.evidenceAudit[size] = await audit(page);
          const captures = page.locator('[href^="media/proof-"]');
          assert.equal(await captures.count(), 16);
          await captures.evaluateAll(links => Promise.all(links.map(link => {
            const image = new Image();
            image.src = link.href;
            return image.decode();
          })));
          assert.equal(await page.locator('[href^="https://explorer.solana.com/"]').count(), 16);
          assert.equal(await page.locator('[href^="http://"]').count(), 0);
        }
      }, width, height, environment);
      await test("view-" + size, async ({ page, snap, requests }) => {
        await start(page);
        record.layout[size] = await layout(page, true);
        assert(![...requests].some(url => url.endsWith(".mp4")), "A movie was fetched before play");
        await snap("hero");
        if (key === "chrome" && [390, 1440].includes(width)) {
          for (const id of ["story", "olympus", "nile", "andes", "japan", "gameplay", "ticket", "play", "settle", "treasury", "technology", "proof", "team"]) {
            await scroll(page, "#" + id);
            await snap(id);
          }
        }
        if (touch) {
          await page.locator("[data-play]").tap();
          assert.equal(await page.locator("#local-game").isVisible(), false);
          await page.locator("#launch button").tap();
        }
      }, width, height, environment);
    }
    await test("described-links", async ({ page, snap, requests }) => {
      const option = '[href="described.html"]';
      await start(page, "#story");
      assert.equal((await page.locator("#cinema " + option).textContent()).trim(), "Watch with audio description");
      assert.equal((await page.locator("#story " + option).innerText()).trim(), "Watch with audio description");
      assert(![...requests].some(url => url.includes("the-pact-described")));
      await page.locator("#story " + option).click();
      await page.waitForURL("**/described.html");
      await press(page, 'nav [href="the-pact.html"]');
      await page.waitForURL("**/the-pact.html");
      await layout(page);
      await snap("regular");
      await press(page, ".chapter " + option);
      await page.waitForURL("**/described.html");
      await press(page, 'nav [href="the-pact.html#transcript"]');
      await page.waitForURL("**/the-pact.html#transcript");
      await page.setViewportSize({ width: 390, height: 844 });
      await layout(page);
      await scroll(page, ".chapter");
      await snap("regular-mobile");
      for (const path of ["the-pact.html", "described.html"]) {
        await page.setViewportSize({ width: 1440, height: 620 });
        await start(page, path);
        await page.locator(".feature").evaluate(player => player.scrollIntoView({ block: "center" }));
        await idle(page);
        const bounds = await page.evaluate(() => {
          const bar = document.querySelector(".mast").getBoundingClientRect();
          const player = document.querySelector(".feature").getBoundingClientRect();
          return { top: player.top - bar.bottom, bottom: innerHeight - player.bottom };
        });
        assert(bounds.top >= -1 && bounds.bottom >= -1, "Partially hidden film " + path + " " + JSON.stringify(bounds));
        await snap(path.replace(".html", "") + "-short");
      }
      assert(![...requests].some(url => url.endsWith(".mp4")), "Navigation started media");
    });

    await test("evidence-links", async ({ page, snap }) => {
      await start(page, "#proof");
      await page.locator('#proof [href="evidence.html"]').click();
      await linkedPage(page, "evidence.html");
      await page.locator("#m2 .capture").click();
      await linkedPage(page, "media/proof-close.webp");
      await start(page);
      await press(page, ".hero [data-play]");
      await snap("launch");
      await page.locator('#launch [href="evidence.html#demo"]').click();
      await linkedPage(page, "evidence.html#demo");
      await page.locator(".brand").first().click();
      await linkedPage(page, "index.html");
      await start(page, "the-pact.html");
      await scroll(page, ".sound-credit");
      await snap("credits");
      assert((await page.locator(".sound-credit").innerText()).includes("Lyria 4"));
      await layout(page);
      await page.locator('[href="evidence.html#w01"]').click();
      await linkedPage(page, "evidence.html#w01");
      await page.locator("#w01 .capture").click();
      await linkedPage(page, "media/proof-w01-results.webp");
      await start(page, "#proof");
      await page.locator('#proof [href="evidence.html#w02"]').click();
      await linkedPage(page, "evidence.html#w02");
      const refund = await page.locator("#w02 a", { hasText: "Final refund" }).getAttribute("href");
      assert(refund.startsWith("https://explorer.solana.com/tx/3tezGcw5TczzxUp"));
      await page.locator("#w02 .capture").click();
      await linkedPage(page, "media/proof-w02-refund.webp");
    });

    if (key === "chrome") await test("evidence-readability", async ({ page, snap }) => {
      await start(page, "evidence.html");
      await press(page, "#demo summary");
      await page.emulateMedia({ forcedColors: "active" });
      await layout(page);
      await snap("forced-colors");
      await page.emulateMedia({ forcedColors: "none" });
      const style = await page.addStyleTag({ content: "*{line-height:1.5!important;letter-spacing:.12em!important;word-spacing:.16em!important}p{margin-block-end:2em!important}" });
      await layout(page);
      await scroll(page, "#demo");
      await snap("spacing");
      await style.evaluate(el => el.remove());
      await page.addStyleTag({ content: ":root{font-size:200%}" });
      await layout(page);
      await scroll(page, "#demo");
      await snap("large");
    }, 320, 568);

    for (const [width, height] of [[412, 823], [320, 568]]) {
      await test("delayed-menu-" + width, async ({ page, snap }) => {
        // Hold the actual deferred resource while the masthead renders and receives input.
        let requestedAt, delayMs, release;
        const gate = new Promise(resolve => { release = resolve; });
        await page.route(base + "site.js", async route => {
          requestedAt = performance.now();
          await gate;
          delayMs = Math.round(performance.now() - requestedAt);
          await route.continue();
        });
        await page.addInitScript(() => {
          if (!PerformanceObserver.supportedEntryTypes.includes("layout-shift")) return;
          window.shiftSum = 0;
          new PerformanceObserver(entries => {
            for (const e of entries.getEntries()) if (!e.hadRecentInput) window.shiftSum += e.value;
          }).observe({ type: "layout-shift", buffered: true });
        });
        const geometry = () => page.evaluate(() => ({
          scrollX, scrollY,
          mastBottom: document.querySelector(".mast").getBoundingClientRect().bottom,
          heroTop: document.querySelector(".hero").getBoundingClientRect().top,
          imageTop: document.querySelector(".key-art img").getBoundingClientRect().top
        }));
        const toggle = page.locator(".menu-toggle");
        const links = page.locator("#chapters");
        let before;
        try {
          await page.goto(base, { waitUntil: "commit" });
          await page.locator(".hero a[data-film]").waitFor();
          await page.waitForFunction(() => document.readyState !== "loading");
          assert(requestedAt, "The site.js request did not reach the delay gate");
          await idle(page);
          before = await geometry();
          assert.equal(before.scrollY, 0);
          assert.equal(before.scrollX, 0);
          assert(before.mastBottom <= 65 && before.heroTop === before.mastBottom);
          assert.equal(before.imageTop, before.heroTop);
          assert(await toggle.isVisible() && !await links.isVisible());
          // WebKit and Firefox wait for deferred resources before settling document.fonts.ready,
          // which Playwright requires for screenshots. All engines measure the early geometry.
          if (key === "chrome") await snap("before");
          await toggle.tap();
          await links.waitFor();
          assert.equal(await toggle.getAttribute("aria-expanded"), "true");
          assert.equal(await links.locator('a[href^="#"]:visible').count(), 6);
          assert.deepEqual(await geometry(), before, "Opening the menu shifted the hero");
          await page.keyboard.press("Escape");
          assert(await toggle.evaluate(el => el === document.activeElement));
          assert.equal(await links.isVisible(), false);
          // Allow the recent-input window to expire before the deferred script arrives.
          await new Promise(done => setTimeout(done, Math.max(600, 2050 - (performance.now() - requestedAt))));
          assert(await page.locator(".hero a[data-film]").isVisible());
          assert.deepEqual(await geometry(), before, "The hero moved before site.js arrived");
        } finally {
          release();
        }
        await page.waitForLoadState("load");
        await page.locator(".hero button[data-film]").waitFor();
        await page.evaluate(() => document.fonts.ready);
        await idle(page);
        const after = await geometry();
        const shiftSum = await page.evaluate(() => window.shiftSum ?? null);
        record.delayedMenu ??= {};
        record.delayedMenu[width] = { delayMs, before, after, shiftSum };
        assert(delayMs >= 2000);
        assert.deepEqual(after, before, "The deferred script shifted the masthead or scroll position");
        if (shiftSum !== null) assert(shiftSum <= .1, "Unexpected layout shift " + shiftSum);
        await snap("after");
        await press(page, ".menu-toggle");
        await links.waitFor();
        await press(page, '#chapters [href="#wallet"]');
        await page.waitForURL("**/#wallet");
        assert.equal(await links.isVisible(), false);
      }, width, height, { hasTouch: true, ...(key === "firefox" ? {} : { isMobile: true }) });
    }

    await test("access", async ({ page, snap }) => {
      await start(page);
      await page.keyboard.press("Tab");
      if (key !== "webkit") {
        assert(await page.locator(".skip").evaluate(el => el === document.activeElement));
        await page.keyboard.press("Enter");
        assert(await page.locator("#title").evaluate(el => el === document.activeElement));
      }
      await press(page, ".hero [data-play]");
      await page.locator("#launch[open]").waitFor();
      assert.equal(await page.locator("#local-game").getAttribute("href"), "http://127.0.0.1:8174/");
      await snap("setup");
      record.axe = { setup: await audit(page) };
      await dismiss(page, ".hero [data-play]");
      await page.locator("header .brand").click();
      record.axe.home = await audit(page);
      await page.setViewportSize({ width: 390, height: 844 });
      await press(page, ".menu-toggle");
      await page.locator("#chapters").waitFor();
      await snap("menu");
      await layout(page);
      record.axe.menu = await audit(page);
      await page.keyboard.press("Escape");
      assert.equal(await page.locator(".menu-toggle").getAttribute("aria-expanded"), "false");
      await press(page, ".menu-toggle");
      await press(page, '#chapters [href="#wallet"]');
      await page.waitForURL("**/#wallet");
      assert.equal(await page.locator("#chapters").isVisible(), false);
      await press(page, "#connect .capture");
      await page.locator("#viewer[open]").waitFor();
      record.axe.capture = await audit(page);
      await dismiss(page, "#connect .capture");
      await start(page, "the-pact.html#transcript");
      await layout(page);
      await snap("transcript");
      record.axe.transcript = await audit(page);
      assert.equal(await page.locator(".scene p strong").count(), 37);
    });

    await test("roster", async ({ page, snap }) => {
      await start(page);
      for (const name of ["Inti", "Raijin", "Zeus", "Anubis"]) {
        await page.locator(".pager button").last().click();
        await page.waitForFunction(expected => document.querySelector(".chosen strong").textContent === expected, name);
        await page.waitForFunction(() => !document.querySelector(".changing"));
        if (key === "chrome" && name !== "Anubis") await snap(name);
      }
      await page.locator(".chosen").click();
      await page.waitForURL("**/#nile");
      assert.equal(await page.locator('#nile [aria-pressed="true"]').getAttribute("data-god"), "anubis");
      await page.locator("#olympus").evaluate(realm => {
        for (const i of [1, 2, 3, 0]) realm.querySelectorAll("button")[i].click();
      });
      await page.waitForFunction(() => !document.querySelector(".changing"));
      assert.equal(await page.locator("#olympus .speaker").innerText().then(t => t.toLowerCase()), "zeus");
      const names = [];
      for (const control of await page.locator(".roster button").all()) {
        const god = await control.getAttribute("data-god");
        await control.click();
        await page.waitForFunction(([node, id]) => {
          const region = node.closest("article");
          const image = region.querySelector(".reveal");
          return region.querySelectorAll('[aria-pressed="true"]').length === 1
            && node.getAttribute("aria-pressed") === "true"
            && node.querySelector("strong").textContent === region.querySelector(".speaker").textContent
            && node.dataset.power === region.querySelector(".ultimate strong").textContent
            && region.querySelector(".ultimate img").src.endsWith("seal-" + id + ".webp")
            && node.dataset.description === image.alt
            && image.complete && image.naturalWidth && image.currentSrc.includes("/" + id + "-");
        }, [await control.elementHandle(), god]);
        names.push(god);
      }
      assert.equal(new Set(names).size, 16);
      record.gods = names;
      await layout(page);
    }, 1280, 800, { reducedMotion: "no-preference" });

    await test("clips", async ({ page, snap }) => {
      await start(page, "#gameplay");
      const video = page.locator(".cut video");
      const clips = record.clips = {};
      for (const control of await page.locator(".scenes button").all()) {
        const scene = await control.getAttribute("data-scene");
        await control.click();
        await page.waitForFunction(scene => {
          const video = document.querySelector(".cut video");
          const track = video.querySelector("track");
          return video.currentSrc.endsWith(scene + ".mp4") && video.currentTime > .15
            && track.src.endsWith(scene + ".vtt") && video.textTracks.length === 1
            && track.track.activeCues?.length === 1;
        }, scene);
        clips[scene] = await video.evaluate(el => ({
          duration: el.duration, width: el.videoWidth, height: el.videoHeight,
          cues: el.textTracks[0].cues.length, mode: el.textTracks[0].mode,
          first: el.textTracks[0].cues[0].text
        }));
        assert.equal(clips[scene].mode, "showing");
        const duration = await control.locator(".length").textContent();
        const [minutes, seconds] = duration.split(":").map(Number);
        assert.equal(60 * minutes + seconds, Math.round(clips[scene].duration), "Stale length for " + scene);
        const expected = readFileSync(media(scene + ".vtt"), "utf8");
        assert(expected.includes(clips[scene].first), "Wrong first caption for " + scene);
        assert.equal(await video.getAttribute("poster"), "media/" + scene + ".webp");
        if (scene === "alliance" || scene === "rivals") await snap(scene);
      }
      assert.deepEqual(Object.keys(clips), scenes);
      await video.evaluate(el => { el.textTracks[0].mode = "disabled"; });
      await page.locator(".scenes button").first().click();
      await page.waitForFunction(() => document.querySelector(".cut video").currentTime > .1);
      assert.equal(await video.evaluate(el => el.textTracks[0].mode), "disabled");
      await scroll(page, "#wallet");
      await page.waitForFunction(() => document.querySelector(".cut video").paused);
    }, 390, 844, { hasTouch: true });

    for (const [width, height] of [[320, 568], [844, 390], [768, 1024], [1440, 900]]) {
      await test("rivals-" + width, async ({ page, snap }) => {
        await start(page, "#gameplay");
        await scroll(page, ".reel");
        const rivals = page.locator(".scenes [data-scene=rivals]");
        if (width < 1000) await rivals.tap();
        else await press(page, ".scenes [data-scene=rivals]");
        await page.waitForFunction(() => {
          const video = document.querySelector(".cut video");
          return !video.paused && video.currentTime > .2 && video.textTracks[0]?.activeCues?.length === 1;
        });
        assert.equal(await page.locator(".cut .eyebrow").textContent(), "WebGL · Simulated");
        assert.equal(await page.locator("#current-clip").textContent(), "Three rivals");
        await layout(page);
        await snap("first");
        await page.locator(".cut video").evaluate(el => { el.currentTime = 4; });
        await page.waitForFunction(() => document.querySelector(".cut video")
          .textTracks[0]?.activeCues?.[0]?.text.includes("three bots"));
        await snap("second");
      }, width, height, { hasTouch: width < 1000 });
    }

    for (const width of [390, 1440]) await test("wallet-" + width, async ({ page, snap }) => {
      await start(page, "#wallet");
      for (const id of ["connect", "sign", "ticket", "play", "settle", "ticket"]) {
        const selector = '.guide [href="#' + id + '"]';
        const control = page.locator(selector);
        if (width < 500) await control.tap();
        else await control.click();
        await page.waitForFunction(css => document.querySelector(css).getAttribute("aria-current") === "step", selector);
        const visible = await page.evaluate(id => {
          const title = document.querySelector("#" + id + " h3").getBoundingClientRect();
          const header = document.querySelector("header").getBoundingClientRect();
          const guide = document.querySelector(".guide nav").getBoundingClientRect();
          return guide.top >= header.bottom - 1 && guide.bottom <= innerHeight &&
            title.top >= (innerWidth < 500 ? guide.bottom : header.bottom) && title.bottom <= innerHeight;
        }, id);
        assert(visible, "Hidden step " + id);
      }
      const captures = [];
      await scroll(page, ".steps .refund");
      await snap("refund");
      for (const trigger of await page.locator("[data-capture]").all()) {
        await trigger.click();
        const image = page.locator("#viewer[open] img");
        await image.evaluate(node => node.decode());
        assert(await image.evaluate(img => img.naturalWidth === Number(img.getAttribute("width"))
          && img.naturalHeight === Number(img.getAttribute("height"))), "Capture size does not match the original");
        const url = await page.locator("#original").getAttribute("href");
        const src = await image.getAttribute("src");
        assert.equal(src, url);
        assert.equal(await page.locator("#caption").innerText(), await trigger.getAttribute("data-capture"));
        captures.push(src.split("/").at(-1));
        if (src.endsWith("proof-w01-entry.webp")) await snap("request");
        if (src.endsWith("proof-w01-settlement.webp")) await snap("payout");
        await page.locator("#viewer button").click();
        await page.locator("#viewer").waitFor({ state: "hidden" });
      }
      for (const image of ["w01-entry", "w01-paid", "w01-agreed", "w01-allies", "w01-settlement", "w01-results", "w02-entry", "w02-transactions", "w02-refund", "close"]) {
        assert(captures.includes("proof-" + image + ".webp"), "Missing capture " + image);
      }
      record.captures = captures;
    }, width, width === 390 ? 844 : 900, { hasTouch: width === 390 });

    if (!skipFilm && describedDownload) await test("downloads", async ({ page }) => {
      // A script-free page exposes the seven scene downloads as well as both film tracks.
      const downloaded = record.downloads = [];
      for (const [path, names] of [
        ["the-pact.html", ["the-pact"]], ["described.html", ["the-pact-described"]], ["#gameplay", scenes]
      ]) {
        await page.goto(base + path);
        for (const name of names) {
          const filename = name + ".vtt";
          const link = page.locator('a[download][href="media/' + filename + '"]');
          const [download] = await Promise.all([page.waitForEvent("download"), link.click()]);
          assert.equal(await download.failure(), null);
          assert.deepEqual(readFileSync(await download.path()), readFileSync(media(filename)));
          downloaded.push(filename);
        }
      }
    }, 1280, 800, { javaScriptEnabled: false, acceptDownloads: true });

    if (!skipFilm) await test("film", async ({ page, snap }) => {
      await start(page);
      await filmSound(page, "#cinema template");
      const trigger = ".hero [data-film]";
      await press(page, trigger);
      await page.locator("#cinema[open]").waitFor();
      if (film) {
        await page.waitForFunction(() => document.querySelector("#cinema video")?.currentTime > .1);
        const video = page.locator("#cinema video");
        const duration = await video.evaluate(el => el.duration);
        assert(Math.abs(duration - 165) < 1, "Incorrect trailer duration");
        assert.equal(await video.evaluate(el => el.querySelector("track").default), false);
        const regular = record.regular = await video.evaluate(el => ({
          width: el.videoWidth, height: el.videoHeight, duration: el.duration,
          mode: el.textTracks[0].mode, src: el.querySelector("track").getAttribute("src")
        }));
        assert.equal(regular.width, 1920);
        assert.equal(regular.height, 1080);
        assert.equal(regular.src, "media/the-pact.vtt");
        await video.evaluate(el => { el.textTracks[0].mode = "hidden"; });
        await page.waitForFunction(() => document.querySelector("#cinema track").readyState === 2);
        regular.cues = await video.evaluate(el => el.textTracks[0].cues.length);
        assert.equal(regular.cues, 44);
        await video.evaluate((el, mode) => { el.textTracks[0].mode = mode; }, regular.mode);
        await video.evaluate(el => { el.currentTime = 130; });
        await page.waitForFunction(() => document.querySelector("#cinema video").currentTime > 130.1);
        record.trailerDuration = duration;
      } else {
        await page.locator("#cinema .unavailable").waitFor();
      }
      await snap(film ? "player" : "offline");
      assert.equal(await page.locator('#cinema .links [href="the-pact.html#transcript"]').count(), 1);
      assert(await page.locator('#cinema .links [href="described.html"]').isVisible());
      await dismiss(page, trigger);
      await page.waitForFunction(() => !document.querySelector("#cinema video"));
      await start(page, "the-pact.html#transcript");
      await filmSound(page, ".feature");
      assert.equal(await page.locator(".scene-head button").count(), 14);
      await press(page, '.scene-head [aria-label*="02:11"]');
      if (film) {
        await page.waitForFunction(() => {
          const movie = document.querySelector(".feature");
          return !movie.paused && movie.readyState >= 2 && movie.currentTime >= 131 && movie.currentTime < 138;
        });
        const visible = await page.evaluate(() => {
          const mast = document.querySelector(".mast").getBoundingClientRect();
          const title = document.querySelector("h1").getBoundingClientRect();
          const movie = document.querySelector(".feature").getBoundingClientRect();
          return title.top >= mast.bottom - 1 && movie.bottom <= innerHeight + 1;
        });
        assert(visible, "The chapter link should reveal the complete player and heading on desktop");
        await snap("chapter");
        await press(page, '.scene-head [aria-label*="01:40"]');
        await page.waitForFunction(() => {
          const movie = document.querySelector(".feature");
          return !movie.paused && !movie.seeking && movie.currentTime > 101.7 && movie.currentTime < 105;
        });
        await snap("rivals");
      } else {
        await page.locator(".film-page .unavailable").waitFor();
        assert.equal(await page.locator(".scene-head button").count(), 0);
      }
    });

    if (!skipFilm && describedFilm && describedTrack) await test("film-description", async ({ page, snap }) => {
      await start(page, "described.html");
      await filmSound(page, "#described-film");
      const video = page.locator("#described-film");
      await video.focus();
      if (key === "webkit") await page.keyboard.press("Alt+Tab"); // Focus WebKit’s native play control.
      await page.keyboard.press("Space");
      await page.waitForFunction(() => document.querySelector("video").currentTime > .1);
      const initialMode = await video.evaluate(el => el.textTracks[0].mode);
      // Some playback preferences override the default attribute. Check the selectable track in that case.
      if (initialMode !== "showing") await video.evaluate(el => { el.textTracks[0].mode = "showing"; });
      await page.waitForFunction(() => {
        const player = document.querySelector("video");
        return !player.paused && player.currentTime > .1 && player.querySelector("track").readyState === 2;
      });
      const details = record.described = await video.evaluate(el => ({
        width: el.videoWidth, height: el.videoHeight, duration: el.duration, tracks: el.textTracks.length,
        mode: el.textTracks[0].mode,
        cues: el.textTracks[0].cues.length, last: el.textTracks[0].cues[el.textTracks[0].cues.length - 1].endTime
      }));
      details.initialMode = initialMode;
      assert.equal(details.width, 1280);
      assert.equal(details.height, 720);
      assert(Math.abs(details.duration - 291.9) < .2 && details.last <= details.duration + .2);
      assert.equal(details.tracks, 1);
      assert.equal(details.cues, 44);
      await video.evaluate(el => { el.currentTime = 187; });
      await page.waitForFunction(() => {
        const movie = document.querySelector("video");
        return !movie.seeking && movie.currentTime > 187.05 && movie.textTracks[0].activeCues?.[0]?.text.includes("three bots");
      });
      await snap("rivals");
      await video.evaluate(el => { el.currentTime = el.duration * .75; });
      await page.waitForFunction(() => {
        const movie = document.querySelector("video");
        return !movie.seeking && !movie.paused && movie.currentTime > .75 * movie.duration;
      });
      await snap("player");
    });

    if (!skipFilm && film) await test("film-touch", async ({ page, snap }) => {
      await start(page);
      await filmSound(page, "#cinema template");
      await page.locator(".hero [data-film]").tap();
      const player = page.locator("#cinema[open] video");
      await page.waitForFunction(() => document.querySelector("#cinema video")?.currentTime > .2);
      for (const [width, height] of [[390, 844], [844, 390], [568, 320]]) {
        await page.setViewportSize({ width, height });
        await idle(page);
        await player.scrollIntoViewIfNeeded();
        const bounds = await player.boundingBox();
        assert(bounds.y >= -1 && bounds.y + bounds.height <= height + 1, "Film extends beyond the phone display");
        const fits = await page.locator("#cinema").evaluate(dialog =>
          dialog.scrollWidth <= dialog.clientWidth + 1 && dialog.scrollHeight <= dialog.clientHeight + 1);
        assert(fits, "Film options clipped at " + width + " × " + height);
        await snap(String(width));
      }
      await page.locator('#cinema a[href="described.html"]').tap();
      await linkedPage(page, "described.html");
      assert(await page.locator("#described-film").isVisible());
    }, 390, 844, { hasTouch: true, ...(key === "firefox" ? {} : { isMobile: true }) });

    await test("public-link", async ({ page }) => {
      // An embedded copy inherits the local base URL, with no loopback hostname of its own.
      await start(page);
      const html = readFileSync(resolve(root, "site/index.html"), "utf8");
      await page.evaluate(html => {
        const frame = document.createElement("iframe");
        frame.srcdoc = html;
        document.body.replaceChildren(frame);
      }, html);
      const preview = page.frameLocator("iframe");
      const play = preview.locator("button[data-play]");
      await play.waitFor();
      assert.equal((await play.innerText()).trim(), "Play on Mac");
      await play.click();
      await preview.locator("#launch[open]").waitFor();
      assert.equal(await preview.locator('#launch [href^="http://"]').count(), 0);
      assert.equal(await preview.locator('#launch [href^="https://github.com/"]').count(), 1);
    });

    await test("no-js", async ({ page, label }) => {
      await page.goto(base);
      await layout(page);
      assert(await page.locator("#chapters").isVisible());
      assert.equal(await page.locator(".menu-toggle").isVisible(), false);
      assert.equal(await page.locator('#chapters a[href^="#"]:visible').count(), 6);
      assert.equal(await page.locator(".roster a").count(), 16);
      assert.equal(await page.locator(".scenes a[data-scene]").count(), scenes.length);
      assert.equal(await page.locator(".scenes a[download]").count(), scenes.length);
      assert.equal(await page.locator('.hero [data-film]').getAttribute("href"), "the-pact.html");
      await page.screenshot({ path: resolve(output, label + "-home.png") });
      await page.locator('#chapters [href="#wallet"]').click();
      await page.waitForURL("**/#wallet");
      assert(await page.locator("#wallet").evaluate(el => el.getBoundingClientRect().top < innerHeight));
      await page.locator('.story [href="the-pact.html#transcript"]').click();
      await page.locator("#transcript").waitFor();
      await layout(page);
    }, 320, 568, { javaScriptEnabled: false });

    if (key === "chrome") await test("fallback", async ({ page, snap }) => {
      await page.addInitScript(() => {
        Object.defineProperty(document, "startViewTransition", { value: undefined });
        Object.defineProperty(window, "IntersectionObserver", { value: undefined });
        Object.defineProperty(HTMLDialogElement.prototype, "showModal", { value: undefined });
      });
      await start(page);
      assert.equal(await page.locator(".hero a[data-film]").getAttribute("href"), "the-pact.html");
      for (const name of ["Inti", "Raijin", "Zeus", "Anubis"]) {
        await page.locator(".pager button").last().tap();
        await page.waitForFunction(expected => document.querySelector(".chosen strong").textContent === expected, name);
        await snap(name);
      }
      await page.locator(".chosen").tap();
      await page.locator('[data-god="horus"]').tap();
      assert.equal(await page.locator("#nile .speaker").textContent(), "Horus");
      await page.locator('.guide [href="#play"]').tap();
      await page.waitForURL("**/#play");
    }, 390, 844, { isMobile: true, hasTouch: true });

    if (key === "chrome") await test("readability", async ({ page, snap }) => {
      await start(page);
      await page.emulateMedia({ forcedColors: "active" });
      await snap("high-contrast");
      await page.emulateMedia({ forcedColors: "none" });
      await page.addStyleTag({ content: "*{line-height:1.5!important;letter-spacing:.12em!important;word-spacing:.16em!important}p{margin-block-end:2em!important}" });
      await layout(page);
      await page.setViewportSize({ width: 320, height: 568 });
      await layout(page);
      await snap("spacing");
      await page.reload();
      await page.addStyleTag({ content: ":root{font-size:200%}" });
      await layout(page);
      await snap("large");
    }, 1280, 720);
  } finally {
    await browser.close();
  }
}
console.log("Checks passed", Object.values(stats.engines).reduce((n, row) => n + row.passed.length, 0));
console.log("Report", summary);
if (stats.failures.length) process.exitCode = 1;
