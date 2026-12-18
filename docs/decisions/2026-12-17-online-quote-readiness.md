# First payment quote and private recovery tests · December 17, 2026

## Context

The API can answer a startup health check before its first treasury observation. In a new private room, one headless player received `409 TREASURY_RESERVE` before any ticket was offered. Ending the client session then could strand the other three players until the funding deadline.

## Decision

Keep the [server reserve requirement](2026-12-17-online-reserve.md). After the independent preflight, allow the [headless client](../../server/tools/chain/headless-players.mjs) five waits of 200, 400, 800, 1,600 and 2,400 milliseconds for that exact initial response. Stop on a persistent shortfall or a different error. End the grace period as soon as the server acknowledges the request. Never use it to resubmit a signed transaction.

Run supplemental recovery tests against a disposable loopback instance of the Release API and private SQLite storage. Use the real HTTP, WebSocket and worker boundaries. Replace network settlement with isolated VMs. Use only in-memory test identities for the player signatures. Keep this outside the server assembly and the [acceptance allocation](2026-12-17-online-acceptance.md).

## Consequences

The reserve and 60-second payment window are unchanged. A cold process can finish its first observation before the test gives up. The recovery fixtures provide no live receipt. The production transaction checker must reject every substitute authority.

## Source section

[Entry and settlement](../18-money-flow.md) · [Process tests](../22-diagnosis.md#outages-in-the-release-process)
