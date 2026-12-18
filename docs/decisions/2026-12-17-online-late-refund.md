# Verify late payment receipts during cancellation · December 17, 2026

## Context

The real-time worker can see a transaction after the funding deadline even when the original payment landed before it. A full four-seat settlement test will not catch a missing refund when only two seats paid.

## Decision

[Exercise the release API](../../server/tools/chain/refund-lab.mjs) with a private SQLite file, four disposable identities and no external RPC. Accept the first payment including one test USDC of armor. Apply the second payment in the VM and withhold the receipt through the 60-second deadline. Leave a third quote unsigned and the last seat untouched.

During the outage, no transfer can proceed. Reconcile the second payment when the VM can return its receipt again. Suppress the first settlement reply as well. Require both paid seats to receive exactly their entry value once and both unpaid seats to receive nothing.

## Consequences

Compare the independent event digests and ledger root with the VM settlement request. Check the transfer queue, results, history and client proofs. No platform reserve is charged. The [cancellation report](../../server/tools/chain/refund-report.mjs) is separate from the successful match audit so an incomplete room can never count toward the 20 slots.

## Source section

[Funding and cancellation](../10-reconnection-and-failures.md) · [Reconciliation](2026-12-17-online-reconciliation.md)
