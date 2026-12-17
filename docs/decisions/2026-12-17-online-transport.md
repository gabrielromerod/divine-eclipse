# Online connections and device builds · December 17, 2026

## Context

A USB-connected test device needs a local route to the server. Remote clients carry sessions over HTTP and WebSocket, and a failed radio link can leave a socket open with no incoming snapshots.

## Decision

Allow HTTP and WS only at localhost and 127.0.0.1. Use HTTPS and WSS remotely. Reject user information, query parameters, fragments and non-root server paths. Android also receives a network security configuration and targets the Phantom package for Mobile Wallet Adapter. Register the iOS callback scheme. Prompt for a fresh wallet connection after a cold launch.

Wait for the server welcome and a usable snapshot on rejoin. Reopen after a silent stream or failed handshake. This transport timeout cannot abandon a player.

## Consequences

Use Android port reversal on USB. A phone in airplane mode can retain the USB route, so tests must interrupt the stream itself and verify the server observed a disconnect. Only the server evaluates the reconnect deadline. Keep operator and test controls private.

## Source section

[Recovery](../10-reconnection-and-failures.md) · [Client](../17-client-states-and-screens.md) · [Platform references](../references/sdk-versions.md)
