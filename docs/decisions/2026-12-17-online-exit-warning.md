# Keep exit estimates current · December 17, 2026

## Context

In [m7](../22-diagnosis.md#exit-after-a-cold-start), combat continued behind the exit confirmation. Three armor pieces broke and the player earned an altar tick before leaving. The warning still showed the first estimate. A Unity Play Mode regression reproduced this by changing armor and earnings with the dialog open.

## Decision

Calculate the estimate from the latest personal balance, intact armor, stake, carried items and configured ticket. Refresh the open prompt when these values change. If a new value arrives before the tap is handled, present it for review. Dismiss the prompt when the player can no longer leave through this action. Keep the server as the source of the actual settlement amount.

## Consequences

No extra network request is needed for a refresh. The server can still process an event in transit. The exit notice and receipt use recorded transfers. A full armor break must reconcile as zero returned and cannot pass the D05 intact-return test.

## Source section

[Forfeiture and return](../10-reconnection-and-failures.md) · [Pending seat recovery](2026-12-17-online-abandoned-seats.md)
