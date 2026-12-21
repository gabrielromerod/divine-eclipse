// Observe the browser display clock. No modification to the player, no recording and no input past Play.
const {chromium} = require('playwright');
const fs = require('node:fs');
const path = require('node:path');
const output = process.argv[2] || 'output/playwright/intro-clock';
const folder = path.resolve(output);
if (fs.existsSync(path.join(folder, 'times.json'))) throw Error('Pick a new capture directory');
fs.mkdirSync(folder, {recursive:true});
async function check() {
  const browser = await chromium.launch({headless:true,channel:'chrome',args:['--enable-gpu','--ignore-gpu-blocklist','--enable-webgl','--use-angle=metal','--mute-audio','--disable-audio-output','--disable-background-timer-throttling']});
  try {
    const size = {width:1536,height:864};
    const page = await browser.newPage({viewport:size,deviceScaleFactor:1});
    let errors=0;
    page.on('pageerror', () => { errors++ });
    await page.goto('http://127.0.0.1:8174/', {waitUntil:'domcontentloaded'});
    const start = page.getByRole('button',{name:'Play',exact:true});
    await start.waitFor({timeout:95000});
    await page.evaluate(() => {
      const f = [];
      const plays = document.getElementById('play');
      window.pulse = new Promise(resolve => plays.addEventListener('click',()=>{
        const t0 = performance.now();
        const round = v => Math.round(v*100)/100;
        function step(ts) {
          const t = performance.now()-t0;
          f.push([round(t),round(ts-t0)]);
          if (t < 91000) requestAnimationFrame(step);
          else resolve(f);
        }
        requestAnimationFrame(step);
      },{once:true}));
    });
    await start.click();
    const now = Date.now();
    console.log('Play clicked');
    for (const elapsed of [48,87]) {
      await page.waitForTimeout(Math.max(0,now+1000*elapsed-Date.now()));
      await page.screenshot({path:path.join(folder, elapsed+'.png')});
      console.log('checkpoint',elapsed);
    }
    const samples = await page.evaluate(() => window.pulse);
    const values = samples.slice(1).map(([t,s],i) => [t,t-samples[i][0],s-samples[i][1]])
      .filter(([t])=>t>54000&&t<=81000);
    function summary(col) {
      const sorted=values.map(v=>v[col]).sort((a,b)=>a-b);
      const pick=p=> +sorted[Math.ceil(p*sorted.length)-1].toFixed(2);
      const over=ms=>sorted.filter(d=>d>ms).length;
      return {median:pick(.5),p95:pick(.95),p99:pick(.99),max:pick(1),
        over50:over(50),over100:over(100),over250:over(250)};
    }
    const pauses = samples.flatMap(([t], i) => {
      if (!i || t <= 2300) return [];
      const gap = t - samples[i-1][0];
      return gap > 200 ? [{callback:i, msFromPlay:t, gapMs:+gap.toFixed(2)}] : [];
    });
    const report = {browser: browser.version(),viewport:size,frameClock:'requestAnimationFrame after the WebGL Play gesture. No recording. Window from 54 to 81 seconds. Measured in ms. Browser callback intervals cannot establish Unity render FPS.',errors,callbacks:values.length,arrival:summary(1),displayTime:summary(2),
      over200msAfterBoot:pauses,
      stalls:values.filter(a=>a[1]>=100||a[2]>=100).map(a=>a.map(d=>+d.toFixed(2)))};
    console.log('Window', report.callbacks, 'callbacks', report.arrival);
    fs.writeFileSync(path.join(folder,'summary.json'), JSON.stringify(report,null,2)+'\n');
    fs.writeFileSync(path.join(folder,'times.json'),JSON.stringify({report,samples})+'\n');
  } finally { await browser.close(); }
}
check().catch(e=>{console.error(e.message.slice(0,140));process.exitCode=1});
