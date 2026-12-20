/** Drive the existing WebGL player through its visible UI. No app state injection. */
const {chromium}=require('playwright'),fs=require('node:fs'),readline=require('node:readline')
const log=console.log
;(async()=>{
 const browser=await chromium.launch({headless:true,channel:'chrome',args:['--enable-gpu','--ignore-gpu-blocklist','--enable-webgl','--use-angle=metal','--mute-audio','--disable-audio-output','--disable-background-timer-throttling']})
 const page=await browser.newPage({viewport:{width:1536,height:864},deviceScaleFactor:1})
 const folder='output/playwright'
 fs.mkdirSync(folder,{recursive:true})
 page.on('pageerror',e=>log(e.message.slice(0,160)))
 page.on('console',e=>{if(e.type()==='error')log('player',e.text().slice(0,120))})
 const fromSite=process.argv[2]==='--showcase'
 await page.goto(fromSite?'http://127.0.0.1:8484/':process.argv[2]||'http://127.0.0.1:8174/',{waitUntil:'domcontentloaded'})
 if(fromSite){
   const launch=page.getByRole('button',{name:'Play in browser',exact:true})
   await launch.waitFor({timeout:15000})
   await page.evaluate(()=>document.fonts.ready)
   await page.screenshot({path:folder+'/showcase.png'})
   await launch.click()
   const link=page.getByRole('link',{name:'Open local game',exact:true})
   await link.waitFor()
   if(await link.getAttribute('href')!=='http://127.0.0.1:8174/')throw Error('Unexpected gateway')
   await page.screenshot({path:folder+'/instructions.png'})
   await link.click()
   await page.waitForURL('http://127.0.0.1:8174/',{waitUntil:'domcontentloaded'})
   log('The showcase opened the local player.')
 }
 const player=page.getByRole('button',{name:'Play',exact:true})
 log((await page.locator('body').ariaSnapshot()).slice(0,230))
 await player.waitFor({timeout:95000})
 log('ready');await player.click()
 const input=readline.createInterface({input:process.stdin,terminal:false})
 for await(const line of input){
   try{
     for(const word of line.trim().split(' ')){
       if(word==='bye'){input.close();process.stdin.pause();await browser.close();return}
       if(word.startsWith('w:'))await page.waitForTimeout(Number(word.slice(2)))
       if(word.startsWith('k:'))await page.keyboard.press(word.slice(2))
       if(word.startsWith('type:'))await page.keyboard.type(decodeURIComponent(word.slice(5)),{delay:80})
       if(word.startsWith('down:'))await page.keyboard.down(word.slice(5))
       if(word.startsWith('up:'))await page.keyboard.up(word.slice(3))
       if(word.startsWith('c:')){let [x,y]=word.slice(2).split(',').map(Number);await page.mouse.click(2*x,2*y,{delay:120});await page.waitForTimeout(480)}
       if(word.startsWith('ss:')){await page.screenshot({path:folder+'/'+word.slice(3)+'.png'});log('saved '+word)}
       if(word.startsWith('movie:')){
         let name=word.slice(6)
         const result=await page.locator('canvas').evaluate(el=>{
            const movie=el.captureStream(30)
            const rec=new MediaRecorder(movie,{mimeType:'video/webm;codecs=vp9',videoBitsPerSecond:15000000})
            const blocks=[]
            rec.ondataavailable=e=>blocks.push(e.data)
            window.finishScreen=()=>new Promise(resolve=>{rec.onstop=async()=>{const b=await new Blob(blocks).arrayBuffer();window.takeBytes=new Uint8Array(b);movie.getTracks().forEach(t=>t.stop());resolve(b.byteLength)};rec.stop()})
            rec.start(1000);const {width,height,frameRate}=movie.getVideoTracks()[0].getSettings();return {width,height,frameRate}
         })
         log('recording',result);globalThis.take=name
       }
       if(word==='stop'){
         let n=await page.evaluate(()=>window.finishScreen()),path=folder+'/'+globalThis.take+'.webm'
         const fh=fs.openSync(path,'wx')
         for(let off=0;off<n;off+=512*1024){
           const chunk=await page.evaluate(k=>{let s='';let a=window.takeBytes.subarray(k,k+524288);for(let i=0;i<a.length;i+=16384)s+=String.fromCharCode.apply(null,a.subarray(i,i+16384));return btoa(s)},off)
           fs.writeSync(fh,Buffer.from(chunk,'base64'))
         }
         fs.closeSync(fh);log(path,n)
       }
     }
     log('next')
   }catch(e){log('error',e.message.slice(0,250))}
 }
})().catch(e=>{console.error(e.message.slice(0,260));process.exit(1)})
