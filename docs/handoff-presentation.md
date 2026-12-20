# Divine Eclipse · presentation handoff

## What the demo can claim

Unity connects to an authoritative four-seat server for combat, bots and reconnection. The native Mac demo uses simulated balances in SQLite and moves no tokens. WebGL uses Phantom on Solana Devnet with test USDC that has no monetary value, and the [receipt table](devnet-evidence.md#match-receipts) lists which payments have been verified.

## Local players

Use the [release checkout](../README.md#run-the-release-on-a-mac) on the build Mac. Files under `client/Divine Eclipse/Build/` stay local. The [WebGL URL](http://127.0.0.1:8174/) is loopback only and needs the player gateway running. Use **Play online → Connect to server → Simulated** for a repeatable demonstration.

| Player | Local path from the release root | Evidence |
| --- | --- | --- |
| Native Mac | `client/Divine Eclipse/Build/Blitz/Divine Eclipse.app` | [Apple Silicon build and signature](../art/evidence/online/blitz/mac-build.json) |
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

## Explorer evidence

- [Deployed program](https://explorer.solana.com/address/A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9?cluster=devnet) and [installation transaction](https://explorer.solana.com/tx/fCLkk19wYC5ProY5Gbu4xJ2gsWiTMe1uR392xq18fzwGWXYxXBQRu7RoLMpvTJq9whTWxNZ8aeoRQbqctTJj4GK?cluster=devnet).
- [Test wallet funding](devnet-evidence.md#deployment) establishes the starting balances. Only [match receipts](devnet-evidence.md#match-receipts) establish player payments, payouts or refunds.
