# Art QA report

**Scope of the measurements.** These captures and player tests cover the presentation branch before the server merge. Its 05:00 combat skip and single-scene build list are historical. The [merged client](../../client/Divine%20Eclipse/ProjectSettings/EditorBuildSettings.asset) opens Menu first and the [current clock](../06-match-flow.md) uses two minutes of preparation. The merged import check passed for 16 avatars, 160 clips, 48 releases, 64 effects, 64 icons and 74 kit modules. The recorded performance figures cover local practice only.

[Champions](#character-budgets) · [Motion](#motion-review) · [Releases](#extended-roster) · [Arena](#arena) · [Practice](#local-practice) · [Lighting](#lighting) · [Event previews](#event-previews) · [Rendering](#editor-rendering) · [Particles](#effect-budgets) · [Regression](#import-and-regression) · [Limits](#open-issues-and-limits)

Recorded December 16, 2026 on Apple Silicon with Blender 5.2.2 LTS, Unity 6000.7.0f1 and URP 17.7.0. The profile comparison covers Mobile, Web and Desktop in the Mac Editor. [Presentation checklist](#presentation-checklist) · [Andean ridge](#andean-ridge) · [Contacts and shadows](#contacts-and-shadows) · [Storm](#olympus-storm). [Pipeline](pipeline.md) · [asset paths](asset-manifest.md) · [production log](PROGRESS.md).

All 16 Humanoid prefabs loaded in Arena_MVP. The [batch review](../../art/evidence/Practice/ImportReview.json) played 160 states and verified 48 releases on the twelve additions. [All imported actors](../../art/renders/Practice/InArena) · [Arena overview](../../art/renders/Practice/Map/Isometric.png) · [In play](../../art/renders/Presentation/Storm/PlayHUD.png). Device frame rates remain unmeasured.

## Character budgets

![Sixteen revised portraits with the same framing and lighting](../../art/renders/Roster/Portraits.png)

Unity and Blender triangle counts agree. Each character has a valid Humanoid avatar and two URP Lit materials sharing one square atlas. Vertex influence count is at most two. Height includes regalia in the imported idle pose.

| God | Triangles | Materials | Atlas px | Height m | Avatar and controller | Turntable | Camera | Inspection |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | [12,214](../../art/evidence/Zeus.json) | 2 | 1024 | 2.183 | [22 bones · 10 clips](../../art/evidence/Zeus-Unity.json) | [Four angles](../../art/renders/Zeus/Turntable.png) | [Isometric](../../art/renders/Zeus/Isometric.png) | [Pairs clear](../../art/evidence/Zeus-inspection.json) |
| Poseidon | [13,336](../../art/evidence/Poseidon.json) | 2 | 1024 | 2.335 | [22 bones · 10 clips](../../art/evidence/Poseidon-Unity.json) | [Four angles](../../art/renders/Poseidon/Turntable.png) | [Isometric](../../art/renders/Poseidon/Isometric.png) | [Pairs clear](../../art/evidence/Poseidon-inspection.json) |
| Ares | [12,524](../../art/evidence/Ares.json) | 2 | 1024 | 2.307 | [22 bones · 10 clips](../../art/evidence/Ares-Unity.json) | [Four angles](../../art/renders/Ares/Turntable.png) | [Isometric](../../art/renders/Ares/Isometric.png) | [Pairs clear](../../art/evidence/Ares-inspection.json) |
| Athena | [12,814](../../art/evidence/Athena.json) | 2 | 1024 | 2.294 | [22 bones · 10 clips](../../art/evidence/Athena-Unity.json) | [Four angles](../../art/renders/Athena/Turntable.png) | [Isometric](../../art/renders/Athena/Isometric.png) | [Pairs clear](../../art/evidence/Athena-inspection.json) |
| Ra | [13,516](../../art/evidence/Ra.json) | 2 | 1024 | 2.486 | [22 bones · 10 clips](../../art/evidence/Ra-Unity.json) | [Four angles](../../art/renders/Ra/Turntable.png) | [Isometric](../../art/renders/Ra/Isometric.png) | [Pairs clear](../../art/evidence/Ra-inspection.json) |
| Horus | [12,332](../../art/evidence/Horus.json) | 2 | 1024 | 2.432 | [22 bones · 10 clips](../../art/evidence/Horus-Unity.json) | [Four angles](../../art/renders/Horus/Turntable.png) | [Isometric](../../art/renders/Horus/Isometric.png) | [Pairs clear](../../art/evidence/Horus-inspection.json) |
| Neith | [10,704](../../art/evidence/Neith.json) | 2 | 1024 | 2.388 | [22 bones · 10 clips](../../art/evidence/Neith-Unity.json) | [Four angles](../../art/renders/Neith/Turntable.png) | [Isometric](../../art/renders/Neith/Isometric.png) | [Pairs clear](../../art/evidence/Neith-inspection.json) |
| Anubis | [10,010](../../art/evidence/Anubis.json) | 2 | 1024 | 2.400 | [22 bones · 10 clips](../../art/evidence/Anubis-Unity.json) | [Four angles](../../art/renders/Anubis/Turntable.png) | [Isometric](../../art/renders/Anubis/Isometric.png) | [Pairs clear](../../art/evidence/Anubis-inspection.json) |
| Tsukuyomi | [12,962](../../art/evidence/Tsukuyomi.json) | 2 | 1024 | 2.362 | [22 bones · 10 clips](../../art/evidence/Tsukuyomi-Unity.json) | [Four angles](../../art/renders/Tsukuyomi/Turntable.png) | [Isometric](../../art/renders/Tsukuyomi/Isometric.png) | [Pairs clear](../../art/evidence/Tsukuyomi-inspection.json) |
| Raijin | [14,860](../../art/evidence/Raijin.json) | 2 | 1024 | 2.699 | [22 bones · 10 clips](../../art/evidence/Raijin-Unity.json) | [Four angles](../../art/renders/Raijin/Turntable.png) | [Isometric](../../art/renders/Raijin/Isometric.png) | [Pairs clear](../../art/evidence/Raijin-inspection.json) |
| Susanoo | [12,712](../../art/evidence/Susanoo.json) | 2 | 1024 | 2.348 | [22 bones · 10 clips](../../art/evidence/Susanoo-Unity.json) | [Four angles](../../art/renders/Susanoo/Turntable.png) | [Isometric](../../art/renders/Susanoo/Isometric.png) | [Pairs clear](../../art/evidence/Susanoo-inspection.json) |
| Amaterasu | [13,194](../../art/evidence/Amaterasu.json) | 2 | 1024 | 2.274 | [22 bones · 10 clips](../../art/evidence/Amaterasu-Unity.json) | [Four angles](../../art/renders/Amaterasu/Turntable.png) | [Isometric](../../art/renders/Amaterasu/Isometric.png) | [Pairs clear](../../art/evidence/Amaterasu-inspection.json) |
| Inti | [11,856](../../art/evidence/Inti.json) | 2 | 1024 | 2.315 | [22 bones · 10 clips](../../art/evidence/Inti-Unity.json) | [Four angles](../../art/renders/Inti/Turntable.png) | [Isometric](../../art/renders/Inti/Isometric.png) | [Pairs clear](../../art/evidence/Inti-inspection.json) |
| Viracocha | [14,174](../../art/evidence/Viracocha.json) | 2 | 1024 | 2.316 | [22 bones · 10 clips](../../art/evidence/Viracocha-Unity.json) | [Four angles](../../art/renders/Viracocha/Turntable.png) | [Isometric](../../art/renders/Viracocha/Isometric.png) | [Pairs clear](../../art/evidence/Viracocha-inspection.json) |
| Supay | [9,386](../../art/evidence/Supay.json) | 2 | 1024 | 2.237 | [22 bones · 10 clips](../../art/evidence/Supay-Unity.json) | [Four angles](../../art/renders/Supay/Turntable.png) | [Isometric](../../art/renders/Supay/Isometric.png) | [Pairs clear](../../art/evidence/Supay-inspection.json) |
| Pachamama | [14,926](../../art/evidence/Pachamama.json) | 2 | 1024 | 2.311 | [22 bones · 10 clips](../../art/evidence/Pachamama-Unity.json) | [Four angles](../../art/renders/Pachamama/Turntable.png) | [Isometric](../../art/renders/Pachamama/Isometric.png) | [Pairs clear](../../art/evidence/Pachamama-inspection.json) |

## Motion review

7,192 frames at 30 Hz, including endpoints. Reviewed consecutive contact sheets for jumps, contact shifts, collisions and loop seams. Unity played every state through its controller with root motion off. Loop gap is the maximum mapped joint displacement across the seam. Stance drift compares foot positions over the two contact intervals, with class travel added. The failure threshold is 1 mm. The largest loop gap was 0.00289 mm. The largest contact drift was 0.03119 mm.

[Mesh inspection](../../art/blender/scripts/audit.py) checks selected free limb, torso, prop and cloth pairs each frame. The check includes hands and prop contacts. Intended surface joins and the attachment anchors are excluded. Floor is the lowest sampled vertex relative to ground. Values within 0.01 mm of zero reflect numeric precision. This sampled test cannot exclude contact between frames.

The [frame audit](../../art/evidence/SequenceReview.json) decoded each 208 px PNG and compared it pixel for pixel with the corresponding contact sheet cell. All cells matched. Foreground pixels differing from the empty studio by over 8 levels on any RGB channel stayed at least 10 px from the image edge. The 48 rendered loops had identical endpoint pixels. The largest adjacent-frame mean RGB change was 12.77/255 during [Tsukuyomi’s basic attack](../../art/renders/Tsukuyomi/Motion/BasicAttack.png).

Early checks caught sliding contacts and intersections near a forearm and lower cloth. Corrected stance travel, held attributes and cloth clearances before the recorded passes. Recovered missing floor orientation on static FBX import and corrected horizontal billboard scaling against the grid.

<details>
<summary>All 160 motion sequences and individual playback checks</summary>

| God | Sequence | Frames | Seconds | Loop mm | Stance mm | Floor mm | Unity |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | [Idle](../../art/renders/Zeus/Motion/Idle.png) | 73 | 2.400 | 0.0008 | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Idle.png) |
| Zeus | [Run](../../art/renders/Zeus/Motion/Run.png) | 19 | 0.600 | 0.0025 | 0.0067 | 0.0 | [Played](../../art/renders/Zeus/Unity/Run.png) |
| Zeus | [BasicAttack](../../art/renders/Zeus/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/BasicAttack.png) |
| Zeus | [H1](../../art/renders/Zeus/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/H1.png) |
| Zeus | [H2](../../art/renders/Zeus/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/H2.png) |
| Zeus | [Ultimate](../../art/renders/Zeus/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Ultimate.png) |
| Zeus | [HitReact](../../art/renders/Zeus/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/HitReact.png) |
| Zeus | [Death](../../art/renders/Zeus/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Death.png) |
| Zeus | [Victory](../../art/renders/Zeus/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Victory.png) |
| Zeus | [Channel](../../art/renders/Zeus/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Channel.png) |
| Poseidon | [Idle](../../art/renders/Poseidon/Motion/Idle.png) | 73 | 2.400 | 0.0007 | — | -0.01 | [Played](../../art/renders/Poseidon/Unity/Idle.png) |
| Poseidon | [Run](../../art/renders/Poseidon/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0151 | -0.02 | [Played](../../art/renders/Poseidon/Unity/Run.png) |
| Poseidon | [BasicAttack](../../art/renders/Poseidon/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.01 | [Played](../../art/renders/Poseidon/Unity/BasicAttack.png) |
| Poseidon | [H1](../../art/renders/Poseidon/Motion/H1.png) | 34 | 1.100 | — | — | -0.01 | [Played](../../art/renders/Poseidon/Unity/H1.png) |
| Poseidon | [H2](../../art/renders/Poseidon/Motion/H2.png) | 41 | 1.333 | — | — | -0.01 | [Played](../../art/renders/Poseidon/Unity/H2.png) |
| Poseidon | [Ultimate](../../art/renders/Poseidon/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.01 | [Played](../../art/renders/Poseidon/Unity/Ultimate.png) |
| Poseidon | [HitReact](../../art/renders/Poseidon/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.01 | [Played](../../art/renders/Poseidon/Unity/HitReact.png) |
| Poseidon | [Death](../../art/renders/Poseidon/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/Death.png) |
| Poseidon | [Victory](../../art/renders/Poseidon/Motion/Victory.png) | 79 | 2.600 | — | — | -0.01 | [Played](../../art/renders/Poseidon/Unity/Victory.png) |
| Poseidon | [Channel](../../art/renders/Poseidon/Motion/Channel.png) | 49 | 1.600 | 0.0003 | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/Channel.png) |
| Ares | [Idle](../../art/renders/Ares/Motion/Idle.png) | 73 | 2.400 | 0.0005 | — | -0.0 | [Played](../../art/renders/Ares/Unity/Idle.png) |
| Ares | [Run](../../art/renders/Ares/Motion/Run.png) | 19 | 0.600 | 0.0028 | 0.0076 | 0.0 | [Played](../../art/renders/Ares/Unity/Run.png) |
| Ares | [BasicAttack](../../art/renders/Ares/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/BasicAttack.png) |
| Ares | [H1](../../art/renders/Ares/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/H1.png) |
| Ares | [H2](../../art/renders/Ares/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/H2.png) |
| Ares | [Ultimate](../../art/renders/Ares/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/Ultimate.png) |
| Ares | [HitReact](../../art/renders/Ares/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/HitReact.png) |
| Ares | [Death](../../art/renders/Ares/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/Death.png) |
| Ares | [Victory](../../art/renders/Ares/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/Victory.png) |
| Ares | [Channel](../../art/renders/Ares/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Ares/Unity/Channel.png) |
| Athena | [Idle](../../art/renders/Athena/Motion/Idle.png) | 73 | 2.400 | 0.0010 | — | -0.0 | [Played](../../art/renders/Athena/Unity/Idle.png) |
| Athena | [Run](../../art/renders/Athena/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0067 | 0.0 | [Played](../../art/renders/Athena/Unity/Run.png) |
| Athena | [BasicAttack](../../art/renders/Athena/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/BasicAttack.png) |
| Athena | [H1](../../art/renders/Athena/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/H1.png) |
| Athena | [H2](../../art/renders/Athena/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/H2.png) |
| Athena | [Ultimate](../../art/renders/Athena/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/Ultimate.png) |
| Athena | [HitReact](../../art/renders/Athena/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/HitReact.png) |
| Athena | [Death](../../art/renders/Athena/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/Death.png) |
| Athena | [Victory](../../art/renders/Athena/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/Victory.png) |
| Athena | [Channel](../../art/renders/Athena/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Athena/Unity/Channel.png) |
| Ra | [Idle](../../art/renders/Ra/Motion/Idle.png) | 73 | 2.400 | 0.0008 | — | -0.0 | [Played](../../art/renders/Ra/Unity/Idle.png) |
| Ra | [Run](../../art/renders/Ra/Motion/Run.png) | 19 | 0.600 | 0.0025 | 0.0067 | 0.0 | [Played](../../art/renders/Ra/Unity/Run.png) |
| Ra | [BasicAttack](../../art/renders/Ra/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/BasicAttack.png) |
| Ra | [H1](../../art/renders/Ra/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/H1.png) |
| Ra | [H2](../../art/renders/Ra/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/H2.png) |
| Ra | [Ultimate](../../art/renders/Ra/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/Ultimate.png) |
| Ra | [HitReact](../../art/renders/Ra/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/HitReact.png) |
| Ra | [Death](../../art/renders/Ra/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/Death.png) |
| Ra | [Victory](../../art/renders/Ra/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/Victory.png) |
| Ra | [Channel](../../art/renders/Ra/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Ra/Unity/Channel.png) |
| Horus | [Idle](../../art/renders/Horus/Motion/Idle.png) | 73 | 2.400 | 0.0009 | — | -0.0 | [Played](../../art/renders/Horus/Unity/Idle.png) |
| Horus | [Run](../../art/renders/Horus/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0077 | 0.0 | [Played](../../art/renders/Horus/Unity/Run.png) |
| Horus | [BasicAttack](../../art/renders/Horus/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/BasicAttack.png) |
| Horus | [H1](../../art/renders/Horus/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/H1.png) |
| Horus | [H2](../../art/renders/Horus/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/H2.png) |
| Horus | [Ultimate](../../art/renders/Horus/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/Ultimate.png) |
| Horus | [HitReact](../../art/renders/Horus/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/HitReact.png) |
| Horus | [Death](../../art/renders/Horus/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/Death.png) |
| Horus | [Victory](../../art/renders/Horus/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/Victory.png) |
| Horus | [Channel](../../art/renders/Horus/Motion/Channel.png) | 49 | 1.600 | 0.0003 | — | -0.0 | [Played](../../art/renders/Horus/Unity/Channel.png) |
| Neith | [Idle](../../art/renders/Neith/Motion/Idle.png) | 73 | 2.400 | 0.0006 | — | -0.0 | [Played](../../art/renders/Neith/Unity/Idle.png) |
| Neith | [Run](../../art/renders/Neith/Motion/Run.png) | 19 | 0.600 | 0.0029 | 0.0078 | 0.0 | [Played](../../art/renders/Neith/Unity/Run.png) |
| Neith | [BasicAttack](../../art/renders/Neith/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/BasicAttack.png) |
| Neith | [H1](../../art/renders/Neith/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/H1.png) |
| Neith | [H2](../../art/renders/Neith/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/H2.png) |
| Neith | [Ultimate](../../art/renders/Neith/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/Ultimate.png) |
| Neith | [HitReact](../../art/renders/Neith/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/HitReact.png) |
| Neith | [Death](../../art/renders/Neith/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/Death.png) |
| Neith | [Victory](../../art/renders/Neith/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/Victory.png) |
| Neith | [Channel](../../art/renders/Neith/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Neith/Unity/Channel.png) |
| Anubis | [Idle](../../art/renders/Anubis/Motion/Idle.png) | 73 | 2.400 | 0.0005 | — | -0.01 | [Played](../../art/renders/Anubis/Unity/Idle.png) |
| Anubis | [Run](../../art/renders/Anubis/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0066 | -0.02 | [Played](../../art/renders/Anubis/Unity/Run.png) |
| Anubis | [BasicAttack](../../art/renders/Anubis/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.01 | [Played](../../art/renders/Anubis/Unity/BasicAttack.png) |
| Anubis | [H1](../../art/renders/Anubis/Motion/H1.png) | 34 | 1.100 | — | — | -0.01 | [Played](../../art/renders/Anubis/Unity/H1.png) |
| Anubis | [H2](../../art/renders/Anubis/Motion/H2.png) | 41 | 1.333 | — | — | -0.01 | [Played](../../art/renders/Anubis/Unity/H2.png) |
| Anubis | [Ultimate](../../art/renders/Anubis/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.01 | [Played](../../art/renders/Anubis/Unity/Ultimate.png) |
| Anubis | [HitReact](../../art/renders/Anubis/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.01 | [Played](../../art/renders/Anubis/Unity/HitReact.png) |
| Anubis | [Death](../../art/renders/Anubis/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/Death.png) |
| Anubis | [Victory](../../art/renders/Anubis/Motion/Victory.png) | 79 | 2.600 | — | — | -0.01 | [Played](../../art/renders/Anubis/Unity/Victory.png) |
| Anubis | [Channel](../../art/renders/Anubis/Motion/Channel.png) | 49 | 1.600 | 0.0006 | — | -0.0 | [Played](../../art/renders/Anubis/Unity/Channel.png) |
| Tsukuyomi | [Idle](../../art/renders/Tsukuyomi/Motion/Idle.png) | 73 | 2.400 | 0.0005 | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Idle.png) |
| Tsukuyomi | [Run](../../art/renders/Tsukuyomi/Motion/Run.png) | 19 | 0.600 | 0.0025 | 0.0067 | 0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Run.png) |
| Tsukuyomi | [BasicAttack](../../art/renders/Tsukuyomi/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/BasicAttack.png) |
| Tsukuyomi | [H1](../../art/renders/Tsukuyomi/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/H1.png) |
| Tsukuyomi | [H2](../../art/renders/Tsukuyomi/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/H2.png) |
| Tsukuyomi | [Ultimate](../../art/renders/Tsukuyomi/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Ultimate.png) |
| Tsukuyomi | [HitReact](../../art/renders/Tsukuyomi/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/HitReact.png) |
| Tsukuyomi | [Death](../../art/renders/Tsukuyomi/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Death.png) |
| Tsukuyomi | [Victory](../../art/renders/Tsukuyomi/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Victory.png) |
| Tsukuyomi | [Channel](../../art/renders/Tsukuyomi/Motion/Channel.png) | 49 | 1.600 | 0.0006 | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Channel.png) |
| Raijin | [Idle](../../art/renders/Raijin/Motion/Idle.png) | 73 | 2.400 | 0.0009 | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Idle.png) |
| Raijin | [Run](../../art/renders/Raijin/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0077 | 0.0 | [Played](../../art/renders/Raijin/Unity/Run.png) |
| Raijin | [BasicAttack](../../art/renders/Raijin/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/BasicAttack.png) |
| Raijin | [H1](../../art/renders/Raijin/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/H1.png) |
| Raijin | [H2](../../art/renders/Raijin/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/H2.png) |
| Raijin | [Ultimate](../../art/renders/Raijin/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Ultimate.png) |
| Raijin | [HitReact](../../art/renders/Raijin/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/HitReact.png) |
| Raijin | [Death](../../art/renders/Raijin/Motion/Death.png) | 51 | 1.667 | — | — | -0.01 | [Played](../../art/renders/Raijin/Unity/Death.png) |
| Raijin | [Victory](../../art/renders/Raijin/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Victory.png) |
| Raijin | [Channel](../../art/renders/Raijin/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Channel.png) |
| Susanoo | [Idle](../../art/renders/Susanoo/Motion/Idle.png) | 73 | 2.400 | 0.0005 | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Idle.png) |
| Susanoo | [Run](../../art/renders/Susanoo/Motion/Run.png) | 19 | 0.600 | 0.0028 | 0.0076 | 0.0 | [Played](../../art/renders/Susanoo/Unity/Run.png) |
| Susanoo | [BasicAttack](../../art/renders/Susanoo/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/BasicAttack.png) |
| Susanoo | [H1](../../art/renders/Susanoo/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/H1.png) |
| Susanoo | [H2](../../art/renders/Susanoo/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/H2.png) |
| Susanoo | [Ultimate](../../art/renders/Susanoo/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Ultimate.png) |
| Susanoo | [HitReact](../../art/renders/Susanoo/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/HitReact.png) |
| Susanoo | [Death](../../art/renders/Susanoo/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Death.png) |
| Susanoo | [Victory](../../art/renders/Susanoo/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Victory.png) |
| Susanoo | [Channel](../../art/renders/Susanoo/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Channel.png) |
| Amaterasu | [Idle](../../art/renders/Amaterasu/Motion/Idle.png) | 73 | 2.400 | 0.0010 | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Idle.png) |
| Amaterasu | [Run](../../art/renders/Amaterasu/Motion/Run.png) | 19 | 0.600 | 0.0025 | 0.0067 | 0.0 | [Played](../../art/renders/Amaterasu/Unity/Run.png) |
| Amaterasu | [BasicAttack](../../art/renders/Amaterasu/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/BasicAttack.png) |
| Amaterasu | [H1](../../art/renders/Amaterasu/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/H1.png) |
| Amaterasu | [H2](../../art/renders/Amaterasu/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/H2.png) |
| Amaterasu | [Ultimate](../../art/renders/Amaterasu/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Ultimate.png) |
| Amaterasu | [HitReact](../../art/renders/Amaterasu/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/HitReact.png) |
| Amaterasu | [Death](../../art/renders/Amaterasu/Motion/Death.png) | 51 | 1.667 | — | — | -0.01 | [Played](../../art/renders/Amaterasu/Unity/Death.png) |
| Amaterasu | [Victory](../../art/renders/Amaterasu/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Victory.png) |
| Amaterasu | [Channel](../../art/renders/Amaterasu/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Channel.png) |
| Inti | [Idle](../../art/renders/Inti/Motion/Idle.png) | 73 | 2.400 | 0.0010 | — | -0.0 | [Played](../../art/renders/Inti/Unity/Idle.png) |
| Inti | [Run](../../art/renders/Inti/Motion/Run.png) | 19 | 0.600 | 0.0025 | 0.0067 | 0.0 | [Played](../../art/renders/Inti/Unity/Run.png) |
| Inti | [BasicAttack](../../art/renders/Inti/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/BasicAttack.png) |
| Inti | [H1](../../art/renders/Inti/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/H1.png) |
| Inti | [H2](../../art/renders/Inti/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/H2.png) |
| Inti | [Ultimate](../../art/renders/Inti/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/Ultimate.png) |
| Inti | [HitReact](../../art/renders/Inti/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/HitReact.png) |
| Inti | [Death](../../art/renders/Inti/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/Death.png) |
| Inti | [Victory](../../art/renders/Inti/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/Victory.png) |
| Inti | [Channel](../../art/renders/Inti/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Inti/Unity/Channel.png) |
| Viracocha | [Idle](../../art/renders/Viracocha/Motion/Idle.png) | 73 | 2.400 | 0.0009 | — | -0.01 | [Played](../../art/renders/Viracocha/Unity/Idle.png) |
| Viracocha | [Run](../../art/renders/Viracocha/Motion/Run.png) | 19 | 0.600 | 0.0023 | 0.0312 | -0.02 | [Played](../../art/renders/Viracocha/Unity/Run.png) |
| Viracocha | [BasicAttack](../../art/renders/Viracocha/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.01 | [Played](../../art/renders/Viracocha/Unity/BasicAttack.png) |
| Viracocha | [H1](../../art/renders/Viracocha/Motion/H1.png) | 34 | 1.100 | — | — | -0.01 | [Played](../../art/renders/Viracocha/Unity/H1.png) |
| Viracocha | [H2](../../art/renders/Viracocha/Motion/H2.png) | 41 | 1.333 | — | — | -0.01 | [Played](../../art/renders/Viracocha/Unity/H2.png) |
| Viracocha | [Ultimate](../../art/renders/Viracocha/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.01 | [Played](../../art/renders/Viracocha/Unity/Ultimate.png) |
| Viracocha | [HitReact](../../art/renders/Viracocha/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.01 | [Played](../../art/renders/Viracocha/Unity/HitReact.png) |
| Viracocha | [Death](../../art/renders/Viracocha/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/Death.png) |
| Viracocha | [Victory](../../art/renders/Viracocha/Motion/Victory.png) | 79 | 2.600 | — | — | -0.01 | [Played](../../art/renders/Viracocha/Unity/Victory.png) |
| Viracocha | [Channel](../../art/renders/Viracocha/Motion/Channel.png) | 49 | 1.600 | 0.0002 | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/Channel.png) |
| Supay | [Idle](../../art/renders/Supay/Motion/Idle.png) | 73 | 2.400 | 0.0003 | — | -0.0 | [Played](../../art/renders/Supay/Unity/Idle.png) |
| Supay | [Run](../../art/renders/Supay/Motion/Run.png) | 19 | 0.600 | 0.0028 | 0.0075 | 0.0 | [Played](../../art/renders/Supay/Unity/Run.png) |
| Supay | [BasicAttack](../../art/renders/Supay/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/BasicAttack.png) |
| Supay | [H1](../../art/renders/Supay/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/H1.png) |
| Supay | [H2](../../art/renders/Supay/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/H2.png) |
| Supay | [Ultimate](../../art/renders/Supay/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/Ultimate.png) |
| Supay | [HitReact](../../art/renders/Supay/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/HitReact.png) |
| Supay | [Death](../../art/renders/Supay/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/Death.png) |
| Supay | [Victory](../../art/renders/Supay/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/Victory.png) |
| Supay | [Channel](../../art/renders/Supay/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Supay/Unity/Channel.png) |
| Pachamama | [Idle](../../art/renders/Pachamama/Motion/Idle.png) | 73 | 2.400 | 0.0005 | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Idle.png) |
| Pachamama | [Run](../../art/renders/Pachamama/Motion/Run.png) | 19 | 0.600 | 0.0026 | 0.0067 | 0.0 | [Played](../../art/renders/Pachamama/Unity/Run.png) |
| Pachamama | [BasicAttack](../../art/renders/Pachamama/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/BasicAttack.png) |
| Pachamama | [H1](../../art/renders/Pachamama/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/H1.png) |
| Pachamama | [H2](../../art/renders/Pachamama/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/H2.png) |
| Pachamama | [Ultimate](../../art/renders/Pachamama/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Ultimate.png) |
| Pachamama | [HitReact](../../art/renders/Pachamama/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/HitReact.png) |
| Pachamama | [Death](../../art/renders/Pachamama/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Death.png) |
| Pachamama | [Victory](../../art/renders/Pachamama/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Victory.png) |
| Pachamama | [Channel](../../art/renders/Pachamama/Motion/Channel.png) | 49 | 1.600 | 0.0006 | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Channel.png) |

</details>

### Extended roster

The [approved pass](../decisions/2026-12-16-presentation-polish.md) revises all 16. The twelve extension prefabs expose four AnimationEvents for independent preview. Practice suppresses preview events and calls the visual release from the simulation for all 16.

Frames start at zero. In Play Mode the Editor advances each Animator controller across the key in half-frame bounds, checks the effect reference and verifies exactly one callback with active emitters. A second mesh audit uses actual Unity BakeMesh samples at 30 Hz. Floor is the lowest observed height and turn is the largest per-frame rotation of the held attribute. The mesh audit uses a 1 mm ground tolerance.

| God | Run m/s | Basic s | Basic | H1 | H2 | Ult | Fired | Unity pairs | Floor mm | Turn ° |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Poseidon | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Poseidon-releases.json) | [Clear](../../art/evidence/Poseidon-skin.json) | -0.282 | 10.5 |
| Ares | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Ares-releases.json) | [Clear](../../art/evidence/Ares-skin.json) | -0.221 | 25.1 |
| Athena | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Athena-releases.json) | [Clear](../../art/evidence/Athena-skin.json) | -0.214 | 20.7 |
| Horus | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Horus-releases.json) | [Clear](../../art/evidence/Horus-skin.json) | -0.222 | 22.6 |
| Neith | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Neith-releases.json) | [Clear](../../art/evidence/Neith-skin.json) | -0.224 | 18.7 |
| Anubis | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Anubis-releases.json) | [Clear](../../art/evidence/Anubis-skin.json) | -0.283 | 10.3 |
| Tsukuyomi | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Tsukuyomi-releases.json) | [Clear](../../art/evidence/Tsukuyomi-skin.json) | -0.218 | 16.5 |
| Raijin | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Raijin-releases.json) | [Clear](../../art/evidence/Raijin-skin.json) | -0.222 | 18.2 |
| Susanoo | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Susanoo-releases.json) | [Clear](../../art/evidence/Susanoo-skin.json) | -0.221 | 25.7 |
| Viracocha | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Viracocha-releases.json) | [Clear](../../art/evidence/Viracocha-skin.json) | -0.272 | 7.8 |
| Supay | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Supay-releases.json) | [Clear](../../art/evidence/Supay-skin.json) | -0.245 | 25.7 |
| Pachamama | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Pachamama-releases.json) | [Clear](../../art/evidence/Pachamama-skin.json) | -0.283 | 10.3 |

