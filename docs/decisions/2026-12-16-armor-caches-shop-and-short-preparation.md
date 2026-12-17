# Armor caches, shop and a 2-minute preparation

## Context

Players without a stake could not equip armor, the map had no place to buy it, and the preparation was 5 minutes. The map already holds four starting caches near the center (north, east, south and west) with contents [left undefined](../11-open-items.md), and a village in each region.

## Decision

- **Preparation lasts 2 minutes.** The clock counts down from 2:00 to the fight, then counts down the time left in the match. Everything else keeps its absolute time: the Eclipse still shrinks from minute 5, contracts still issue until minute 12, the relic still appears at minute 12 and the match still ends at minute 15.
- **Four armor caches, one per region.** The first player to reach a cache turns its 0.50 USDC into armor. The money comes from the contract budget and goes straight to armor, never to earnings. The armor cap still applies. Nobody can take a cache twice.
- **Shop.** Armor is bought with earnings at a village or a sanctuary; away from one the server refuses with `NOT_AT_SHOP`. Items: light plate 0.25, reinforced plate 0.50, heavy plate 1.00 and divine plate 2.00 USDC, each spread over head, torso and legs. `GET /shop` lists them.
- **Bounty waves.** The eight loot drops appear two at a time every minute from minute 1 to minute 4, announced to everyone and shown in gold. Loot is paid from the existing loot budget, so no new money is created.
- **Sign-up.** A player chooses a nickname (2 to 20 characters) and a country from `GET /countries`, saved with `PUT /me/profile`.

## Consequences

- The contract budget loses up to 2.00 USDC to caches in a four-player match, so fewer contracts can be reserved late in the match.
- New endpoints `GET /shop`, `GET /countries`, `PUT /me/profile`, and caches, shops and `atShop` in the snapshot `world`.
- Team consensus is still needed on the 2-minute preparation and the cache funding: both change approved parameters and were requested by one team member.

## Source

[§3 game mode](../03-game-mode.md), [§6 match flow](../06-match-flow.md), [§7 economy](../07-economy.md), [open items](../11-open-items.md).
