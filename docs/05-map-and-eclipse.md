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

Each region has its own visual identity, mechanics, and environmental conditions. Champions spawn around the central zone, find their starting resources there, and then spread out. The MVP map measures [**160 × 160 meters**](decisions/2026-12-16-arena-expansion.md).

## Arena layout

- 4 regional altars, one per pantheon.
- 4 regional sanctuaries for securing loot, one per region.
- 1 central Eclipse Sanctuary.
- At least 2 access points per region.

The [practice scene](art/asset-manifest.md#map-checklist) has twelve distinct starting positions in four groups around the sanctuary. The smaller session uses the middle position of each group. [Measured routes](art/qa-report.md#navigation-and-sightlines) connect the spawns, objectives, settlements, landmarks and encounters. Both Inca passes can close together. Their alternate approaches stay open.

| Region | Landmark and route |
| --- | --- |
| Olympus | Climb past the whitewashed village to the marble temple. Olive and laurel groves flank the approach. |
| Japanese shrines | Follow the torii toward the shrine, with the castle, wooden houses and pond to either side of the road network. |
| Inca Empire | Stone stairs cross planted terraces toward the hilltop settlement and sun stone above the stream. |
| Egyptian desert | Pass the oasis and reed beds to reach the pylons and obelisk. The pyramids mark the horizon. |
| Eclipse Sanctuary | The dark, gold-inlaid center leads to all four regions. The innermost 4 m remain traversable. |

## Terrain and trails

The [terrain decision](decisions/2026-12-16-regional-terrain.md) applies to all champions. Each trail connects at both ends. Keep visible shortcuts at least 1.5 m wide and retain an alternate route during a landslide. Each region has a settlement, a landmark with a boss arena, and a forest or jungle pocket with [neutral camps](04-pantheons-and-champions.md#jungle-encounters).

| Region | Ground rule | What the player can do |
| --- | --- | --- |
| Greek Olympus | Marked storm areas off the trail deal 2% of maximum HP each second, an initial value. | Use a trail to avoid standing damage. Lightning strikes remain a separate event. |
| Japanese shrines | Bamboo groves and tall grass conceal champions. | Break target locks by entering cover. |
| Inca Empire | Terraces and elevated paths give wider vision. | Spot exposed enemies farther away. Stats and attack ranges stay unchanged. |
| Egyptian desert | Sand off the trail reduces speed by 20%. Reeds conceal champions. | Take the trail at full speed or hide in a reed bed. |

An enemy in the same patch can see the concealed champion. Attacking reveals a champion for two seconds. AI can investigate the last known point. Shots already released follow their path, and area effects can hit concealed champions. High ground does not reveal them.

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
| 5 | 113 m | 1% |
| 7 | 73 m | 1.5% |
| 9 | 53 m | 2% |
| 11 | 33 m | 3% |
| 13 | 16 m | 4% |
| 15 | 4 m | 6% |

The radius decreases and damage increases gradually between these milestones. These initial parameters are approved and subject to validation during playtesting.

---

[Pantheons and champions](04-pantheons-and-champions.md) · [Match flow](06-match-flow.md) · [Open items](11-open-items.md) · [Documentation index](README.md)

## Playtest candidate

The local playtest candidate uses narrower trunk capsules, lateral movement and a fresh server grid exported from the Unity bake. See the [decision](decisions/2026-12-21-playtest.md) and [release notes](playtest/README.md).
