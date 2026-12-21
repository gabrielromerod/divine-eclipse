# Open items

This section tracks implementation, balance, integration, and validation work that remains after design.

Source: design doc §11 · [Spanish original](source/Divine_Eclipse.es.md)

## Current release blockers

Both [funded WebGL checks](09-mvp-scope.md#mvp-acceptance-criteria) passed. The [Huawei](22-diagnosis.md#blitz-on-the-huawei) completed a simulated match. The existing Phantom installation was left untouched, so a dedicated Android test wallet is still needed to verify sign-in, payment and return to the game.

The [deployed Devnet program](devnet-evidence.md#deployment) settled both rooms. The following limitations matter for any repeat run.

1. **[W01 verified](devnet-evidence.md#w01-winner-payout).** The wallet refresh briefly [reported an error after payment](../art/evidence/online/blitz/browser/W01Paid.jpg). The final balance matched the confirmed ticket and payout.
2. **[W02 verified](devnet-evidence.md#w02-funding-refund).** The validator delay cleared without another payment. Both tests used zero initial stake. Verify a paid stake and a loss of service during combat separately. [Forfeit rules](10-reconnection-and-failures.md#disconnections) apply to abandonment after play begins.

## Server follow-up

- The [approved online rules](decisions/2026-12-17-online-rules.md) cover two-minute preparation, contract-funded armor caches, 16 picks and per-slot pricing. Repeat the [simulated checks](22-diagnosis.md#unity-online-client) with human players on separate computers.
- [Divine Alliance completes automatically](../server/src/Divine.Combat/World/WorldRules.Contracts.cs) at a shared altar. Playtest split negotiation and simultaneous arrival with teammates. The operator API exists. The [console](14-screens-operator-console-and-fakes.md) remains a proposal.
- Move tutorial completion and portrait choice into the shared profile when its API supports them. Until then the Live adapter stores these fields locally and the queue gate is client-side.

## Arena practice · December 16, 2026

- The [new map and ring](decisions/2026-12-16-arena-expansion.md), [terrain and cover](decisions/2026-12-16-regional-terrain.md), [camps and bosses](decisions/2026-12-16-jungle-encounters.md) and [local AI practice](decisions/2026-12-16-arena-practice.md) passed [local checks](art/qa-report.md#local-practice). Validate these rules with human players and an authoritative server before competitive use.
- Tune the [36 additional specials](04-pantheons-and-champions.md#provisional-abilities-for-local-practice) and provisional targeting, sight and event settings with players. [All 128 action cases](../art/evidence/Practice/PlayCasts.csv) used controlled unlocks. Measure how often players reach 450 XP through normal exploration and combat.
- In the four [12-champion simulations](../art/evidence/Practice/Journeys.csv), two to three champions entered lethal combat with 1 HP. The human slot stood still. Test with moving players before adjusting damage, recovery or retreat behavior. Keep the preparation floor and class stats.
- Validate the [Mobile and Web presets](art/qa-report.md#quality-presets) on Android, iOS and in browsers. The [Mac measurements](art/qa-report.md#editor-rendering) include close-range fights around each boss. Sustained frame rates and thermal limits remain open.
- The [presentation pass](decisions/2026-12-16-presentation-polish.md) addressed weapon length, grip and wrist motion across the [sixteen champions](art/qa-report.md#champion-identities). Review transitions on uneven terrain with human players. [Contact and collision checks](art/qa-report.md#contacts-and-shadows) cover sampled poses and routes.

## Implementation and balance

The following tasks concern the competitive game. [Local practice](06-match-flow.md#local-arena-practice) keeps combat, exploration and progression in memory. Contract, loot and sanctuary objects have no settlement behavior.

- Balance the [sixteen selectable champions](decisions/2026-12-17-sixteen-champion-pick.md) in network matches. Compare targeting, timing, XP and hitboxes with the approved values.
- Test regional events, path closures and safe-zone transitions with networked players.
- Verify all six contract types against the implemented subset, including issuance, reservations, expiry, splits and relic funding.
- Reuse the server’s integer accounting and rounding tests when validating the Devnet adapters.

## Security and integration

- Validate the [30 Hz authoritative fight](../server/src/Divine.Combat/Match/MatchCombat.cs) under latency and packet loss. Check prediction, interpolation, abandonment and recovery. The [latency measurements](playtest/latency/README.md) cover 50–250 ms on one Mac through a loopback link shaper. Still open: a browser and a phone on real Lima and Tokyo routes, frame rate and memory in a WebGL match with the new client, and whether to raise the 200 ms movement replay cap for players above 200 ms.
- Compare each [Devnet transfer](18-money-flow.md) with the matched ledger event, amount, signature and wallet balance. The [offline refund checks](22-diagnosis.md#cancellation-after-a-provisional-result) cover receipt correction and duplicate prevention. The [release audit](../art/evidence/online/blitz/funded-rooms.json) covers the first two funded checks.
- Validate protections against objective manipulation, duplicate payments and collusion, including coordinated abandonment.

## Playtesting and release

- Repeat the [local server sizing test](22-diagnosis.md#server-sizing) on the chosen cloud host with full matches, concurrent WebGL downloads and Devnet settlement. Measure tick delays and memory across repeated rooms.

- The [historical test matrix](22-diagnosis.md#four-seat-network-acceptance) was replaced by the [two WebGL rooms](decisions/2026-12-17-online-web-release.md). Further device testing is deferred. [Huawei multiplayer and restart](22-diagnosis.md#server-restart-on-the-huawei) used simulated funds. Funded Android play, a signed iPhone build and hardware verification remain untested.
- Measure performance on supported devices against the 60 FPS target and in 30 FPS mode. Measure network stability and assess combat balance, XP, objectives, and the economy.
- Adjust initial parameters using test evidence. Changes to core decisions require consensus.
- Evaluate distribution and regulatory requirements before considering an economy with real monetary value. The hackathon build uses only test USDC on Devnet. Real-money mainnet play is a future target.
- Future work outside the MVP includes buying cosmetic skins with match earnings. Armor bought with earnings is [part of the MVP](decisions/2026-12-16-paid-armor.md).

## Wallet economy questions

- [Rule tests](22-diagnosis.md#rule-checks) cover paused altar intervals and the final participant leaving. Verify the same outcomes against funded receipts when testing those scenarios.
- The [forfeit service](../server/src/Divine.Core/Economy/ForfeitService.cs) splits each forfeit among the other eligible players at that time. A recipient who later abandons forfeits their earnings too. Check sequential departures against the final funded receipt.

## Paid armor questions

The [paid armor decision](decisions/2026-12-16-paid-armor.md) is approved. These details remain to settle during implementation.

- Which hit zone maps to the head, torso and legs pieces?
- Are the constants right: 20.00 USDC cap, 100 base durability, 200 maximum gain, 6.00 USDC curve midpoint, and 70/20/10 split? Tune them in playtests.
- The [8.00 test USDC split](07-economy.md#server-prototype) covers four tickets. Stakes are accounted for separately. Verify both sources in rooms that use armor.
- How should the server detect two accounts that feed each other through armor breaks?

## Training prototype

**Implementation note · December 16, 2026** — [Sun Trial](../client/Divine%20Eclipse/Assets/Scenes/SunTrial.unity) is a standalone exercise in the free training mode. It uses an isometric camera, UI Toolkit, and a small practice arena. Move Inti to the golden relic, then to the turquoise sanctuary within 15 seconds. The red shadow slows movement. These exercise settings do not change competitive rules.

The [Unity client](../client/Divine%20Eclipse/Assets/Training/SunTrial.cs) stores a personal best locally and syncs it through Unity Cloud Save when anonymous sign-in succeeds and Remote Config permits it. The prototype uses Engine Diagnostics and [Insights Events](../client/Divine%20Eclipse/Assets/Training/TrialTelemetry.cs) for sessions, screens, attempts, outcomes, and sound preferences. It has no competitive rewards, token transfers, or multiplayer.

Editor checks covered movement, pickup, delivery, pause, timeout, restart, and Cloud Save. The standalone macOS build launched successfully. Unity verified 24 sandbox telemetry records. These checks are separate from the [MVP acceptance tests](09-mvp-scope.md#mvp-acceptance-criteria). Physical device testing remains pending.

## Art integration questions

- The [server caches](07-economy.md#server-prototype) have armor values. Local practice keeps the props visual only. The [approved rule](decisions/2026-12-17-online-rules.md) draws each claim from the contract budget.
- Neith’s Divine Arrow uses a bow animation at the [Assassin basic range of 2.5 m](04-pantheons-and-champions.md#base-stats-by-class). No exception to the range is approved. Review individual shapes and durations in playtesting.
- The Guardian display object is for the [Guardian contract](07-economy.md#divine-contracts). Objective selection and verification remain open. The [current draft](09-mvp-scope.md#prototype-coverage) includes all 16 champions.

## Questions raised during translation

These notes flag ambiguities in the source. They do not change the design.

- [Standings](decisions/2026-12-17-online-rules.md) use total damage for simultaneous eliminations. Test exact ties with all four seats.
- **Relic funding.** [§6](06-match-flow.md) and [§7](07-economy.md#the-final-eclipse-and-pot-closure) protect active contract reserves at minute 12. Does carried but unsecured loot count as available, and can later expirations increase the relic reward?
- **Reserved USDC.** [§7](07-economy.md#divine-contracts) reserves the full reward at issue. [§8](08-architecture.md) couples credit with a budget reduction. How should the ledger represent both steps so the same amount is deducted only once?
- [Settlement finality](decisions/2026-12-17-online-ledger.md) requires confirmed settlement. Verify reconciliation on Devnet.
- [Treasury custody](decisions/2026-12-17-online-modes.md) stays on Devnet with the server custody key. Ephemeral SPL Token custody remains outside this release.

---

[Pantheons and champions](04-pantheons-and-champions.md) · [The Divine Treasury System](07-economy.md) · [Architecture](08-architecture.md) · [MVP scope](09-mvp-scope.md) · [Reconnection, failures, and safe settlement](10-reconnection-and-failures.md) · [Documentation index](README.md)

## Playtest candidate

The controlled sample still favors ranged champions at 58%. Revisit with human players and check the new controls on Android. See the [decision](decisions/2026-12-21-playtest.md) and [release notes](playtest/README.md).
