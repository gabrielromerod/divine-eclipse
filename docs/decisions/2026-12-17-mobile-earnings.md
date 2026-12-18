# In-match earnings on mobile · December 17, 2026

## Context

In [m4 on the Huawei](../22-diagnosis.md#physical-four-seat-recovery), the [Forge](../../art/evidence/online/phone/m4/PriorHint.jpg) suggested adding test funds when the champion had zero match earnings. The altar card showed the [contract total](../../art/evidence/online/phone/m4/AllTicks.jpg) alongside the player's lower [provisional balance](../../art/evidence/online/phone/m4/First.jpg). Both figures were correct.

## Decision

Keep the server's `BALANCE_SHORT` code. The match screen must explain that only provisional earnings buy plates. Entry keeps the ticket and stake guidance. Label altar progress as the total for all players. Use the existing English table for the Forge, network errors and contract panel.

## Consequences

The player can distinguish a wallet shortage from insufficient earnings. Progress still comes from the server's per-contract totals. Costs, expiry, tick intervals, distribution, and wallet settlement are unchanged.

## Source section

[Shop and rewards](../07-economy.md#server-prototype) · [Player journey](../17-client-states-and-screens.md#match-recovery)
