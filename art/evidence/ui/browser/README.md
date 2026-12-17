# Browser verification

The [local Web build](../web-build.json) ran in a new Chromium profile on the Mac. The [file hashes](file-hashes.json) identify the local bundle. All accounts used simulated test USDC. The [player guide](../../../../docs/17-client-states-and-screens.md) explains the two adapters and the separate guided demo.

| Check | Captures |
| --- | --- |
| Activate browser audio and play the film | [Play](launch.jpg) · [Dawn](first-dawn.jpg) · [Olympus](olympus.jpg) · [Egypt](egypt.jpg) · [Japan](japan.jpg) · [Andes](andes.jpg) · [Sanctuary](sanctuary.jpg) |
| Resize during the same session | [1560 × 720](title-phone.jpg) · [960 × 720](title-tablet.jpg) · [1280 × 720](title-desktop.jpg) |
| Replay from Settings | [Desktop preset](desktop.jpg) · [Council close-up](focus.jpg) · [Skip back to Settings](settings-return.jpg) · [Mobile](mobile-ui.jpg) · [Web](web-ui.jpg) |
| Mouse and keyboard | [Test funds](notice.jpg) · [Development sign-in](sign-in.jpg) · [Nickname and portrait](inti.jpg) · [Training](onboarding.jpg) |
| Onboarding and storage | [Question](lesson-02.jpg) · [Incorrect](wrong.jpg) · [Corrected immediately](corrected.jpg) · [Before reload](before-reload.jpg) · [Same lesson after reload](restored.jpg) |
| Planned altar preview | [F8](tools.jpg) · [Chapter list](chapters.jpg) · [Unpaid](altar-start.jpg) · [First tick](altar-earned.jpg) · [Take control](altar-handover.jpg) · [Move away](altar-manual.jpg) · [Return to autoplay](altar-resume.jpg) |
| Touch and text entry | [Play](touch-launch.jpg) · [Skip](touch-skip.jpg) · [Title](touch-title.jpg) · [Notice](touch-notice.jpg) · [Sign-in](touch-sign-in.jpg) · [Browser keyboard](touch-keyboard.jpg) · [Entered name](touch-typed.jpg) |
| Touch in the arena | [Five taps](touch-tools.jpg) · [Select the altar](touch-chapters.jpg) · [Autoplay](touch-altar.jpg) · [Manual](touch-control.jpg) · [Drag](touch-drag.jpg) · [Release](touch-release.jpg) · [Resume](touch-resume.jpg) |

## Checks that caught issues

**Audio.** The player waits for a gesture before advancing the first cut. [Cue timings](intro-audio.csv) compare each of the 16 completed mono sources to its recording length and the [exported cue list](../../../renders/cinematic/intro-actions.txt). Times are relative to the first spoken line. An observer recorded the source start, context state and completion. It excluded sources stopped before rescheduling. The largest observed start offset was 26 ms. This verifies browser playback scheduling. It cannot measure loudspeaker latency.

**Focus.** The original runtime-only profile led Unity to strip the Gaussian effect. The [shader build](shader-build.json) and its [compiler check](shader-check.json) show seven retained Web programs for that effect. The final [incremental touch build](../web-check.json) reused the shaders. Its log contains no new shader counts. The Desktop close-up was captured in the browser after that build.

**Touch.** We reproduced [Unity issue 28227](https://issuetracker.unity.com/issues/28227) with six uncaught errors on three canvas taps. The [Web-only plug-in](../../../../client/Divine%20Eclipse/Assets/Plugins/WebGL/JourneyTouch.jslib) uses a promise-aware callback on browsers supporting JavaScript Promise Integration. The build hook targets the 6000.7.0f1 touch registration function. Review it on an Editor upgrade, and remove it when the SDK supplies the fix. The plug-in leaves the Unity installation and the browser's global WebAssembly functions unchanged.

The [rerun](touch.json) recorded 15 canvas touch starts, 12 moves and 15 ends with no uncaught errors, console warnings or cancellations. A new context emulated an 844 × 390 CSS pixel viewport at 2× pixel density. We entered text into the browser field using simulated keystrokes. Manual movement took Zeus away from the altar. The marker moved from 10.3 m on release to 6.6 m when autoplay resumed. This is browser emulation. Physical multi-touch input, soft keyboard behavior on an actual phone, Safari, and device frame rates still need testing.

## Repeat the touch path

Start the [loopback preview](../../../../client/Tools/preview_web.py) from the root with a local Web build available. With Playwright CLI and Chromium installed, use another terminal in the repository root. A fresh browser context isolates the run from earlier saves.

```sh
repo="$PWD"
mkdir -p art/.scratch/journey/output/playwright
cd art/.scratch/journey
playwright-cli -s=journey-touch open http://127.0.0.1:8173/ --browser chromium
playwright-cli -s=journey-touch run-code --filename "$repo/client/Tools/check_touch.js"
playwright-cli -s=journey-touch close
```

Review the returned counts and the screenshots in `output/playwright`. The [input check](../../../../client/Tools/check_touch.js) uses fixed coordinates at this viewport. Verify the correct screens, a changed stick position and a decreasing distance after resuming. The event counters alone cannot prove movement.
