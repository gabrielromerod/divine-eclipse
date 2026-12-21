# Online movement and combat feedback · December 20, 2026

## Context

Players reported lag and hits that appeared to have no effect against bots. A reproducible test at five metres hit a stationary target but missed the same target moving sideways. Clicking the arena also selected the nearest rival regardless of the pointer position.

## Decision

In online matches, click a rival to prioritize it or hold Space for the closest valid target. Basic projectiles lead a moving target once at release and continue in a straight line. Targets can still dodge. Existing range, cover, cooldowns, armor and the preparation HP floor still apply. A cyan number shows remaining armor when a hit reduces durability.

Use [compact snapshots](../15-api-guide-for-unity.md#5-playing-over-the-websocket), local movement prediction with correction from server positions, and interpolation for other units. Show client FPS, WebSocket round-trip time and variation in snapshot arrival intervals. Detect silent connections after five seconds and retry with backoff within the existing reconnect window. Limit web pixel density and shorten web shadow distance to 32 metres.

## Consequences

Old clients continue with full snapshots. Simulated and Devnet matches share combat rules. No financial event depends on client prediction. Server tests cover motion, armor, HP, concealment and reconnect baselines in [RealtimeCombatTests](../../server/tests/Divine.Tests/RealtimeCombatTests.cs).

In the San Francisco simulated room m3, a headless client observed 20.3 updates per second in its first 100 frames, averaging 1,008 JSON characters against a sampled full frame of 2,806. One rival bot took four 75 HP hits down to 950 HP. The client received 202 frames over two connections with no protocol errors. This measures transport and combat only. Browser frame rate and player perception need a separate check.

## Source

Player feedback and the approved online optimization request. See [combat](../04-pantheons-and-champions.md) and [reconnection](../10-reconnection-and-failures.md).

## Release verification

- The .NET Release test run passed 293 of 293 tests. Unity 6000.7.0f1 Edit Mode passed 141 of 141 tests.
- Unity built the three-scene WebGL player with zero errors and seven warnings. The compressed WASM downloaded from [the demo](https://64.23.177.184/play/) matched the build SHA-256 `5c9aa7eac5ee230e5f426bb09db085a6671aa5fd8fbc001a03a19b75666d1ae7`.
- Both simulated and signed Devnet challenge verification and profile reads passed. The Devnet test used an ephemeral signing identity. It did not exercise the browser extension or submit a new transfer.
- Three local simulated clients joined the normal shared queue. No fourth seat joined during the retest window. The clients withdrew without starting another match.
