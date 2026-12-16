# Multiplayer synchronization

Recorded 2026-12-16 from the design document.

## Context

Simulation, rendering, and economic events have independent rates.

## Decision

Start the authoritative simulation at 30 Hz. Predict local movement and interpolate remote states. Target 60 FPS on supported devices with a 30 FPS mode.

## Consequences

Validate positions, damage, combat, and objectives on the server. Record verifiable economic events independently of frame and simulation rates.

## Source section

[Design doc §8 · Architecture](../08-architecture.md) · [Spanish original](../source/Divine_Eclipse.es.md)
