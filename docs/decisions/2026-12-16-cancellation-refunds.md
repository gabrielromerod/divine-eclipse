# Server failure and refunds

Recorded 2026-12-16 from the design document.

## Context

A verifiable server failure may cancel a match before or after some rewards settle.

## Decision

Keep settled rewards, invalidate unsettled provisional credits, and return the remaining pot including the uncharged operating reserve in proportion to original tickets. Refund full tickets if nothing settled.

## Consequences

Process payments and refunds idempotently. Use largest remainders to conserve the original pot. Verify partial cancellation before enabling it.

## Source section

[Design doc §10 · Reconnection, failures, and safe settlement](../10-reconnection-and-failures.md) · [Spanish original](../source/Divine_Eclipse.es.md)

> **Update · December 16, 2026.** The [wallet USDC decision](2026-12-16-wallet-usdc.md) supersedes conflicting currency, altar, abandonment and payment terms. All other rules in this record stand.
