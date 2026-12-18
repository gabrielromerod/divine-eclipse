# Check an exit at the server · December 17, 2026

## Context

During the [remote handset match](../22-diagnosis.md#remote-android-settlement), a second altar credit arrived in the final frames of an open confirmation. The last rendered estimate and the receipt agreed. An event can also land after the tap and before the server processes it. Another timing risk is a request to cancel funding arriving after collection.

## Decision

Unity submits the kind of departure and the exact displayed loss, protected armor, ticket and carried pickup count to a dedicated player route. Compare all four values under the same lock that applies abandonment. Use integer base units. The ledger determines the amounts. Only an unpaid seat in Funding may use the cancellation choice. Reject a stale review with `EXIT_CHANGED`, keep the player in the match and require a new decision. Never retry an exit automatically or fall back to the older route when the server lacks this check.

## Consequences

The existing bodyless route and WebSocket command remain available to legacy clients. They cannot supply this guarantee. An accepted leave replays from its original journal action without replaying the UI check. Rejections produce no journal action or forfeit. Disconnect expiry remains a server decision. The [existing estimate refresh](2026-12-17-online-exit-warning.md) still handles changes while the dialog is open.

For the phone rehearsal, `delayexit` pauses a single outgoing review by eight seconds over the USB relay. It checks the simulated-only host and local ledger. It expires unused in 12 seconds and cannot run on a D slot. Neither request contents nor credentials enter the report. After remote tests, `loopback` restores only the fixed private address in the focused game field.

## Source section

[Abandonment and refunds](../10-reconnection-and-failures.md) · [Player endpoints](../13-system-map-and-endpoints.md) · [Unity flow](../17-client-states-and-screens.md)
