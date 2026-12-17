# Verified rollup settlement and operator holds

Approved on December 17, 2026 for the online release. See [verification status](../22-diagnosis.md).

## Context

Play must continue during an outage. Token payments require independent proof.

## Decision

Use an Anchor match ledger with a mode flag on MagicBlock in both modes. Commit every 30 seconds and undelegate before settlement. Record each event by ID. Simulated anchors transfer no tokens. Mark local fallback matches unanchored. Local simulation may be selected for automated tests. Show a verified explorer link for each anchored match.

## Consequences

Retry with backoff. Compare each event with the returned ledger or a verified committed prefix and durable event log. Require exact zero closure. Never pay from a local-only Solana ledger. Hold and alert on any mismatch or 15 minutes without verification. Preserve the deadline and every transfer ID. Show pending amounts and the reason. Operator release requires verification. Cancellation follows §10 after reconciling attempts. Confirm settlement once before distributing payouts.

## Source section

[§8](../08-architecture.md) · [§10](../10-reconnection-and-failures.md) · [§18](../18-money-flow.md)
