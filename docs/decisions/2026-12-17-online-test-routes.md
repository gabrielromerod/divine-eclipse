# Route automated players on the public arena · December 17, 2026

## Context

During the [first standalone network rehearsal](../../art/evidence/online/maintenance/lab-actions-before.json), a player sent stop commands for 144.73 seconds without an attack or ability. Another requested the same direction for 141.37 seconds. The steering loop turned by a fixed angle after a single short step and could return to the same obstacle. The old logs show commands only. They cannot identify a specific wall or a hidden rival.

## Decision

Use the [static walkability grid](../../server/data/navigation.bin.gz) exported from Arena_MVP and require the digest of the matching layout. Plan conservatively around both collapsible passes. Choose targets only from an ordinary player's WebSocket view. Keep a direct route when possible. When an obstacle intervenes, follow connected cells and skip ahead only along clear segments. Search within the safe zone when visible objectives run out.

Track travel progress across snapshots so that a blocked player can turn away. Allow a player to stand still while holding an altar or the central relic. The [separate command audit](../../server/tools/online/action-analysis.mjs) runs after play. It reads only the disposable rehearsal database.

## Consequences

[Headless clients](../../server/tools/online/headless.mjs) still send ordinary movement and ability inputs at the rate of incoming snapshots. The production bot, Unity controls, combat rules and server remain unchanged. Compare each new run with its own champion names and enemy encounters. A difference between two randomly assigned rosters does not isolate the effect of routing.

## Source section

[Map](../05-map-and-eclipse.md) · [Authorized tests](2026-12-17-online-acceptance.md) · [Diagnosis](../22-diagnosis.md#standalone-match-clock)
