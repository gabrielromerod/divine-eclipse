# Gold precision and rounding

Recorded 2026-12-16 from the design document.

## Context

A split may leave fractions of a minimum unit.

## Decision

Use integer minimum units only, with 100 units per G. Apply largest remainders to cooperative splits, tied prizes, and refunds.

## Consequences

Allocations must preserve the exact total. Equal remainders use a fixed, stable, program-verifiable participant order for the match. The exact criterion remains pending.

## Source section

[Design doc §7 · The Divine Treasury System](../07-economy.md) · [Spanish original](../source/Divine_Eclipse.es.md)

> **Update · December 16, 2026.** The [wallet USDC decision](2026-12-16-wallet-usdc.md) supersedes conflicting currency, altar, abandonment and payment terms. All other rules in this record stand.
