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

## Checks after rebuilding

The [160 m map](../05-map-and-eclipse.md) replaces the tile network. The new world coordinates below do not scale the old positions. Positive X is east, positive Z north. The capsule tests exercise the movement code used by the player and AI.

| Position or test | Finding and repair | Final check |
| --- | --- | --- |
| Japanese south path toward Inca, (49, −42) | The old canopy boxes blocked open-looking ground. Trunk colliders now leave the shortcut open. | [4.337 m clear, both directions](../../art/evidence/Practice/TraversalGaps.csv) |
| Acropolis (−1, 71.26) and sun stone (8, −72) | Part of each base stood above the hillside. Level landings now support both. | [Landmarks](../../art/renders/Practice/Map/LandmarkComparison.png) · [site coordinates](../../art/evidence/Practice/Sites.csv) |
| Kallanka (27.376, −45.136) | An AI stalled for 19.77 s against a tangent. The movement code keeps a small margin when sliding. | [Trace](../../art/evidence/Practice/KallankaBefore.csv) · [final patrols](../../art/evidence/Practice/JourneysActors.csv) |
| Center (±0.015, 0), (0, ±0.015) | Eight [axial walks](../../art/evidence/Practice/WalkAudit.csv) stopped on a navigation seam. Check the nearest real edge when a cast returns no normal. Keep the physical sweep. | [30 crossings](../../art/evidence/Practice/CornerWalks.csv) at 5, 5.5 and 6 m/s |
| Carved corners (±5.345, −43.515) | Eight [blocked-route walks](../../art/evidence/Practice/WalkSlideAudit.csv) discarded a turn too early. Offset the approach from the carved edge using capsule clearance. | [1,656 closed walks](../../art/evidence/Practice/WalkClosed.csv) and [1,680 restored](../../art/evidence/Practice/WalkRestored.csv) |
| Inca stairs (±9, −27.3), (±9, −37.3), (±9, −47.3) | Tested both ends of each run and checked the nine platforms. | [Six through staircases and 7–12 open directions per platform](../../art/evidence/Practice/Exits.csv) |

The [trail graph](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Eclipse_Layout.json) contains 152 segments in one connected component. Its only single-connection vertex is the temple destination at (−1, 67). Every other trail node has at least two connections. There are zero unused ends and zero trapped platforms.

[3,048 approaches](../../art/evidence/Practice/TraversalSolids.csv) stopped at 762 solid colliders. [1,067 passages](../../art/evidence/Practice/TraversalGaps.csv) passed, with 1.561 m the narrowest. [392 seam samples](../../art/evidence/Practice/Seams.csv) include 309 open crossings, 67 beside solids and 16 at the perimeter. Worst height difference was 1.21 mm. These are sampled geometric checks. [Play Mode routes and visibility](qa-report.md#navigation-and-sightlines) cover the saved map.

## Visible supports

The [Edit Mode probe](../../client/Divine%20Eclipse/ArenaTools/SolidAlignment.cs) found a renderer for each of the 762 solid colliders. It sampled box perimeters at six or more points per side and convex outcrops in 24 directions. At each sample, it clipped the rendered triangles to the band from 0.04 m to 2 m above the floor and measured the horizontal distance to their projection. The 0.20 m review threshold matches the initial survey. Seventeen overhead parts had at least 2.736 m clearance.

The [raw comparison](../../art/evidence/Practice/SolidAlignment.csv) includes one value over the threshold. At (59.575, 1.068), the Japanese castle’s upper box was 0.2995 m from the projected shell. All 47 samples on that tier fell inside the wider solid base at waist height. None had walkable ground within the 0.46 m capsule radius. The exposed base itself measured at most 0.0130 m from the shell. No layout change was needed.

Across 23,642 samples, 70 were inside other solid supports with no nearby walkable point. The largest exposed distance was 0.1742 m at the Greek outcrop near (−11.529, 75.544). This test samples how closely blocking surfaces follow visible geometry. The separate capsule sweeps and passage walks check whether movement actually stops or passes.
