# Delegated match ledger

Recorded 2026-12-16 from the design document.

## Context

The pot stays in Solana custody while match balances change.

## Decision

Delegate match state and the ledger to MagicBlock. Pair validated credits and budget changes in one non-repeatable operation. Commit checkpoints every 30 seconds, confirm final state, undelegate, and settle on Devnet.

## Consequences

Distinguish credits from final settlement. Give events and settlements unique IDs for safe recovery. Validate the commit workflow with MagicBlock.

## Source section

[Design doc §8 · Architecture](../08-architecture.md) · [Spanish original](../source/Divine_Eclipse.es.md)

> **Update · December 16, 2026.** The [wallet USDC decision](2026-12-16-wallet-usdc.md) supersedes conflicting currency, altar, abandonment and payment terms. All other rules in this record stand.
