// Playwright CLI run-code. Open the local Web player first from a scratch folder.
// The test uses a new browser context and a disposable development name.
async page => {
    const url = new URL(page.url());
    if (url.hostname !== "127.0.0.1" || url.protocol !== "http:") throw Error("Use the loopback preview");
    const context = await page.context().browser().newContext({
        viewport: {width:844,height:390}, deviceScaleFactor:2, hasTouch:true, isMobile:true
    });
    const faults = [];
    try {
        const tab = await context.newPage();
        tab.on("pageerror", error => faults.push(error.message));
        tab.on("console", event => {
            if (event.type() === "warning" || event.type() === "error") faults.push(event.text());
        });
        await tab.addInitScript(() => {
            window.touchCounts = {};
            for (const name of ["touchstart","touchmove","touchend","touchcancel"]) {
                window.touchCounts[name] = 0;
                document.addEventListener(name, e => {
                    if (e.isTrusted && e.target.tagName === "CANVAS") window.touchCounts[name]++;
                }, {capture:true,passive:true});
            }
        });
        const shot = key => tab.screenshot({path:"output/playwright/touch-"+key+".png"});
        const tap = async (x,y,wait=690) => {
            await tab.touchscreen.tap(x,y);
            await tab.waitForTimeout(wait);
        };
        await tab.goto(url.href);
        const play = tab.getByRole("button", {name:"Play",exact:true});
        await play.waitFor({timeout:20000});
        await shot("launch");
        await play.tap();
        await tab.waitForTimeout(6300);
        await shot("skip");
        await tap(804,21,1300);
        await shot("title");
        await tap(420,313);
        await shot("notice");
        await tap(419,311);
        await shot("sign-in");
        await tap(387,191,530);
        await tab.keyboard.type("SilverRiver",{delay:50});
        await tab.waitForTimeout(470);
        await shot("keyboard");
        const field = await tab.evaluate(() => document.activeElement.value);
        await tab.keyboard.press("Enter");
        await tab.waitForTimeout(600);
        await shot("typed");
        await tap(34,22);
        for(let i=0;i<5;i++) await tap(57,22,175);
        await shot("tools");
        await tap(409,150);
        await shot("chapters");
        await tap(536,117,4150);
        await shot("altar");
        await tap(561,299);
        await shot("control");
        const input = await context.newCDPSession(tab);
        for(let i=0;i<=12;i++){
            await input.send("Input.dispatchTouchEvent", {
                type:i===0?"touchStart":"touchMove",touchPoints:[{x:60,y:329+3.9*i}]
            });
            await tab.waitForTimeout(45);
        }
        await tab.waitForTimeout(850);
        await shot("drag");
        await input.send("Input.dispatchTouchEvent",{type:"touchEnd",touchPoints:[]});
        await tab.waitForTimeout(400);
        await shot("release");
        await tap(561,299);
        await shot("resume");
        const metrics = await tab.evaluate(() => ({
            viewport:[innerWidth,innerHeight],
            canvas:[document.querySelector("canvas").width,document.querySelector("canvas").height],
            pixelRatio:devicePixelRatio, jspi:typeof WebAssembly.promising==="function", events:window.touchCounts
        }));
        const ok = field==="SilverRiver" && metrics.events.touchmove>0 && !faults.length &&
              metrics.events.touchstart === metrics.events.touchend;
        return {metrics,fieldEntered:field==="SilverRiver",faults,ok};
    } finally {
        await context.close();
    }
}
