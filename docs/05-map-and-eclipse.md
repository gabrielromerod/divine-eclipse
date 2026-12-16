# Map and eclipse

This section describes the arena, regional hazards, and the eclipse’s effect on the safe zone.

Source: design doc §5 · [Spanish original](source/Divine_Eclipse.es.md)

| Region | Setting |
| --- | --- |
| North | Greek Olympus |
| East | Japanese shrines |
| South | Inca Empire |
| West | Egyptian desert |
| Center | Eclipse Sanctuary, a neutral zone |

Each region has its own visual identity, mechanics, and environmental conditions. Champions spawn around the central zone, find their starting resources there, and then spread out. The MVP map measures **120 × 120 meters**.

## Arena layout

- 4 regional altars, one per pantheon.
- 4 regional sanctuaries for securing loot, one per region.
- 1 central Eclipse Sanctuary.
- At least 2 access points per region.

## Advanced environmental mechanics

| Region | Base mechanic | Dynamic event |
| --- | --- | --- |
| Greek Olympus | Electrical discharges in marked areas | Each lightning strike deals 8% of maximum health as damage |
| Japanese shrines | Temporary concealment zones | Fog for 20 seconds |
| Egyptian desert | Reduced visibility | Sandstorm for 20 seconds |
| Inca Empire | Elevation changes, terraces, and alternate routes | Landslides block paths for 15 seconds |

Regional events trigger every 90 seconds with a 5-second warning. They affect all characters equally. No pantheon has exclusive immunity, and events cannot eliminate anyone during preparation. Validate the specific patterns of impacts, distribution, and route closures during testing.

## Safe zone

From minute 5, the eclipse gradually shrinks the safe zone. Outside it, champions take increasing environmental damage based on their maximum health.

| Minute | Safe-zone radius | Damage per second (% of maximum HP) |
| ---: | ---: | ---: |
| 5 | 85 m | 1% |
| 7 | 55 m | 1.5% |
| 9 | 40 m | 2% |
| 11 | 25 m | 3% |
| 13 | 12 m | 4% |
| 15 | 3 m | 6% |

The radius decreases and damage increases gradually between these milestones. These initial parameters are approved and subject to validation during playtesting.

---

[Pantheons and champions](04-pantheons-and-champions.md) · [Match flow](06-match-flow.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
