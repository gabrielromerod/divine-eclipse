# Traversal before the expansion

December 16, 2026 · Editor 6000.7.0f1 · saved 120 m arena at `5dd0f6c`. This survey preceded layout changes. The saved scene had one Humanoid surface with 2,257 triangles, 224 modifiers, two carving obstacles, no links, no modifier volumes and no agents. The previous 16-agent movement demo was temporary.

## What the player could reach

[LegacyRoutes.csv](../../art/evidence/Practice/LegacyRoutes.csv) records both ends of all 80 road modules, four ramps and two platforms in world meters, including the results that passed.

- Twenty road ends were blocked. The radial roads meet walls at 20 m and 60 m along all four axes. Twelve central tile ends meet or run into the four spire footprints near (±10, ±10).
- Sixteen other centerlines lacked a connection at the endpoint. Eight cross streets stop at local (±35, 50). Four approaches stop 1.35 m before the inner wall at local (0, 18.65). Four diagonal endpoints just touch the central apron at (±4.084, ±4.084), so the apron can serve as a destination there.
- The west Inca platform has blocked straight approaches at (−16, −22.55) and (−16, −49.45). The platform itself has exits. Ten other ramp or platform probes had a straight path. The [previous route check](../../art/evidence/NavMeshOpen.json) tested destinations and could take detours.

## Collision and misleading shortcuts

[LegacySolids.csv](../../art/evidence/Practice/LegacySolids.csv) lists 213 placed solid modules with their pivots and worst sample positions. The [survey tool](../../client/Divine%20Eclipse/ArenaTools/LegacyMovementAudit.cs) projects triangles 0.40–1.78 m above each pivot onto a 0.10 m grid. It compares that footprint with the union of the boxes below head height. Distances are in meters. X and Z locate the sample, Y is the probe plane.

- 110 modules had collision extending more than 0.20 m past the projected surface. Tree canopy boxes also block the space below foliage. On the Japanese south side inspect the pine at (35.1, −23.5), the grove at (45.1, −23) and the two eastern groves at (55, −12) and (55.4, −46). The pine box extends 1.85 m beyond the low silhouette.
- 44 modules had low surfaces extending more than 0.20 m outside a box. On 12 of them a navigation sample could lie over visible low geometry more than 0.40 m beyond the box. These include Greek rocks, Japanese ruins and Inca and Egyptian terrain. All column groups and walls were included.
- These are conservative flags. Foliage, overhangs and point samples can overstate full capsule passage. All unboxed groups taller than 0.39 m were vegetation, pickups, the central relic or ramps with a separate inclined child collider. See [the position inventory](../../art/evidence/Placements.json). Collectible triggers and flexible ground cover should remain passable.

## Replacement criteria

Eliminate disconnected strips, build a connected route graph, derive terrain and traversal from one surface, and give each rigid trunk or boulder a matching collider. Keep openings at least 1.5 m wide. Verify both clear and blocked paths in Play Mode with the actual movement code and capsule. Track the south Japanese shortcut explicitly. Keep the old evidence for comparison.
