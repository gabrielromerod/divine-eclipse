# Match receipts after outages · December 17, 2026

## Context

A settlement may be confirmed while its RPC response is lost. An equal total can conceal a wrong refund. The journal commits in sequence, with a final sealed return.

## Decision

A cancellation before any transfer returns each confirmed deposit to its own seat with zero reserve. The program applies all four payouts atomically. Keep the partial-settlement rule for any future path capable of partial delivery.

Before sending, compare the durable request with the match, append-time event proofs, checkpoint order, transfer IDs and current chain state. Confirm the ordered base commits and returned journal before settlement. Resolve ambiguous results from chain state and signatures. An unavailable result can delay a payment. A mismatch must hold it. A retry keeps the original transfer ID.

## Consequences

A closed program room cannot be paid again. The operator must resolve holds. The server must prove the existing transaction before accepting its receipt. No local-only Solana payouts are permitted.

## Source section

[Cancellation and outage rules](../10-reconnection-and-failures.md) · [Rollup verification](2026-12-17-online-ledger.md) · [Program constraints](../../programs/README.md)
