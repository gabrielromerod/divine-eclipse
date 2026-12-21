# Divine Eclipse · presentation handoff

## What the demo can claim

Unity connects to an authoritative four-seat server for combat, bots and reconnection. WebGL on macOS used Phantom and MagicBlock to [pay the winner and refund a cancelled entry](devnet-evidence.md#match-receipts) in Devnet test USDC with no monetary value. Native Mac and the tested Huawei multiplayer sessions used simulated balances and moved no tokens.

## Release and showcase

The [published release](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz) requires GitHub repository access. Check that judges can access the files before sharing a download link. For the screening, open [The Pact and the pitch deck](../presentation/README.md) from `main` with Git LFS. The [tagged players](decisions/2026-12-20-blitz-publication.md) predate the revised motion previews. The release includes no hosted game URL.

## Local players

Use the [release checkout](../README.md#run-the-release-on-a-mac) on the build Mac. Files under `client/Divine Eclipse/Build/` stay local. The [WebGL URL](http://127.0.0.1:8174/) is loopback only and needs the player gateway running. Use **Play online → Connect to server → Simulated** for a repeatable demonstration.

| Player | Local path from the release root | Evidence |
| --- | --- | --- |
| Native Mac | `client/Divine Eclipse/Build/Blitz/Divine Eclipse.app` | [Apple Silicon build and signature](../art/evidence/online/blitz/mac-build.json) and [Metal startup](../art/evidence/online/blitz/mac-start.json). This run checked startup only. |
| WebGL | `client/Divine Eclipse/Build/Blitz/JourneyWeb/index.html` | [Files served through the gateway](../art/evidence/online/blitz/gateway.json). Open the URL above with the server running. |
| Android | `client/Divine Eclipse/Build/Blitz/DivineEclipse.apk` | [Signed ARM64 development build](../art/evidence/online/blitz/android-build.json) and [matching phone package](../art/evidence/online/android-devnet/install.json) |

## Suggested footage

**Current Huawei build.** The [draft](../art/evidence/online/android-devnet/Draft.jpg), [entry confirmation](../art/evidence/online/android-devnet/SimTicket.jpg), [combat](../art/evidence/online/android-devnet/Combat.jpg), [Amaterasu on the altar](../art/evidence/online/android-devnet/Capture.jpg), [final standings](../art/evidence/online/android-devnet/Settlement.jpg) and [settlement](../art/evidence/online/android-devnet/Receipt.jpg) follow one simulated match. The [capture index](../art/evidence/online/android-devnet/index.json) lists all 27 images. The debug build watermark and simulated labels belong in these shots.

The following recordings predate the release wallet changes. Keep the simulated label visible on payment and settlement shots.

| Clip | What to show |
| --- | --- |
| [Opening film](../art/evidence/online/phone/intro.mp4) | At 00:06 the eclipse fills the sky. At 00:30 Ra stands in the temple. Around 01:06 he crosses the stream. |
| [Tutorial](../art/evidence/ui/tutorial.mp4) | Around 00:42 the ticket-funded pot appears. Around 01:06 the player identifies Olympus on the arena map. |
| [Online draft](../art/evidence/online/phone/gateway/gateway.mp4) | Around 00:06 show Amaterasu beside the sixteen-character roster. The later payment is simulated. |
| [Server restart](../art/evidence/online/phone/m8/restart.mp4) | Cut from the reconnect countdown at 00:18 to Ra back on the Egyptian altar around 00:42. |
| [Abandonment review](../art/evidence/online/phone/m9/review.mp4) | Around 00:18 the altar credits a tick. At 00:30 the game asks the player to review the updated forfeit. This is an active match, unlike the W02 cancellation. |

| Still | What it shows |
| --- | --- |
| [Ra in the draft](../art/evidence/online/phone/m6/Draft.jpg) | Four pantheons, sixteen choices and Ra’s abilities. |
| [Reconnected](../art/evidence/online/phone/m8/BackOnline.jpg) | The live arena HUD and reconnect banner. |
| [Results](../art/evidence/online/phone/m8/Results.jpg) | Placement and a provisional balance after simulated play. |
| [Local settlement](../art/evidence/online/phone/m8/Settlement.jpg) | The explicit simulated and unanchored labels. |
| [Phantom settings](../art/evidence/online/blitz/phantom-devnet.png) | Solana Devnet selected in the isolated test profile. |

### December 20 WebGL captures

| Still | What it shows |
| --- | --- |
| [Home after training](../art/evidence/online/blitz/browser/WebHome.jpg) | The dedicated Devnet account on the current WebGL build. |
| [Practice roster](../art/evidence/online/blitz/browser/IntiPick.jpg) | All 16 portraits, Inti’s abilities and 11 AI rivals. |
| [Amaru encounter](../art/evidence/online/blitz/browser/AmaruStrike.jpg) | Inti faces the Andean boss during free practice. |
| [Preparation floor](../art/evidence/online/blitz/browser/AmaruBattle.jpg) | Inti stays alive with 1 HP during the boss fight. |
| [Vitality](../art/evidence/online/blitz/browser/AmaruEnd.jpg) | The blessing after the fight. Inti is now level 2. |
| [Terraces](../art/evidence/online/blitz/browser/AndesRun.jpg) | The route across the cultivated hillside. |
| [Central sanctuary](../art/evidence/online/blitz/browser/Approach.jpg) | Inti crosses the neutral center with Vitality active. |
| [Olympus combat](../art/evidence/online/blitz/browser/WebCombat.jpg) | Free practice after the two-minute preparation. The safe radius is 113 m. |
| [Tutorial ledger](../art/evidence/online/blitz/browser/lesson-22.jpg) | The exercise credits two 0.05 entries. This is training only. |
| [Token balance](../art/evidence/online/blitz/browser/WalletReady.jpg) | 2.00 test USDC and 0.002 Devnet SOL before the ticket. |
| [Declined ticket](../art/evidence/online/blitz/browser/M1Declined.jpg) | Phantom did not sign and the seat was never charged. |
| [Zero collection](../art/evidence/online/blitz/browser/M2Closed.jpg) | MagicBlock returned an empty journal. No refund was owed. |

## Funded gameplay on WebGL

Use these December 20 shots together and keep the Devnet labels visible. [Zeus enters](../art/evidence/online/blitz/browser/W01Entry4.jpg), [earns a tick](../art/evidence/online/blitz/browser/W01Tick.jpg), [carries loot](../art/evidence/online/blitz/browser/W01Carrying.jpg), [secures it](../art/evidence/online/blitz/browser/W01Shrine.jpg) and [agrees to a 50/50 split](../art/evidence/online/blitz/browser/W01Agreed.jpg) with Ra. They [meet at an Andean altar](../art/evidence/online/blitz/browser/W01Allies.jpg). Ra wins, Zeus finishes second. Compare [results](../art/evidence/online/blitz/browser/W01ResultsFinal.jpg), [confirmed settlement](../art/evidence/online/blitz/browser/W01Settlement.jpg) and [Zeus's balance](../art/evidence/online/blitz/browser/W01Balance.jpg). [W01](devnet-evidence.md#w01-winner-payout) used one browser player and three funded bots.

### Show the cancellation refund

| Still | What it shows |
| --- | --- |
| [Entry](../art/evidence/online/blitz/browser/W02Entry6.jpg) | Amaterasu reviews a 2.00 test USDC ticket and zero stake. |
| [Pending refund](../art/evidence/online/blitz/browser/W02Cancel.jpg) | The unpaid player has left during funding. The server is waiting for verification. |
| [Confirmed refund](../art/evidence/online/blitz/browser/W02Refund.jpg) | The full ticket returns to the original wallet. |
| [Transaction list](../art/evidence/online/blitz/browser/W02Transactions.jpg) | One debit and one matching refund in m6, plus the earlier m4 settlement. |

Keep the distinction between a cancelled room and [abandonment after play starts](10-reconnection-and-failures.md#disconnections). Both funded runs used zero initial stake. The isolated Phantom profile could not preview the ticket. [Independent checks and owner approval](22-diagnosis.md#blitz-webgl-approvals) covered those two requests only.

## Explorer evidence

- [Deployed program](https://explorer.solana.com/address/A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9?cluster=devnet) and [installation transaction](https://explorer.solana.com/tx/fCLkk19wYC5ProY5Gbu4xJ2gsWiTMe1uR392xq18fzwGWXYxXBQRu7RoLMpvTJq9whTWxNZ8aeoRQbqctTJj4GK?cluster=devnet).
- W01 · [Browser ticket](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet) · [Delegation](https://explorer.solana.com/tx/V8jbt96db2sZ7MASNYg6QrseMPH64efDiNXLThg9Pwc8tGvgadzvYX2ZNYeBq1hjZf3VJ7R16Daw3NrpAvEL6MY?cluster=devnet) · [All four payouts](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet). Ra was a funded bot. Zeus was the WebGL player.
- W02 · [Browser ticket](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) · [Refund](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet). One settlement signature also proves the individual credit.
- [Test wallet funding](devnet-evidence.md#deployment) establishes the starting balances. Only [match receipts](devnet-evidence.md#match-receipts) establish player payments, payouts or refunds.
