# Full roster art and detailed arena

Recorded December 16, 2026.

## Context

The [MVP art pass](2026-12-16-mvp-art.md) established a shared Humanoid skeleton, four champion models, 64 ability previews and an arena kit. The next art pass expands character production while keeping the four-player design intact.

## Decision

Build the other 12 art sets on `art/full-roster`, using Poseidon for calibration. Preserve the four original champion assets from `79eca18`. Extend the separate arena with placed objectives, lighting, baked navigation, a sky and display components that respond to external calls. Keep inference about targeting limited to configurable art. Validate the Mac Editor and defer mobile hardware tests.

## Consequences

Only the new 12 prefabs receive release events. Presentation scripts cannot issue loot, advance capture timers, trigger match events or change hitboxes. Maintain the four-champion competitive scope and the training build list. Record the starting cache ambiguity and use the class range for Neith’s shot. The design name Custodian and the Guardian objective prop refer to the same contract.

## Source section

[Champions](../04-pantheons-and-champions.md) · [Map](../05-map-and-eclipse.md) · [Flow](../06-match-flow.md) · [Contracts and loot](../07-economy.md) · [MVP scope](../09-mvp-scope.md) · [Open items](../11-open-items.md)

> **Update · December 16, 2026.** The [wallet USDC decision](2026-12-16-wallet-usdc.md) uses Guardian for the same protection contract.
