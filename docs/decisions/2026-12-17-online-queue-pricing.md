# Check slot prices before seating a player · December 17, 2026

## Context

A four-seat signing test sent a total of 1.00 test USDC without specifying armor slots. The old default split created values of 333,333, 333,334 and 333,333 units. The queue accepted these values but the funded payment intent correctly refused them. Unity already supplies all three prices.

## Decision

Validate a missing slot list using the existing equal split before admitting a human to either online queue. Accept the split only if each value appears in the same approved tier list. For an uneven loadout supply three prices in head, torso and legs order. Reject invalid selections with `BAD_LOADOUT` before assigning a seat. Preserve the total cap and the ability to select armor before payment.

## Consequences

No slot is chosen on the player's behalf for an ambiguous total. A 1.00 torso choice uses `[0,1000000,0]`. A zero stake and legal equal splits keep working without a slot list. Training, bot choices, accepted match data and ticket prices stay unchanged.

## Source section

[Approved online rules](2026-12-17-online-rules.md) · [Queue and payment](../15-api-guide-for-unity.md#4-from-queue-to-match) · [Signed API tests](../../server/tests/Divine.Tests/Api/SignedSeatTests.cs)
