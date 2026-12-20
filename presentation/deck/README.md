# Divine Eclipse · War of the Pantheons

[PowerPoint with speaker notes](divine-eclipse.pptx) · [PDF with attached speaker notes](divine-eclipse.pdf) · [Film script](../video/script.md)

## Present the pitch

Allow two minutes for 12 slides. Start with Athena’s question, pause on the proposed split, then show the change in Amaterasu’s balance. PowerPoint’s Notes pane contains the spoken cues and sources for each slide.

The PDF opens with the same 12 slides for projection. To read the notes, open the PDF’s **Attachments** panel, usually marked with a paperclip. Open or save **speaker-notes.txt**. This UTF-8 file contains the same cues and sources in slide order. Some browser viewers hide attachments. A desktop PDF reader with attachment support can open the file, or you can extract it with Poppler from `deck/`.

```sh
pdfdetach -savefile speaker-notes.txt divine-eclipse.pdf
```

On slide 12, **Watch The Pact** opens the 2 minute 45 second film. Keep `deck/` and `site/` together in the presentation directory. Both exports use the relative link `../site/media/the-pact.mp4`. If the viewer blocks local links, open that file directly. [English captions](../site/media/the-pact.vtt) sit alongside the film. Slide 11 links to the project repository, which may require access.

## What the evidence shows

The first truce takes place in a simulation. The [Devnet evidence page](../site/evidence.html) covers the two funded rooms in release `e9b781b4`. Both used WebGL on macOS with the Phantom extension. The restricted profile could not display a transaction preview, so the tester checked both tickets independently before approval. The tokens have no monetary value.

