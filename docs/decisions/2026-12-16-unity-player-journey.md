# Unity player journey and mock match recovery

## Context

Players need to learn the map and understand the wallet model without connecting to a game server. The team also needs to show planned features without confusing them with current server behavior.

## Decision

The default mock follows the current four-seat server. One local player faces three bots. If multiple champions survive sudden death, the mock automatically simulates the operator's existing finish action after the server tiebreak order is ready. Live waits for the actual server. Restore the mock account, tutorial, active match, and settlement after an app restart.

The mandatory narrated tutorial teaches the current rules and traces a reward from the objective through settlement. Explain the possibility of gains and losses in the future wallet design. All funds in this build are simulated test USDC with no monetary value.

The hidden demo supports autoplay, manual control and chapter jumps. Keep future mechanics and forced failures isolated from player balances. Preserve free practice. A dropped socket alone cannot trigger a client-side forfeit. Demonstrate the planned disconnect expiry in the guided scenario.

## Consequences

Use one UI Toolkit experience with a single backend boundary. Keep mock, demo and connected data separate. Reconcile replayed ledger events by ID. Protect the existing HTTP and WebSocket clients. Leave the server, economy parameters, and landing page unchanged.

## Source section

[Approved player journey](https://chatgpt.com/space/page_93773d6b55a48191979edf75518f1605) · [Prototype rules](2026-12-16-server-combat-and-bots.md) · [Unity API](../15-api-guide-for-unity.md) · [Recovery design](../10-reconnection-and-failures.md)
