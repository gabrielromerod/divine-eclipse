# Preserve checkpoint order across clock advances · December 17, 2026

## Context

A simulated match on the dual-mode API paid its local balances while the test rollup was offline. One operator request advanced preparation from 0 to 120 seconds. The server recorded one checkpoint at 120. Both the immediate retry and a later release correctly rejected this as `CHECKPOINT_CHANGED_1`. The normal one-second scheduler and MatchLab runs had recorded the expected sequence.

## Decision

Advance the manual clock under the same director lock as its rooms. For a running room, process elapsed logical seconds in order, including expirations, objective updates, journal actions and checkpoints. Record the event count at each boundary. A restored room first excludes process downtime. No synthetic combat input or retroactive change to an existing record is permitted.

## Consequences

A 120-second jump during preparation must produce checkpoints at 30, 60, 90 and 120 seconds. Keep the [proof validation](../../server/src/Divine.Persistence/ProofStore.cs) strict. Simulated settlement remains available during an outage. A verified recovery adds its proof without paying or recording a win twice. Report zero pending wallet units for simulated rooms, even when their proof is delayed. The simulated wallet has already received its local settlement. A funded payout still needs a verified return.

## Source section

[Checkpoint order](../08-architecture.md#approved-integration--delegated-ledger) · [Downtime and settlement](../10-reconnection-and-failures.md) · [Outage regression](../../server/tests/Divine.Tests/Api/SimulatedOutageTests.cs)
