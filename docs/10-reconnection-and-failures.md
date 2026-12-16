# Reconnection, failures, and safe settlement

This section defines player recovery, abandonment, and how to return Gold after a verifiable server failure.

Source: design doc §10 · [Spanish original](source/Divine_Eclipse.es.md)

## Disconnections

- A player has 60 seconds to reconnect.
- During combat, the character remains on the map and vulnerable. During preparation, the no-elimination rule still applies.
- On reconnection, restore the authoritative match state.
- A disconnect grants no automatic refund and does not remove secured Gold.
- If the 60-second window expires during combat, eliminate the player for abandonment. If it expires during preparation, apply the elimination when combat begins. In both cases, the player keeps secured Gold and normal unsecured loot rules apply.
- Recover from authoritative state and available checkpoints without duplicating rewards.

## Cancellations after a verifiable server failure

| Settlement state | Treatment |
| --- | --- |
| No rewards settled | Refund tickets in full and invalidate the canceled match’s provisional credits. |
| Some rewards settled | Preserve settled rewards. Return the entire remaining balance in proportion to participants’ original entries. Invalidate all unsettled provisional credits from the canceled match. |

Do not charge the operating reserve on a verifiable server failure. Include any reserve still in custody in the balance to return.

### Refund calculation

- **Refundable balance** = initial pot − rewards already settled.
- **Individual refund** = refundable balance × (individual ticket / total ticket contributions).

In the MVP example, **800 G − 120 G = 680 G**. Dividing the balance equally among the four players gives each a **170 G** refund in addition to any rewards already received.

Every payment and refund must be idempotent. Settled rewards plus refunds must equal the original pot. Allocate rounding remainders using the [largest-remainder method](07-economy.md#gold-precision-and-rounding) in §7.

Verify the cancellation flow for partially settled matches before enabling it. These rules apply to the MVP with test Gold on Devnet, which has no real monetary value.

---

[The Divine Treasury System](07-economy.md) · [Architecture](08-architecture.md) · [MVP scope](09-mvp-scope.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
