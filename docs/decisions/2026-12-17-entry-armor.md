# Preserve entry prices independently of equipped armor

## Context

A combat restart reproduced a failed loadout check. Two bots had won armor after entering at zero stake. The running equipment and the snapshot of what they paid shared the same array.

## Decision

Copy each loadout at the entry boundary and when building the equipped set. Restore paid slots from the independent, checksummed entry manifest when it describes the same room, roster and paid seats. Before any transfer, compare each ticket plus stake with the immutable incoming ledger entries.

## Consequences

A cache, repair, purchase or break may affect equipment and payouts. None can change a ticket receipt or retroactively charge an entry stake. An unresolved price mismatch stops verification. The [regression test](../../server/tests/Divine.Tests/LoadoutSnapshotTests.cs) covers array ownership and restoration.

## Source section

[§7](../07-economy.md) · [§10](../10-reconnection-and-failures.md) · [recovery decision](2026-12-17-online-recovery.md)
