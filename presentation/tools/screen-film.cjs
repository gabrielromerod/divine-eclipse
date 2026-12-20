/** Play the hero film, at normal speed, without seeking. No audio reaches system speakers. */
const { chromium, webkit } = require('playwright');
const alt = process.argv.includes('--webkit');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const out = path.resolve(__dirname, '../output/playwright/screening');
fs.mkdirSync(out, {recursive: true});

async function screen(browser, silent) {
  const viewport = silent ? {width:844, height:390} : {width:1440, height:900};
  const page = await browser.newPage({viewport, hasTouch:silent, isMobile:silent});
  const scriptErrors = [];
  page.on('pageerror', error => scriptErrors.push(error.name));
  try {
    await page.goto('http://127.0.0.1:8484/', {waitUntil:'domcontentloaded'});
    await page.locator('.hero [data-film]').waitFor();
    if (alt) {
      // No speaker output in a WebKit audit. Apply mute before the first play gesture.
      await page.locator('#cinema template').evaluate(node => {
        node.content.querySelector('video').setAttribute('muted','');
      });
    }
    await page.evaluate(silent => {
      // Listen before clicking so the first frame and the first cue are included.
      window.screening = new Promise((resolve, reject) => {
        const timer = setTimeout(() => reject(Error('The film did not end within 183 seconds')), 183000);
        const observer = new MutationObserver(() => {
          const v = document.querySelector('dialog[open] video.feature');
          if (!v) return;
          observer.disconnect();
          const start = performance.now();
          const caption = v.textTracks[0];
          const cues = new Set();
          const events = [];
          const fetchPauses = [];
          let presented = 0, previous = 0, largestFrameStep = 0, callbacks = 0;
          const seen = (_, f) => {
            largestFrameStep = Math.max(largestFrameStep, f.mediaTime-previous);
            previous = f.mediaTime;
            presented = f.presentedFrames;
            callbacks += 1;
            if (!v.ended) v.requestVideoFrameCallback(seen);
          };
          if (v.requestVideoFrameCallback) v.requestVideoFrameCallback(seen);
          // A stalled fetch can occur while the player has many seconds of media buffered.
          v.addEventListener('stalled', () => {
            let ahead = 0;
            for (let i=0;i<v.buffered.length;i++) {
              if (v.buffered.start(i)<=v.currentTime && v.currentTime<=v.buffered.end(i)) {
                ahead = v.buffered.end(i)-v.currentTime;
                break;
              }
            }
            fetchPauses.push({at:+v.currentTime.toFixed(3), buffered:+ahead.toFixed(3), state:v.readyState});
          });
          const firstMuted = v.muted;
          if (silent) v.muted = true;
          // The film has open captions. A hidden track also lets us audit cue changes.
          caption.mode = 'hidden';
          caption.oncuechange = () => {
            for (const c of caption.activeCues || []) cues.add(c.startTime);
          };
          for (const type of ['playing','waiting','seeking','pause','stalled','error','ended']) {
            v.addEventListener(type, () => events.push([type, +v.currentTime.toFixed(3)]));
          }
          v.addEventListener('ended', () => {
            clearTimeout(timer);
            const q = v.getVideoPlaybackQuality();
            resolve({events, fetchPauses, presented, callbacks, largestFrameStep:+largestFrameStep.toFixed(3), seconds:+((performance.now()-start)/1000).toFixed(3),
              width:v.videoWidth, height:v.videoHeight, duration:v.duration, rate:v.playbackRate,
              firstMuted, muted:v.muted, audioBytes:v.webkitAudioDecodedByteCount,
              allCues:caption.cues?.length, observedCues:cues.size, frames:q.totalVideoFrames,
              dropped:q.droppedVideoFrames, corrupted:q.corruptedVideoFrames});
          });
        });
        observer.observe(document.body, {childList:true, subtree:true});
      });
    },silent);
    if (silent) await page.locator('.hero [data-film]').tap();
    else await page.locator('.hero [data-film]').click();
    const v = page.locator('dialog[open] video.feature');
    await v.waitFor({timeout:5000});
    await page.waitForFunction(() => document.querySelector('dialog[open] video.feature')?.currentTime>0.3, null, {timeout:9000});
    console.log('Film running', viewport, silent ? 'silent' : 'audio enabled at player');
    const stats = await page.evaluate(() => window.screening);
    const result = {engine:alt ? 'WebKit' : 'Chrome', version:browser.version(), viewport, scriptErrors, ...stats};
    console.log(JSON.stringify(result));
    const name = alt ? 'webkit-muted' : silent ? 'small-muted' : 'desktop';
    fs.writeFileSync(path.join(out, name+'.json'), JSON.stringify(result,null,2)+'\n');
    assert.deepEqual(scriptErrors, []);
    if (!alt) assert.equal(stats.firstMuted,false);
    assert.equal(stats.muted,silent);
    assert.equal(stats.width,1920);
    assert.equal(stats.height,1080);
    assert.equal(stats.duration,165);
    assert.equal(stats.rate,1);
    assert.equal(stats.events.at(-1)[1],165);
    assert.equal(stats.allCues,44);
    assert.equal(stats.observedCues,44);
    assert(!stats.events.some(([type,t]) => ['error','seeking'].includes(type) || (type==='waiting'&&t>0.25)));
    assert(stats.fetchPauses.every(p=>p.state===4 && p.buffered>2), 'Fetch paused with insufficient buffered media');
    if (stats.corrupted !== undefined) assert.equal(stats.corrupted,0);
    if (!silent) assert(stats.audioBytes>0);
    await page.keyboard.press('Escape');
    await v.waitFor({state:'hidden'});
    assert(await page.locator('.hero [data-film]').evaluate(btn => btn === document.activeElement));
    assert(Math.abs(stats.seconds-stats.duration)<1, 'Elapsed browser time exceeded the one-second playback tolerance');
  } finally {
    await page.close();
  }
}

async function main() {
  const browser = alt ? await webkit.launch({headless:true}) : await chromium.launch({headless:true,channel:'chrome',
    args:['--mute-audio','--disable-audio-output','--disable-background-timer-throttling']});
  try {
    const runs = await Promise.allSettled(alt ? [screen(browser,true)] : [screen(browser,false),screen(browser,true)]);
    for (const attempt of runs) if (attempt.status === 'rejected') throw attempt.reason;
  } finally {
    await browser.close();
  }
}
main().catch(e=>{console.error(e.message.slice(0,260));process.exitCode=1});
