# Server combat, bots and network settings

## Context

The team wants real multiplayer matches that can also be completed with non-real players, and a server that other computers can join through a configured address.

## Decision

- The server runs the fight. It compiles the client's engine-free arena rules unchanged, so practice and match share one set of rules. Numbers are exported from the Unity asset to `server/data`.
- Armor absorbs damage from other players until a piece breaks (rule G4: damage splits equally across intact pieces). Durability follows the existing curve. A broken piece pays attackers by damage dealt (70/20/10). Zone and creature damage bypasses armor.
- A death with no attacker credits the last player who damaged the victim within 10 seconds, otherwise the armor goes to the Ascension fund (rule G9). At the time limit, survivors rank by damage dealt (rule G10).
- Bots fill empty seats. A bot is a roster entry whose ticket the house pays from the test faucet, so the pot closes at zero. Bots can win and keep that test money in the simulated bank. A bot win is not recorded in profiles. Bots start after `BotFillSeconds` of waiting or at once with `fillBots`.
- Objectives are proximity actions checked once a second: loot is picked up within 2.2 m, secured inside any sanctuary, an open Altar of Faith pays a tick every 5 s while standing on an altar (the player is accepted automatically), the Lost Relic contract completes on reaching its point, and the relic needs one capturer alone within 4.7 m for 20 s. Divine Alliance stays operator-driven until it has a screen.
- Host and port come from `.env` (`DIVINE_HOST`, `DIVINE_PORT`).

## Consequences

Matches with bots are test-money practice, not wagers between people. The server's ground has no scenery yet, so walls and rocks in Unity are not collision on the server.

## Source

Design sections 8 and 10 of the system map ([13](../13-system-map-and-endpoints.md)), gaps G4, G9 and G10.