The following sheets group three consecutive Blender frames for Basic, H1, H2 and Ultimate in that order. The rule under the middle pose indicates the Unity release frame. Each sheet uses the timing report for the three champions listed from top to bottom.

| Review | Champion order |
| --- | --- |
| [Greek](../../art/renders/Roster/GreekReleases.png) | Poseidon, Ares, Athena |
| [Egyptian](../../art/renders/Roster/EgyptianReleases.png) | Horus, Neith, Anubis |
| [Japanese](../../art/renders/Roster/JapaneseReleases.png) | Tsukuyomi, Raijin, Susanoo |
| [Inca](../../art/renders/Roster/IncaReleases.png) | Viracocha, Supay, Pachamama |

Common-scale [lineup of sixteen](../../art/renders/Roster/All.png) and [four rows](../../art/renders/Roster/ByPantheon.png) use one Blender camera and light rig. The rows show Mage, Tank, Assassin and Support from left to right. The [portrait sheet](../../art/renders/Roster/Portraits.png) compares the 512 px portraits at half size.

Neith’s [draw](../../art/renders/Neith/Unity/BasicAttackDraw.png) and [release](../../art/renders/Neith/Unity/BasicAttackReleased.png) use an animated bowstring. The [Poseidon thrust](../../art/renders/Poseidon/Motion/BasicAttack.png) and [Susanoo sweep](../../art/renders/Susanoo/Motion/BasicAttack.png) are contact attacks. The [protected file check](../../art/evidence/Presentation/Scope.json) records display changes and verifies the non-art boundaries.

## Presentation checklist

