# Screening notes for The Pact

Athena asks for a truce. Amaterasu decides what it is worth. The film follows them through a simulated match. The **Zeus and Ra** sequence at 01:55 cuts to another player and another room.

[Wide master](../site/media/the-pact.mp4) · [4:5 master](the-pact-social.mp4) · [English SRT](the-pact.srt) · [Audio description](../site/described.html) · [Script and takes](script.md)

## What the viewer sees

| Time | Image and source |
| --- | --- |
| 00:00–00:15 | A moving rim of sunlight, Athena and five excerpts of the [new Unity prologue](../locomotion/films/intro.mp4). These are story shots. |
| 00:15–01:40 | Each of the [16 original rigs](../../art/blender/source) has 3.5 seconds on screen. The [camera and light cues](../tools/shoot.py) follow the skinned performances. The [elemental effects](../tools/powers.py) belong to the film. |
| 00:29 | Two simulations. The [Android recording](../site/media/draft.mp4) shows Amaterasu. In the [WebGL draft](sources/draft-web.mp4) the player considers Zeus and Inti. The cut returns to the [Android player](../../art/evidence/online/phone/gateway/gateway.mp4) as Ra appears. These are previews. |
| 00:51–01:01 | In [simulation m3](../site/evidence.html#m3), Amaterasu and Athena split a reward. Both stand at the altar. A 0.40 test USDC credit appears for each side. No tokens moved. |
| 01:15–01:26 | [Altar of Faith](../site/media/altar.mp4) and [Lost Relic](../site/media/relic.mp4) are recordings of guided scenes. The film enters the altar take near the end of the first interval. |
| 01:40–01:55 | [The shrinking zone](sources/zone-web.mp4) brings Amaterasu through the shrine gates in the [second WebGL rehearsal](sources/second-room.json). The [earlier site clip](../site/media/rivals.mp4) shows [another room](sources/webgl.json) in preparation. [Relic interruption](../site/media/eclipse.mp4) uses a guided scene. The [spectator](../../art/evidence/online/trio/Duel-Android.jpg) and [player](../site/media/proof-duel.webp) views return to m3. |
| 01:55–02:18 | The [browser sign-in](../site/evidence.html#signin) proves control of a wallet. [W01](../site/evidence.html#w01) shows the separate paid ticket and the match that followed. Ra was a server bot. Zeus finished second and received 1.394999 test USDC on a 2.00 ticket. That is a net loss of 0.605001 test USDC. All tokens in this test have no monetary value. |
| 02:18–02:27 | Back in m3, Amaterasu loses the fight and keeps her share. A [different Android rehearsal](../../art/evidence/online/phone/m9/review.mp4) shows the warning for abandoning a match. The refund in [room W02](../site/evidence.html#w02) belongs to the site and pitch only. There, a second seat left **before** funding completed. |
| 02:27–02:45 | Athena and Amaterasu meet a second time. Two animated performances meet at the clash. The disk closes over the title. |

The [gameplay section](../site/index.html#gameplay) also includes [a guided duel](../site/media/combat.mp4) and [a 60/40 alliance](../site/media/alliance.mp4). That split differs from the even split in m3 and W01. The [excerpts](../tools/excerpts.py) keep their original timing. The [delivery timeline](sequence.json) lists the shot order, media inputs, captions and fingerprints. Both formats fit the complete game capture inside the picture. Lettering and subtitles sit outside the recorded UI.

## After the shrine run

The second local rehearsal continued after the cut. Amaterasu [finished second](sources/second-room-place.png) and Pachamama won. The [result](sources/second-room-results.png) separates the placement prize from the total credit. The [confirmation](sources/second-room-settlement.png) says “Not anchored.” All 18.00 simulated units reconcile to four player credits of 15.45 in total and a 2.55 reserve. The [60 event IDs](sources/second-room.json) are unique. No token moved. These rehearsal numbers are unrelated to the Devnet match on screen at 01:55.

## Local player

The [screening build](sources/release-preview.json) uses the release motion package on a disposable copy of `e9b781b4`. Unity built WebGL with 0 errors and 44 warnings. These included SDK and older Unity API calls. The [launch dialog](sources/preview-instructions.png) opens the WebGL gateway. Its Play button starts the [intro](sources/preview-intro.png). The following frames come from one continuous browser capture of the updated cast.

[Down the terraces with Inti](sources/preview-inti.png) · [Ra at the ford](sources/preview-ra.png) · [Amaterasu at the gates](sources/preview-amaterasu.png) · [Zeus on Olympus](sources/preview-zeus.png)

The [title](sources/preview-title.png) leads to [the server prompt](sources/preview-connect.png), [Play on this server](sources/preview-connected.png) and the [simulated queue](sources/preview-simOnly.png). The launcher checks the local build files and both servers’ public configuration. No wallet was involved in this check.

### WebGL frame timing

The raw browser recording skipped 262 ms during Amaterasu’s run. A [second pass with no recorder](sources/intro-timing.json) measured Chrome’s animation callbacks during the live WebGL intro. From 54 to 81 seconds after pressing Play, 1,571 callbacks arrived a median 16.6 ms apart. Three gaps measured 289.5, 284.1 and 304.7 ms. There were further gaps at the title. Callback times do not measure the game's rendered frames per second.

Two independent short profiles reproduced delays even before the running shots. A static page with the trailer paused also had gaps of 241 and 230 ms, about seven seconds apart. The comparable WebGL profile included one much longer pause of 4.27 seconds. Neither measurement isolates a cause. These headless runs cannot establish smooth playback on a physical device.

The game advances the prologue by elapsed time. A pause can therefore skip part of a stride even though the [authored poses join cleanly](../locomotion/eye-review.md). The four runner stills above demonstrate pose and framing. Use the [frame-rendered prologue](../locomotion/films/intro.mp4) to examine the complete action. The trailer uses that render. The WebGL recording with pauses does not appear in it.

To repeat the check on the screening Mac, use the [browser dependencies](../site-qa.md#repeat-the-review) and the [local launcher](../README.md#show-it-locally). In a second terminal under `presentation/`, run `NODE_PATH="$PWD/.work/site/node_modules:$PWD/.work/node_modules" node tools/intro-clock.cjs output/playwright/intro-check`. Give each pass its own output directory. The test clicks Play, leaves the intro untouched and takes a screenshot on either side of the measurement window.

## Evidence boundary

The release team recorded two Devnet sessions in WebGL on macOS using the Phantom extension. The team verified each payment separately when the wallet could not preview the transaction. This presentation uses their captured UI and receipts. Its static site never initiates an approval. See the [W01 accounting](sources/w01.json), [W02 accounting](sources/w02.json) and [source frame hashes](sources/captures.json). Reconciliation used local Git revision `e9b781b4`, including both release documents. The [evidence page](../site/evidence.html) links directly to the transactions.

## Finishing

The cast has 16 gods and one narrator. The [selected recordings](session/recordings.json) supply 37 readings, three score sections and two instrumental layers. The [mix](../tools/soundstage.py) shapes each voice, ducks the music, adds original effects and places the impact at the first Phantom screen. The two edits share the same clock. In the taller frame, the owl, falcon eye and jackal shadow have their own staging. The typographic layout follows the crop.

The [described edition](../site/media/the-pact-described.mp4) pauses both picture and sound 23 times. A separate voice describes action in the gaps. The player adds [only the extra captions](../site/media/the-pact-description-cues.vtt) over the existing English text. The [complete caption file](../site/media/the-pact-described.vtt) includes all 88 cues. The [timing record](description/timing.json) maps holds to frames of the main cut.

## Browser screening

[Playback records](sources/browser-playback.json) cover the actual Watch trailer control in two separate Chrome viewports. Both videos ran at normal speed to the 165-second end marker. They each exposed all 44 caption cues. The desktop player was unmuted, the landscape phone viewport muted and hardware audio output disabled for both. Chrome decoded 4,950 frames per view with no corrupt frames. Its playback counters recorded seven dropped frames on desktop and two on the smaller view.

Neither player reported a seek or mid-film buffer wait. The browser measured 169.689 and 169.688 seconds from opening the player to receiving the end event. Both exceeded the one-second timing tolerance in [the screening check](../tools/screen-film.cjs). A separate [timestamp audit](sources/media-timing.json) checked all 18,657 video frames and 29,156 audio packets across the two prints and the extended edition. There were no presentation gaps or overlaps. Both the video and audio streams end at 165 seconds in each main cut. The browser readings do not establish how the film will play on another machine.

A separate headless WebKit pass at 844 × 390 finished in 165.17 seconds with all 44 cues while the browser suite was running. WebKit reported 1,785 dropped frames out of 4,926 and eight [fetch stalls](https://developer.mozilla.org/en-US/docs/Web/API/HTMLMediaElement/stalled_event). It emitted no [waiting event](https://developer.mozilla.org/en-US/docs/Web/API/HTMLMediaElement/waiting_event) after the start. The lab flags both slow delivery and late frames. This viewport is an emulation on the Mac.

Three isolated 23-second checks of the same opening compared 1080p, a temporary 720p encode and 1080p again. WebKit reported 673, 671 and 674 frames submitted to the compositor. The largest step between observed video times was 267 ms each time. At each reported fetch stall, 40.49 seconds or more were already buffered. Reducing resolution did not solve the timing issue, so the site retains the sharper 1080p film.

The isolated 1080p WebKit screening completed in 165.166 seconds. It played the 44 cues and reported eight fetch alerts with 40.501 to 66.128 seconds buffered, no mid-film wait and no script errors. Frame callbacks reported 4,809 frames submitted to the compositor and a maximum 0.4-second step in observed media time. The player returned zero for both total and dropped frames in its separate quality summary, so the dropped-frame rate for this pass is unknown. Use the local MP4 when presenting to a timer.

To repeat the playback measurements, serve the site and use the [browser dependencies](../site-qa.md#repeat-the-review). Run `NODE_PATH="$PWD/.work/site/node_modules:$PWD/.work/node_modules" node tools/screen-film.cjs` from `presentation/`. Add `--webkit` for a separate muted pass. Results go to `output/playwright/screening/`.

## Final checks

[Opening and cast](act-1.jpg) · [Alliance and eclipse](act-2.jpg) · [Consequences](act-3.jpg)

| Edition | Frame size | Frames at 30 fps | Duration | Integrated level | True peak |
| --- | --- | ---: | ---: | ---: | ---: |
| Widescreen | 1920 × 1080 | 4,950 | 2:45.0 | −14.07 LUFS | −1.44 dBTP |
| Social | 1080 × 1350 | 4,950 | 2:45.0 | −14.07 LUFS | −1.44 dBTP |
| Extended descriptions | 1280 × 720 | 8,757 | 4:51.9 | −14.35 LUFS | −1.61 dBTP |

- **Picture.** The [print check](screening.json) compares decoded thumbnails of every frame with the lossless edit and verifies the 52 shots and the English captions. The [description check](description/review.json) follows every hold and all 24 original sound intervals. The regular and social editions share all 44 cues.
- **Story.** Reviewed the full soundtrack in order, alongside frames at half-second intervals. Repeated the visual pass on the silent vertical cut. Recut the opening to keep the runner in each region visible, followed the draft across two devices and replaced a preparation shot with the shrinking safe zone. In the closing duel, the light hits the shield as the two gods meet. The last spoken words give the title.
- **Sound.** The [mix review](mix-review.json) compares both encodes to the stereo mix and measures speech against music and effects in the voice band. The closest line was Raijin’s at +6.71 dB. The voice, drum stroke and lightning remain distinct. Listening here used decoded digital audio. A physical headphone and laptop-speaker audition is still outstanding.
- **Motion.** Fast changes over the marble in the prologue led to a softer highlight curve in all four running shots. The [frame scan](rapid-changes.json) covers ten files, including the seven site clips. It tracks how much of a moving 64 × 48 window shows at least seven luminance reversals or red switches in a rolling second. The peak fractions were 22.72% for the wide cut, 23.47% for social and 22.59% for the extended edition. The review limit is 25%. This downsampled screen helps identify shots for inspection. It cannot establish formal accessibility conformance.
