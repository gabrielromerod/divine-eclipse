# Refresh provisional receipts after review · December 17, 2026

## Context

The worker may cancel a held Solana match after the server has published provisional results. The socket result is then older than the final refund. [The operator rehearsal](../../art/evidence/online/maintenance/operator-review.json) returned 3.00 test USDC to the first player after initially showing 2.80. Updating just the signature would associate it with the wrong amount.

## Decision

For a funded game, reread the signed-in player's settlement after a proof change and before presenting a final transaction. Fetch the proof first. Resolve the amount, outcome, ledger entries and final placement from the same match. A payer may see a ticket included late in a cancellation. Show the refund, including their confirmed stake, and separate any voided provisional credit from the actual transfer in activity.

An authenticated cancellation for the same match may replace a provisional Solana result. A final confirmed receipt, a simulated result and ordinary phase changes cannot use this exception. A disputed or unpaid receipt never establishes a wallet transfer. Preserve the active screen if the player navigated away while waiting. Exclude provisional Solana results from career totals until the transfer confirms. An anchoring delay alone does not withhold a simulated result.

## Consequences

Results and settlement can open the cancellation explanation. History detail can refresh in place. Unchanged pending receipts still use one polling request. No extra signatures, mutations, wallet prompts or new server endpoints are needed. The existing server refund policy and 15-minute limit remain in force.

## Source section

[Failures and cancellation](../10-reconnection-and-failures.md) · [Unity screens](../17-client-states-and-screens.md) · [Immediate holds](2026-12-17-online-worker-conflicts.md)
