# Pick from all 16 champions

Status: **proposed by the gameplay request, needs team consensus** because it widens the [MVP's four champions](../09-mvp-scope.md).

## Context

The [champion pick](2026-12-16-champion-pick.md) offered four champions. The practice screen built for the arena already shows all 16 with portraits, numbers and actions, and the combat data already contains all 16. The menu used a plain four-button list instead.

## Decision

- The pick offers all 16 champions, four per pantheon. The server still deals each player a different pantheon at random, so a four-player room always has one player per pantheon.
- Picking a champion of another player's pantheon swaps pantheons with that player: they receive a champion of the pantheon the picker leaves. Picking inside one's own pantheon only changes the champion.
- A pick still locks. A pantheon whose player locked cannot be taken (`CHAMPION_TAKEN`), so all four of its champions show as taken by that player.
- `GET /matches/{id}/champions` lists 16 rows with `pantheon`, `takenBy` and `mine`. `POST /matches/{id}/pick` accepts any of the 16 names.
- The Unity menu reads portraits, icons and combat numbers from the arena catalog, so there is one source for what a champion looks like.

## Consequences

- Balance is untested for the 12 champions beyond the MVP's four. Competitive acceptance stays open.
- The alliance phase still works per pantheon, since there is one player in each.

Source sections: [§4 Pantheons and champions](../04-pantheons-and-champions.md), [§3 Game mode](../03-game-mode.md).
