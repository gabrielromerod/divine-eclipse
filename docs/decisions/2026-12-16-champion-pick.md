# Champion pick before the match

## Context

The draft assigned one champion per pantheon at random ([§13 system 2](../13-system-map-and-endpoints.md), gaps G15 and G22). The gameplay team asked for a Dota-style pick step so players choose who they play.

## Decision

- Each player may pick one of the four MVP champions (Zeus, Ra, Amaterasu, Inti) after the room fills and before paying. The pick window is the Open and Funding states, which keep the existing 60 s payment limit.
- A pick locks that champion. Nobody else can take it (`CHAMPION_TAKEN`) and the picker cannot change it (`ALREADY_PICKED`).
- Everyone starts with a random champion. Taking a champion that its holder has not locked swaps the two, so the room always has one champion per player.
- A player who skips keeps the assigned champion. Bots never lock, so a human can take a bot's champion.
- Picking closes when the match leaves Funding. The rest of the rules (one champion per pantheon, no late joins) are unchanged.

## Consequences

- New endpoints `GET /matches/{id}/champions` and `POST /matches/{id}/pick`, and the `ChampionPicks` class in the core.
- The Unity menu shows a champion screen between the queue and the payment screens.
- The picks stay in server memory like the rest of the match state.

## Source

Gameplay team request, building on [§13 system 2](../13-system-map-and-endpoints.md) and [§14 screens](../14-screens-operator-console-and-fakes.md).
