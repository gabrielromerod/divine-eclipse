# Armor items chosen per slot, after the hero

Status: proposed. It changes an approved rule, so it needs team consensus before it is final.

## Context

The approved rule lets a player stake 0 to 15 USDC before the match and spreads it evenly over three armor pieces ([economy](../07-economy.md#usdc-precision-and-rounding)). Players saw only a slider, and the armor felt like a number, not like equipment. The team wants armor to be items with a theme per culture, chosen after the hero.

## Decision

1. Matchmaking no longer asks for a stake. The player joins the queue with stake 0.
2. After the hero is picked, and before paying, the player chooses one item for each slot: head, torso and legs.
3. Every slot offers four tiers: Sencillo (0 USDC), Plata (1), Oro (3) and Divino (5). Each item has the name of its pantheon piece plus the tier.
4. The three chosen values are the stake. The maximum is 15 USDC, the same cap as before, so the money rules do not change.
5. The value of a piece is what breaks and passes to the attackers. Durability keeps the approved curve, applied to the value of each piece.
6. The choice is locked when the ticket is paid. Before that it can be changed any number of times.

## Consequences

- API: `POST /matches/{id}/loadout` with `{"pieces":[head,torso,legs]}`, and `GET /matches/{id}/armor` returns `slots` with the options of each slot. Refusal code `BAD_LOADOUT`.
- Bots no longer take the stake of the first player. They join with the default even split of the stake they were given, which is 0.
- Pieces can have different values, so the three pieces of a player no longer break for the same amount. The pot still closes at exactly zero; the end-to-end test checks it.
- Tier prices and names are display and balance choices that the team can change in `ArmorTiers`.
- Icons are drawn by code until the team has art.

## Source

[Economy](../07-economy.md) and [open items](../11-open-items.md). It supersedes the stake slider of the first design.
