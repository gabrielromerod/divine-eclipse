# Hold a reused worker signature immediately · December 17, 2026

## Context

The stored attempt log already protects a signature from reassignment. When the worker prepared a signature that belonged to another operation, SQLite rejected the update. The worker grouped that exception with transport failures. Two [regression cases](../../server/tests/Divine.Tests/Chain/ReceiptConflictTests.cs) reproduced a delay with automatic retry, one within the room and one across rooms.

## Decision

Treat `SIGNATURE_REUSED` and `PAYMENT_MISMATCH` from the rollup worker's checked persistence path as verification failures. Hold the room, record a single operator alert and retain the existing receipt. No newly prepared job can broadcast during the hold. A concurrent version change still requires a fresh read. A temporary outage still follows the 15-minute recovery policy.

Keep the input path separate. This decision does not let a malformed client submission freeze another player's room. Only a conflict encountered by the worker during its own verified operation triggers this hold.

## Consequences

An operator can release a hold for re-verification. A repeated conflict must hold again. Only a new, consistent result can settle the room. No schema, client protocol or economic rule changes.

## Source section

[Settlement delays](../10-reconnection-and-failures.md#settlement-delays) · [Reconciliation](2026-12-17-online-reconciliation.md) · [Worker](../../server/src/Divine.Api/Chain/RollupRunner.cs)
