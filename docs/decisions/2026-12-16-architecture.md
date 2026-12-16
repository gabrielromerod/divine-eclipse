# Component responsibilities

Recorded 2026-12-16 from the design document.

## Context

The mobile game needs rendering, play validation, and economic settlement.

## Decision

Use Unity C# and the Solana Unity SDK, an authoritative game server, Rust/Anchor programs on Solana Devnet with a test SPL token, and MagicBlock Ephemeral Rollups.

## Consequences

Keep game validation on the server, delegated match records on the rollup, and pot custody and final settlement on Solana. The client cannot award rewards.

## Source section

[Design doc §8 · Architecture](../08-architecture.md) · [Spanish original](../source/Divine_Eclipse.es.md)

> **Update · December 16, 2026.** The [wallet USDC decision](2026-12-16-wallet-usdc.md) supersedes conflicting currency, altar, abandonment and payment terms. All other rules in this record stand.
