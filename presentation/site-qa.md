# Divine Eclipse site review

[The showcase](site/index.html), [The Pact](site/the-pact.html), [the audio-described edition](site/described.html) and [the match evidence](site/evidence.html) are static documents. Serve the contents of `presentation/site/` at the root of the proposed project Pages site. All media, fonts and icons use relative URLs. The canonical and social preview URLs assume `https://gabrielromerod.github.io/divine-eclipse/`. A different public path needs corresponding changes in all four HTML heads. The report uses local release `e9b781b4`. Visitors can read the match records and Mac setup steps before the release reaches GitHub.

## What a visitor can do

- Watch the trailer with native controls, read the English transcript with descriptions, jump to one of 14 scenes or download the captions. The regular cut leaves the WebVTT track optional because the film contains burned-in English captions. The seven silent gameplay clips have their own English tracks and text descriptions.
- Choose “Watch with audio description” from the story section, trailer dialog or regular film page. The separate 720p cut pauses the action for extended English narration. The [described player](site/described.html) works without JavaScript. Its default English track covers the descriptions. The picture carries dialogue and sound captions. A separate download contains all 88 cues.
- Pick a featured god, jump to their pantheon and study any of the 16 portraits, roles and ultimate abilities. Choosing a god changes the portrait and its associated caption. It never initiates gameplay.
- Inspect the five wallet steps by scrolling or using the numbered links. Select any capture to zoom in, then open the original at full resolution. Esc closes a dialog and focus returns to its trigger.
- Check the [four payouts in one transaction](site/evidence.html#w01) and [the separate cancellation refund](site/evidence.html#w02) against the ticket, MagicBlock return and Solana receipts. The local report also documents [an unpaid room](site/evidence.html#m2) and [the simulated alliance](site/evidence.html#m3).
- Follow the [Mac setup steps](site/evidence.html#demo) for a simulated game. The browser link appears only on the local Mac preview. It needs the game server and WebGL gateway running separately. The site makes no gateway probe, contains no wallet integration and never submits a transaction. The release checkout includes the source required to build the player. Git excludes local builds.

## Evidence and limits

| On the page | Evidence and scope |
| --- | --- |
| The Pact and the four worlds | [Art direction](brand.md), [script](video/script.md) and [portraits](tools/posters.py). The story is a dramatization. |
| Draft and six arena scenes | The Android draft uses a simulated match. [Three rivals](site/media/rivals.mp4) is a separate WebGL simulation with Amaterasu and three server bots during preparation. Combat, Altar of Faith, Divine Alliance, Lost Relic and Final Eclipse use guided WebGL demonstrations. Each scene has a mode label, a summary and a caption file. |
| Connect and sign | [WebGL login](site/media/proof-connect.webp), [profile setup](site/media/proof-session.webp) and [sign-in](site/evidence.html#signin). A message verified control of the wallet. Phantom could not preview either funded ticket in the isolated profile. The team checked the transactions independently and the wallet owner approved only those two Devnet tests. |
| Funded entry in room m4 | The [2.00 test USDC request](site/media/proof-w01-entry.webp) shows Zeus with zero armor stake. The [payment screen](site/media/proof-w01-paid.webp) confirmed the ticket and also displayed a balance warning. The [W01 report](site/evidence.html#w01) links the finalized transaction. |
| Alliance and settlement in m4 | The WebGL player chose Zeus and a bot played Ra. The [agreed split](site/media/proof-w01-agreed.webp) and [altar credit](site/media/proof-w01-allies.webp) show Zeus’s 0.40 share. The [results](site/media/proof-w01-results.webp) show Ra first and Zeus second. The [settlement](site/media/proof-w01-settlement.webp) and [wallet](site/media/proof-w01-balance.webp) confirm 1.394999 test USDC for Zeus. |
| Cancellation in room m6 | Amaterasu’s player [entered for 2.00 test USDC](site/media/proof-w02-entry.webp). An unpaid client left during funding and canceled the room. The [refund confirmation](site/media/proof-w02-refund.webp), [two matching transactions](site/media/proof-w02-transactions.webp) and [final W02 receipt](site/evidence.html#w02) show all 2.00 test USDC returned to the payer. The test SOL network fee was separate. The [earlier screen](site/media/proof-w02-cancel.webp) still shows the refund pending. Leaving during an active match forfeits earnings. |
| Separate local simulation | The [three-client test](site/evidence.html#m3) used WebGL, Mac and an Android emulator. Event 35 credited 0.40 simulated test USDC to both Amaterasu and the Athena bot. The local server and a separate unpaid Devnet test both used room ID m3. |
| Treasury and infrastructure | The [pot split](site/index.html#treasury) and [server overview](site/index.html#technology) follow `docs/07-economy.md` and `docs/08-architecture.md` at `e9b781b4`. Four seats with no armor stakes fund the example. Test USDC has no monetary value. |
| Earlier unpaid check in room m2 | The [request](site/media/proof-request.webp) remained unsigned. MagicBlock returned its ledger and the [room closed with zero collected](site/media/proof-close.webp). No refund was due. |

## Local review on December 20, 2026

### Browser and accessibility checks

All 127 Playwright scenarios passed on macOS with both final films, the revised Mac setup instructions and the menu change. Chrome 159.0.8154.108 ran 59 scenarios, WebKit 26.5 ran 34 and Firefox 153.0 ran 34. The checks resolved 134 local asset references. The 27 axe scans reported no violations and flagged contrast for manual review. All three engines used touch emulation at phone and tablet sizes. Chrome and WebKit also used mobile viewport emulation. Physical phones, screen readers and live hosting remain outside this review. The detailed report is `output/playwright/site/checks-chrome-webkit-firefox.json`.

| Scope | Checks |
| --- | --- |
| Layout | Chrome at 320 × 568, 375 × 667, 390 × 844, 430 × 932, 568 × 320, 844 × 390, 768 × 1024, 1024 × 768, 1280 × 720, 1440 × 900, 1920 × 1080 and 2560 × 1080. WebKit and Firefox repeated 320 × 568, 390 × 844, 844 × 390, 768 × 1024 and 1440 × 900. |
| Controls | All four opening portraits, all 16 roster buttons, rapid switching, 5 anchored wallet steps, 17 zoomable captures, local and public setup paths, keyboard operation, Escape and focus return. Visible site links, buttons and disclosure controls were checked against a 44 × 44 CSS pixel minimum. Native media controls follow each browser. |
| Delayed script | At 412 × 823 and 320 × 568, the test holds `site.js` for at least two seconds. It opens the menu by touch, checks six chapter links and closes it with Escape before releasing the request. It then opens the menu by keyboard and follows the Wallet link. A separate test at 320 × 568 with JavaScript disabled follows the visible Wallet and transcript links. |
| Playback | Seven real clips with matching caption text, one active cue, rounded duration labels, preserved caption choice and pause on exit. Three rivals has separate checks in portrait, landscape, tablet and desktop layouts. The guided WebGL clips show 0.50 test USDC for combat, 0.05 for the altar, 0.48 for the alliance and 0.60 for the lost relic. The Final Eclipse clip ends during the second attempt. |
| Film controls | The homepage dialog opens from the keyboard or a tap. Escape stops it and restores focus. On short landscape screens, the close button, transcript and described edition sit beside the picture. Tests rotate the same player through 390 × 844, 844 × 390 and 568 × 320. Chapter links seek to 02:11 and back to 01:40. |
| Downloads | In each engine the browser downloaded the two film caption files and seven gameplay tracks. All 27 downloads matched the local WebVTT files byte for byte. These checks used the script-free view, where the seven scene links appear. |
| Accessibility | axe-core 4.14.1 with WCAG A and AA rules through 2.2 and best practices on the home page, mobile menu, setup dialog, capture dialog, transcript, described player and evidence page. Chrome also exercised forced colors, 200% text enlargement, [text spacing overrides](https://www.w3.org/WAI/WCAG22/Understanding/text-spacing.html) and missing enhancement APIs. The review covered reduced motion and JavaScript disabled. |
| Sources | The 26 external destinations include 16 Explorer URLs checked against the local Devnet report. The linked Unity build section matched between cached `origin/main` and `e9b781b4`. Both setup commands matched the release README. The transcript and WebVTT include all 37 spoken lines in the script. These checks did not open live public links. |

The initial screenshot review caught low contrast behind the film label, two featured names in landscape and some team links. The evidence page also needed more contrast where Athena’s shield sits behind the copy at tablet widths. After adjusting the image masks, a second comparison sampled foreground and background pixels at 15 viewport sizes across the four opening images, story, proof and credits. The evidence page introduction was checked at 22 sizes from 320 × 568 to 2560 × 1080. Sampled solid text cleared the [WCAG contrast thresholds](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html). This comparison excludes the gradient wordmark, native controls and text within recordings. The automated checks and visual review do not certify WCAG conformance.

With the refreshed artwork, the [crop and contrast check](tools/site-art.mjs) sampled 627 solid text lines across 65 views at ten sizes. The lowest sampled ratio for normal text was 5.65:1 on Inti’s pantheon label at 2048 × 900. Large text reached at least 10.32:1. Tablet crops now keep Raijin’s five drums visible. A separate resize sequence confirmed that the chapter highlight clears when returning from the pantheons to the hero.

The screenshots below are examples from the visual review. They can be reproduced under `output/playwright/site/`. A separate check at 1440 × 620 caught about 30 pixels of the picture hidden at each edge when a chapter centered the player. Both film pages now reserve space for the navigation bar. Three browser engines repeated the short-window check successfully. A keyboard check caught the mobile menu closing on the first key press after a resize. The resize handler now closes the menu only when the desktop navigation appears.

| Screenshot | Review |
| --- | --- |
| `art-1440x900-Anubis.png` | Opening image, scales, title and full eclipse |
| `art-820x1180-Raijin.png` | All five drums visible at tablet width |
| `art-390x844-Japan.png` | Four portraits, Amaterasu and the mobile caption |
| `chrome-view-1440x900-story.png` | Poster, story and both film options |
| `chrome-access-setup.png` | Updated Mac instructions for an existing demo and a first launch. Both “Open local game” and “Local setup” are visible. The game stayed closed. |
| `chrome-delayed-menu-320-before.png` and `chrome-delayed-menu-320-after.png` | The masthead and opening portrait keep their positions while the main script loads. |
| `chrome-delayed-menu-412-before.png` and `chrome-delayed-menu-412-after.png` | The portrait controls appear below the hero copy without moving the image or the heading. |
| `chrome-no-js-home.png` | Expanded links remain visible with JavaScript disabled. |
| `chrome-rivals-320-second.png` | Narrowest arena player with a caption |
| `chrome-evidence-1440x900-approvals.png` | Approval caveat and first funded match |
| `chrome-wallet-390-refund.png` | Confirmed W02 refund next to the distinction from a forfeit |
| `chrome-described-390x844-player.png` | Instructions, player and full-caption download |
| `webkit-described-links-the-pact-short.png` | Unobscured film under the masthead at 1440 × 620 |
| `chrome-film-touch-568.png` | Film, transcript, described version and close control at 568 × 320 |
| `webkit-film-touch-568.png` and `firefox-film-touch-568.png` | The same landscape view. WebKit’s native control overlay can cover part of the embedded captions while visible. |
| `chrome-film-chapter.png` | Keyboard seek to the W01 ledger scene with title and picture in view |
| `chrome-film-rivals.png` | Return to the 01:40 chapter. Amaterasu approaches the sanctuary from the shrines. |
| `chrome-film-description-rivals.png` | A single description cue at 03:07 in the extended cut |

### Loading and interactions

**All seven final navigations met the 2.5 s LCP and 0.1 CLS targets.** The three mobile homepage runs scored 99 for performance. All desktop runs and the mobile evidence page scored 100. Each run scored 100 in accessibility, best practices and SEO. All seven reported zero total blocking time.

Lighthouse 13.8.0 ran sequentially in headless Chrome 159 against the HTTP/1.1 loopback preview with gzip enabled and both films in place. Each navigation started a fresh Chrome process. Lighthouse simulated mobile at 412 × 823, scale 1.75, a 150 ms round trip, 1,638.4 Kbps and 4× CPU slowdown. Desktop used 1350 × 940, scale 1, a 40 ms round trip, 10,240 Kbps and no CPU slowdown.

These lab results cover navigation and initial rendering. FCP and LCP measure first and largest contentful paint. CLS measures cumulative layout shift. TBT is total blocking time. Each median uses all three homepage runs for that metric.

| Profile | Performance | Accessibility | Best practices | SEO | FCP | LCP | CLS | TBT | Transfer |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Mobile 1 | 99 | 100 | 100 | 100 | 0.755 s | 2.107 s | 0.0209 | 0 ms | 575 KiB |
| Mobile 2 | 99 | 100 | 100 | 100 | 0.756 s | 2.107 s | 0.0000 | 0 ms | 575 KiB |
| Mobile 3 | 99 | 100 | 100 | 100 | 0.755 s | 2.107 s | 0.0209 | 0 ms | 575 KiB |
| **Mobile median** | **99** | 100 | 100 | 100 | 0.755 s | 2.107 s | 0.0209 | 0 ms | 575 KiB |
| Desktop 1 | 100 | 100 | 100 | 100 | 0.207 s | 0.449 s | 0.0003 | 0 ms | 715 KiB |
| Desktop 2 | 100 | 100 | 100 | 100 | 0.215 s | 0.459 s | 0.0013 | 0 ms | 715 KiB |
| Desktop 3 | 100 | 100 | 100 | 100 | 0.248 s | 0.426 s | 0.0022 | 0 ms | 715 KiB |
| **Desktop median** | **100** | 100 | 100 | 100 | 0.215 s | 0.449 s | 0.0013 | 0 ms | 715 KiB |
| Evidence, mobile | 100 | 100 | 100 | 100 | 0.903 s | 1.653 s | 0.0059 | 0 ms | 618 KiB |

The final reports are `output/playwright/site/gzip-mobile-{1,2,3}.json`, `output/playwright/site/gzip-desktop-{1,2,3}.json` and `output/playwright/site/gzip-evidence-mobile.json`. No run fetched a film or gameplay MP4. Each mobile homepage load requested the 820 px Anubis image once at high priority. The two largest remaining mobile shifts involved the hero text, with CLS of 0.0209 in both cases.

#### Text compression

On the updated preview, gzip reduced the combined homepage HTML, CSS, JavaScript and SVG body sizes from 118,596 to 26,609 bytes, a 77.6% reduction before headers. Mobile median LCP fell from 3.157 s to 2.107 s between the two batches. The server also changed from HTTP/1.0 to HTTP/1.1. The measurements cover the combined change and do not isolate gzip’s contribution. Delivery settings and network conditions on a public host can differ.

All 127 Playwright scenarios passed twice on the same release files. The first run used uncompressed HTTP/1.0 (`output/playwright/site/checks-chrome-webkit-firefox-http10.json`). The final run used HTTP/1.1 with gzip (`output/playwright/site/checks-chrome-webkit-firefox.json`). The scenario names, 27 downloads and film cue checks matched across both reports. The delayed script and interaction figures below describe the first run. On the final preview, the six script delays ranged from 2,054 to 2,697 ms with the same stable scroll and hero positions.

Separate HTTP checks on the final preview verified 11 text responses, including all four HTML documents and three film caption files. The compressed and uncompressed representations decoded to the local files byte for byte. HEAD lengths matched, `Vary: Accept-Encoding` was present and `gzip;q=0` returned the plain files. The opening WebP and Cinzel font also matched. Both film players’ MP4 files returned the exact requested 1,024 bytes from the middle of each file with HTTP 206 and no extra compression.

<details>
<summary>After the menu change, before compression</summary>

| Profile | Performance | Accessibility | Best practices | SEO | FCP | LCP | CLS | TBT | Transfer |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Mobile 1 | 93 | 100 | 100 | 100 | 1.206 s | 3.158 s | 0.0000 | 0 ms | 664 KiB |
| Mobile 2 | 93 | 100 | 100 | 100 | 1.206 s | 3.157 s | 0.0209 | 0 ms | 664 KiB |
| Mobile 3 | 98 | 100 | 100 | 100 | 1.358 s | 2.408 s | 0.0048 | 0 ms | 664 KiB |
| **Mobile median** | **93** | 100 | 100 | 100 | 1.206 s | 3.157 s | 0.0048 | 0 ms | 664 KiB |
| Desktop 1 | 100 | 100 | 100 | 100 | 0.287 s | 0.629 s | 0.0003 | 0 ms | 804 KiB |
| Desktop 2 | 100 | 100 | 100 | 100 | 0.336 s | 0.652 s | 0.0003 | 0 ms | 804 KiB |
| Desktop 3 | 100 | 100 | 100 | 100 | 0.287 s | 0.628 s | 0.0003 | 0 ms | 804 KiB |
| **Desktop median** | **100** | 100 | 100 | 100 | 0.287 s | 0.629 s | 0.0003 | 0 ms | 804 KiB |
| Evidence, mobile | 99 | 100 | 100 | 100 | 1.355 s | 1.880 s | 0.0059 | 0 ms | 671 KiB |

All six homepage runs met the 0.1 CLS target. Two mobile loads exceeded the 2.5 s LCP target. The unchanged evidence page was measured once in the preceding session. The local reports are `output/playwright/site/release-mobile-{1,2,3}.json`, `output/playwright/site/release-desktop-{1,2,3}.json` and `output/playwright/site/evidence-final-mobile.json`.

</details>

#### Mobile navigation

Before the menu change, mobile run 3 scored 81 with 3.161 s LCP and 0.2437 CLS. Lighthouse attributed 0.2389 of that shift to the opening section. The four rows of fallback chapter links could appear before the deferred script collapsed the header. The menu now initializes between the header and main content, before the browser lays out the opening section. The earlier reports remain in `output/playwright/site/final-mobile-{1,2,3}.json` and `output/playwright/site/final-desktop-{1,2,3}.json`.

<details>
<summary>Initial homepage measurements before the menu change</summary>

| Profile | Performance | Accessibility | Best practices | SEO | FCP | LCP | CLS | TBT | Transfer |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Mobile 1 | 97 | 100 | 100 | 100 | 1.507 s | 2.407 s | 0.0048 | 0 ms | 664 KiB |
| Mobile 2 | 97 | 100 | 100 | 100 | 1.507 s | 2.407 s | 0.0048 | 0 ms | 664 KiB |
| Mobile 3 | 81 | 100 | 100 | 100 | 1.208 s | 3.161 s | 0.2437 | 0 ms | 664 KiB |
| **Mobile median** | **97** | 100 | 100 | 100 | 1.507 s | 2.407 s | 0.0048 | 0 ms | 664 KiB |
| Desktop 1 | 100 | 100 | 100 | 100 | 0.287 s | 0.628 s | 0.0033 | 0 ms | 804 KiB |
| Desktop 2 | 100 | 100 | 100 | 100 | 0.289 s | 0.509 s | 0.0033 | 0 ms | 804 KiB |
| Desktop 3 | 100 | 100 | 100 | 100 | 0.287 s | 0.507 s | 0.0027 | 0 ms | 804 KiB |
| **Desktop median** | **100** | 100 | 100 | 100 | 0.287 s | 0.509 s | 0.0033 | 0 ms | 804 KiB |

</details>

The regression held `site.js` for 2,055 to 2,098 ms across six loads. In Chrome, WebKit and Firefox, the hero and opening image started 64 px from the top at 412 px wide and 60 px at 320 px wide. Neither position changed while the menu opened or when the script arrived. Both scroll coordinates stayed at zero. Chrome recorded a summed shift of 0.0028 at 412 px and 0 at 320 px, excluding recent input. WebKit and Firefox provided geometry measurements. The 320 px fallback kept all six chapter links available with scripting disabled.

#### Evidence page and interaction checks

The isolated evidence page check reported 0 ms TBT. Two earlier exploratory loads recorded 1,922 ms and 456 ms. No scripts were requested on that page. The reports do not establish why the long tasks varied. The earlier files are `output/playwright/site/evidence-mobile.json` and `output/playwright/site/exploration-evidence-mobile.json`. A separate exploratory homepage load is in `output/playwright/site/exploration-index-mobile.json`. These samples are excluded from the table.

An unthrottled Chrome run at 1440 × 900 exercised the setup dialog, chapter navigation, roster and wallet capture. The [Event Timing API](https://developer.mozilla.org/en-US/docs/Web/API/PerformanceEventTiming) reported seven interaction IDs at or above the 16 ms observation threshold. The longest event for each interaction took 48, 40, 48, 56, 32, 40 and 32 ms in sequence. An earlier run reached 496 ms, so the single-run figures should be treated as variable lab samples. There is no field INP or production traffic sample. See [web.dev on INP](https://web.dev/articles/inp) and [lab and field measurements](https://web.dev/articles/vitals).

### Final film review

The initial review exercised the transcript fallback while the film was in production. The 14 chapter starts follow the [edit list](tools/film_cut.py), preserving four half-second offsets for seeking. The WebGL recut switches from the Android draft to a WebGL simulation at 00:31.10 and back to Android at 00:35.33. From 01:40.00 to 01:45.10, Amaterasu runs toward the Eclipse Sanctuary in a WebGL simulation against three bots. The guided final relic scene follows. The separate [Three rivals clip](site/media/rivals.mp4) still shows preparation. At 02:00 the film switches to W01 and follows the ticket, altar, results and [settlement](site/evidence.html#w01). The exit at 02:18 returns to simulated balances.

The revised opening softens the highlights in four running shots. Stills from both cuts showed the same sequence of Inti on the steps, Ra at the river, Amaterasu under the gates and Zeus in the courtyard. The samples were taken at 8.10, 10.10, 12.10 and 14.00 seconds in the regular cut and at 12.73, 20.07, 22.07 and 23.97 seconds in the described cut. The stills check content and caption placement. They cannot establish flash safety.

Ten stills decoded with FFmpeg matched the [draft transcript](site/the-pact.html#transcript). The regular cut showed Amaterasu on Android at 30.50 seconds, Zeus and Inti on WebGL at 31.80 and 34.30, then Amaterasu and Ra on Android at 36.10 and 37.17. The described edition showed the same sequence at 53.40, 57.80, 60.30, 62.10 and 63.17 seconds. Both versions labeled the simulations.

The original players use [the regular cut](site/media/the-pact.mp4) with the optional [English track](site/media/the-pact.vtt). The extended cut follows [W3C technique G8](https://www.w3.org/WAI/WCAG22/Techniques/general/G8) with a separate player for [the described cut](site/media/the-pact-described.mp4). Its [default track](site/media/the-pact-description-cues.vtt) contains the 44 spoken descriptions. The [complete download](site/media/the-pact-described.vtt) combines them with all 44 original captions, retimed for the longer cut. The review checked the cue text and sequence, description timings and absence of overlapping cues.

| Edition | Picture | Runtime | Audio | English captions |
| --- | --- | --- | --- | --- |
| Regular | 1920 × 1080, 4,950 frames | 165.0 s | AAC stereo, 48 kHz | 44 in the picture, optional WebVTT |
| Described | 1280 × 720, 8,757 frames | 291.9 s | AAC stereo, 48 kHz | 44 in the picture, 44 description cues in the player |

FFprobe identified both streams as H.264 at 30 fps. The browser review exercised playback and seeking in the dialog and on both standalone pages. The original track was off in all three browsers. Chrome and Firefox showed the description track by default. Playwright WebKit kept it off, so the test selected English and verified that the corresponding cue appeared at 03:07. Option-Tab followed by Space started the WebKit player. The other two browsers accepted Space after focus.

A separate Playwright check at 982 × 740 sampled the opening, draft and sanctuary scenes in each engine. All 93 seeks passed. In each browser, the regular track had one expected cue at 11 of 14 timestamps and none at the remaining three. The described track had one expected cue at 6 of 17 timestamps and none at the remaining 11. No sample had overlapping cues. The same check verified the updated first step in the Mac dialog, with requests limited to the preview and its own media blobs. The local results are in `output/playwright/site/final-seeks.json`.

Both films stalled at the first frame during initial headless tests with system audio output. The checks verified that the delivered players start unmuted. They disabled audio output in the isolated Chrome process and muted the disposable WebKit and Firefox players. FFmpeg separately decoded both complete AAC tracks to a null output. It measured mean and peak levels of −16.9 and −1.5 dB for the regular cut and −17.5 and −1.6 dB for the described cut. The browser results cover picture playback, controls, caption timing and seeks. They do not establish audible playback. See the separate [film review](video/review.md) for the mix.

The final files are 90,857,361 bytes for the regular cut and 68,795,968 bytes for the described cut.

### Full playback on the local host

[The screening log](video/review.md#browser-screening) distinguishes encoded timing, resource warnings and playback. Both Chrome viewports played every cue. Their elapsed time exceeded the one-second tolerance. The isolated landscape WebKit pass ended at 165.166 seconds and reported all 44 cues, with gaps between some presentation callbacks. No physical phone or tablet was used. For a timed talk, keep [the widescreen copy](site/media/the-pact.mp4) available offline.

## Repeat the review

Run from `presentation/` with Node 24, Python 3 and Google Chrome installed. Dependencies and browser reports stay out of the published folder. The [local preview](tools/screening.py) binds only to loopback and serves media with range support. Serve the site folder alone.

```sh
npm install --prefix .work/site --no-save --no-package-lock --ignore-scripts \
  playwright@1.62.1 axe-core@4.14.1 lighthouse@13.8.0 pngjs@7.0.0
.work/site/node_modules/.bin/playwright install webkit firefox
python3 tools/screening.py site 8484
```

In another terminal from the same directory, choose one browser check. Use `--skip-film` while editing and `--require-film` once both cuts are present. With both flags omitted, a missing original MP4 exercises the player’s transcript fallback. For medians, repeat each homepage Lighthouse command three times with distinct output names. Run the evidence check once.

```sh
node tools/site-checks.mjs --skip-film
node tools/site-checks.mjs --require-film
.work/site/node_modules/.bin/lighthouse http://127.0.0.1:8484/ \
  --quiet --chrome-flags="--headless --disable-extensions --no-first-run" \
  --output=json --output-path=output/playwright/site/mobile.json
.work/site/node_modules/.bin/lighthouse http://127.0.0.1:8484/ \
  --preset=desktop --quiet --chrome-flags="--headless --disable-extensions --no-first-run" \
  --output=json --output-path=output/playwright/site/desktop.json
.work/site/node_modules/.bin/lighthouse http://127.0.0.1:8484/evidence.html \
  --quiet --chrome-flags="--headless --disable-extensions --no-first-run" \
  --output=json --output-path=output/playwright/site/evidence-check-mobile.json
```

[The browser checks](tools/site-checks.mjs) write viewport screenshots and a JSON report under `output/playwright/site/`. Pass `chrome`, `webkit` or `firefox` to limit the run to one engine. Use `node tools/site-checks.mjs --require-film --only=film,downloads` to repeat the film and caption checks after replacing a cut. Use `node tools/site-checks.mjs --require-film --only=delayed-menu,no-js` to repeat the six delayed loads and three script-free checks. The tests use fresh contexts and the isolated local preview. They do not open the game, the repository, social profiles or an Explorer service.

After a change to the hero or eclipse mark, `node tools/site-assets.mjs` captures the 1200 × 630 social image, 48 × 48 favicon and 180 × 180 touch icon from the local site. This is a refresh step, separate from the checks.

The [art review](tools/site-art.mjs) uses one Chrome tab at scale 1 with reduced motion. It resizes the desktop viewport and keeps the local Mac controls. It saves rendered crops under `output/playwright/site/` and writes the measurements to `art-contrast.json` there.

```sh
node tools/site-art.mjs 320x568 390x844 568x320 844x390 768x1024 \
  820x1180 1024x768 1180x820 1440x900 2048x900
```

## Implementation notes

The review follows Modern Web Guidance. The initial picture uses a responsive preload, explicit dimensions and high fetch priority. Secondary images use native lazy loading. The page postpones video loading until playback. See [web.dev on LCP](https://web.dev/articles/optimize-lcp).

[Container queries](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Containment/Container_queries) adapt the roster and portrait captions to available space. [Scroll-driven animations](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Scroll-driven_animations) and [View Transitions](https://developer.mozilla.org/en-US/docs/Web/API/Document/startViewTransition) are optional enhancements. The reduced-motion setting skips the reveals. Fragment links, direct image and clip links, and the complete transcript work with scripting disabled.

The site uses [native dialogs](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/dialog) and [caption tracks](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/track). [Cinzel](site/fonts/cinzel-OFL.txt) and [Source Sans 3](site/fonts/sourcesans3-OFL.txt) ship locally with their licenses. There are no third-party runtime scripts.