| Check | Result | Evidence |
| --- | --- | --- |
| Andean region | Met in the reviewed kit and views | [Before and after](#andean-ridge) · [references](references.md) |
| Connected terrain | Met with either pass state | [Reachability](#navigation-and-sightlines) · [sight tests](../../art/evidence/Presentation/HighGround.csv) |
| Faces, handling and movement | Met at the sampled poses | [All sixteen](#champion-identities) · [clip tests](#motion-review) |
| Cast shadows and contacts | Met at the measured precision | [Twenty-five actors](#contacts-and-shadows) · [bake](#lighting) |
| Collision | Met for the tested solids and passages | [Capsule tests and approximation limits](#navigation-and-sightlines) |
| Springs and magic | Met for the two simulation budgets | [Runs, attacks, cloth and releases](#secondary-motion-and-magic) |
| Off-trail storm and scheduled strike | Met | [Live traces](#olympus-storm) · [pause and restart](../../art/evidence/Presentation/StormPlayback.txt) |
| Regional life and retained layouts | Met | [Ambient movement](#ambient-motion) · [preserved positions](../../art/evidence/Presentation/Scope.json) |
| Generated assets and shared skeleton | Met | [Sources](references.md) · [pipeline](pipeline.md) · [models and budgets](#character-budgets) |
| Unchanged rules, tuning and protected code | Met | [Scope audit](../../art/evidence/Presentation/Scope.json) · [brief](../decisions/2026-12-16-presentation-polish.md) |
| Editor budget | Met in the matched Mac views | [Preset counts and methods](#editor-rendering) |
| Physical device and browser FPS | One later [Huawei match](../22-diagnosis.md#physical-four-seat-recovery) averaged 59.45 presented FPS. Browser FPS remains unmeasured. | [Device telemetry](../../art/evidence/online/phone/m4/capture.json) · [Earlier limits](#open-issues-and-limits) |
| Import, practice and Mac builds | Met | [Regression](#import-and-regression) |

### Andean ridge

The south now climbs 7.2 m in three stages. The two paths meet at the crop terraces and rejoin the settlement above. The Inca sanctuary stands at 7.369 m. The peaks frame the playable ridge. Compare the matching cameras below. The [reference notes](references.md) record the architectural and textile cues used in the original meshes.

| Camera | Previous 160 m map | Current 160 m map |
| --- | --- | --- |
| Isometric | [Before](../../art/renders/Presentation/Before/IncaIsometric.png) | [After](../../art/renders/Presentation/After/IncaIsometric.png) |
| TopDown | [Before](../../art/renders/Presentation/Before/IncaTopDown.png) | [After](../../art/renders/Presentation/After/IncaTopDown.png) |
| Landmark | [Before](../../art/renders/Presentation/Before/IncaLandmark.png) | [After](../../art/renders/Presentation/After/IncaLandmark.png) |
| Village | [Before](../../art/renders/Presentation/Before/IncaVillage.png) | [After](../../art/renders/Presentation/After/IncaVillage.png) |

![Final ridge with the climb, stream and mountain edge](../../art/renders/Presentation/After/IncaIsometric.png)

| Visual check | Result | Inspect |
| --- | --- | --- |
| Mountain edge, rolling soil, cropped andenes, ichu, stream, cloud forest | Present | [Landscape](../../art/renders/Practice/Map/IncaIsometric.png) |
| Interlocking irregular ashlar, tapered portals, niches and openings | Present | [Masonry construction](../../art/blender/scripts/andes.py) · [Court](../../art/renders/Practice/Map/IncaLandmark.png) |
| Stone stairs, plazas, fitted roads and waystation | Present | [Qhapaq Ñan and tambo](../../art/renders/Practice/Map/IncaVillage.png) · [Stair ends](../../art/evidence/Practice/Exits.csv) |
| Fieldstone homes, gabled ichu roofs and woven panels | Present | [Settlement](../../art/renders/Presentation/After/IncaVillage.png) |
| Intihuatana-style carved stone and red, gold, green and earth textiles | Present | [Upper plaza](../../art/renders/Presentation/After/IncaLandmark.png) |
| Feline Amaru, mineral and gold scales, no plumage | Present | [Boss](../../art/renders/Practice/Guardians/Amaru_Idle.png) · [Special](../../art/renders/Practice/Guardians/Amaru_Special.png) |
| Temple pyramids, feathered serpents, calendar stones, Maya or Aztec glyphs and wooden houses | Absent in the inspected south | [Placement catalog](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Inca_Scenery.json) · [Final views](../../art/renders/Presentation/After) |

Earlier modeling views show the construction sequence. [Ayllu](../../art/renders/Presentation/Ridge/Ayllu.png) · [Bird](../../art/renders/Presentation/Ridge/Bird.png) · [Court](../../art/renders/Presentation/Ridge/Court.png) · [Farm](../../art/renders/Presentation/Ridge/Farm.png) · [Vista](../../art/renders/Presentation/Ridge/Vista.png). The final scene and placement counts are in the [manifest](asset-manifest.md#all-scene-placements).

[192 observations](../../art/evidence/Presentation/HighGround.csv) put each god in the human and AI slots on two approaches, both intermediate landings, the ridge and the sanctuary. Sight was 19 m below the 1.25 m threshold and 24 m above it. A target at 21 m became visible on high ground, one at 25 m stayed out of sight and a covered target stayed hidden at 1 m. Neither movement speed nor any of the four action ranges changed. [Test method](../../client/Divine%20Eclipse/ArenaTools/RidgeReview.cs).

### Champion identities

Compared the [prior portraits](../../art/renders/Presentation/Before/Portraits.png), [revised faces](../../art/renders/Roster/Portraits.png), [profiles](../../art/renders/Presentation/Profiles.png) and the [four-angle renders](#character-budgets). Horus and Raijin established the scale and grip treatment. The [hand shapes](../../art/blender/scripts/fittings.py) follow separate left and right sockets. The [pose curves](../../art/blender/scripts/gestures.py) include wrist follow-through, shoulder counter-rotation and contact targets. The run and basic columns open complete frame sequences. Numbered frames show Unity effects on the release and selected surrounding poses.

| Arena instance | Identity | Attribute and action | Run | Basic | Release frames | Retargeted pairs |
| --- | --- | --- | --- | --- | --- | --- |
| [Zeus](../../art/renders/Practice/InArena/Zeus.png) | Swept white brows, high cheekbones, branching crown | Vertical bolt, overhead call and downward stroke | [5.5 m/s](../../art/renders/Zeus/Motion/Run.png) | [0.900 s](../../art/renders/Zeus/Motion/BasicAttack.png) | [06](../../art/renders/Presentation/Releases/Desktop/Zeus_06.png) · [11](../../art/renders/Presentation/Releases/Desktop/Zeus_11.png) · [12](../../art/renders/Presentation/Releases/Desktop/Zeus_12.png) · [13](../../art/renders/Presentation/Releases/Desktop/Zeus_13.png) · [15](../../art/renders/Presentation/Releases/Desktop/Zeus_15.png) · [18](../../art/renders/Presentation/Releases/Desktop/Zeus_18.png) · [20](../../art/renders/Presentation/Releases/Desktop/Zeus_20.png) | [Clear](../../art/evidence/Zeus-skin.json) |
| [Poseidon](../../art/renders/Practice/InArena/Poseidon.png) | Deep blue beard and wave crest | Trident thrust and trailing water | [5 m/s](../../art/renders/Poseidon/Motion/Run.png) | [1.067 s](../../art/renders/Poseidon/Motion/BasicAttack.png) | [10](../../art/renders/Presentation/Releases/Desktop/Poseidon_10.png) · [15](../../art/renders/Presentation/Releases/Desktop/Poseidon_15.png) · [16](../../art/renders/Presentation/Releases/Desktop/Poseidon_16.png) · [17](../../art/renders/Presentation/Releases/Desktop/Poseidon_17.png) · [19](../../art/renders/Presentation/Releases/Desktop/Poseidon_19.png) · [22](../../art/renders/Presentation/Releases/Desktop/Poseidon_22.png) · [24](../../art/renders/Presentation/Releases/Desktop/Poseidon_24.png) | [Clear](../../art/evidence/Poseidon-skin.json) |
| [Ares](../../art/renders/Practice/InArena/Ares.png) | Bronze cheek plates under a crested helm | Direct sword cut | [6 m/s](../../art/renders/Ares/Motion/Run.png) | [0.800 s](../../art/renders/Ares/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Ares_12.png) | [Clear](../../art/evidence/Ares-skin.json) |
| [Athena](../../art/renders/Practice/InArena/Athena.png) | Winged helm and level, angled brows | Left shield drives one spectral spear | [5.5 m/s](../../art/renders/Athena/Motion/Run.png) | [0.900 s](../../art/renders/Athena/Motion/BasicAttack.png) | [06](../../art/renders/Presentation/Releases/Desktop/Athena_06.png) · [11](../../art/renders/Presentation/Releases/Desktop/Athena_11.png) · [12](../../art/renders/Presentation/Releases/Desktop/Athena_12.png) · [13](../../art/renders/Presentation/Releases/Desktop/Athena_13.png) · [15](../../art/renders/Presentation/Releases/Desktop/Athena_15.png) · [18](../../art/renders/Presentation/Releases/Desktop/Athena_18.png) · [20](../../art/renders/Presentation/Releases/Desktop/Athena_20.png) | [Clear](../../art/evidence/Athena-skin.json) |
| [Ra](../../art/renders/Practice/InArena/Ra.png) | Light falcon face and high solar disc | Solar power raised and brought down from above | [5.5 m/s](../../art/renders/Ra/Motion/Run.png) | [0.900 s](../../art/renders/Ra/Motion/BasicAttack.png) | [06](../../art/renders/Presentation/Releases/Desktop/Ra_06.png) · [11](../../art/renders/Presentation/Releases/Desktop/Ra_11.png) · [12](../../art/renders/Presentation/Releases/Desktop/Ra_12.png) · [13](../../art/renders/Presentation/Releases/Desktop/Ra_13.png) · [15](../../art/renders/Presentation/Releases/Desktop/Ra_15.png) · [18](../../art/renders/Presentation/Releases/Desktop/Ra_18.png) · [20](../../art/renders/Presentation/Releases/Desktop/Ra_20.png) | [Clear](../../art/evidence/Ra-skin.json) |
| [Horus](../../art/renders/Practice/InArena/Horus.png) | Dark hooked falcon profile and double crown | Long straight blade with a closed grip | [5 m/s](../../art/renders/Horus/Motion/Run.png) | [1.067 s](../../art/renders/Horus/Motion/BasicAttack.png) | [16](../../art/renders/Presentation/Releases/Desktop/Horus_16.png) | [Clear](../../art/evidence/Horus-skin.json) |
| [Neith](../../art/renders/Practice/InArena/Neith.png) | Tall red crown and framed eyes | Nock, draw, loose and string recovery | [6 m/s](../../art/renders/Neith/Motion/Run.png) | [0.800 s](../../art/renders/Neith/Motion/BasicAttack.png) | [06](../../art/renders/Presentation/Releases/Desktop/Neith_06.png) · [11](../../art/renders/Presentation/Releases/Desktop/Neith_11.png) · [12](../../art/renders/Presentation/Releases/Desktop/Neith_12.png) · [13](../../art/renders/Presentation/Releases/Desktop/Neith_13.png) · [15](../../art/renders/Presentation/Releases/Desktop/Neith_15.png) · [18](../../art/renders/Presentation/Releases/Desktop/Neith_18.png) · [20](../../art/renders/Presentation/Releases/Desktop/Neith_20.png) | [Clear](../../art/evidence/Neith-skin.json) |
| [Anubis](../../art/renders/Practice/InArena/Anubis.png) | Long muzzle and upright jackal ears | Long grounded staff carried through the stride | [5.5 m/s](../../art/renders/Anubis/Motion/Run.png) | [0.900 s](../../art/renders/Anubis/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Anubis_12.png) | [Clear](../../art/evidence/Anubis-skin.json) |
| [Raijin](../../art/renders/Practice/InArena/Raijin.png) | Fierce face, tusks and white mane | Two sticks strike the back-mounted drum ring | [5 m/s](../../art/renders/Raijin/Motion/Run.png) | [1.067 s](../../art/renders/Raijin/Motion/BasicAttack.png) | [10](../../art/renders/Presentation/Releases/Desktop/Raijin_10.png) · [15](../../art/renders/Presentation/Releases/Desktop/Raijin_15.png) · [16](../../art/renders/Presentation/Releases/Desktop/Raijin_16.png) · [17](../../art/renders/Presentation/Releases/Desktop/Raijin_17.png) · [19](../../art/renders/Presentation/Releases/Desktop/Raijin_19.png) · [22](../../art/renders/Presentation/Releases/Desktop/Raijin_22.png) · [24](../../art/renders/Presentation/Releases/Desktop/Raijin_24.png) | [Clear](../../art/evidence/Raijin-skin.json) |
| [Susanoo](../../art/renders/Practice/InArena/Susanoo.png) | Square jaw and storm-swept knot | Storm blade and bright edge | [6 m/s](../../art/renders/Susanoo/Motion/Run.png) | [0.800 s](../../art/renders/Susanoo/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Susanoo_12.png) | [Clear](../../art/evidence/Susanoo-skin.json) |
| [Tsukuyomi](../../art/renders/Practice/InArena/Tsukuyomi.png) | Long narrow face and crescent cap | Open silver lunar focus | [5.5 m/s](../../art/renders/Tsukuyomi/Motion/Run.png) | [0.900 s](../../art/renders/Tsukuyomi/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Tsukuyomi_12.png) | [Clear](../../art/evidence/Tsukuyomi-skin.json) |
| [Amaterasu](../../art/renders/Practice/InArena/Amaterasu.png) | Dark framed face and solar headdress | Mirror turns toward the cast | [5.5 m/s](../../art/renders/Amaterasu/Motion/Run.png) | [0.900 s](../../art/renders/Amaterasu/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Amaterasu_12.png) | [Clear](../../art/evidence/Amaterasu-skin.json) |
| [Inti](../../art/renders/Practice/InArena/Inti.png) | Golden face, solar disc and stepped rays | Gold regalia and solar emphasis | [5.5 m/s](../../art/renders/Inti/Motion/Run.png) | [0.900 s](../../art/renders/Inti/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Inti_12.png) | [Clear](../../art/evidence/Inti-skin.json) |
| [Viracocha](../../art/renders/Practice/InArena/Viracocha.png) | High headpiece and weathered cheeks | Paired staffs and rain motifs | [5 m/s](../../art/renders/Viracocha/Motion/Run.png) | [1.067 s](../../art/renders/Viracocha/Motion/BasicAttack.png) | [16](../../art/renders/Presentation/Releases/Desktop/Viracocha_16.png) | [Clear](../../art/evidence/Viracocha-skin.json) |
| [Supay](../../art/renders/Practice/InArena/Supay.png) | Angular mineral mask and green inlays | Paired dark forms evoke Ukhu Pacha | [6 m/s](../../art/renders/Supay/Motion/Run.png) | [0.800 s](../../art/renders/Supay/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Supay_12.png) | [Clear](../../art/evidence/Supay-skin.json) |
| [Pachamama](../../art/renders/Practice/InArena/Pachamama.png) | Rounded cheeks and sprouting crown | Seed, woven mantle and living green | [5.5 m/s](../../art/renders/Pachamama/Motion/Run.png) | [0.900 s](../../art/renders/Pachamama/Motion/BasicAttack.png) | [12](../../art/renders/Presentation/Releases/Desktop/Pachamama_12.png) | [Clear](../../art/evidence/Pachamama-skin.json) |

[Greek motion](../../art/renders/Presentation/GreekMotion.png) · [Japanese motion](../../art/renders/Presentation/JapaneseMotion.png) · [Inca motion](../../art/renders/Presentation/IncaMotion.png) · [Egyptian motion](../../art/renders/Presentation/EgyptianMotion.png)

The Unity importer uses keyframe reduction with rotation error 0.025 and position and scale errors 0.01. [Native clip measurements](../../art/evidence/Presentation/AnimationKeys.csv) found 472,539 keys on the imported float curves. At 30 Hz the same bindings would require 1,870,812 keys if sampled on every frame, including endpoints. The clips retain 25.26% of that reference. This comparison measures key density. It does not measure the size of the player or a change in RAM usage.

### Contacts and shadows

At rest all 25 actors measured **0.00 cm** to the nearest 0.01 cm. The largest absolute gap or penetration was 0.005245 mm. The acceptance tolerance is 0.05 mm. The [independent sampler](../../client/Divine%20Eclipse/Assets/Editor/Art/SupportReview.cs) baked the posed mesh on the CPU and raycast the low vertices of each support against the actual court, stair relief and slope at four idle phases. The [744 readings](../../art/evidence/Presentation/Rest.csv) include paws, talons, the Amaru coil and planted staff tips. The [pose solver](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PoseFooting.cs) adjusts the visual skeleton after animation. The motor owns world travel. No agent or root motion translates the rig.

The [1,184 stair samples](../../art/evidence/Presentation/Stairs.csv) cover 37 positions per run and 37 basic poses per champion. The largest planted foot error was 0.00739 mm and the worst walking tip error was 0.00381 mm. Swing feet are allowed to rise. Inspect [Anubis’s 18-frame stride](../../art/renders/Presentation/Supports). The floor column in the clip tables records raw imported motion before the terrain correction.

The [creature test](../../client/Divine%20Eclipse/ArenaTools/TravelReview.cs) independently skinned the nine moving rigs at their configured speeds. Two cycles in each direction across the court, stairs and incline give 6,630 poses across 13 rig and camp combinations. It measured the lowest visible vertex and the closest support against the surface. The tolerance was 0.5 mm. The largest absolute support error was 0.007153 mm. [Whole frames](../../art/evidence/Presentation/Travel.csv) · [Interpolated frames](../../art/evidence/Presentation/HalfSteps.csv) · [By role](../../art/evidence/Presentation/CreatureTravel.json).

The [first sweep](../../art/evidence/Presentation/Before/Travel.csv) found 398 frames with raised supports. Removing the terrain tilt from the stride calculation revealed [three shell contacts](../../art/evidence/Presentation/Before/TiltCorrection.csv) on descending stairs. Raising the scarab’s underside by 56 mm preserved its width, top and joints. Only running poses lose common lift. Boss leaps keep their authored height.

| Creature | Camp | Speed m/s | Poses | Lowest vertex mm | Max support error mm | Outside tolerance |
| --- | --- | --- | --- | --- | --- | --- |
| Amaru | Boss | 3.5 | 510 | -0.000775 | 0.003815 | 0 |
| Condor | Minor | 3.3 | 510 | -0.003934 | 0.003934 | 0 |
| Cyclops | Boss | 3.5 | 510 | -0.004172 | 0.004172 | 0 |
| Harpy | Buff | 3.7 | 510 | -0.001729 | 0.001729 | 0 |
| Harpy | Minor | 3.3 | 510 | -0.003934 | 0.003934 | 0 |
| Kappa | Buff | 3.7 | 510 | -0.003815 | 0.003815 | 0 |
| Kappa | Minor | 3.3 | 510 | -0.003815 | 0.003815 | 0 |
| Oni | Boss | 3.5 | 510 | -0.004292 | 0.004292 | 0 |
| Puma | Buff | 3.7 | 510 | -0.003934 | 0.003934 | 0 |
| Puma | Minor | 3.3 | 510 | -0.003934 | 0.003934 | 0 |
| Scarab | Buff | 3.7 | 510 | -0.002146 | 0.002742 | 0 |
| Scarab | Minor | 3.3 | 510 | -0.004172 | 0.004172 | 0 |
| Sphinx | Boss | 3.5 | 510 | -0.003695 | 0.007153 | 0 |

The [shadow test](../../client/Divine%20Eclipse/Assets/Editor/Art/PresentationReview.cs) renders idle and attack poses with the Mobile pipeline. Disabling the caster and then rendering only the shadow isolates the silhouette from the character. The changed-pixel count compares the two masks. [Raw differences](../../art/evidence/Presentation/Shadows.csv) · [per-actor summary](../../art/evidence/Presentation/Contacts.json) · [support counts](../../art/evidence/Presentation/Supports.csv).

| Actor | Samples | Max rest mm | Planted mm | Tip mm | Attack frame | Changed px | Peak shadow |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | 24 | 0.002742 | 0.00668 | — | 12 | 21,614 | [Capture](../../art/renders/Presentation/Shadows/Zeus.png) |
| Poseidon | 36 | 0.004649 | 0.00566 | 0.00381 | 16 | 20,190 | [Capture](../../art/renders/Presentation/Shadows/Poseidon.png) |
| Ares | 24 | 0.002623 | 0.00739 | — | 12 | 26,640 | [Capture](../../art/renders/Presentation/Shadows/Ares.png) |
| Athena | 24 | 0.002980 | 0.00620 | — | 12 | 25,902 | [Capture](../../art/renders/Presentation/Shadows/Athena.png) |
| Ra | 24 | 0.002742 | 0.00668 | — | 12 | 19,113 | [Capture](../../art/renders/Presentation/Shadows/Ra.png) |
| Horus | 24 | 0.002146 | 0.00560 | — | 16 | 28,340 | [Capture](../../art/renders/Presentation/Shadows/Horus.png) |
| Neith | 24 | 0.002027 | 0.00691 | — | 12 | 16,503 | [Capture](../../art/renders/Presentation/Shadows/Neith.png) |
| Anubis | 36 | 0.002861 | 0.00644 | 0.00203 | 12 | 19,813 | [Capture](../../art/renders/Presentation/Shadows/Anubis.png) |
| Tsukuyomi | 24 | 0.003338 | 0.00620 | — | 12 | 20,633 | [Capture](../../art/renders/Presentation/Shadows/Tsukuyomi.png) |
| Raijin | 24 | 0.002146 | 0.00560 | — | 16 | 26,990 | [Capture](../../art/renders/Presentation/Shadows/Raijin.png) |
| Susanoo | 24 | 0.002742 | 0.00739 | — | 12 | 22,708 | [Capture](../../art/renders/Presentation/Shadows/Susanoo.png) |
| Amaterasu | 24 | 0.002503 | 0.00620 | — | 12 | 19,956 | [Capture](../../art/renders/Presentation/Shadows/Amaterasu.png) |
| Inti | 24 | 0.002503 | 0.00620 | — | 12 | 20,103 | [Capture](../../art/renders/Presentation/Shadows/Inti.png) |
| Viracocha | 48 | 0.002384 | 0.00551 | 0.00286 | 16 | 25,310 | [Capture](../../art/renders/Presentation/Shadows/Viracocha.png) |
| Supay | 24 | 0.005245 | 0.00715 | — | 12 | 31,743 | [Capture](../../art/renders/Presentation/Shadows/Supay.png) |
| Pachamama | 36 | 0.002861 | 0.00572 | 0.00250 | 12 | 19,853 | [Capture](../../art/renders/Presentation/Shadows/Pachamama.png) |
| Harpy | 24 | 0.000358 | — | — | 10 | 28,766 | [Capture](../../art/renders/Presentation/Shadows/Harpy.png) |
| Cyclops | 24 | 0.000477 | — | — | 10 | 26,323 | [Capture](../../art/renders/Presentation/Shadows/Cyclops.png) |
| Kappa | 24 | 0.000238 | — | — | 10 | 20,073 | [Capture](../../art/renders/Presentation/Shadows/Kappa.png) |
| Oni | 24 | 0.001788 | — | — | 10 | 21,047 | [Capture](../../art/renders/Presentation/Shadows/Oni.png) |
| Condor | 24 | 0.000358 | — | — | 10 | 29,221 | [Capture](../../art/renders/Presentation/Shadows/Condor.png) |
| Puma | 48 | 0.003934 | — | — | 10 | 27,341 | [Capture](../../art/renders/Presentation/Shadows/Puma.png) |
| Amaru | 12 | 0.000119 | — | — | 10 | 6,120 | [Capture](../../art/renders/Presentation/Shadows/Amaru.png) |
| Scarab | 72 | 0.001013 | — | — | 10 | 50,086 | [Capture](../../art/renders/Presentation/Shadows/Scarab.png) |
| Sphinx | 48 | 0.003695 | — | — | 10 | 31,133 | [Capture](../../art/renders/Presentation/Shadows/Sphinx.png) |

At normal play zoom, [six Desktop comparisons](../../art/evidence/Presentation/GameplayShadows.csv) of Athena and Raijin on the court, road and meadow recorded 932–3,028 changed pixels. Restoring the caster restored each frame exactly. [Caster, control and difference crops](../../art/renders/Presentation/Distance.png) · [full frames](../../art/renders/Presentation/Distance) · [first pass](../../art/evidence/Presentation/Before/GameplayShadows.csv) · [filter comparison](../../art/evidence/Presentation/Before/Medium.csv). The separate contact contour follows the planted support points.

### Secondary motion and magic

The [64 run and attack sequences](../../art/evidence/Presentation/Springs.csv) measured 24 updates per second for four secondary joints on Mobile and Web, and 60 updates for eight joints on Desktop. Neith has one additional string joint on both. Cape, hair or headdress, strips and cords follow the body. Anchors and restored poses measured zero drift. Each of [twelve banners](../../art/evidence/Presentation/Pennants.csv) used two or three moving links, with the top fixed. Compare [lower-cost motion](../../art/renders/Presentation/Springs/Budget) and [full motion](../../art/renders/Presentation/Springs/Desktop).

[128 release trials](../../art/evidence/Presentation/Releases.csv) tested four actions per champion in both simulation budgets. The maximum measured gap at the launch socket was 0 mm. No traces remained after reset. The additional [ribbons and arcs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/ArenaStrokes.cs) use a shared procedural mesh with up to 230 triangles observed in one test and no new particle emitters. [Budget captures](../../art/renders/Presentation/Releases/Budget) · [Desktop captures](../../art/renders/Presentation/Releases/Desktop).

At frame 12 Athena’s [shield bash](../../art/renders/Presentation/Releases/Desktop/Athena_12.png) launches one spectral spear on the existing confirmed release. Neith’s bow keeps a visible string through nocking, draw, release and recovery. Raijin’s stick-to-drum errors stayed within 0.2384 mm across the eight paired checks. Inspect [the drum arc](../../art/renders/Presentation/Releases/Desktop/Raijin_16.png), [Zeus’s bolt](../../art/renders/Presentation/Releases/Desktop/Zeus_12.png) and [the water trail](../../art/renders/Presentation/Releases/Desktop/Poseidon_16.png). The [particle table](#effect-budgets) measures the stand-alone prefabs separately.

### Olympus storm

The four off-trail zones use cloud edges, moving wind and scorched rocks. No warning is painted onto the trail. [Approach](../../art/renders/Presentation/Storm/Boundary.png) · [flash](../../art/renders/Presentation/Storm/PlayFlash.png) · [strike](../../art/renders/Presentation/Storm/PlayContact.png) · [sparks](../../art/renders/Presentation/Storm/PlaySparks.png) · [back on the road](../../art/renders/Presentation/Storm/PlayTrail.png) · [generated thunder](../../art/evidence/Presentation/Thunder.wav).

![An exposed champion struck by lightning in Play Mode](../../art/renders/Presentation/Storm/PlayHUD.png)

The [67 recorded observations](../../art/evidence/Presentation/Storm.csv) and [damage measurements](../../art/evidence/Presentation/Storm.txt) show 20.9985 HP lost from 1,050 HP in one second off the trail at (12.86, 33.09), within 0.0002 percentage points of 2%. On the trail in the charged area the loss was zero. The preparation limit held at 1 HP. The [five-second warning](../../art/evidence/Practice/Rules.txt) and separate 8% strike at 90 s remain independent. All [nine playback checks](../../art/evidence/Presentation/StormPlayback.txt) passed, including pause, thunder, return to the road and reset. [Visual driver](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/OlympusStorm.cs) · [regional strike](../../art/renders/Presentation/Storm/Scheduled.png).

The [layout comparison](../../art/evidence/Presentation/Scope.json) against e3036ee2 preserved 116 sites, 108 road segments and 560 existing decorative placements outside the south. The [life pass](../../art/evidence/Presentation/AmbientLayout.csv) added one nonblocking group per sector. See [ambient motion](#ambient-motion) for animation and coverage.

## Arena

The [walkable surface bounds](../../art/evidence/Practice/PracticeOpen.txt) measure **160 × 160 m** across X and Z. The height span is 7.82 m. Horizons extend beyond that footprint. The [saved scene](../../art/evidence/Practice/Placements.json) has 816 placed modules, 818 active renderers and 582,418 active triangles. Including inactive objects gives 610,058 triangles. Actors spawn after selection.

![Four landmark views from the game camera](../../art/renders/Practice/Map/LandmarkComparison.png)

Compare the [top-down](../../art/renders/Practice/Map/TopDownComparison.png) and [isometric](../../art/renders/Practice/Map/IsometricComparison.png) sets in compass order. Marble columns, layered eaves, planted Andean terraces and the pylon entrance are the main orientation cues. [Site list](asset-manifest.md#map-checklist) · [style references](style-guide.md#reading-the-landscape).

| Region | Overhead | Isometric | Landmark | Village | Altar | Sanctuary |
| --- | --- | --- | --- | --- | --- | --- |
| Greek | [TopDown](../../art/renders/Practice/Map/GreekTopDown.png) | [Isometric](../../art/renders/Practice/Map/GreekIsometric.png) | [Landmark](../../art/renders/Practice/Map/GreekLandmark.png) | [Village](../../art/renders/Practice/Map/GreekVillage.png) | [Altar](../../art/renders/Practice/Map/GreekAltar.png) | [Sanctuary](../../art/renders/Practice/Map/GreekSanctuary.png) |
| Japanese | [TopDown](../../art/renders/Practice/Map/JapaneseTopDown.png) | [Isometric](../../art/renders/Practice/Map/JapaneseIsometric.png) | [Landmark](../../art/renders/Practice/Map/JapaneseLandmark.png) | [Village](../../art/renders/Practice/Map/JapaneseVillage.png) | [Altar](../../art/renders/Practice/Map/JapaneseAltar.png) | [Sanctuary](../../art/renders/Practice/Map/JapaneseSanctuary.png) |
| Inca | [TopDown](../../art/renders/Practice/Map/IncaTopDown.png) | [Isometric](../../art/renders/Practice/Map/IncaIsometric.png) | [Landmark](../../art/renders/Practice/Map/IncaLandmark.png) | [Village](../../art/renders/Practice/Map/IncaVillage.png) | [Altar](../../art/renders/Practice/Map/IncaAltar.png) | [Sanctuary](../../art/renders/Practice/Map/IncaSanctuary.png) |
| Egyptian | [TopDown](../../art/renders/Practice/Map/EgyptianTopDown.png) | [Isometric](../../art/renders/Practice/Map/EgyptianIsometric.png) | [Landmark](../../art/renders/Practice/Map/EgyptianLandmark.png) | [Village](../../art/renders/Practice/Map/EgyptianVillage.png) | [Altar](../../art/renders/Practice/Map/EgyptianAltar.png) | [Sanctuary](../../art/renders/Practice/Map/EgyptianSanctuary.png) |
| Eclipse | [TopDown](../../art/renders/Practice/Map/EclipseTopDown.png) | [Isometric](../../art/renders/Practice/Map/EclipseIsometric.png) | — | — | — | — |
| Whole map | [TopDown](../../art/renders/Practice/Map/TopDown.png) | [Isometric](../../art/renders/Practice/Map/Isometric.png) | — | — | — | — |

[Scene inventory](../../art/evidence/Practice/RegionGeometry.csv) counts the saved geometry by root. The separate display layer adds five active two-triangle dials plus inactive weather and ring geometry. Camera-dependent costs appear in [Editor rendering](#editor-rendering).

| Group | Active renderers | Active triangles | All triangles | Colliders |
| --- | --- | --- | --- | --- |
| Greek | 212 | 107,778 | 107,778 | 221 |
| Japanese | 248 | 159,800 | 159,800 | 231 |
| Inca | 164 | 170,263 | 170,923 | 225 |
| Egyptian | 174 | 130,345 | 130,345 | 157 |
| Eclipse | 15 | 14,222 | 15,662 | 14 |
| Display layer | 5 | 10 | 25,550 | 0 |

### Navigation and sightlines

The [pre-change audit](movement-audit.md) records the old faults by position. The current [motor](../../client/Divine%20Eclipse/Assets/Scripts/Arena/ArenaFooting.cs) sweeps a 0.46 m radius, 2 m tall capsule. [3296 approaches](../../art/evidence/Practice/TraversalSolids.csv) stopped at 824 solids. [1090 passages](../../art/evidence/Practice/TraversalGaps.csv) passed both ways. Narrowest gap 1.568 m against a 1.5 m minimum. The southern Japanese shortcut at (49, −42) passed in both directions. The pine and cherry trunks have 4.323 m of horizontal clearance. The explicit path test measured 4.330 m in 3D. [No narrow pairs flagged](../../art/evidence/Practice/TraversalNarrow.csv).

The [mesh comparison](../../art/evidence/Practice/SolidAlignment.csv) found a renderer for each collider and checked 24,441 perimeter samples against triangles in the 2 m standing band. 16 overhead colliders clear the capsule. 1026 samples were inside other solid supports with no walkable point within one capsule radius. The largest shell difference was 0.1742 m at DE_Greek_Outcrop (-11.529, 75.544). The projected shell includes parts of the convex hull below the visible surface. At that outcrop the 23 grounded contacts differed by at most 0.00001 m in plan. The [original audit](movement-audit.md#visible-supports) retains the castle measurements.

The [grounded test](../../client/Divine%20Eclipse/ArenaTools/SolidAlignment.cs) measures the distance from a capsule’s first physics hit to the visible footprint within its standing height. It recorded 16,940 hits on 801 of 824 solids. The other 23 had no directly sampled standing contact. The separate four-direction sweeps include them. The largest measured gap was 4.322 cm at DE_Inca_Kallanka (19.075, 8.070, -74.027). These are discrete samples. Beveled corners still differ from simple collision shapes.

| Capsule test | Hits | Greek columns cm | Central posts cm | Curved trunks cm | Largest gap cm |
| --- | --- | --- | --- | --- | --- |
| [Before fitting](../../art/evidence/Presentation/Before/GroundedSweeps.csv) | 16,885 | 23.170 | 11.760 | 8.250 | 23.170 |
| [After shaft and base fit](../../art/evidence/Presentation/Before/ColumnFit.csv) | 16,940 | 2.236 | 0.000 | 8.250 | 8.250 |
| [After trunk fit](../../art/evidence/Presentation/GroundedSweeps.csv) | 16,940 | 2.236 | 0.000 | 1.535 | 4.322 |

The [refit comparison](../../art/evidence/Presentation/SurfaceFit.json) preserved the visual bindings of all 861 placed renderers and the lighting bake. The [navigation trials](../../art/evidence/Presentation/RoundedVoxels.txt) found a clean crossing at 0.0625 m per voxel. The [trunk tests](../../art/evidence/Presentation/TreeTrials.txt) compared five offsets before the final bake.

The [endpoint survey](../../art/evidence/Practice/Exits.csv) and [graph audit](../../art/evidence/Practice/Gameplay.json) show 153 connected trails through 102 nodes, zero unused ends and zero exitless platforms. The temple is the only single-connection destination. All 6 stairs have two ends. All 9 decks have at least 7 exits. [Terrain seams](../../art/evidence/Practice/Seams.csv) differ by at most 1.23 mm. [Thirty corner walks](../../art/evidence/Practice/CornerWalks.csv) passed across the three class speeds.

All 12 spawns reached the other 11 starts and every available site, including trail nodes, landmarks, camps and bosses. The two closed passes alone drop out while carved. The 5,088 paths also passed 1,261,337 capsule steps in a separate traversal test. Blocking the passes lengthened 40 routes by more than 0.1 m. The largest increase was 3.47 m. The restored navigation CSV matches the open one byte for byte.

| State | Nav triangles | Sites | Direct trails | NavMesh | Capsule steps | Issues |
| --- | --- | --- | --- | --- | --- | --- |
| Open | 9289 | 143 | 153 | [1704 paths](../../art/evidence/Practice/PracticeOpen.csv) | [422,727](../../art/evidence/Practice/WalkOpen.csv) | 0 flags |
| Closed | 9317 | 141 | 145 | [1680 paths](../../art/evidence/Practice/PracticeClosed.csv) | [415,883](../../art/evidence/Practice/WalkClosed.csv) | 0 flags |
| Restored | 9289 | 143 | 153 | [1704 paths](../../art/evidence/Practice/PracticeRestored.csv) | [422,727](../../art/evidence/Practice/WalkRestored.csv) | 0 flags |

Static sightline checks compare a white target in isolation and with its surroundings as occluders. The [19 pickups, markers and relics](../../art/evidence/Practice/Sightlines.json) retained 100% at rest. The least visible of [five dials](../../art/evidence/Practice/CaptureSightlines.json) retained 98.07%. The [Play Mode check](../../art/evidence/Practice/Field.txt) exposed [the player below the roof](../../art/renders/Practice/Field/Acropolis.png) and found no overlap among [clustered labels](../../art/renders/Practice/Field/Cluster.png) or with controls in the test view.

### Lighting

The [Progressive GPU bake](../../art/evidence/Practice/Lighting.json) covers 242 renderers with three non-directional BC6H lightmaps at 5 texels/m. The scene has 1,300 probes, 558 probe receivers, 9 baked lights, one mixed directional sun with three shadow masks and a 128 px reflection probe. [Eclipse sky](../../art/renders/Practice/Map/EclipseSky.png) · [baked files](asset-manifest.md#baked-lighting).

The last column measures the mean RGB difference on a 0–255 scale when toggling the local volume at the sample position.

| Region | Profile | Temperature | Tint | Mean change |
| --- | --- | --- | --- | --- |
| Eclipse | [DE_Eclipse_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Eclipse_Dawn.asset) | 0 | 0 | 4.394 |
| Greek | [DE_Greek_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Greek_Dawn.asset) | -12 | -3 | 6.480 |
| Japanese | [DE_Japanese_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Japanese_Dawn.asset) | 5 | 10 | 1.736 |
| Inca | [DE_Inca_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Inca_Dawn.asset) | -6 | -10 | 2.883 |
| Egyptian | [DE_Egyptian_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Egyptian_Dawn.asset) | 15 | 1 | 3.630 |

### Ambient motion

All [30 regional material groups](../../art/evidence/Practice/Ambient.csv) changed between paired captures. Each 384 × 240 comparison counts pixels whose summed RGB difference exceeded 12 between 0.23 s and 1.27 s. The [probe](../../client/Divine%20Eclipse/ArenaTools/AmbientReview.cs) isolates a representative mesh from each group.

| Region | Motion | Instances | Example | Changed pixels |
| --- | --- | --- | --- | --- |
| Greek | Cinder | 1 | [DE_Greek_StormMark](../../art/renders/Practice/Ambient/GreekCinder.png) | 108 |
| Greek | Cloud | 9 | [DE_Greek_CloudBank](../../art/renders/Practice/Ambient/GreekCloud.png) | 1816 |
| Greek | Flight | 9 | [DE_Greek_Swallow](../../art/renders/Practice/Ambient/GreekFlight.png) | 253 |
| Greek | Grass | 4 | [DE_Greek_Thyme3](../../art/renders/Practice/Ambient/GreekGrass.png) | 823 |
| Greek | Leaves | 107 | [DE_Greek_OliveTree](../../art/renders/Practice/Ambient/GreekLeaves.png) | 964 |
| Greek | Smoke | 3 | [DE_Greek_Hearth](../../art/renders/Practice/Ambient/GreekSmoke.png) | 1866 |
| Greek | Wings | 1 | [DE_Greek_MeadowWings](../../art/renders/Practice/Ambient/GreekWings.png) | 619 |
| Japanese | Blossom | 1 | [DE_Japanese_CherryDrift](../../art/renders/Practice/Ambient/JapaneseBlossom.png) | 463 |
| Japanese | Flight | 9 | [DE_Japanese_Swallow](../../art/renders/Practice/Ambient/JapaneseFlight.png) | 147 |
| Japanese | Grass | 11 | [DE_Japanese_Sedge3](../../art/renders/Practice/Ambient/JapaneseGrass.png) | 904 |
| Japanese | Koi | 1 | [DE_Japanese_Koi](../../art/renders/Practice/Ambient/JapaneseKoi.png) | 939 |
| Japanese | Leaves | 151 | [DE_Japanese_Sakura](../../art/renders/Practice/Ambient/JapaneseLeaves.png) | 1754 |
| Japanese | Pulse | 13 | [DE_Japanese_Toro](../../art/renders/Practice/Ambient/JapanesePulse.png) | 4682 |
| Japanese | Smoke | 2 | [DE_Japanese_Hearth](../../art/renders/Practice/Ambient/JapaneseSmoke.png) | 1779 |
| Japanese | Water | 2 | [DE_Japanese_InlandSea](../../art/renders/Practice/Ambient/JapaneseWater.png) | 2568 |
| Inca | Flight | 9 | [DE_Inca_Swallow](../../art/renders/Practice/Ambient/IncaFlight.png) | 166 |
| Inca | Grass | 6 | [DE_Inca_Ichu3](../../art/renders/Practice/Ambient/IncaGrass.png) | 5160 |
| Inca | Leaves | 79 | [DE_Inca_Quenua](../../art/renders/Practice/Ambient/IncaLeaves.png) | 1454 |
| Inca | Smoke | 3 | [DE_Inca_Hearth](../../art/renders/Practice/Ambient/IncaSmoke.png) | 1673 |
| Inca | Water | 1 | [DE_Inca_Urubamba](../../art/renders/Practice/Ambient/IncaWater.png) | 1404 |
| Inca | Wings | 1 | [DE_Inca_ForestWings](../../art/renders/Practice/Ambient/IncaWings.png) | 865 |
| Egyptian | Flight | 9 | [DE_Egyptian_Swallow](../../art/renders/Practice/Ambient/EgyptianFlight.png) | 242 |
| Egyptian | Grass | 9 | [DE_Egyptian_OasisGrass2](../../art/renders/Practice/Ambient/EgyptianGrass.png) | 1337 |
| Egyptian | Leaves | 73 | [DE_Egyptian_DatePalm](../../art/renders/Practice/Ambient/EgyptianLeaves.png) | 2268 |
| Egyptian | Smoke | 4 | [DE_Egyptian_Hearth](../../art/renders/Practice/Ambient/EgyptianSmoke.png) | 1939 |
| Egyptian | Water | 1 | [DE_Egyptian_Oasis](../../art/renders/Practice/Ambient/EgyptianWater.png) | 3992 |
| Egyptian | Wings | 1 | [DE_Egyptian_RiverWings](../../art/renders/Practice/Ambient/EgyptianWings.png) | 841 |
| Eclipse | Orbit | 1 | [DE_Eclipse_VesperWings](../../art/renders/Practice/Ambient/EclipseOrbit.png) | 577 |
| Eclipse | Orrery | 4 | [DE_Eclipse_Armillary](../../art/renders/Practice/Ambient/EclipseOrrery.png) | 6945 |
| Eclipse | Pulse | 1 | [DE_Eclipse_Meridian](../../art/renders/Practice/Ambient/EclipsePulse.png) | 165 |

## Event previews

The [preview window](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaPreview.cs) drove [47 captures](../../art/evidence/Practice/EventPreviews.json) in the Mobile profile of the Mac Editor. CaptureMobile exercised the same controls on a temporary scene load outside Play Mode. The NavMesh closure tests ran in Play Mode. The visuals have no event schedule, damage, chance or scoring logic.

### Regional events

All four received a five-second warning. Lightning uses a one-second sample for art review. The other durations match [the event table](../05-map-and-eclipse.md#advanced-environmental-mechanics). The caller controls each transition. Only the two Inca obstacles were active during a collapse.

Motion change compares two samples while the effect plays. Stop change compares the final frame with the clear region. Both are mean absolute differences per RGB channel on a 0–255 scale.

| Region | Effect | Zones | Play input (s) | Telegraph | Active | Next | Coverage | Clear | Motion change | Stop change |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Greek | Lightning | 4 | 1 | [Warning](../../art/renders/Practice/Events/Greek_Warning.png) | [Play](../../art/renders/Practice/Events/Greek_Play.png) | [Motion](../../art/renders/Practice/Events/Greek_Motion.png) | [Coverage](../../art/renders/Practice/Events/Greek_Coverage.png) | [Stop](../../art/renders/Practice/Events/Greek_Stop.png) | 0.70 | 0.00 |
| Japanese | Fog | 4 | 20 | [Warning](../../art/renders/Practice/Events/Japanese_Warning.png) | [Play](../../art/renders/Practice/Events/Japanese_Play.png) | [Motion](../../art/renders/Practice/Events/Japanese_Motion.png) | [Coverage](../../art/renders/Practice/Events/Japanese_Coverage.png) | [Stop](../../art/renders/Practice/Events/Japanese_Stop.png) | 1.61 | 0.00 |
| Inca | Landslide | 2 | 15 | [Warning](../../art/renders/Practice/Events/Inca_Warning.png) | [Play](../../art/renders/Practice/Events/Inca_Play.png) | [Motion](../../art/renders/Practice/Events/Inca_Motion.png) | [Coverage](../../art/renders/Practice/Events/Inca_Coverage.png) | [Stop](../../art/renders/Practice/Events/Inca_Stop.png) | 1.25 | 0.00 |
| Egyptian | Sandstorm | 4 | 20 | [Warning](../../art/renders/Practice/Events/Egyptian_Warning.png) | [Play](../../art/renders/Practice/Events/Egyptian_Play.png) | [Motion](../../art/renders/Practice/Events/Egyptian_Motion.png) | [Coverage](../../art/renders/Practice/Events/Egyptian_Coverage.png) | [Stop](../../art/renders/Practice/Events/Egyptian_Stop.png) | 3.62 | 0.00 |

### Eclipse boundary

Each 1,536 px overhead image measures the brightest added radial band against the same view without the boundary. Interior change excludes the 0.85 m nearest the band. To isolate tint strength, a separate test held the radius at 33 m and measured mean RGB from 36 to 67 m for each tier. The exterior darkens at every step.

| Requested m | Tier | Peak m | Error m | m/px | Interior change | Exterior at 33 m | Overhead | Isometric |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 113 | 0 | 113.102 | 0.102 | 0.1611 | 0.002 | 108.12 | [Top](../../art/renders/Practice/Events/Radius_113m.png) | [Edge](../../art/renders/Practice/Events/Edge_113m.png) |
| 73 | 1 | 73.066 | 0.066 | 0.1041 | 0.003 | 103.29 | [Top](../../art/renders/Practice/Events/Radius_73m.png) | [Edge](../../art/renders/Practice/Events/Edge_73m.png) |
| 53 | 2 | 53.048 | 0.048 | 0.0756 | 0.005 | 97.87 | [Top](../../art/renders/Practice/Events/Radius_53m.png) | [Edge](../../art/renders/Practice/Events/Edge_53m.png) |
| 33 | 3 | 33.030 | 0.030 | 0.0471 | 0.007 | 91.76 | [Top](../../art/renders/Practice/Events/Radius_33m.png) | [Edge](../../art/renders/Practice/Events/Edge_33m.png) |
| 16 | 4 | 15.969 | 0.031 | 0.0228 | 0.006 | 84.73 | [Top](../../art/renders/Practice/Events/Radius_16m.png) | [Edge](../../art/renders/Practice/Events/Edge_16m.png) |
| 4 | 5 | 4.063 | 0.063 | 0.0076 | 0.061 | 76.38 | [Top](../../art/renders/Practice/Events/Radius_4m.png) | [Edge](../../art/renders/Practice/Events/Edge_4m.png) |

### Capture areas

Each dial has nine walkable samples, one at its center and eight at 76% of its displayed radius. The visual radius follows the dais. The [relic](../07-economy.md#the-final-eclipse-and-pot-closure) represents a 20-second capture. The four [Altar of Faith](../07-economy.md#divine-contracts) displays accept the same normalized fill input. Only the caller determines eligibility, elapsed time and ownership. Resetting fill preserved the given owner. Restoring the neutral color then reproduced the initial frame.

| Region | Visual m | Walkable | Swatch | Empty | Half | Full | Reset change |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Greek | 1.93 | 9 | 1 | [0%](../../art/renders/Practice/Events/Greek_Claim_000.png) | [50%](../../art/renders/Practice/Events/Greek_Claim_050.png) | [100%](../../art/renders/Practice/Events/Greek_Claim_100.png) | 0.00 |
| Japanese | 1.93 | 9 | 2 | [0%](../../art/renders/Practice/Events/Japanese_Claim_000.png) | [50%](../../art/renders/Practice/Events/Japanese_Claim_050.png) | [100%](../../art/renders/Practice/Events/Japanese_Claim_100.png) | 0.00 |
| Inca | 1.93 | 9 | 3 | [0%](../../art/renders/Practice/Events/Inca_Claim_000.png) | [50%](../../art/renders/Practice/Events/Inca_Claim_050.png) | [100%](../../art/renders/Practice/Events/Inca_Claim_100.png) | 0.00 |
| Egyptian | 1.93 | 9 | 0 | [0%](../../art/renders/Practice/Events/Egyptian_Claim_000.png) | [50%](../../art/renders/Practice/Events/Egyptian_Claim_050.png) | [100%](../../art/renders/Practice/Events/Egyptian_Claim_100.png) | 0.00 |
| Eclipse | 2.68 | 9 | 2 | [0%](../../art/renders/Practice/Events/Eclipse_Claim_000.png) | [50%](../../art/renders/Practice/Events/Eclipse_Claim_050.png) | [100%](../../art/renders/Practice/Events/Eclipse_Claim_100.png) | 0.00 |

## Local practice

[Play the scene](../06-match-flow.md#playing-in-unity) · [check totals](../../art/evidence/Practice/Gameplay.json) · [serialized parameters](../../art/evidence/Practice/Tuning.json) · [simulation](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeSession.cs) · [scene and input](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeView.cs). The tests use local 30 Hz rules. This pass has no networked match, wallet, USDC, settlement or standings.

| Report | Passed | Coverage |
| --- | --- | --- |
| [Terrain and progression](../../art/evidence/Practice/Rules.txt) | 45 | 0.8× sand, 1× road, 2% storm per second, 8% lightning, 19/24 m vision, XP boundaries, warning, skip, six radii and interpolation |
| [Combat and rewards](../../art/evidence/Practice/Combat.txt) | 169 | Both roster sizes, ally protection, lethal hits, 20/30/120 XP, buff refresh and respawn, 90 s blessings, contested last hit |
| [Encounter and visibility cases](../../art/evidence/Practice/Encounters.txt) | 139 | Approach, retaliation, reset, telegraphed specials, loss of targeting, in-flight shots, 1 HP floor, simultaneous impacts, 48 dashes at obstacles |
| [Play Mode input](../../art/evidence/Practice/Session.txt) | 43 | Selection, movement, basic and aimed special, terrace aim, cover, escape from closure, pause, skip, automatic phase, defeat, minute 15, restart and reset |
| [In-scene visual checks](../../art/evidence/Practice/Field.txt) | 18 | Roof cutaway, clustered labels and all four boss attacks |
| [All actions in simulation](../../art/evidence/Practice/Combat.csv) | 128 | 16 champions × four slots × two roster sizes, cooldown and single-release checks |
| [All actions in Play Mode](../../art/evidence/Practice/PlayCasts.csv) | 128 | Actual controllers and emitters, release count, target HP, healing, shields and cooldown locks |

The action matrix grants 450 XP to each champion through progression in a disposable test. Normal runs start at zero. Separate checks cover 99/100, 249/250, 449/450 and 699/700 XP. Time-boundary cases advance the test clock directly. [36 provisional specials](../04-pantheons-and-champions.md#provisional-abilities-for-local-practice) and the four original kits use the same rules for player and AI.

All ten concealment patches broke targeting from outside. Pursuers in the same patch could see the target. Attacks revealed champions through tick 59 and cover resumed at tick 60. AI retained the last sighting. In-flight projectiles kept their original direction. The player could target the 5.46 m terrace with zero measured aim error. [Bamboo](../../art/renders/Practice/Session/Bamboo.png) · [Terrace](../../art/renders/Practice/Session/Terrace.png) · [Warning](../../art/renders/Practice/Session/LandslideWarning.png) · [Blocked passes](../../art/renders/Practice/Session/Landslide.png).

### Creatures and encounters

Blender and the [Unity Animator measurements](../../art/evidence/Practice/Guardians.csv) agree on triangles, the single material and one 1,024 px atlas per creature. Idle and Run loop. Endpoint is the greater of the two measured loop displacements. Boss warnings locked the target 1.167 s before impact in the dodge tests. Standing in each marked area in the separate field test produced one 128 HP hit.

| Rig | Tri budget | Triangles | Materials | Atlas px | Clips | Endpoint mm | Idle | Attack | Special | In play |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| [Harpy](../../art/evidence/Practice/Guardians/Harpy.json) | 1.5–4k | 1,740 | 1 | 1024 | 5 | 0.001 | [Idle](../../art/renders/Practice/Guardians/Harpy_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Harpy_Attack.png) | — | — |
| [Cyclops](../../art/evidence/Practice/Guardians/Cyclops.json) | 8–15k | 10,040 | 1 | 1024 | 6 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Cyclops_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Cyclops_Attack.png) | [Special](../../art/renders/Practice/Guardians/Cyclops_Special.png) | [Warning](../../art/renders/Practice/Field/Cyclops.png) |
| [Kappa](../../art/evidence/Practice/Guardians/Kappa.json) | 1.5–4k | 1,820 | 1 | 1024 | 5 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Kappa_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Kappa_Attack.png) | — | — |
| [Oni](../../art/evidence/Practice/Guardians/Oni.json) | 8–15k | 8,402 | 1 | 1024 | 6 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Oni_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Oni_Attack.png) | [Special](../../art/renders/Practice/Guardians/Oni_Special.png) | [Warning](../../art/renders/Practice/Field/Oni.png) |
| [Condor](../../art/evidence/Practice/Guardians/Condor.json) | 1.5–4k | 1,716 | 1 | 1024 | 5 | 0.002 | [Idle](../../art/renders/Practice/Guardians/Condor_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Condor_Attack.png) | — | — |
| [Puma](../../art/evidence/Practice/Guardians/Puma.json) | 1.5–4k | 2,024 | 1 | 1024 | 5 | 0.001 | [Idle](../../art/renders/Practice/Guardians/Puma_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Puma_Attack.png) | — | — |
| [Amaru](../../art/evidence/Practice/Guardians/Amaru.json) | 8–15k | 12,680 | 1 | 1024 | 6 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Amaru_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Amaru_Attack.png) | [Special](../../art/renders/Practice/Guardians/Amaru_Special.png) | [Warning](../../art/renders/Practice/Field/Amaru.png) |
| [Scarab](../../art/evidence/Practice/Guardians/Scarab.json) | 1.5–4k | 1,558 | 1 | 1024 | 5 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Scarab_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Scarab_Attack.png) | — | — |
| [Sphinx](../../art/evidence/Practice/Guardians/Sphinx.json) | 8–15k | 8,264 | 1 | 1024 | 6 | 0.001 | [Idle](../../art/renders/Practice/Guardians/Sphinx_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Sphinx_Attack.png) | [Special](../../art/renders/Practice/Guardians/Sphinx_Special.png) | [Warning](../../art/renders/Practice/Field/Sphinx.png) |

Minor camps stayed cleared. Buff camps reduced cooldowns by 15% for 60 s, reappeared at 90 s and refreshed without more XP. Each boss stayed down. The killer received XP. The four 10% effects changed damage, resistance, healing or maximum HP for 90 s. Eligible allies shared the blessing during preparation. A nearer late projectile won the contested Amaru hit.

### Rival exploration

[Eight accelerated sessions](../../art/evidence/Practice/Journeys.csv) used normal progression, a stationary human slot and either three or eleven AI. Each ran until defeat or the time limit. All 56 [AI participants](../../art/evidence/Practice/JourneysActors.csv) visited all four regions and cast abilities. Longest observed idle interval was 1.23 s. Multiple attackers on the same boss count as a contest. Camp counts include returning buff camps.

| Player | AI | End s | Min prep HP | At 1 HP before combat | Clears | Boss kills | Contested | PvP hits | Hits on player | Top XP |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | 3 | 336.90 | 1.00 | 2 | 13 | 3 | 0 | 60 | 7 | 610 |
| Zeus | 11 | 307.93 | 1.00 | 3 | 19 | 3 | 2 | 230 | 10 | 380 |
| Athena | 3 | 319.40 | 1.00 | 0 | 13 | 3 | 1 | 42 | 12 | 690 |
| Athena | 11 | 304.03 | 1.00 | 2 | 20 | 4 | 2 | 180 | 16 | 600 |
| Supay | 3 | 351.83 | 1.00 | 1 | 7 | 2 | 3 | 94 | 15 | 400 |
| Supay | 11 | 301.57 | 1.00 | 3 | 22 | 4 | 2 | 169 | 9 | 450 |
| Horus | 3 | 317.67 | 1.00 | 1 | 17 | 3 | 2 | 51 | 16 | 740 |
| Horus | 11 | 313.13 | 1.00 | 3 | 20 | 4 | 3 | 266 | 16 | 480 |

Earlier five-second position traces cover [three](../../art/evidence/Practice/Roam3.csv) and [eleven](../../art/evidence/Practice/Roam11.csv) rivals. The initial [patrol audit](../../art/evidence/Practice/PatrolAudit.csv) found six to nine champions at the floor in the larger group. In the current four runs with eleven rivals, two to three entered combat at 1 HP. [Human playtesting](../11-open-items.md) should address this before balance changes.

The survival runs ended before minute six. A separate [Eclipse probe](../../client/Divine%20Eclipse/ArenaTools/RingRetreat.cs) placed one full-health AI outside the ring with a stationary player at the relic. It advanced the clock to 9:00, 11:00, 13:00 or 14:45 before enabling simulation at a boss site, village, altar or spawn respectively. All 16 champions retreated on the first tick, took damage and reached safety in at most 6.600 s across [256 tests](../../art/evidence/Practice/RingRetreat.csv). In the 64 final approaches, every rival reached safety before hitting the player. The latest first hit came 3.167 s after placement.

### Unity UI review

The interface follows the project’s existing UI Toolkit setup. [Layout](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Practice.uxml) · [styles](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Practice.uss) · [controller](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/PracticeHud.cs) · [map and indicators](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Compass.cs) · [test fixture](../../client/Divine%20Eclipse/Assets/Scripts/Arena/Tests/ArenaHudStates.cs). The fixture uses the existing UI Test Framework. This pass added no packages.

The [Play Mode UI test](../../art/evidence/Practice/UIStates.json) passed selection, both group sizes, interaction and layout checks, drag aiming, attack hold, map expansion, skip, pause, defeat and restart. The initial attempt exposed an incorrectly sized root. After fixing the hit bounds, the first visual pass introduced the star chart, larger type and pantheon selection cues. New images showed weak cooldown contrast and an unclear map. A second pass strengthened the controls and corrected the inverted map axis. The current cards keep faces in frame and Raijin’s mark matches the drum ring.

| Mock state | Dark | Light |
| --- | --- | --- |
| initial | [Dark](../../art/renders/Practice/HUD/initial-dark.png) | [Light](../../art/renders/Practice/HUD/initial-light.png) |
| choose | [Dark](../../art/renders/Practice/HUD/choose-dark.png) | [Light](../../art/renders/Practice/HUD/choose-light.png) |
| prepare | [Dark](../../art/renders/Practice/HUD/prepare-dark.png) | [Light](../../art/renders/Practice/HUD/prepare-light.png) |
| navigation | [Dark](../../art/renders/Practice/HUD/navigation-dark.png) | [Light](../../art/renders/Practice/HUD/navigation-light.png) |
| combat | [Dark](../../art/renders/Practice/HUD/combat-dark.png) | [Light](../../art/renders/Practice/HUD/combat-light.png) |
| defeat | [Dark](../../art/renders/Practice/HUD/defeat-dark.png) | [Light](../../art/renders/Practice/HUD/defeat-light.png) |

Earlier practice captures show [all 16 choices](../../art/renders/Practice/HUD/roster.png), [movement and XP controls](../../art/renders/Practice/HUD/local.png) and [the boundary](../../art/renders/Practice/HUD/eclipse.png). For the current art see the [standalone check](#import-and-regression) and the [storm view](../../art/renders/Presentation/Storm/PlayHUD.png). Pointer tests cover touch-style input. A phone has yet to be tested.

Unity 6000.7 references consulted for the interface

[Panel Renderer component](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component.md) · [Panel Settings](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-panel-settings.md) · [Theme Style Sheet](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/uie-tss.md) · [USS properties reference](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/reference.md) · [USS custom properties](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/variables/custom-properties.md) · [Transitions](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uie-transitions.md)

[Set background images](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds.md) · [Visual elements](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-element-ref.md) · [Work with text](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-work-with-text.md) · [Events](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events.md) · [Manipulators](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-manipulators.md)

[Generate 2D visual content](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-generate-2d-visual-content.md) · [Radial progress](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-radial-progress-use-vector-api.md) · [USS selectors](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/selectors.md) · [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d.md) · [FillGradient](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/fillgradient.md)

## Editor rendering

**48 of 48 comparisons passed** for average and peak draw calls and batch counts. The [paired measurements](../../art/evidence/Presentation/Performance.csv) cover every view separately. The tables show the previous 160 m arena at e3036ee2 → the revised 160 m arena at 4a7f9495. Peak counters need not occur on the same frame.

Peak values across the four boss fights

| Preset | Triangles | Draw calls | Batches | Shadow casters |
| --- | --- | --- | --- | --- |
| Mobile | 444,513 → 460,002 | 276 → 239 | 70 → 68 | 87 → 87 |
| Web | 444,513 → 460,002 | 276 → 239 | 70 → 68 | 87 → 87 |
| Desktop | 1,062,761 → 855,217 | 472 → 381 | 83 → 72 | 229 → 188 |

Geometry cost rose in 15 views. The scene has 582,418 active triangles at rest, up from 490,995. The new ridge and longer visible silhouettes make triangle and shadow costs worth monitoring even when draws fall. No device FPS is inferred.

### Quality presets

The [saved quality map](../../art/evidence/Presentation/Presets.csv) selects the active URP asset by platform. Mobile and Web share renderer data and use separate pipeline assets. The Desktop pipeline keeps the former PC asset identity. These defaults are project-wide and also affect SunTrial and SampleScene. See [pipeline and rollback](pipeline.md#quality-and-lighting).

| Platform | Tier | Render scale | Shadow atlas | Distance m | Cascades | Filter | Spring Hz |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Android | Mobile | 0.8 | 1024 | 42 | 1 | Hard | 24 |
| Standalone | Desktop | 1 | 2048 | 64 | 2 | Soft | 60 |
| WebGL | Web | 0.8 | 1024 | 42 | 1 | Hard | 24 |
| iPhone | Mobile | 0.8 | 1024 | 42 | 1 | Hard | 24 |

Each profile ran in its own Editor process on Apple M5 Pro under Metal at 1,920 × 1,080 with multithreaded rendering. The previous Web default used Mobile. The platform filter can show Standalone’s tier during Play Mode. Each sample checks the actual pipeline asset. [Comparison script](../../art/blender/scripts/presentation_verify.py).

| Profile | Previous | Baseline data | Revision data | Stress captures |
| --- | --- | --- | --- | --- |
| Mobile | Mobile | [Fixed](../../art/evidence/Presentation/Before/Mobile.json) · [Play](../../art/evidence/Presentation/Before/MobileCrowd.csv) · [Debugger](../../art/evidence/Presentation/Before/MobileEvents.csv) | [Fixed](../../art/evidence/Presentation/After/Mobile.json) · [Play](../../art/evidence/Presentation/After/MobileCrowd.csv) · [Debugger](../../art/evidence/Presentation/After/MobileEvents.csv) | [Frame pairs](../../art/renders/Presentation/Populated/Mobile) |
| Web | Mobile | [Fixed](../../art/evidence/Presentation/Before/Mobile.json) · [Play](../../art/evidence/Presentation/Before/MobileCrowd.csv) · [Debugger](../../art/evidence/Presentation/Before/MobileEvents.csv) | [Fixed](../../art/evidence/Presentation/After/Web.json) · [Play](../../art/evidence/Presentation/After/WebCrowd.csv) · [Debugger](../../art/evidence/Presentation/After/WebEvents.csv) | [Frame pairs](../../art/renders/Presentation/Populated/Web) |
| Desktop | PC | [Fixed](../../art/evidence/Presentation/Before/PC.json) · [Play](../../art/evidence/Presentation/Before/PCCrowd.csv) · [Debugger](../../art/evidence/Presentation/Before/PCEvents.csv) | [Fixed](../../art/evidence/Presentation/After/Desktop.json) · [Play](../../art/evidence/Presentation/After/DesktopCrowd.csv) · [Debugger](../../art/evidence/Presentation/After/DesktopEvents.csv) | [Frame pairs](../../art/renders/Presentation/Populated/Desktop) |

### Fixed cameras

The [fixed camera test](../../client/Divine%20Eclipse/Assets/Editor/Art/FrameReview.cs) recorded 16 frames after eight warmups for each of 11 viewpoints. The same objectives, zoom settings and weather states are compared. Cameras follow the revised Inca objectives. A separate Frame Debugger capture confirmed the SRP batch count in each view. No static, dynamic or instanced batches were recorded in these views.

| Tier | View | Triangles | Draws | SRP | Dynamic | Batches | Shadow casters |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Mobile | Center | 124,848 → 158,619 | 125 → 113 | 11 → 6 | 0 → 0 | 11 → 6 | 62 → 52 |
| Mobile | Greek altar | 123,516 → 96,641 | 119 → 111 | 10 → 7 | 0 → 0 | 10 → 7 | 56 → 45 |
| Mobile | Japanese altar | 189,095 → 163,124 | 172 → 169 | 10 → 6 | 0 → 0 | 10 → 6 | 79 → 79 |
| Mobile | Inca altar | 146,296 → 145,621 | 146 → 118 | 12 → 6 | 0 → 0 | 12 → 6 | 68 → 53 |
| Mobile | Egyptian altar | 131,035 → 117,753 | 131 → 107 | 11 → 6 | 0 → 0 | 11 → 6 | 62 → 43 |
| Mobile | Greek event and boundary | 138,492 → 114,679 | 129 → 127 | 8 → 8 | 0 → 0 | 8 → 8 | 56 → 49 |
| Mobile | Japanese event and boundary | 160,408 → 138,688 | 167 → 161 | 8 → 7 | 0 → 0 | 8 → 7 | 77 → 69 |
| Mobile | Inca event and boundary | 132,003 → 152,250 | 136 → 121 | 12 → 6 | 0 → 0 | 12 → 6 | 61 → 40 |
| Mobile | Egyptian event and boundary | 130,750 → 80,309 | 119 → 98 | 10 → 6 | 0 → 0 | 10 → 6 | 55 → 37 |
| Mobile | Final relic and boundary | 124,850 → 158,621 | 126 → 114 | 11 → 6 | 0 → 0 | 11 → 6 | 62 → 52 |
| Mobile | Whole map | 492,678 → 580,976 | 879 → 836 | 14 → 11 | 0 → 0 | 14 → 11 | 0 → 0 |
| Web | Center | 124,848 → 158,619 | 125 → 113 | 11 → 6 | 0 → 0 | 11 → 6 | 62 → 52 |
| Web | Greek altar | 123,516 → 96,641 | 119 → 111 | 10 → 7 | 0 → 0 | 10 → 7 | 56 → 45 |
| Web | Japanese altar | 189,095 → 163,124 | 172 → 169 | 10 → 6 | 0 → 0 | 10 → 6 | 79 → 79 |
| Web | Inca altar | 146,296 → 145,621 | 146 → 118 | 12 → 6 | 0 → 0 | 12 → 6 | 68 → 53 |
| Web | Egyptian altar | 131,035 → 117,753 | 131 → 107 | 11 → 6 | 0 → 0 | 11 → 6 | 62 → 43 |
| Web | Greek event and boundary | 138,492 → 114,679 | 129 → 127 | 8 → 8 | 0 → 0 | 8 → 8 | 56 → 49 |
| Web | Japanese event and boundary | 160,408 → 138,688 | 167 → 161 | 8 → 7 | 0 → 0 | 8 → 7 | 77 → 69 |
| Web | Inca event and boundary | 132,003 → 152,250 | 136 → 121 | 12 → 6 | 0 → 0 | 12 → 6 | 61 → 40 |
| Web | Egyptian event and boundary | 130,750 → 80,309 | 119 → 98 | 10 → 6 | 0 → 0 | 10 → 6 | 55 → 37 |
| Web | Final relic and boundary | 124,850 → 158,621 | 126 → 114 | 11 → 6 | 0 → 0 | 11 → 6 | 62 → 52 |
| Web | Whole map | 492,678 → 580,976 | 879 → 836 | 14 → 11 | 0 → 0 | 14 → 11 | 0 → 0 |
| Desktop | Center | 244,238 → 281,272 | 241 → 201 | 25 → 10 | 0 → 0 | 25 → 10 | 141 → 103 |
| Desktop | Greek altar | 236,924 → 167,656 | 235 → 181 | 23 → 11 | 0 → 0 | 23 → 11 | 142 → 87 |
| Desktop | Japanese altar | 388,889 → 280,835 | 323 → 269 | 23 → 10 | 0 → 0 | 23 → 10 | 202 → 155 |
| Desktop | Inca altar | 287,714 → 252,430 | 283 → 204 | 27 → 10 | 0 → 0 | 27 → 10 | 167 → 112 |
| Desktop | Egyptian altar | 251,201 → 184,662 | 267 → 188 | 26 → 10 | 0 → 0 | 26 → 10 | 164 → 94 |
| Desktop | Greek event and boundary | 259,784 → 208,492 | 230 → 215 | 19 → 12 | 0 → 0 | 19 → 12 | 129 → 111 |
| Desktop | Japanese event and boundary | 328,222 → 247,175 | 336 → 271 | 19 → 11 | 0 → 0 | 19 → 11 | 219 → 154 |
| Desktop | Inca event and boundary | 275,197 → 269,893 | 262 → 202 | 27 → 10 | 0 → 0 | 27 → 10 | 148 → 83 |
| Desktop | Egyptian event and boundary | 253,290 → 148,274 | 231 → 176 | 23 → 10 | 0 → 0 | 23 → 10 | 133 → 84 |
| Desktop | Final relic and boundary | 244,240 → 281,274 | 242 → 202 | 25 → 10 | 0 → 0 | 25 → 10 | 141 → 103 |
| Desktop | Whole map | 699,554 → 827,254 | 1,178 → 1,120 | 23 → 16 | 0 → 0 | 23 → 16 | 0 → 0 |

### Populated camera views

The [Play Mode probe](../../client/Divine%20Eclipse/ArenaTools/PopulationReview.cs) recorded 120 consecutive frames after ten warmups at spawn and around each boss. Every boss test starts Zeus and eleven level-one AI 4.35 m from the boss. The runs share the same time steps, trigger the same actions and include thirteen active combatants in the fight. Normal spawn visibility varies. The two images per view are samples 28 and 78.

| Tier | View | Triangles | Draws | SRP | Dynamic | Batches | Shadow casters |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Mobile | [Spawn](../../art/renders/Presentation/Populated/Mobile/Spawn28.png) · [later](../../art/renders/Presentation/Populated/Mobile/Spawn78.png) | 277,934 → 324,751 | 124 → 119 | 8 → 7 | 0 → 0 | 8 → 7 | 59 → 53 |
| Mobile | [Greek](../../art/renders/Presentation/Populated/Mobile/Greek28.png) · [later](../../art/renders/Presentation/Populated/Mobile/Greek78.png) | 404,214 → 386,896 | 220 → 197 | 8 → 8 | 61 → 60 | 69 → 68 | 69 → 55 |
| Mobile | [Japanese](../../art/renders/Presentation/Populated/Mobile/Japanese28.png) · [later](../../art/renders/Presentation/Populated/Mobile/Japanese78.png) | 444,513 → 424,370 | 243 → 239 | 9 → 7 | 61 → 60 | 70 → 67 | 79 → 87 |
| Mobile | [Inca](../../art/renders/Presentation/Populated/Mobile/Inca28.png) · [later](../../art/renders/Presentation/Populated/Mobile/Inca78.png) | 415,545 → 460,002 | 276 → 220 | 9 → 7 | 59 → 57 | 68 → 64 | 87 → 54 |
| Mobile | [Egyptian](../../art/renders/Presentation/Populated/Mobile/Egyptian28.png) · [later](../../art/renders/Presentation/Populated/Mobile/Egyptian78.png) | 410,313 → 400,063 | 220 → 197 | 8 → 7 | 61 → 59 | 69 → 66 | 62 → 54 |
| Web | [Spawn](../../art/renders/Presentation/Populated/Web/Spawn28.png) · [later](../../art/renders/Presentation/Populated/Web/Spawn78.png) | 277,934 → 324,751 | 124 → 119 | 8 → 7 | 0 → 0 | 8 → 7 | 59 → 53 |
| Web | [Greek](../../art/renders/Presentation/Populated/Web/Greek28.png) · [later](../../art/renders/Presentation/Populated/Web/Greek78.png) | 404,214 → 386,896 | 220 → 197 | 8 → 8 | 61 → 60 | 69 → 68 | 69 → 55 |
| Web | [Japanese](../../art/renders/Presentation/Populated/Web/Japanese28.png) · [later](../../art/renders/Presentation/Populated/Web/Japanese78.png) | 444,513 → 424,370 | 243 → 239 | 9 → 7 | 61 → 60 | 70 → 67 | 79 → 87 |
| Web | [Inca](../../art/renders/Presentation/Populated/Web/Inca28.png) · [later](../../art/renders/Presentation/Populated/Web/Inca78.png) | 415,545 → 460,002 | 276 → 220 | 9 → 7 | 59 → 57 | 68 → 64 | 87 → 54 |
| Web | [Egyptian](../../art/renders/Presentation/Populated/Web/Egyptian28.png) · [later](../../art/renders/Presentation/Populated/Web/Egyptian78.png) | 410,313 → 400,063 | 220 → 197 | 8 → 7 | 61 → 59 | 69 → 66 | 62 → 54 |
| Desktop | [Spawn](../../art/renders/Presentation/Populated/Desktop/Spawn28.png) · [later](../../art/renders/Presentation/Populated/Desktop/Spawn78.png) | 603,058 → 572,432 | 234 → 207 | 17 → 11 | 0 → 0 | 17 → 11 | 127 → 98 |
| Desktop | [Greek](../../art/renders/Presentation/Populated/Desktop/Greek28.png) · [later](../../art/renders/Presentation/Populated/Desktop/Greek78.png) | 910,934 → 745,887 | 350 → 308 | 18 → 12 | 61 → 60 | 79 → 72 | 153 → 121 |
| Desktop | [Japanese](../../art/renders/Presentation/Populated/Desktop/Japanese28.png) · [later](../../art/renders/Presentation/Populated/Desktop/Japanese78.png) | 1,024,273 → 828,164 | 410 → 381 | 22 → 11 | 61 → 60 | 83 → 71 | 202 → 188 |
| Desktop | [Inca](../../art/renders/Presentation/Populated/Desktop/Inca28.png) · [later](../../art/renders/Presentation/Populated/Desktop/Inca78.png) | 1,062,761 → 855,217 | 472 → 338 | 21 → 11 | 59 → 57 | 80 → 68 | 229 → 120 |
| Desktop | [Egyptian](../../art/renders/Presentation/Populated/Desktop/Egyptian28.png) · [later](../../art/renders/Presentation/Populated/Desktop/Egyptian78.png) | 943,979 → 757,438 | 377 → 297 | 20 → 11 | 61 → 59 | 81 → 70 | 168 → 106 |

The generic Batches Count counter returned zero in this Editor. The batch column combines SRP flushes and Unity’s Dynamic Batches Count **within each frame**, then reports the maximum. Static and instanced batch counters read zero. In the [separate diagnostic replays](../../art/evidence/Presentation/CameraEvents.csv) the camera paused at sample 30 or 78. Frame Debugger SRPBatch events matched the profiler on all 50 paused replays and 50 of the corresponding uninterrupted frames. DynamicGeometry and InstancedMesh are separate event types and remain in the raw debugger captures. The reported sum is a proxy for grouped submissions. It excludes individual unbatched draws.

The [visibility test](../../art/evidence/Presentation/ViewBounds.csv) compared 30 gameplay pairs at 896 × 504 with no pixel exceeding two levels of channel difference. The five overview LODs remove small airborne details on 74 of 451,584 pixels at orthographic size 84. The extra bounds test covers 37 noncasting renderers in 434 spans. Native shadow culling remains active for casters. [Editor setup](../../client/Divine%20Eclipse/Assets/Editor/Art/SceneryBudget.cs) · [bounds data](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/SceneryBounds.cs).

## Effect budgets

One prefab at a time. Each 512 px pair covers 16 m on a 1 m grid. Measured mesh edges give range for traces and radius for circles. Guard values are preview-only. The 30 Hz sampler adds warning and impact samples. Live/cap gives the largest observed live population and the sum of emitter caps.

The Editor draws baked Particle System quads into a 256 × 256 floating-point counting target without depth rejection. Peak counts fragments per pixel. Masked counts fragments above the 4% alpha threshold. Covered and screen are peak mean layers over covered pixels and the full target. These are separate maxima. Viewing angle, concurrent effects and hardware change the result.

[Greek](../../art/renders/VFX/Greek.png) · [Egyptian](../../art/renders/VFX/Egyptian.png) · [Japanese](../../art/renders/VFX/Japanese.png) · [Inca](../../art/renders/VFX/Inca.png)

| God | Slot | Meters | Samples | Live/cap | Peak | Masked | Covered | Screen | Grid | Burst |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | [Basic](../../art/evidence/VFX/DE_VFX_Zeus_Basic.json) | 8.000 | 24 | 11/12 | 7 | 6 | 2.813 | 0.070 | [Warning](../../art/renders/VFX/Greek/Zeus/Basic_Warning.png) | [Impact](../../art/renders/VFX/Greek/Zeus/Basic_Impact.png) |
| Zeus | [H1](../../art/evidence/VFX/DE_VFX_Zeus_H1.json) | 12.000 | 30 | 14/15 | 8 | 7 | 2.686 | 0.156 | [Warning](../../art/renders/VFX/Greek/Zeus/H1_Warning.png) | [Impact](../../art/renders/VFX/Greek/Zeus/H1_Impact.png) |
| Zeus | [H2](../../art/evidence/VFX/DE_VFX_Zeus_H2.json) | 3.000 | 32 | 16/17 | 7 | 6 | 2.449 | 0.258 | [Warning](../../art/renders/VFX/Greek/Zeus/H2_Warning.png) | [Impact](../../art/renders/VFX/Greek/Zeus/H2_Impact.png) |
| Zeus | [Ultimate](../../art/evidence/VFX/DE_VFX_Zeus_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.555 | 0.752 | [Warning](../../art/renders/VFX/Greek/Zeus/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Greek/Zeus/Ultimate_Impact.png) |
| Poseidon | [Basic](../../art/evidence/VFX/DE_VFX_Poseidon_Basic.json) | 2.500 | 24 | 11/11 | 8 | 7 | 2.712 | 0.042 | [Warning](../../art/renders/VFX/Greek/Poseidon/Basic_Warning.png) | [Impact](../../art/renders/VFX/Greek/Poseidon/Basic_Impact.png) |
| Poseidon | [H1](../../art/evidence/VFX/DE_VFX_Poseidon_H1.json) | 1.050 | 30 | 14/15 | 9 | 7 | 2.805 | 0.036 | [Warning](../../art/renders/VFX/Greek/Poseidon/H1_Warning.png) | [Impact](../../art/renders/VFX/Greek/Poseidon/H1_Impact.png) |
| Poseidon | [H2](../../art/evidence/VFX/DE_VFX_Poseidon_H2.json) | 3.000 | 32 | 16/17 | 7 | 6 | 2.449 | 0.258 | [Warning](../../art/renders/VFX/Greek/Poseidon/H2_Warning.png) | [Impact](../../art/renders/VFX/Greek/Poseidon/H2_Impact.png) |
| Poseidon | [Ultimate](../../art/evidence/VFX/DE_VFX_Poseidon_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.567 | 0.752 | [Warning](../../art/renders/VFX/Greek/Poseidon/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Greek/Poseidon/Ultimate_Impact.png) |
| Ares | [Basic](../../art/evidence/VFX/DE_VFX_Ares_Basic.json) | 2.500 | 24 | 11/11 | 8 | 7 | 2.736 | 0.042 | [Warning](../../art/renders/VFX/Greek/Ares/Basic_Warning.png) | [Impact](../../art/renders/VFX/Greek/Ares/Basic_Impact.png) |
| Ares | [H1](../../art/evidence/VFX/DE_VFX_Ares_H1.json) | 12.000 | 30 | 14/15 | 8 | 6 | 2.686 | 0.156 | [Warning](../../art/renders/VFX/Greek/Ares/H1_Warning.png) | [Impact](../../art/renders/VFX/Greek/Ares/H1_Impact.png) |
| Ares | [H2](../../art/evidence/VFX/DE_VFX_Ares_H2.json) | 3.000 | 32 | 16/17 | 7 | 6 | 2.449 | 0.258 | [Warning](../../art/renders/VFX/Greek/Ares/H2_Warning.png) | [Impact](../../art/renders/VFX/Greek/Ares/H2_Impact.png) |
| Ares | [Ultimate](../../art/evidence/VFX/DE_VFX_Ares_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.555 | 0.752 | [Warning](../../art/renders/VFX/Greek/Ares/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Greek/Ares/Ultimate_Impact.png) |
| Athena | [Basic](../../art/evidence/VFX/DE_VFX_Athena_Basic.json) | 7.000 | 24 | 10/11 | 7 | 6 | 2.924 | 0.064 | [Warning](../../art/renders/VFX/Greek/Athena/Basic_Warning.png) | [Impact](../../art/renders/VFX/Greek/Athena/Basic_Impact.png) |
| Athena | [H1](../../art/evidence/VFX/DE_VFX_Athena_H1.json) | 1.050 | 30 | 13/14 | 8 | 6 | 2.790 | 0.036 | [Warning](../../art/renders/VFX/Greek/Athena/H1_Warning.png) | [Impact](../../art/renders/VFX/Greek/Athena/H1_Impact.png) |
| Athena | [H2](../../art/evidence/VFX/DE_VFX_Athena_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.448 | 0.258 | [Warning](../../art/renders/VFX/Greek/Athena/H2_Warning.png) | [Impact](../../art/renders/VFX/Greek/Athena/H2_Impact.png) |
| Athena | [Ultimate](../../art/evidence/VFX/DE_VFX_Athena_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 5 | 2.564 | 0.751 | [Warning](../../art/renders/VFX/Greek/Athena/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Greek/Athena/Ultimate_Impact.png) |
| Ra | [Basic](../../art/evidence/VFX/DE_VFX_Ra_Basic.json) | 8.000 | 24 | 12/13 | 7 | 6 | 2.961 | 0.070 | [Warning](../../art/renders/VFX/Egyptian/Ra/Basic_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Ra/Basic_Impact.png) |
| Ra | [H1](../../art/evidence/VFX/DE_VFX_Ra_H1.json) | 12.000 | 30 | 15/16 | 8 | 7 | 2.719 | 0.156 | [Warning](../../art/renders/VFX/Egyptian/Ra/H1_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Ra/H1_Impact.png) |
| Ra | [H2](../../art/evidence/VFX/DE_VFX_Ra_H2.json) | 3.000 | 32 | 17/18 | 7 | 6 | 2.453 | 0.259 | [Warning](../../art/renders/VFX/Egyptian/Ra/H2_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Ra/H2_Impact.png) |
| Ra | [Ultimate](../../art/evidence/VFX/DE_VFX_Ra_Ultimate.json) | 5.000 | 38 | 21/22 | 8 | 6 | 2.568 | 0.752 | [Warning](../../art/renders/VFX/Egyptian/Ra/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Ra/Ultimate_Impact.png) |
| Horus | [Basic](../../art/evidence/VFX/DE_VFX_Horus_Basic.json) | 2.500 | 24 | 12/12 | 8 | 7 | 2.901 | 0.042 | [Warning](../../art/renders/VFX/Egyptian/Horus/Basic_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Horus/Basic_Impact.png) |
| Horus | [H1](../../art/evidence/VFX/DE_VFX_Horus_H1.json) | 1.050 | 30 | 15/16 | 9 | 7 | 2.811 | 0.036 | [Warning](../../art/renders/VFX/Egyptian/Horus/H1_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Horus/H1_Impact.png) |
| Horus | [H2](../../art/evidence/VFX/DE_VFX_Horus_H2.json) | 3.000 | 32 | 17/18 | 7 | 6 | 2.453 | 0.259 | [Warning](../../art/renders/VFX/Egyptian/Horus/H2_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Horus/H2_Impact.png) |
| Horus | [Ultimate](../../art/evidence/VFX/DE_VFX_Horus_Ultimate.json) | 5.000 | 38 | 21/22 | 8 | 6 | 2.568 | 0.752 | [Warning](../../art/renders/VFX/Egyptian/Horus/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Horus/Ultimate_Impact.png) |
| Neith | [Basic](../../art/evidence/VFX/DE_VFX_Neith_Basic.json) | 2.500 | 24 | 11/12 | 7 | 6 | 2.744 | 0.035 | [Warning](../../art/renders/VFX/Egyptian/Neith/Basic_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Neith/Basic_Impact.png) |
| Neith | [H1](../../art/evidence/VFX/DE_VFX_Neith_H1.json) | 3.000 | 30 | 13/14 | 6 | 5 | 2.429 | 0.256 | [Warning](../../art/renders/VFX/Egyptian/Neith/H1_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Neith/H1_Impact.png) |
| Neith | [H2](../../art/evidence/VFX/DE_VFX_Neith_H2.json) | 12.000 | 32 | 17/18 | 12 | 10 | 2.817 | 0.206 | [Warning](../../art/renders/VFX/Egyptian/Neith/H2_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Neith/H2_Impact.png) |
| Neith | [Ultimate](../../art/evidence/VFX/DE_VFX_Neith_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.567 | 0.752 | [Warning](../../art/renders/VFX/Egyptian/Neith/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Neith/Ultimate_Impact.png) |
| Anubis | [Basic](../../art/evidence/VFX/DE_VFX_Anubis_Basic.json) | 7.000 | 24 | 12/13 | 7 | 6 | 2.734 | 0.064 | [Warning](../../art/renders/VFX/Egyptian/Anubis/Basic_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Anubis/Basic_Impact.png) |
| Anubis | [H1](../../art/evidence/VFX/DE_VFX_Anubis_H1.json) | 3.000 | 30 | 14/15 | 6 | 5 | 2.432 | 0.256 | [Warning](../../art/renders/VFX/Egyptian/Anubis/H1_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Anubis/H1_Impact.png) |
| Anubis | [H2](../../art/evidence/VFX/DE_VFX_Anubis_H2.json) | 12.000 | 32 | 18/19 | 12 | 10 | 2.822 | 0.206 | [Warning](../../art/renders/VFX/Egyptian/Anubis/H2_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Anubis/H2_Impact.png) |
| Anubis | [Ultimate](../../art/evidence/VFX/DE_VFX_Anubis_Ultimate.json) | 5.000 | 38 | 21/22 | 8 | 6 | 2.561 | 0.752 | [Warning](../../art/renders/VFX/Egyptian/Anubis/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Egyptian/Anubis/Ultimate_Impact.png) |
| Tsukuyomi | [Basic](../../art/evidence/VFX/DE_VFX_Tsukuyomi_Basic.json) | 8.000 | 24 | 11/12 | 7 | 6 | 2.767 | 0.070 | [Warning](../../art/renders/VFX/Japanese/Tsukuyomi/Basic_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Tsukuyomi/Basic_Impact.png) |
| Tsukuyomi | [H1](../../art/evidence/VFX/DE_VFX_Tsukuyomi_H1.json) | 3.000 | 30 | 13/14 | 6 | 5 | 2.430 | 0.256 | [Warning](../../art/renders/VFX/Japanese/Tsukuyomi/H1_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Tsukuyomi/H1_Impact.png) |
| Tsukuyomi | [H2](../../art/evidence/VFX/DE_VFX_Tsukuyomi_H2.json) | 3.000 | 32 | 16/17 | 7 | 6 | 2.449 | 0.258 | [Warning](../../art/renders/VFX/Japanese/Tsukuyomi/H2_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Tsukuyomi/H2_Impact.png) |
| Tsukuyomi | [Ultimate](../../art/evidence/VFX/DE_VFX_Tsukuyomi_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.567 | 0.752 | [Warning](../../art/renders/VFX/Japanese/Tsukuyomi/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Tsukuyomi/Ultimate_Impact.png) |
| Raijin | [Basic](../../art/evidence/VFX/DE_VFX_Raijin_Basic.json) | 2.500 | 24 | 11/11 | 8 | 7 | 2.766 | 0.027 | [Warning](../../art/renders/VFX/Japanese/Raijin/Basic_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/Basic_Impact.png) |
| Raijin | [H1](../../art/evidence/VFX/DE_VFX_Raijin_H1.json) | 3.000 | 30 | 13/14 | 6 | 5 | 2.420 | 0.162 | [Warning](../../art/renders/VFX/Japanese/Raijin/H1_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/H1_Impact.png) |
| Raijin | [H2](../../art/evidence/VFX/DE_VFX_Raijin_H2.json) | 1.050 | 32 | 17/18 | 10 | 9 | 2.953 | 0.024 | [Warning](../../art/renders/VFX/Japanese/Raijin/H2_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/H2_Impact.png) |
| Raijin | [Ultimate](../../art/evidence/VFX/DE_VFX_Raijin_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.560 | 0.478 | [Warning](../../art/renders/VFX/Japanese/Raijin/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/Ultimate_Impact.png) |
| Susanoo | [Basic](../../art/evidence/VFX/DE_VFX_Susanoo_Basic.json) | 2.500 | 24 | 10/10 | 7 | 6 | 2.642 | 0.042 | [Warning](../../art/renders/VFX/Japanese/Susanoo/Basic_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/Basic_Impact.png) |
| Susanoo | [H1](../../art/evidence/VFX/DE_VFX_Susanoo_H1.json) | 12.000 | 30 | 13/14 | 7 | 6 | 2.692 | 0.156 | [Warning](../../art/renders/VFX/Japanese/Susanoo/H1_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/H1_Impact.png) |
| Susanoo | [H2](../../art/evidence/VFX/DE_VFX_Susanoo_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.441 | 0.258 | [Warning](../../art/renders/VFX/Japanese/Susanoo/H2_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/H2_Impact.png) |
| Susanoo | [Ultimate](../../art/evidence/VFX/DE_VFX_Susanoo_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 5 | 2.545 | 0.751 | [Warning](../../art/renders/VFX/Japanese/Susanoo/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/Ultimate_Impact.png) |
| Amaterasu | [Basic](../../art/evidence/VFX/DE_VFX_Amaterasu_Basic.json) | 7.000 | 24 | 11/12 | 7 | 6 | 2.744 | 0.064 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/Basic_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/Basic_Impact.png) |
| Amaterasu | [H1](../../art/evidence/VFX/DE_VFX_Amaterasu_H1.json) | 1.050 | 30 | 14/15 | 9 | 8 | 2.805 | 0.036 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/H1_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/H1_Impact.png) |
| Amaterasu | [H2](../../art/evidence/VFX/DE_VFX_Amaterasu_H2.json) | 1.050 | 32 | 17/18 | 12 | 10 | 2.967 | 0.038 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/H2_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/H2_Impact.png) |
| Amaterasu | [Ultimate](../../art/evidence/VFX/DE_VFX_Amaterasu_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.567 | 0.752 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/Ultimate_Impact.png) |
| Inti | [Basic](../../art/evidence/VFX/DE_VFX_Inti_Basic.json) | 8.000 | 24 | 10/11 | 7 | 6 | 2.942 | 0.043 | [Warning](../../art/renders/VFX/Inca/Inti/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/Basic_Impact.png) |
| Inti | [H1](../../art/evidence/VFX/DE_VFX_Inti_H1.json) | 3.000 | 30 | 12/13 | 6 | 5 | 2.424 | 0.162 | [Warning](../../art/renders/VFX/Inca/Inti/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/H1_Impact.png) |
| Inti | [H2](../../art/evidence/VFX/DE_VFX_Inti_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.428 | 0.162 | [Warning](../../art/renders/VFX/Inca/Inti/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/H2_Impact.png) |
| Inti | [Ultimate](../../art/evidence/VFX/DE_VFX_Inti_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 6 | 2.570 | 0.478 | [Warning](../../art/renders/VFX/Inca/Inti/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/Ultimate_Impact.png) |
| Viracocha | [Basic](../../art/evidence/VFX/DE_VFX_Viracocha_Basic.json) | 2.500 | 24 | 10/10 | 7 | 6 | 2.684 | 0.026 | [Warning](../../art/renders/VFX/Inca/Viracocha/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/Basic_Impact.png) |
| Viracocha | [H1](../../art/evidence/VFX/DE_VFX_Viracocha_H1.json) | 1.050 | 30 | 13/14 | 8 | 6 | 2.791 | 0.023 | [Warning](../../art/renders/VFX/Inca/Viracocha/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/H1_Impact.png) |
| Viracocha | [H2](../../art/evidence/VFX/DE_VFX_Viracocha_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.422 | 0.163 | [Warning](../../art/renders/VFX/Inca/Viracocha/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/H2_Impact.png) |
| Viracocha | [Ultimate](../../art/evidence/VFX/DE_VFX_Viracocha_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 6 | 2.549 | 0.478 | [Warning](../../art/renders/VFX/Inca/Viracocha/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/Ultimate_Impact.png) |
| Supay | [Basic](../../art/evidence/VFX/DE_VFX_Supay_Basic.json) | 2.500 | 24 | 10/10 | 7 | 6 | 2.810 | 0.026 | [Warning](../../art/renders/VFX/Inca/Supay/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/Basic_Impact.png) |
| Supay | [H1](../../art/evidence/VFX/DE_VFX_Supay_H1.json) | 12.000 | 30 | 13/14 | 7 | 6 | 2.723 | 0.101 | [Warning](../../art/renders/VFX/Inca/Supay/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/H1_Impact.png) |
| Supay | [H2](../../art/evidence/VFX/DE_VFX_Supay_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.428 | 0.162 | [Warning](../../art/renders/VFX/Inca/Supay/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/H2_Impact.png) |
| Supay | [Ultimate](../../art/evidence/VFX/DE_VFX_Supay_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 6 | 2.570 | 0.478 | [Warning](../../art/renders/VFX/Inca/Supay/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/Ultimate_Impact.png) |
| Pachamama | [Basic](../../art/evidence/VFX/DE_VFX_Pachamama_Basic.json) | 7.000 | 24 | 11/12 | 7 | 6 | 2.779 | 0.039 | [Warning](../../art/renders/VFX/Inca/Pachamama/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/Basic_Impact.png) |
| Pachamama | [H1](../../art/evidence/VFX/DE_VFX_Pachamama_H1.json) | 3.000 | 30 | 13/14 | 6 | 5 | 2.426 | 0.162 | [Warning](../../art/renders/VFX/Inca/Pachamama/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/H1_Impact.png) |
| Pachamama | [H2](../../art/evidence/VFX/DE_VFX_Pachamama_H2.json) | 3.000 | 32 | 16/17 | 7 | 6 | 2.432 | 0.163 | [Warning](../../art/renders/VFX/Inca/Pachamama/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/H2_Impact.png) |
| Pachamama | [Ultimate](../../art/evidence/VFX/DE_VFX_Pachamama_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.572 | 0.478 | [Warning](../../art/renders/VFX/Inca/Pachamama/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/Ultimate_Impact.png) |

## Import and regression

A [fresh batch import](../../art/evidence/Practice/CleanImport.json) of 4a7f9495 started without a Library folder. Unity refreshed 1,425 asset paths in 109.981 s, returned code 0 and reported zero import errors and zero art warnings. Sites, collision settings and open path measurements match the working Editor. The report lists two existing PlayerAuthentication warnings, built-in shader notices and a licensing refresh notice. Local entitlements resolved.

The [batch check](../../art/evidence/Practice/ImportReview.json) opened both scenes with no missing scripts. It verified 74 shared kit modules, 231 materials, 10 custom shaders, 16 portraits, 64 icons and 64 effects with 423 Particle Systems. Each prefab loaded at a spawn in a temporary scene with a valid Humanoid avatar, root motion disabled and ten played clips.

[Zeus](../../art/renders/Practice/InArena/Zeus.png) · [Poseidon](../../art/renders/Practice/InArena/Poseidon.png) · [Ares](../../art/renders/Practice/InArena/Ares.png) · [Athena](../../art/renders/Practice/InArena/Athena.png) · [Ra](../../art/renders/Practice/InArena/Ra.png) · [Horus](../../art/renders/Practice/InArena/Horus.png) · [Neith](../../art/renders/Practice/InArena/Neith.png) · [Anubis](../../art/renders/Practice/InArena/Anubis.png) · [Tsukuyomi](../../art/renders/Practice/InArena/Tsukuyomi.png) · [Raijin](../../art/renders/Practice/InArena/Raijin.png) · [Susanoo](../../art/renders/Practice/InArena/Susanoo.png) · [Amaterasu](../../art/renders/Practice/InArena/Amaterasu.png) · [Inti](../../art/renders/Practice/InArena/Inti.png) · [Viracocha](../../art/renders/Practice/InArena/Viracocha.png) · [Supay](../../art/renders/Practice/InArena/Supay.png) · [Pachamama](../../art/renders/Practice/InArena/Pachamama.png)

| Mac arm64 player | Revision | Scene list | Result | Seconds | Bytes | Errors | Warnings |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [SunTrial](../../art/evidence/Practice/TrainingBuild.json) | 4a7f9495 | Default | Succeeded | 67.02 | 86,739,371 | 0 | 2 |
| [Arena_MVP](../../art/evidence/Practice/ArenaBuild.json) | 4a7f9495 | Override | Succeeded | 336.75 | 261,146,707 | 0 | 2 |

The arena player packed 140 environment FBXs, including three dedicated collision meshes, 16 champions, 9 creatures and 64 ability icons. The [collision import check](../../art/evidence/Practice/MeshBakes.csv) covers 18 placed mesh assets with 113 instances. The separate shared kit check also validated 28 collider prefabs. SunTrial remains the sole default build scene. The [earlier training Play Mode run](../../art/evidence/Practice/TrainingRegression.json) covers 11 observations. This pass opened and built SunTrial and exercised Arena_MVP in Play Mode.

Both builds and the local copy passed [macOS integrity checks](../../art/evidence/Presentation/Signatures.json). These were local builds without distribution notarization. The [windowed arena test](../../art/evidence/Practice/MacPlayer.json) matched 217 files to the arm64 build. The process exited with code 0 and no logged errors or exceptions. Unity printed 15 thread finalization notices on exit. The app retains the existing [authentication component](../../client/Divine%20Eclipse/Assets/PlayerAuthentication/PlayerAuthentication.cs).

- All 16 portraits appeared with 11 AI selected. Raijin entered the arena, cast Resonant Drum and showed a 6.6 s cooldown at the sampled frame.
- Climbed through the terraces and saw Andes / High ground at 80 XP. Skip to combat and Escape paused Raijin at 05:00.
- Changed to Athena and three AI. Spear of Wisdom showed 7 m range, 55 damage and one attack per second. Reached Olympus with 40 XP and activated Aegis Shield on the trail.
- Off the road the HUD changed to Storm damage. It returned to Trail on the road. On re-entry a bolt visibly connected to Athena at 886 HP. The same strike was visible at 1 HP during preparation at 01:08.
- Skipping to combat while exposed at 1 HP produced defeat at 05:00. Restart restored the sanctuary at 00:00 with 1,050 HP, 0 XP and no storm. Quit the test build normally.

The [Git and metadata audit](../../art/evidence/Presentation/Scope.json) found 1,498 distinct asset GUIDs and no missing metadata. The simulation, tuning, design numbers, SunTrial scene, default scene list, package manifests, authentication, telemetry, economy, server and programs are unchanged against e3036ee2. Shared quality settings apply to every scene. The work stayed on the local art branch.

## Open issues and limits

- Device and browser FPS, memory, thermal behavior and touch performance remain unmeasured. Budget passes cover the tested Mac Editor views. No sustained 30 or 60 FPS result is claimed.

- Each isolated Mac build reported two warnings about Services linkage and native symbol upload. The isolated profiler runs also logged a Package Manager pipe error at shutdown after saving their counters. They exited successfully. The [clean import](../../art/evidence/Practice/CleanImport.json) and player checks are separate.

- Pose and visibility tests sample frames and viewpoints. They cannot rule out every overlap during transitions or occlusion from every angle. The [collision checks](#navigation-and-sightlines) use fitted proxies. The maximum projected shell difference was 17.42 cm. The maximum at a sampled standing capsule hit was 4.322 cm. Resting contact rounds to zero at the stated precision.

- Review [preparation HP and XP pace](../11-open-items.md) with human players. Additional ability tuning and presentation shapes are provisional. The local practice clock ends at defeat or 15 minutes. No competitive acceptance test is claimed.

- [Starting resources, Guardian selection and Neith’s class range](../11-open-items.md#art-integration-questions) retain their recorded status.
