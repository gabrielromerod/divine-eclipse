# Architecture

This section defines which components validate play, record rewards, and settle the pot.

Source: design doc §8 · [Spanish original](source/Divine_Eclipse.es.md)

## Current implementation

The [program and wire format](../programs/README.md) compile and pass [local SBPFv3 checks](22-diagnosis.md#program-verification). The [two-VM replay](22-diagnosis.md#delegation-replay) tests the public delegation program, schedule requests and ownership return with synthetic accounts. The [Devnet check](devnet-evidence.md#verified) confirmed validator identity. The [deployed program](devnet-evidence.md#deployment) recorded deposits, delegated the journal and settled after its return. [W01](devnet-evidence.md#w01-winner-payout) verified 14 checkpoints and four payouts. [W02](devnet-evidence.md#w02-funding-refund) verified the refund of a single paid ticket.

The Unity [Menu](../client/Divine%20Eclipse/Assets/Scenes/Menu.unity) defaults to an offline four-player simulation. The [shared backend interface](17-client-states-and-screens.md#screen-to-backend-map) also supports the [.NET 10 API](../server/src/Divine.Api/Program.cs) through LiveBackend. HTTP handles login, matchmaking, champion selection and payment confirmation. The server simulates wallets by default. The funded path requires `Wallet=solana` and `Ledger=magicblock`. The [WebGL provider](17-wallet-and-solana-sdk.md#browser-connection) verified a Phantom sign-in on macOS. Payment is a separate signature over a treasury-approved deposit. The server alone submits the signed transaction. Native macOS uses simulation. The [connected client](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/LiveFeed.cs) sends commands over WebSocket and mirrors server snapshots in Arena_MVP. The [combat server](../server/src/Divine.Combat) runs the fight at 30 Hz. [World rules](../server/src/Divine.Combat/World/WorldRules.cs) check most objectives once per second and altar control every step. Online movement uses the [scene export](22-diagnosis.md#navigation-and-visibility). The server computes visibility, masks unseen rivals, and limits aim compensation to six ticks.

[SQLite adapters](../server/src/Divine.Persistence) store profiles, sessions, simulated funds and ledger records. [Recovery](20-database.md#versioned-migrations-and-recovery) replays ordered actions, restores clock offsets and checks event order and balances before a fight can resume. See the [API guide](15-api-guide-for-unity.md) and [remaining checks](16-gameplay-script.md#what-is-not-built-or-not-checked).

Opening Arena_MVP directly starts [local practice](06-match-flow.md#local-arena-practice). It has no stake or payouts. The [landing page](16-gameplay-script.md#landing-page) has a separate entry demo.

### Unity build settings

The [dedicated-server content settings](../client/Divine%20Eclipse/ProjectSettings/Packages/com.unity.dedicated-server/ContentSelectionSettings.asset) enable safety checks. Automatic stripping of rendering, UI and audio components is disabled, and the custom component list is empty. The [authoritative match server](../server/AGENTS.md) still runs on .NET 10.

## Planned components

| Component | Responsibility |
| --- | --- |
| Unity (C#) | 3D client, camera, animation, touch interface, and rendering |
| Authoritative game server | Validate movement, combat, objectives, and positions. Never trust rewards reported by the client. |
| Solana Devnet + Rust/Anchor | Test USDC, wallet payments, pot custody, rules, and final settlement |
| MagicBlock Ephemeral Rollups | Delegated state, contract progress, balances, and rewards during the match |
| Solana Unity SDK | Link each player’s own Solana wallet and request ticket payment |

## Multiplayer synchronization

- The initial authoritative server simulation rate is 30 Hz.
- The Unity client targets 60 FPS on supported devices and offers a 30 FPS mode.
- Predict local movement and interpolate remote states. The [latency decision](decisions/2026-12-21-latency-netcode.md) adds movement acknowledgments, cosmetic ability prediction, a three-step cast buffer and step-timed interpolation. The client shows a windup early. It never decides a hit, a cooldown or a reward.
- Each step runs when its own clock says it is due and a frame follows two of every three steps. Reading a frame takes the match lock without a database transaction.
- The server validates positions, damage, combat, and objectives. The client cannot award rewards.
- MagicBlock records verifiable economic events independently of rendering and simulation rates.

## Approved integration · delegated ledger

In simulated mode the local bank closes the pot. MagicBlock can attest the event history with a simulated flag. The server [checks all four token slots](decisions/2026-12-17-online-attestation.md) for zero deposits, zero payouts and a zero reserve. A mismatch holds the proof while the local result remains available.

An unavailable [validator identity](decisions/2026-12-17-online-validator-outage.md) blocks the next rollup operation while local play continues. The worker retries after a service failure. An explicit identity conflict holds settlement for review.

The [runtime clock](decisions/2026-12-17-online-clock-checkpoints.md) advances each elapsed room second before recording checkpoints. Recovery excludes server downtime. [API outage tests](22-diagnosis.md#simulated-play-while-proof-is-unavailable) verify that a simulated match pays once through the local ledger even when the external proof is delayed.

1. Collect 2.00 test USDC per linked wallet. The Solana program holds the pot in custody on Devnet. Use [Circle’s verified Devnet mint](decisions/2026-12-16-wallet-usdc.md). All amounts are integer USDC base units.
2. Delegate match state and the reward ledger to MagicBlock.
3. Immediately record captures, reservations, altar ticks, contracts, secured loot, prizes, refunds and forfeits on the rollup. Show the resulting match balance live.
4. Credit a reward when the program validates the objective. Crediting the reward and debiting its budget or existing reservation must form a single consistent operation that cannot take effect twice.
5. Checkpoint the ledger every 30 seconds for persistence and recovery. Use commits following a workflow still to be validated with MagicBlock. At match end, confirm the final state and return control to Solana through undelegation.
6. After undelegation, settle once per match on Solana. Pay each player’s net amount once into their linked wallet’s USDC token account. Give each economic event and each settlement a unique identity to prevent duplicates during retries and recovery.

The [paid armor decision](decisions/2026-12-16-paid-armor.md) adds four ledger events: stake, purchase, break and return. Each carries a unique ID, is idempotent, and closes its armor account at zero. The server computes durability and assigns every hit. The client never decides a break or a payment.

On [abandonment](10-reconnection-and-failures.md), move all match earnings from the player’s balance to a forfeit entry with its own unique event ID. Retry without duplicating the debit or distribution. Include [equal shares for non-abandoning participants](07-economy.md#abandonment-and-redistribution) in the same settlement.

The funded queue uses a delegated journal with the pot held on Solana. It does not make a separate SPL transfer for each combat action. The in-match balance display must distinguish credited rewards from final settlement. The Ephemeral SPL Token variant is outside the approved scope.

## Protection against manipulation and collusion

- Validate positions, damage, and objectives authoritatively.
- Give every economic event a unique ID. Make processing idempotent to prevent duplicate payments from retries or replays.
- Monitor coordinated abandonment and detect abusive coordination while distinguishing it from cooperation permitted by the game rules.
- Test detection and response rules before enabling automatic sanctions.

---

[The Divine Treasury System](07-economy.md) · [MVP scope](09-mvp-scope.md) · [Reconnection, failures, and safe settlement](10-reconnection-and-failures.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