- **Slides 3 and 4** follow [simulated room m3](../../art/evidence/online/trio/audit.json). Athena was a bot. Event 35 credited 0.40 to each ally and moved Amaterasu’s balance from 0.05 to 0.45. All 40 event digests matched and all 15 local accounts closed at zero. No tokens moved.
- **Slide 6** follows [W01](../site/evidence.html#w01), a separate funded match in WebGL room m4. The player signed in with Phantom and approved a [2.00 test USDC ticket](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet) as Zeus. A balance refresh warning appeared after payment. The server retried the check and charged the ticket once. At the altar, Zeus earned a provisional 0.40 credit with Ra.
- **Slide 7** links to the [program](https://explorer.solana.com/address/A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9?cluster=devnet), [installation](https://explorer.solana.com/tx/fCLkk19wYC5ProY5Gbu4xJ2gsWiTMe1uR392xq18fzwGWXYxXBQRu7RoLMpvTJq9whTWxNZ8aeoRQbqctTJj4GK?cluster=devnet), [MagicBlock return](https://explorer.solana.com/tx/32oUXfnMAQgN8rjyaJQo4uFgZ6znurGyq7HTn98HSmd1ZK39MHpJkZeKuGsGUyYBAV9yfryShkTCTmsdtCxryTud?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) and [Solana confirmation](https://explorer.solana.com/tx/3FF2Btv9tsCbTmAyxmGMU8gUYfXWuyV6tag6L5zZ3gKDB7ckn4r5rTkDHqoTQencrfpJXzURLX29yCfRdqRTNojg?cluster=devnet). The W01 journal recorded 53 economic events and 14 checkpoints.
- **Slide 8** links to both outcomes. In W01 the WebGL player and three bots paid 8.00 test USDC in total. [One transaction](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet) paid 6.849996 to four wallets. The treasury retained 1.150004 and all 15 ledger balances closed at zero. Ra won 3.544997. Zeus received 1.394999, a net change of −0.605001.
- In [W02](../site/evidence.html#w02), room m6 closed before combat when an unpaid client left. The initial pending message changed to the confirmation shown on slide 8. The [sole payer](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) then received the [full 2.00 test USDC refund](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet). The test SOL network fee still applied. A player who quits during combat forfeits match earnings.
- **Slides 9 and 10** describe the [proposed 10% operating reserve](../../docs/07-economy.md#ticket-and-shared-pot) and a future four-person playtest. The proposal would reserve 0.80 per four tickets. The W01 treasury total is a separate figure.

## Rebuild offline

Run from `presentation/` in a full repository checkout. The released PowerPoint doubles as a source archive for 17 pictures and three font files. The offline command reads them directly, including the original WebGL captures `W01Entry4.jpg`, `W01Allies.jpg`, `W01ResultsFinal.jpg` and `W02Refund.jpg`. It needs no art production directory, global font installation, wallet, network access or signing keys.

```sh
DECK_USE_PACKAGE=1 bash tools/deck/rebuild.sh offline-01
```

Use a fresh revision name each time. The build leaves the released pair untouched. Inspect `.work/deck/offline-01/pptx-sheet.jpg` and `pdf-sheet.jpg`, then check each full-size PNG in `pptx/` and `pdf/`. Copy the matching files from `validated/` to `deck/` after review.

### Local dependencies

[rebuild.sh](../tools/deck/rebuild.sh) includes the build Mac’s defaults. Override the following variables for another local installation.

- `RUNTIME_NODE`, `RUNTIME_NODE_MODULES`, `RUNTIME_PYTHON` and `RUNTIME_BIN_DIR` point to the presentation runtime. This build used Node 24, `@oai/artifact-tool` 2.8.266, `sharp` 0.35.6 and `jszip` 3.10.1.
- `SKILL_DIR` points to the Presentations package containing `container_tools/` for layout, speaker notes, validation and rendering. The tested package version is 26.1218.11356.
- `DECK_PYTHON` points to a Python 3.12 environment with `fontTools` and `PyMuPDF`. The default is `.work/env/bin/python`. The attachment step uses the MuPDF bindings in PyMuPDF 2.3.
- `SOFFICE` points to the LibreOffice executable. The script runs Impress headlessly with a private profile. Place Poppler’s `pdftoppm` and FFmpeg’s `ffprobe` on the command path.

### Update the pitch

[story.mjs](../tools/deck/story.mjs) holds the cues, sources, team and links. [build.mjs](../tools/deck/build.mjs) holds the editable slide text, picture selection and layout. [package.py](../tools/deck/package.py) embeds [Cinzel](../site/fonts/cinzel-OFL.txt) and [Source Sans 3](../site/fonts/sourcesans3-OFL.txt). [notes.py](../tools/deck/notes.py) attaches the slide-numbered cues and sources to the PDF.

For a new art pass, omit `DECK_USE_PACKAGE`. The build reads fresh `.work/posters/*.png`, `.work/type/*.ttf` and project captures where available. Missing images fall back to the released slide number and picture description. Provide the original before changing a picture description or moving it to another slide.

For a release check, point `DECK_EVIDENCE_DIR` to the release checkout’s `docs/` directory. It must contain `devnet-evidence.md` and `handoff-presentation.md` with the matching capture and receipt files in the sibling `art/` directory. With these files in the current checkout, the build detects the W01 and W02 records automatically.

```sh
DECK_EVIDENCE_DIR="$release_checkout/docs" bash tools/deck/rebuild.sh release-01
```

## Verify the results

The build extracts the attached notes, compares them with the PowerPoint notes and renders all 12 PDF pages before and after attachment. It requires identical pixels, text, link positions and targets. The PDF should open without a side panel. To check the print layout, Impress also exports the PowerPoint notes to `notes-review/divine-eclipse.pdf` under the selected revision. Each page must include the slide preview, cues and sources. This review copy stays outside the released pair.

[check.py](../tools/deck/check.py) checks native text, notes, 11 link targets, font embedding, slide bounds, overlap, exact images, team names and the gameplay audit. With release evidence it also compares the ticket, journal, settlement and refund receipts to the original room records. It reconciles test USDC and test SOL fees against the wallet snapshots before and after each room, then checks both results against `funded-rooms.json`. [review.mjs](../tools/deck/review.mjs) compares each independent PowerPoint and PDF render at 1280 × 720. The full review uses Artifact Tool and LibreOffice. Microsoft PowerPoint itself has not been tested.

### Quick offline check

Run the following from `presentation/` against the released pair. It takes no revision name and needs only Python, PyMuPDF and FFmpeg’s `ffprobe`. It checks the actual clickable text and local paths on slides 8 and 12 in both files, compares the PDF attachment with all 12 PowerPoint notes and inspects the linked film’s duration, video, audio and caption timing. It reads local files without launching a viewer or connecting to a network.

```sh
.work/env/bin/python -B tools/deck/check.py
```

During editing, append `--allow-pending-film` to skip the MP4 probe while still checking the links and captions. The same option works after the revision name in `rebuild.sh`. Omit the option for release verification.
