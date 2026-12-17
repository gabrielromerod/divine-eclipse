# Loading the match on the Mobile preset

Unity 6000.7.0f1 · Apple M5 Pro · Metal · 1280 × 720 · 17 December 2026

These are elapsed intervals between rendered frames on the Mac, with the Mobile URP preset selected and the frame limit off. The test runs the real Menu, additive arena, HUD and match simulation. The test account starts with the tutorial complete. The adapter has no simulated network delay. Each run uses a new process. Disk, shader and system caches can affect timings. **Physical phone and tablet FPS remain unmeasured.**

## What changed

- The first Mac build omitted rendering variants for two selectable quality levels. [Missing scenery](comparison/before-presets.jpg) and the [Metal diagnostic](comparison/metal.txt) showed why its fast frame times could not be used. All three quality levels are now included.
- In the [first working version](before-loading/mac-player.json), the last loading frame included the first arena render, all actor poses, and both HUD layers. The instrumented Mac player recorded peaks of 209.699, 63.931 and 56.437 ms.
- In a separate controlled comparison, two runs per version used temporary timing markers around the same work. The original peaks were 52.226 and 52.319 ms. Preparing actors as they arrived and rendering the party behind the loading screen reduced the peaks to 23.329 and 23.446 ms. Separating the two HUD updates brought them to 18.790 and 18.085 ms. See the [timed frames](comparison/handoff.csv) and [markers](comparison/markers.csv). File and shader cache state differed from the first run.
- The bar follows [scene loading, stream status and the placed actor count](../../../../client/Divine%20Eclipse/Assets/Scripts/Experience/UI/LoadingPage.cs). A waiting state covers the connection. There is no time-based progress estimate. Rendering the arena behind the page does not authorize input.

## Mac player

[Summary](mac-player.json) for the client at `5b301d61`. Each [run](mac-player-1.txt) switched from Mobile to Web to Desktop and back to Mobile after 300 additional frames on the field. The [driver](../../../../client/Tools/PlayerProbe.cs) and [runner](../../../../client/Tools/probe_player.py) operate on an isolated copy with its own bundle ID. They check the selected pipeline, draw errors, 20 placements and an active arena before taking screenshots.

| Timed sample | Preload peak | 24 loading frames, total | Loading p95 | Loading peak | Frames above 16.67 / 33.33 ms | First 300 field frames, peak |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [Run 1](mac-player-1.csv) | 43.771 ms | 103.083 ms | 17.852 ms | 18.106 ms | 3 / 0 | 3.164 ms |
| [Run 2](mac-player-2.csv) | 42.433 ms | 98.243 ms | 15.815 ms | 17.359 ms | 1 / 0 | 3.682 ms |
| [Run 3](mac-player-3.csv) | 43.212 ms | 100.489 ms | 16.294 ms | 17.270 ms | 1 / 0 | 1.811 ms |

The earlier preload begins at the armor picker. Its maximum is reported separately. Five of 72 transition frames exceeded a 60 Hz interval. No transition frame exceeded a 30 Hz interval. These short, uncapped measurements do not predict sustained gameplay, thermal limits, cold shader compilation or browser performance.

| Run | Mobile | Web preset on Mac | Desktop | Back to Mobile |
| --- | --- | --- | --- | --- |
| [1](mac-player-1.txt) | [Frame](mac-player-1-Mobile.jpg) | [Frame](mac-player-1-Web.jpg) | [Frame](mac-player-1-Desktop.jpg) | [Frame](mac-player-1-return.jpg) |
| [2](mac-player-2.txt) | [Frame](mac-player-2-Mobile.jpg) | [Frame](mac-player-2-Web.jpg) | [Frame](mac-player-2-Desktop.jpg) | [Frame](mac-player-2-return.jpg) |
| [3](mac-player-3.txt) | [Frame](mac-player-3-Mobile.jpg) | [Frame](mac-player-3-Web.jpg) | [Frame](mac-player-3-Desktop.jpg) | [Frame](mac-player-3-return.jpg) |

## Editor

The uncapped [Editor run](progress.txt) recorded [24 transition frames](frames.csv) over 125.723 ms with a 16.092 ms p95 and 30.078 ms maximum. The [earlier preload](preload.csv) took 251.605 ms with a 173.816 ms spike. Earlier samples remain in [the original run](baseline.csv), [the first staged run](initial-frames.csv) and [the previous HUD layout](before-loading/frames.csv).

[Phone](placement-phone.csv), [tablet](placement-tablet.csv) and [desktop](placement-desktop.csv) checked all actor counts with screenshots enabled. Those runs include image readback and use a controlled game clock. Use the uncapped samples above for frame times.
