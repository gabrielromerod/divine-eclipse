# Reconnection, failures, and safe settlement

This section defines player recovery, abandonment, and how to return USDC after a verifiable server failure.

Source: design doc §10 · [Spanish original](source/Divine_Eclipse.es.md)

The server enforces the grace period and restores local match state using [SQLite](20-database.md). [Restart evidence](22-diagnosis.md#recovery-checks) covers local simulated play. The [Huawei rehearsal](22-diagnosis.md#server-restart-on-the-huawei) verified the same simulation step and 60 seconds of fresh grace after 74 seconds of downtime. The [WebGL cancellation](devnet-evidence.md#w02-funding-refund) verified a refund before play. Recovery from a crash during a funded fight and Android wallet approval remain unverified.

## Disconnections

- A player has 60 seconds to reconnect.
- During combat, the character remains on the map and vulnerable. During preparation, the no-elimination rule still applies.
- On reconnection, restore the authoritative match state.
- Unity [checks a voluntary exit with the server](decisions/2026-12-17-online-exit-review.md). If the forfeiture, protected stake, ticket or carried loot changed after confirmation, the request fails and the player can review the new amounts. A rejected request causes no forfeit. This check never changes the 60-second deadline.
- A temporary disconnect grants no automatic refund. Preserve credits during the reconnect window.
- Leaving voluntarily or failing to reconnect within 60 seconds constitutes abandonment. Eliminate the player immediately in combat or at combat start if abandonment occurs during preparation.
- Abandonment forfeits every credited match reward, including altar ticks, contracts and secured loot. The ticket is not refunded. Under the [paid armor decision](decisions/2026-12-16-paid-armor.md), the player keeps their intact paid armor, capped at the original stake. Unsecured loot drops on the map. Combat elimination alone preserves earnings.
- Immediately move the balance to a unique, idempotent rollup forfeit entry. Divide it equally among all other participants who did not abandon using [largest remainders](07-economy.md#usdc-precision-and-rounding). Pay these shares once in the same end-of-match settlement after undelegation. If everyone abandons, return intact armor first and divide the rest in proportion to original entries as specified in [§7](07-economy.md#abandonment-and-redistribution).
- Recover from authoritative state and available checkpoints without duplicating rewards.

### Server downtime

A room journals the cast buffer and target hint values its fight started with, and recovery replays the room with those values even if the [server switches](decisions/2026-12-21-latency-netcode.md#switches) changed in between. Freeze every active clock, including reconnect windows. A player who was already offline keeps their remaining time. A previously connected player gets a fresh 60 seconds after restoration. Downtime never counts toward abandonment. Cancel under the rules below if downtime exceeds ten minutes or if recovery cannot preserve money exactly. See the [recovery decision](decisions/2026-12-17-online-recovery.md).

The [simulated phone test](22-diagnosis.md#physical-four-seat-recovery) resumed after a USB interruption. The handset accepted a contract after reconnecting and received its earnings at settlement.

## Settlement delays

The [rollup decision](decisions/2026-12-17-online-ledger.md) keeps the game playable on the local ledger during an outage. Show the pending amount and reason from `GET /matches/{id}/proof`. A Solana payout must wait for matching receipts, a verified event chain, an empty pot and the returned account. The server backs off between attempts. A mismatch immediately holds the room. After 15 minutes of failed verification the server stops sending for that room and records an operator alert.

Use the authenticated local `GET /operator/settlements/alerts` and `POST /operator/settlements/{id}/release` or `/cancel` routes. Release rechecks proof. Cancellation cannot replace a potentially accepted settlement. Reconcile the signature first. A deposit found after funding timeout joins the same verified refund. The [late-receipt rehearsal](22-diagnosis.md#funding-expired-with-two-deposits) returned exactly two entries after a four-seat timeout in isolated test VMs. [Duplicate signature tests](22-diagnosis.md#receipt-conflicts) verify immediate holds and rechecks on release.

If a review changes the outcome, the client [refreshes the receipt](decisions/2026-12-17-online-receipt-refresh.md) before showing the wallet transfer. A voided provisional payout contributes nothing to the player's earnings or place. Check the [four-seat cancellation exercise](22-diagnosis.md#cancellation-after-a-provisional-result) for the refund amounts.

## Cancellations after a verifiable server failure

A verified cancellation follows these rules instead of abandonment. Live rollup credits remain provisional until wallet settlement. The partial case concerns interruption of the single settlement.

| Settlement state | Treatment |
| --- | --- |
| No rewards settled | Refund tickets in full and invalidate the canceled match’s provisional credits. Under the [paid armor decision](decisions/2026-12-16-paid-armor.md), also return every armor stake in full. |
| Some rewards settled | Preserve settled rewards. Return the entire remaining balance in proportion to participants’ original entries. Invalidate all unsettled provisional credits from the canceled match. |

Do not charge the operating reserve on a verifiable server failure. Include any reserve still in custody in the balance to return.

### Refund calculation

- **Refundable balance** = initial pot − rewards already settled.
- **Individual refund** = refundable balance × (individual ticket / total ticket contributions).

In the MVP example, **8.00 USDC − 1.20 USDC = 6.80 USDC**. Dividing the balance equally among the four players gives each a refund of **1.70 USDC** in addition to any rewards already received.

Every payment and refund must be idempotent. Settled rewards plus refunds must equal the original pot. Allocate rounding remainders using the [largest-remainder method](07-economy.md#usdc-precision-and-rounding) in §7.

The [atomic program](../programs/README.md) has no partial state. An unsettled cancellation requires a zero reserve and the exact amount received from each seat. Verify the partial case before enabling any path with partial settlement. These rules apply to the MVP with test USDC on Devnet, which has no real monetary value.

---

[The Divine Treasury System](07-economy.md) · [Architecture](08-architecture.md) · [MVP scope](09-mvp-scope.md) · [Open items](11-open-items.md) · [Documentation index](README.md)

## Playtest candidate

The local candidate gives humans 60 seconds to sign and up to 15 seconds for submitted tickets to confirm. An incomplete funded room follows the existing refund path. Simulated rooms replace unpaid players with bots when a human has paid. See the [decision](decisions/2026-12-21-playtest.md) and [release notes](playtest/README.md).
