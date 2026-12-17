# Restore play without charging for server downtime

Approved on December 17, 2026 for the online release. See [verification status](../22-diagnosis.md).

## Context

The baseline lost active matches on restart and accepted late reconnects.

## Decision

Checkpoint the authoritative match and economic events in SQLite with versioned migrations. Freeze match, zone, altar, contract and reconnect time during downtime. Give previously connected humans 60 seconds to return. Preserve the exact remaining window for previously disconnected humans. Only running match time may trigger abandonment.

## Consequences

Downtime over ten minutes or unsafe financial recovery requires verified cancellation under §10. Record cancelled matches. Never forfeit earnings because of downtime. Preserve event identity across replay.

## Source section

[§10](../10-reconnection-and-failures.md) · [§19](../19-solution-architecture.md) · [§20](../20-database.md)
