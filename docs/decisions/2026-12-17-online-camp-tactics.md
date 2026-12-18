# Keep ranged bots within camp reach · December 17, 2026

## Context

In the first physical cross-play rehearsal the support spent more than six minutes switching between two Inca camps. Three of four starts in [a controlled reproduction](../../server/tests/Divine.Tests/BotLeashTests.cs) produced 17 health resets and zero clears in 75 seconds. Backpedaling beyond the creature's leash caused it to lose interest and heal.

## Decision

Use the visible opponent and the camp's public spawn and leash to constrain the bot's attack position. Keep enough room to move until the next decision. Apply the safe-zone restriction last. Retreat, healing, player combat, movement commands, line of sight, damage, XP and rewards keep their existing rules. Start the updated simulation only between matches.

## Consequences

Compare the same positions and the three difficulty levels. Include the combat project explicitly in the .NET solution so Release-mode fixtures use Release-mode combat. Use the same simulation assembly for the API and the private match lab. Existing settled matches keep their recorded payouts.

## Source section

[Bot calibration](../22-diagnosis.md#bot-calibration) · [Terrain and camps](../05-map-and-eclipse.md#terrain-and-trails) · [Online modes](2026-12-17-online-modes.md)
