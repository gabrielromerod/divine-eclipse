# 16 · Gameplay script and what works today

Start with [Menu](17-client-states-and-screens.md#first-match). **Local simulation** runs without a service. To test **Dev server**, follow [Switch to LiveBackend](17-client-states-and-screens.md#switch-to-livebackend) first. The default server and local simulation use simulated balances. The [funded WebGL rooms](devnet-evidence.md#match-receipts) used Phantom on Devnet. Native Mac play uses simulation. All paths use test USDC with no real value. The [two-minute preparation and cache funding](decisions/2026-12-16-armor-caches-shop-and-short-preparation.md) are [approved](decisions/2026-12-17-online-rules.md).

The [Huawei rehearsal](22-diagnosis.md#physical-android-rehearsal) covers the upgraded game, the 37-step tutorial, wallet loading and selection using the simulated queue. A [three-client match](22-diagnosis.md#physical-three-client-rehearsal) on the local server covers the altar split, a Forge purchase and settlement with one bot. The [Unity gallery](../art/evidence/ui/index.html) covers the current screens. The [loopback run](../art/evidence/online/unity-network.txt) uses one Unity client, three bots and a disposable service on the same Mac.

| # | Step | What the player does | Evidence |
| --- | --- | --- | --- |
| 1 | Launch | Watch the opening film or skip after three seconds. Choose Play and read the test-funds notice. | [First launch and replay](../art/evidence/ui/proof/cinema-desktop.txt) |
| 2 | Sign in | Enter a development wallet name. First sign-in adds a nickname, country and portrait. | [Live sign-in](../art/evidence/ui/live-api.txt) |
| 3 | Tutorial and Home | Start playing immediately or choose Tutorial on Home. Review wins and balance. In Wallet request 20 test USDC. Sign out from Settings. | [One account](../art/evidence/ui/proof/player-tablet.txt) · [Narrated tutorial](../art/evidence/ui/tutorial.mp4) |
| 4 | Stake and queue | Choose 0 to 15 test USDC, then wait or fill with bots. | [Wallet and queue](../art/evidence/ui/proof/control-phone.txt). Earlier server checks used four humans and one human with bots. |
| 5 | Champion pick | Choose from [16 champions](decisions/2026-12-17-sixteen-champion-pick.md) or keep the assignment. A lock reserves the entire pantheon. | [Draft and loadout](../art/evidence/ui/live-api.txt) · [Tested controls](../art/evidence/ui/proof/control-desktop.txt) |
| 6 | Payment | Optionally select **Customize armor**, then **Review total**. Confirm 2 test USDC plus stake within the shared 60 s deadline. Unfunded rooms cancel and refund. | [Payment and cancellation](../art/evidence/ui/proof/control-tablet.txt) |
| 7 | Preparation, 2:00 down to 0 | Race to a cache for 0.50 test USDC of armor. Secure carried loot at a sanctuary. Spend only [provisional match earnings](decisions/2026-12-17-mobile-earnings.md) at a village or sanctuary forge. No eliminations. Paid armor starts absorbing hits in combat. | [Match controls](../art/evidence/ui/proof/battle-phone.txt). Earlier cache and shop checks used four players. |
| 8 | Bounty waves | Look for two gold-colored drops every minute from minute 1 to minute 4. Deliver carried loot to a sanctuary. | [Tutorial delivery](../art/evidence/ui/tablet/Tutorial-secure.jpg) · [Guided example](../art/evidence/ui/proof/demo-tablet.txt) |
| 9 | Fight | Move, use basic attacks and fire Q, E and R. Check armor damage and provisional earnings. | [Ordinary first place](../art/evidence/ui/proof/fight-desktop.txt). In the earlier four-player test a hit reduced durability from 315 to 240 while health stayed full. |
| 10 | Eclipse | Stay inside the safe zone as it shrinks from minute 5. Look for regional warnings. | [Guided warnings and boundary](../art/evidence/ui/proof/demo-phone.txt) |
| 11 | Altars, contracts, relic | Accept a public offer, stand on a purple altar, reach the orange pickup or hold the funded center alone for 20 s at minute 12. | [Contract acceptance](../art/evidence/ui/proof/battle-desktop.txt) · [Objective examples](../art/evidence/ui/proof/demo-desktop.txt) |
| 12 | End | Watch after elimination or return Home. Review standings, armor returned, gross payout, net change, settlement and history. | [Endings](../art/evidence/ui/proof/ending-phone.txt) · [Tiebreak](../art/evidence/ui/proof/tie-tablet.txt) · [History](../art/evidence/ui/proof/record-desktop.txt) |

During an online match, open the options panel to review what leaving would cost. If a credit, an armor break or a pickup changes the totals before the server accepts, [review the updated amounts](15-api-guide-for-unity.md#reviewed-departure) or cancel to keep playing. The match continues while the dialog is open. The [remote phone run](22-diagnosis.md#remote-android-settlement) shows how to recover a pending receipt after restarting the game.

## Map colors

The minimap and the arena use the same legend. All amounts below are simulated test USDC.

| Color | Thing | What it does |
| --- | --- | --- |
| Gold (circle) | Bounty loot | Two drops appear every minute from minute 1 to minute 4. Walk over one to carry it, then enter a sanctuary to secure 0.10 USDC. If you are eliminated while carrying, it returns to the map |
| Gold (diamond) | Armor cache | Four near the center. The first player to arrive gets 0.50 USDC of armor, even with no stake. It equips armor directly |
| Green | Sanctuary | Secures carried loot. Also a shop |
| Pink | Village | A shop, in each region |
| Purple | Altar | While an Altar of Faith contract is open, holding it alone earns 0.05 test USDC every 15 s of control, up to 8 times |
| Orange | Lost relic point | Carry it to a sanctuary to complete the Lost Relic contract |
| Red (big ring) | Central relic | Appears at minute 12. Hold it alone for 20 s to win the relic fund |
| Red (dot) | Rival champion in sight | Can be attacked. Its armor breaks into your earnings |
| Cyan (dot) | Allied champion | Pantheon teammate, harmless during preparation |
| White (dot) | You | |
| Gray | Creatures | Camps, buffs and bosses, who give XP and never USDC |

Shops accept only provisional earnings. Prices are light 0.25, reinforced 0.50, heavy 1.00 and divine 2.00 USDC.

## Review a server match

Open the [local review page](../art/evidence/online/bots/index.html) from a checkout. Select a difficulty and search for a decision such as `retreat` or `deliver`. The map interpolates server samples. The panel reports HP, the last orders and verified ledger counts. These [calibration matches](22-diagnosis.md#bot-calibration) used local simulated funds.

## Landing page

[Landing page v1](../landing-gods/src/App.jsx) is a separate React and Vite site. It includes a champion selector, regional gallery, match timeline, [altar demo](../landing-gods/src/components/AltarDemo.jsx), treasury and armor explanations, FAQ and team information. The [wallet modal](../landing-gods/src/components/WalletModal.jsx) simulates a wallet choice, ticket and optional stake in browser state. It cannot fund a match or transfer USDC.

From `landing-gods/`, run `npm ci` with the committed lockfile. The [package scripts](../landing-gods/package.json) provide `npm run dev` for development, `npm run build` for production output and `npm run preview` to inspect that build locally.

## Verified server behavior

- [Automatic contract completion and standings](../server/tests/Divine.Tests/OnlineRuleTests.cs) cover Divine Alliance partners meeting at one altar, survivor ranking and tied prizes.
- [Server recovery](22-diagnosis.md#recovery-checks) restores a match from SQLite, checks the stored economic events and preserves reconnect windows. The [Unity Menu run](../art/evidence/online/unity-network.txt) rejoined over WebSocket and settled once.
- In [W01](devnet-evidence.md#w01-winner-payout), Zeus earned altar ticks, secured loot and placed second. The four tickets funded one settlement. Ra won the match.
- In [W02](devnet-evidence.md#w02-funding-refund), the unpaid player left during funding. WebGL showed [a pending refund](../art/evidence/online/blitz/browser/W02Cancel.jpg), then [one debit and one refund](../art/evidence/online/blitz/browser/W02Transactions.jpg).

## What is not built or not checked

- [Funded Android play](22-diagnosis.md#blitz-on-the-huawei) and an initial armor stake paid with Phantom are unverified.
- [Guided previews](17-client-states-and-screens.md#guided-demos) also show rules and scenarios outside the current server rotation.
- The armor ring shows piece count. The champion mesh does not change with purchased armor.
- The three layout sets are Unity render targets. The [Huawei rehearsal](22-diagnosis.md#physical-four-seat-recovery) includes measured Android frame intervals, memory and battery temperature. Other devices and a broader human playtest remain open.

[Screen map and adapter checklist](17-client-states-and-screens.md) · [Unity API](15-api-guide-for-unity.md) · [Documentation index](README.md)
