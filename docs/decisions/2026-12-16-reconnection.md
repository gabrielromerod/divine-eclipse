# Reconnection and abandonment

Recorded 2026-12-16 from the design document.

## Context

A disconnected player may return while the match continues.

## Decision

Allow 60 seconds to reconnect. Keep combatants vulnerable and preserve preparation protections. Restore authoritative state using available checkpoints without duplicating rewards.

## Consequences

Eliminate for abandonment on timeout in combat or at combat start after a preparation timeout. Preserve secured Gold, apply normal loot rules, and grant no automatic refund.

## Source section

[Design doc §10 · Reconnection, failures, and safe settlement](../10-reconnection-and-failures.md) · [Spanish original](../source/Divine_Eclipse.es.md)

> **Update · December 16, 2026.** The [wallet USDC decision](2026-12-16-wallet-usdc.md) supersedes conflicting currency, altar, abandonment and payment terms. All other rules in this record stand.
