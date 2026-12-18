# Verify paid seats separately from standings · December 17, 2026

## Context

[Room m6](../22-diagnosis.md#physical-voluntary-exit) had four payers and three ranked champions. The SQL history projected place zero for the player who left. The old verifier required a rank for every payer and rejected the genuine local receipt.

## Decision

Keep the full roster in the deposit ledger, payout vector and account reconciliation. Match each abandoned seat to its unique forfeit event. Exclude that seat from standings and require place zero in history. Cross-check ranks, ties, roster membership and returns. A pending return is distinct from a confirmed payment. When the player has left, Home should offer a status check and the exit screen should recover the protected amount from the ledger.

## Consequences

A simulated exit can exercise the independent evidence verifier without submitting a transaction. Its fixture cannot satisfy a MagicBlock run. A new app process must reconstruct the protected amount even if the last player snapshot never arrived. Keep the existing queue and payout rules.

## Source section

[Leaving a match](../10-reconnection-and-failures.md) · [Flow and receipts](../17-client-states-and-screens.md) · [Acceptance scenarios](2026-12-17-online-acceptance.md)
