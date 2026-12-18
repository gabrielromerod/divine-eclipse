# Open items

This section tracks implementation, balance, integration, and validation work that remains after design.

Source: design doc §11 · [Spanish original](source/Divine_Eclipse.es.md)

The [server prototype](16-gameplay-script.md) implements a four-seat match with a simulated wallet by default. The [MVP acceptance checklist](09-mvp-scope.md#mvp-acceptance-criteria) remains open.

## Server follow-up

- Verify the [approved online rules](decisions/2026-12-17-online-rules.md), including two-minute preparation, contract-funded caches, 16 picks and per-slot pricing. Eclipse start remains at minute 5. See [baseline failures](22-diagnosis.md).
- Complete [the client journey](17-client-states-and-screens.md) on two computers, a fresh Android test wallet and a signed iPhone. The [Huawei cross-play test](22-diagnosis.md#physical-three-client-rehearsal) used the local ledger with both other clients on one Mac. [Local recovery checks](22-diagnosis.md#recovery-checks) cover process restart and disconnect expiry.
- Test the contract and split controls with human teammates. Test willing partners reaching the same altar after agreeing on the split. Validate the operator console separately from its API.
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

- Validate the [30 Hz authoritative fight](../server/src/Divine.Combat/Match/MatchCombat.cs) under latency and packet loss. Check prediction, interpolation, abandonment and recovery.
- Run the [Phantom connection check](17-wallet-and-solana-sdk.md#check-a-phone-connection) on Android and iOS. Verify first login and reconnection after sign-out with the runtime wallet options. The [offline wallet checks](22-diagnosis.md#phone-wallet-protocol) exercise serialization and callbacks. They cannot validate the installed Phantom app or its approval prompts.
- Validate the [Devnet program and wallet adapters](22-diagnosis.md#program-verification) in [the 13 anchored matches](decisions/2026-12-17-online-acceptance.md). Verify SDK ticket payments, custody, live ledger credits, altar ticks, forfeits, 30-second checkpoints and one Devnet wallet settlement after undelegation.
- Repeat the [offline cancellation and refund checks](22-diagnosis.md#cancellation-after-a-provisional-result) on Devnet. Verify retries, idempotency and USDC conservation. Validate protections against objective manipulation, duplicate payments, and collusion, including coordinated abandonment.
- Complete the [six Android acceptance scenarios](22-diagnosis.md#four-seat-network-acceptance) on MagicBlock. The [Android build and unsigned iPhone build](22-diagnosis.md#player-builds) passed. The iPhone still needs signing, installation and tests on hardware.

## Playtesting and release

- Run at least 20 complete test matches with four simultaneous players. Acceptance requires zero critical settlement errors, zero duplicate payments, and correct pot closure.
- Measure performance on supported devices against the 60 FPS target and in 30 FPS mode. Measure network stability and assess combat balance, XP, objectives, and the economy.
- Adjust initial parameters using test evidence. Changes to core decisions require consensus.
- Evaluate distribution and regulatory requirements before considering an economy with real monetary value. The hackathon build will use only test USDC on Devnet. Real-money mainnet play is a future target.
- Future work outside the MVP includes buying cosmetic skins with match earnings. Armor bought with earnings is [part of the MVP](decisions/2026-12-16-paid-armor.md).

## Wallet economy questions

- Test the [approved fallback and paused altar intervals](decisions/2026-12-17-online-rules.md). Everyone abandoning returns intact armor first, then divides the rest in proportion to entries.
- If a participant later abandons after another player forfeits, when should the ledger finalize the eligible recipient list? The final split must exclude all who abandoned.

## Paid armor questions

The [paid armor decision](decisions/2026-12-16-paid-armor.md) is approved. These details remain to settle during implementation.

- Which hit zone maps to the head, torso and legs pieces?
- Are the constants right: 20.00 USDC cap, 100 base durability, 200 maximum gain, 6.00 USDC curve midpoint, and 70/20/10 split? Tune them in playtests.
- Does a fixed 2.00 USDC ticket plus an optional stake still fit the 8.00 USDC MVP budget tables?
- How should the server detect two accounts that feed each other through armor breaks?

## Training prototype

**Implementation note · December 16, 2026** — [Sun Trial](../client/Divine%20Eclipse/Assets/Scenes/SunTrial.unity) is a standalone exercise in the free training mode. It uses an isometric camera, UI Toolkit, and a small practice arena. Move Inti to the golden relic, then to the turquoise sanctuary within 15 seconds. The red shadow slows movement. These exercise settings do not change competitive rules.

The [Unity client](../client/Divine%20Eclipse/Assets/Training/SunTrial.cs) stores a personal best locally and syncs it through Unity Cloud Save when anonymous sign-in succeeds and Remote Config permits it. The prototype uses Engine Diagnostics and [Insights Events](../client/Divine%20Eclipse/Assets/Training/TrialTelemetry.cs) for sessions, screens, attempts, outcomes, and sound preferences. It has no competitive rewards, token transfers, or multiplayer.

Editor checks covered movement, pickup, delivery, pause, timeout, restart, and Cloud Save. The standalone macOS build launched successfully. Unity verified 24 sandbox telemetry records. These checks are separate from the [MVP acceptance tests](09-mvp-scope.md#mvp-acceptance-criteria). Physical device testing remains pending.

## Art integration questions

- The [server caches](07-economy.md#server-prototype) have armor values. Local practice keeps the props visual only. Their funding is still under review.
- Neith’s Divine Arrow uses a bow animation at the [Assassin basic range of 2.5 m](04-pantheons-and-champions.md#base-stats-by-class). No exception to the range is approved. Review individual shapes and durations in playtesting.
- The Guardian display object is for the [Guardian contract](07-economy.md#divine-contracts). Objective selection and verification remain open. Additional champion art does not expand [MVP eligibility](09-mvp-scope.md).

## Questions raised during translation

These notes flag ambiguities in the source. They do not change the design.

- [Standings](decisions/2026-12-17-online-rules.md) use total damage for simultaneous eliminations. Test exact ties with all four seats.
- **Relic funding.** [§6](06-match-flow.md) and [§7](07-economy.md#the-final-eclipse-and-pot-closure) protect active contract reserves at minute 12. Does carried but unsecured loot count as available, and can later expirations increase the relic reward?
- **Reserved USDC.** [§7](07-economy.md#divine-contracts) reserves the full reward at issue. [§8](08-architecture.md) couples credit with a budget reduction. How should the ledger represent both steps so the same amount is deducted only once?
- [Settlement finality](decisions/2026-12-17-online-ledger.md) requires confirmed settlement. Verify reconciliation on Devnet.
- [Treasury custody](decisions/2026-12-17-online-modes.md) stays on Devnet with the server custody key. Ephemeral SPL Token custody remains outside this release.

---

[Pantheons and champions](04-pantheons-and-champions.md) · [The Divine Treasury System](07-economy.md) · [Architecture](08-architecture.md) · [MVP scope](09-mvp-scope.md) · [Reconnection, failures, and safe settlement](10-reconnection-and-failures.md) · [Documentation index](README.md)
