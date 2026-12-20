# Divine Eclipse · The Pact

[Showcase](site/index.html) · [Film](site/media/the-pact.mp4) · [Social cut](video/the-pact-social.mp4) · [English subtitles](video/the-pact.srt) · [Audio description](site/described.html) · [PowerPoint](deck/divine-eclipse.pptx) · [PDF](deck/divine-eclipse.pdf) · [Speaker notes](deck/speaker-notes.txt)

Athena and Amaterasu agree to share an altar. Only one can win the match. Their story follows a [simulated fight](site/evidence.html#m3). Two separate WebGL sessions on macOS show [four payouts](site/evidence.html#w01) and [a refund after funding was cancelled](site/evidence.html#w02). Both used Phantom and **Devnet test USDC with no monetary value**.

## Show it locally

Use `main` for this showcase. Install Git LFS and run `git lfs pull` from the repository root before playback or packaging. Run `git lfs ls-files` to check the [five video paths](../.gitattributes). An asterisk beside each path indicates the full file is present.

The [published players](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz) require repository access and predate the motion previews. For a fresh checkout use the [release setup](../README.md#run-the-release-on-a-mac) to start the game separately from the site.

For the site alone, run `python3 tools/screening.py site 8484` from `presentation/` and open [the showcase](http://127.0.0.1:8484/). Start the 2:45 film with sound or select [the described edition](site/described.html). Keep `deck/` beside `site/` for the film link on slide 12. The [deck notes](deck/README.md) explain how to read the speaker notes in both formats.

On the screening Mac, double-click `output/Start-Divine-Eclipse.command` or run `python3 tools/rehearse.py` from this folder to start the site and the [simulated WebGL game](http://127.0.0.1:8174/) together. Select **Play in browser → Open local game → Play**. Then choose **Play online → Connect to server → Play on this server → Simulated**. The launcher recognizes a matching site on port 8484. Use `--game-only` to start just the game. Press Control-C in the launcher to close the services it started. This shortcut needs the private `.work/release-audit` copy, Node 24 and .NET 10. A machine without these files can still run the site alone.

The [local build record](video/sources/release-preview.json) identifies the controller-preserving import, seven file hashes and ten browser frames. Unity 6000.7.0f1 built it with zero errors and 44 warnings. The [four runners](video/review.md#local-player) lead to the [simulated queue](video/sources/preview-simOnly.png). The live WebGL intro showed [occasional pauses](video/review.md#webgl-frame-timing). Use the film for the continuous running shots. See [screening timings](video/review.md#browser-screening) before rehearsing a timed pitch.

The showcase is a static site and never connects a wallet. The playable game needs a separate [local server and WebGL gateway](site/evidence.html#demo) on the release Mac. To prepare a deployment, stage only `site/` and check the proposed public URL in [the browser report](site-qa.md) before publishing. There is no public game server in this package.

[Art direction](brand.md) · [Judging map](judging-map.md) · [Script and casting](video/script.md) · [Film review](video/review.md) · [Motion viewer and Unity packages](locomotion/README.md) · [Production log](agent-log.md)

## Make an offline copy

Run `python3 tools/bundle.py` with Python 3.12 to put the site, films, subtitles and slides in `output/Divine-Eclipse-Showcase.zip`. Extract it and read `Start here.txt`. Keep the file structure intact for local playback and slide links. The ZIP excludes the game, build workspaces and recording sessions. The same command prepares `output/Divine-Eclipse-Site.zip` with only public files and `index.html` at the root. It does not publish anything.

For the animation team, `python3 tools/motion_bundle.py` packages the committed [pose viewer](locomotion/index.html), [comparison](locomotion/before-after.mp4), Unity packages, prologue, tutorial and checks in `output/Divine-Eclipse-Motion.zip`. Use [the release package](locomotion/divine-eclipse-release.unitypackage) to keep the ten-state controllers. Walk is a separate clip. The game currently plays Run at variable speed. Use the other package only on a disposable project to preview explicit Walk states.

## Rebuild from the game checkout

The selected recordings, browser captures and gameplay cuts are included. No API key is needed. Use Blender 5.2, FFmpeg with libx264, ffprobe and Python 3.12 with the [pinned dependencies](tools/requirements.txt). From this directory, in a Python environment with those packages installed, run the following commands. The camera job resumes completed frames. Add `--cpu` on machines without Metal.

```sh
python tools/letters.py
python tools/soundstage.py
python tools/plates.py --size 10
python tools/plates.py --verify
python tools/posters.py cast key
python tools/finish.py edit
python tools/finish.py master
python tools/describe.py
python tools/review_film.py --compare
python tools/review_description.py
python tools/review_mix.py
python tools/media_timing.py
python tools/flash_check.py
```

Follow the [site checks](site-qa.md) to refresh the link image and the [deck instructions](deck/README.md) for the presentation. To check the Devnet receipts against local release history, fetch revision `e9b781b4` if needed and run `python tools/check_receipts.py --ref e9b781b4`, `python tools/check_receipts.py --w02 --ref e9b781b4` and `python tools/receipts.py --check --ref e9b781b4`. These checks use local files and never send a transaction.
