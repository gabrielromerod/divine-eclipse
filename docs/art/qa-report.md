# Art QA report

[Champions](#character-budgets) · [Motion](#motion-review) · [Releases](#extended-roster) · [Arena](#arena) · [Practice](#local-practice) · [Lighting](#lighting) · [Event previews](#event-previews) · [Rendering](#editor-rendering) · [Particles](#effect-budgets) · [Regression](#import-and-regression) · [Limits](#open-issues-and-limits)

Recorded December 16, 2026 on Apple Silicon with Blender 5.2.2 LTS, Unity 6000.7.0f1 and URP 17.7.0. The paired map profiles used the Mobile quality tier. The populated Play Mode profile used the same render pipeline on the Standalone PC tier. [Pipeline](pipeline.md) · [asset paths](asset-manifest.md) · [production log](PROGRESS.md).

All 16 Humanoid prefabs loaded in Arena_MVP. The [batch review](../../art/evidence/Practice/ImportReview.json) played 160 states and verified 48 releases on the twelve additions. [Earlier Unity lineup](../../art/renders/Roster/UnityArena.png) · [Arena overview](../../art/renders/Practice/Map/Isometric.png) · [In play](../../art/renders/Practice/HUD/local.png). Device frame rates remain unmeasured.

## Character budgets

![Earlier art comparison of all sixteen champions on the 120 m map](../../art/renders/Roster/UnityArena.png)

Unity and Blender triangle counts agree. Each character has a valid Humanoid avatar and two URP Lit materials sharing one square atlas. Vertex influence count is at most two. Height includes regalia in the imported idle pose.

| God | Triangles | Materials | Atlas px | Height m | Avatar and controller | Turntable | Camera | Inspection |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | [10,746](../../art/evidence/Zeus.json) | 2 | 1024 | 2.183 | [22 bones · 10 clips](../../art/evidence/Zeus-Unity.json) | [Four angles](../../art/renders/Zeus/Turntable.png) | [Isometric](../../art/renders/Zeus/Isometric.png) | [Pairs clear](../../art/evidence/Zeus-inspection.json) |
| Poseidon | [11,748](../../art/evidence/Poseidon.json) | 2 | 1024 | 2.388 | [22 bones · 10 clips](../../art/evidence/Poseidon-Unity.json) | [Four angles](../../art/renders/Poseidon/Turntable.png) | [Isometric](../../art/renders/Poseidon/Isometric.png) | [Pairs clear](../../art/evidence/Poseidon-inspection.json) |
| Ares | [11,200](../../art/evidence/Ares.json) | 2 | 1024 | 2.307 | [22 bones · 10 clips](../../art/evidence/Ares-Unity.json) | [Four angles](../../art/renders/Ares/Turntable.png) | [Isometric](../../art/renders/Ares/Isometric.png) | [Pairs clear](../../art/evidence/Ares-inspection.json) |
| Athena | [11,482](../../art/evidence/Athena.json) | 2 | 1024 | 2.285 | [22 bones · 10 clips](../../art/evidence/Athena-Unity.json) | [Four angles](../../art/renders/Athena/Turntable.png) | [Isometric](../../art/renders/Athena/Isometric.png) | [Pairs clear](../../art/evidence/Athena-inspection.json) |
| Ra | [12,908](../../art/evidence/Ra.json) | 2 | 1024 | 2.486 | [22 bones · 10 clips](../../art/evidence/Ra-Unity.json) | [Four angles](../../art/renders/Ra/Turntable.png) | [Isometric](../../art/renders/Ra/Isometric.png) | [Pairs clear](../../art/evidence/Ra-inspection.json) |
| Horus | [11,160](../../art/evidence/Horus.json) | 2 | 1024 | 2.432 | [22 bones · 10 clips](../../art/evidence/Horus-Unity.json) | [Four angles](../../art/renders/Horus/Turntable.png) | [Isometric](../../art/renders/Horus/Isometric.png) | [Pairs clear](../../art/evidence/Horus-inspection.json) |
| Neith | [9,208](../../art/evidence/Neith.json) | 2 | 1024 | 2.388 | [22 bones · 10 clips](../../art/evidence/Neith-Unity.json) | [Four angles](../../art/renders/Neith/Turntable.png) | [Isometric](../../art/renders/Neith/Isometric.png) | [Pairs clear](../../art/evidence/Neith-inspection.json) |
| Anubis | [9,250](../../art/evidence/Anubis.json) | 2 | 1024 | 2.400 | [22 bones · 10 clips](../../art/evidence/Anubis-Unity.json) | [Four angles](../../art/renders/Anubis/Turntable.png) | [Isometric](../../art/renders/Anubis/Isometric.png) | [Pairs clear](../../art/evidence/Anubis-inspection.json) |
| Tsukuyomi | [10,802](../../art/evidence/Tsukuyomi.json) | 2 | 1024 | 2.362 | [22 bones · 10 clips](../../art/evidence/Tsukuyomi-Unity.json) | [Four angles](../../art/renders/Tsukuyomi/Turntable.png) | [Isometric](../../art/renders/Tsukuyomi/Isometric.png) | [Pairs clear](../../art/evidence/Tsukuyomi-inspection.json) |
| Raijin | [14,946](../../art/evidence/Raijin.json) | 2 | 1024 | 2.446 | [22 bones · 10 clips](../../art/evidence/Raijin-Unity.json) | [Four angles](../../art/renders/Raijin/Turntable.png) | [Isometric](../../art/renders/Raijin/Isometric.png) | [Pairs clear](../../art/evidence/Raijin-inspection.json) |
| Susanoo | [10,940](../../art/evidence/Susanoo.json) | 2 | 1024 | 2.348 | [22 bones · 10 clips](../../art/evidence/Susanoo-Unity.json) | [Four angles](../../art/renders/Susanoo/Turntable.png) | [Isometric](../../art/renders/Susanoo/Isometric.png) | [Pairs clear](../../art/evidence/Susanoo-inspection.json) |
| Amaterasu | [11,878](../../art/evidence/Amaterasu.json) | 2 | 1024 | 2.274 | [22 bones · 10 clips](../../art/evidence/Amaterasu-Unity.json) | [Four angles](../../art/renders/Amaterasu/Turntable.png) | [Isometric](../../art/renders/Amaterasu/Isometric.png) | [Pairs clear](../../art/evidence/Amaterasu-inspection.json) |
| Inti | [10,656](../../art/evidence/Inti.json) | 2 | 1024 | 2.315 | [22 bones · 10 clips](../../art/evidence/Inti-Unity.json) | [Four angles](../../art/renders/Inti/Turntable.png) | [Isometric](../../art/renders/Inti/Isometric.png) | [Pairs clear](../../art/evidence/Inti-inspection.json) |
| Viracocha | [12,274](../../art/evidence/Viracocha.json) | 2 | 1024 | 2.316 | [22 bones · 10 clips](../../art/evidence/Viracocha-Unity.json) | [Four angles](../../art/renders/Viracocha/Turntable.png) | [Isometric](../../art/renders/Viracocha/Isometric.png) | [Pairs clear](../../art/evidence/Viracocha-inspection.json) |
| Supay | [10,470](../../art/evidence/Supay.json) | 2 | 1024 | 2.237 | [22 bones · 10 clips](../../art/evidence/Supay-Unity.json) | [Four angles](../../art/renders/Supay/Turntable.png) | [Isometric](../../art/renders/Supay/Isometric.png) | [Pairs clear](../../art/evidence/Supay-inspection.json) |
| Pachamama | [13,074](../../art/evidence/Pachamama.json) | 2 | 1024 | 2.311 | [22 bones · 10 clips](../../art/evidence/Pachamama-Unity.json) | [Four angles](../../art/renders/Pachamama/Turntable.png) | [Isometric](../../art/renders/Pachamama/Isometric.png) | [Pairs clear](../../art/evidence/Pachamama-inspection.json) |

## Motion review

7,192 frames at 30 Hz, including endpoints. Reviewed consecutive contact sheets for jumps, contact shifts, collisions and loop seams. Unity played every state through its controller with root motion off. Loop gap is the maximum mapped joint displacement across the seam. Stance drift compares foot positions over the two contact intervals, with class travel added. The failure threshold is 1 mm. The largest loop gap was 0.00289 mm. The largest contact drift was 0.00914 mm.

[Mesh inspection](../../art/blender/scripts/audit.py) checks selected free limb, torso, prop and cloth pairs each frame. Intentional joins and grips are excluded. Floor is the lowest sampled vertex relative to ground. Values within 0.01 mm of zero reflect numeric precision. This sampled test cannot exclude contact between frames.

The [frame audit](../../art/evidence/SequenceReview.json) decoded each 208 px PNG and compared it pixel for pixel with the corresponding contact sheet cell. All cells matched. Foreground pixels differing from the empty studio by over 8 levels on any RGB channel stayed at least 10 px from the image edge. The 48 rendered loops had identical endpoint pixels. The largest adjacent-frame mean RGB change was 11.81/255 during [Tsukuyomi’s basic attack](../../art/renders/Tsukuyomi/Motion/BasicAttack.png).

Early checks caught sliding contacts and intersections near a forearm and lower cloth. Corrected stance travel, held attributes and cloth clearances before the recorded passes. Recovered missing floor orientation on static FBX import and corrected horizontal billboard scaling against the grid.

<details>
<summary>All 160 motion sequences and individual playback checks</summary>

| God | Sequence | Frames | Seconds | Loop mm | Stance mm | Floor mm | Unity |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | [Idle](../../art/renders/Zeus/Motion/Idle.png) | 73 | 2.400 | 0.0007 | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Idle.png) |
| Zeus | [Run](../../art/renders/Zeus/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0067 | 0.0 | [Played](../../art/renders/Zeus/Unity/Run.png) |
| Zeus | [BasicAttack](../../art/renders/Zeus/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/BasicAttack.png) |
| Zeus | [H1](../../art/renders/Zeus/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/H1.png) |
| Zeus | [H2](../../art/renders/Zeus/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/H2.png) |
| Zeus | [Ultimate](../../art/renders/Zeus/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Ultimate.png) |
| Zeus | [HitReact](../../art/renders/Zeus/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/HitReact.png) |
| Zeus | [Death](../../art/renders/Zeus/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Death.png) |
| Zeus | [Victory](../../art/renders/Zeus/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Victory.png) |
| Zeus | [Channel](../../art/renders/Zeus/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Zeus/Unity/Channel.png) |
| Poseidon | [Idle](../../art/renders/Poseidon/Motion/Idle.png) | 73 | 2.400 | 0.0006 | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/Idle.png) |
| Poseidon | [Run](../../art/renders/Poseidon/Motion/Run.png) | 19 | 0.600 | 0.0021 | 0.0067 | 0.0 | [Played](../../art/renders/Poseidon/Unity/Run.png) |
| Poseidon | [BasicAttack](../../art/renders/Poseidon/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/BasicAttack.png) |
| Poseidon | [H1](../../art/renders/Poseidon/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/H1.png) |
| Poseidon | [H2](../../art/renders/Poseidon/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/H2.png) |
| Poseidon | [Ultimate](../../art/renders/Poseidon/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/Ultimate.png) |
| Poseidon | [HitReact](../../art/renders/Poseidon/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/HitReact.png) |
| Poseidon | [Death](../../art/renders/Poseidon/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/Death.png) |
| Poseidon | [Victory](../../art/renders/Poseidon/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/Victory.png) |
| Poseidon | [Channel](../../art/renders/Poseidon/Motion/Channel.png) | 49 | 1.600 | 0.0005 | — | -0.0 | [Played](../../art/renders/Poseidon/Unity/Channel.png) |
| Ares | [Idle](../../art/renders/Ares/Motion/Idle.png) | 73 | 2.400 | 0.0006 | — | -0.0 | [Played](../../art/renders/Ares/Unity/Idle.png) |
| Ares | [Run](../../art/renders/Ares/Motion/Run.png) | 19 | 0.600 | 0.0026 | 0.0091 | 0.0 | [Played](../../art/renders/Ares/Unity/Run.png) |
| Ares | [BasicAttack](../../art/renders/Ares/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/BasicAttack.png) |
| Ares | [H1](../../art/renders/Ares/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/H1.png) |
| Ares | [H2](../../art/renders/Ares/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/H2.png) |
| Ares | [Ultimate](../../art/renders/Ares/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/Ultimate.png) |
| Ares | [HitReact](../../art/renders/Ares/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/HitReact.png) |
| Ares | [Death](../../art/renders/Ares/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/Death.png) |
| Ares | [Victory](../../art/renders/Ares/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Ares/Unity/Victory.png) |
| Ares | [Channel](../../art/renders/Ares/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Ares/Unity/Channel.png) |
| Athena | [Idle](../../art/renders/Athena/Motion/Idle.png) | 73 | 2.400 | 0.0008 | — | -0.0 | [Played](../../art/renders/Athena/Unity/Idle.png) |
| Athena | [Run](../../art/renders/Athena/Motion/Run.png) | 19 | 0.600 | 0.0025 | 0.0070 | 0.0 | [Played](../../art/renders/Athena/Unity/Run.png) |
| Athena | [BasicAttack](../../art/renders/Athena/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/BasicAttack.png) |
| Athena | [H1](../../art/renders/Athena/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/H1.png) |
| Athena | [H2](../../art/renders/Athena/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/H2.png) |
| Athena | [Ultimate](../../art/renders/Athena/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/Ultimate.png) |
| Athena | [HitReact](../../art/renders/Athena/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/HitReact.png) |
| Athena | [Death](../../art/renders/Athena/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/Death.png) |
| Athena | [Victory](../../art/renders/Athena/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Athena/Unity/Victory.png) |
| Athena | [Channel](../../art/renders/Athena/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Athena/Unity/Channel.png) |
| Ra | [Idle](../../art/renders/Ra/Motion/Idle.png) | 73 | 2.400 | 0.0007 | — | -0.0 | [Played](../../art/renders/Ra/Unity/Idle.png) |
| Ra | [Run](../../art/renders/Ra/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0067 | 0.0 | [Played](../../art/renders/Ra/Unity/Run.png) |
| Ra | [BasicAttack](../../art/renders/Ra/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/BasicAttack.png) |
| Ra | [H1](../../art/renders/Ra/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/H1.png) |
| Ra | [H2](../../art/renders/Ra/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/H2.png) |
| Ra | [Ultimate](../../art/renders/Ra/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/Ultimate.png) |
| Ra | [HitReact](../../art/renders/Ra/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/HitReact.png) |
| Ra | [Death](../../art/renders/Ra/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/Death.png) |
| Ra | [Victory](../../art/renders/Ra/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Ra/Unity/Victory.png) |
| Ra | [Channel](../../art/renders/Ra/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Ra/Unity/Channel.png) |
| Horus | [Idle](../../art/renders/Horus/Motion/Idle.png) | 73 | 2.400 | 0.0009 | — | -0.0 | [Played](../../art/renders/Horus/Unity/Idle.png) |
| Horus | [Run](../../art/renders/Horus/Motion/Run.png) | 19 | 0.600 | 0.0022 | 0.0069 | 0.0 | [Played](../../art/renders/Horus/Unity/Run.png) |
| Horus | [BasicAttack](../../art/renders/Horus/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/BasicAttack.png) |
| Horus | [H1](../../art/renders/Horus/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/H1.png) |
| Horus | [H2](../../art/renders/Horus/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/H2.png) |
| Horus | [Ultimate](../../art/renders/Horus/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/Ultimate.png) |
| Horus | [HitReact](../../art/renders/Horus/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/HitReact.png) |
| Horus | [Death](../../art/renders/Horus/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/Death.png) |
| Horus | [Victory](../../art/renders/Horus/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Horus/Unity/Victory.png) |
| Horus | [Channel](../../art/renders/Horus/Motion/Channel.png) | 49 | 1.600 | 0.0005 | — | -0.0 | [Played](../../art/renders/Horus/Unity/Channel.png) |
| Neith | [Idle](../../art/renders/Neith/Motion/Idle.png) | 73 | 2.400 | 0.0004 | — | -0.0 | [Played](../../art/renders/Neith/Unity/Idle.png) |
| Neith | [Run](../../art/renders/Neith/Motion/Run.png) | 19 | 0.600 | 0.0029 | 0.0090 | 0.0 | [Played](../../art/renders/Neith/Unity/Run.png) |
| Neith | [BasicAttack](../../art/renders/Neith/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/BasicAttack.png) |
| Neith | [H1](../../art/renders/Neith/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/H1.png) |
| Neith | [H2](../../art/renders/Neith/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/H2.png) |
| Neith | [Ultimate](../../art/renders/Neith/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/Ultimate.png) |
| Neith | [HitReact](../../art/renders/Neith/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/HitReact.png) |
| Neith | [Death](../../art/renders/Neith/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/Death.png) |
| Neith | [Victory](../../art/renders/Neith/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Neith/Unity/Victory.png) |
| Neith | [Channel](../../art/renders/Neith/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Neith/Unity/Channel.png) |
| Anubis | [Idle](../../art/renders/Anubis/Motion/Idle.png) | 73 | 2.400 | 0.0008 | — | -0.0 | [Played](../../art/renders/Anubis/Unity/Idle.png) |
| Anubis | [Run](../../art/renders/Anubis/Motion/Run.png) | 19 | 0.600 | 0.0026 | 0.0068 | 0.0 | [Played](../../art/renders/Anubis/Unity/Run.png) |
| Anubis | [BasicAttack](../../art/renders/Anubis/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/BasicAttack.png) |
| Anubis | [H1](../../art/renders/Anubis/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/H1.png) |
| Anubis | [H2](../../art/renders/Anubis/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/H2.png) |
| Anubis | [Ultimate](../../art/renders/Anubis/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/Ultimate.png) |
| Anubis | [HitReact](../../art/renders/Anubis/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/HitReact.png) |
| Anubis | [Death](../../art/renders/Anubis/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/Death.png) |
| Anubis | [Victory](../../art/renders/Anubis/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Anubis/Unity/Victory.png) |
| Anubis | [Channel](../../art/renders/Anubis/Motion/Channel.png) | 49 | 1.600 | 0.0005 | — | -0.0 | [Played](../../art/renders/Anubis/Unity/Channel.png) |
| Tsukuyomi | [Idle](../../art/renders/Tsukuyomi/Motion/Idle.png) | 73 | 2.400 | 0.0008 | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Idle.png) |
| Tsukuyomi | [Run](../../art/renders/Tsukuyomi/Motion/Run.png) | 19 | 0.600 | 0.0025 | 0.0067 | 0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Run.png) |
| Tsukuyomi | [BasicAttack](../../art/renders/Tsukuyomi/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/BasicAttack.png) |
| Tsukuyomi | [H1](../../art/renders/Tsukuyomi/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/H1.png) |
| Tsukuyomi | [H2](../../art/renders/Tsukuyomi/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/H2.png) |
| Tsukuyomi | [Ultimate](../../art/renders/Tsukuyomi/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Ultimate.png) |
| Tsukuyomi | [HitReact](../../art/renders/Tsukuyomi/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/HitReact.png) |
| Tsukuyomi | [Death](../../art/renders/Tsukuyomi/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Death.png) |
| Tsukuyomi | [Victory](../../art/renders/Tsukuyomi/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Victory.png) |
| Tsukuyomi | [Channel](../../art/renders/Tsukuyomi/Motion/Channel.png) | 49 | 1.600 | 0.0005 | — | -0.0 | [Played](../../art/renders/Tsukuyomi/Unity/Channel.png) |
| Raijin | [Idle](../../art/renders/Raijin/Motion/Idle.png) | 73 | 2.400 | 0.0009 | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Idle.png) |
| Raijin | [Run](../../art/renders/Raijin/Motion/Run.png) | 19 | 0.600 | 0.0022 | 0.0069 | 0.0 | [Played](../../art/renders/Raijin/Unity/Run.png) |
| Raijin | [BasicAttack](../../art/renders/Raijin/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/BasicAttack.png) |
| Raijin | [H1](../../art/renders/Raijin/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/H1.png) |
| Raijin | [H2](../../art/renders/Raijin/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/H2.png) |
| Raijin | [Ultimate](../../art/renders/Raijin/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Ultimate.png) |
| Raijin | [HitReact](../../art/renders/Raijin/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/HitReact.png) |
| Raijin | [Death](../../art/renders/Raijin/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Death.png) |
| Raijin | [Victory](../../art/renders/Raijin/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Victory.png) |
| Raijin | [Channel](../../art/renders/Raijin/Motion/Channel.png) | 49 | 1.600 | 0.0005 | — | -0.0 | [Played](../../art/renders/Raijin/Unity/Channel.png) |
| Susanoo | [Idle](../../art/renders/Susanoo/Motion/Idle.png) | 73 | 2.400 | 0.0006 | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Idle.png) |
| Susanoo | [Run](../../art/renders/Susanoo/Motion/Run.png) | 19 | 0.600 | 0.0026 | 0.0091 | 0.0 | [Played](../../art/renders/Susanoo/Unity/Run.png) |
| Susanoo | [BasicAttack](../../art/renders/Susanoo/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/BasicAttack.png) |
| Susanoo | [H1](../../art/renders/Susanoo/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/H1.png) |
| Susanoo | [H2](../../art/renders/Susanoo/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/H2.png) |
| Susanoo | [Ultimate](../../art/renders/Susanoo/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Ultimate.png) |
| Susanoo | [HitReact](../../art/renders/Susanoo/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/HitReact.png) |
| Susanoo | [Death](../../art/renders/Susanoo/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Death.png) |
| Susanoo | [Victory](../../art/renders/Susanoo/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Victory.png) |
| Susanoo | [Channel](../../art/renders/Susanoo/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Susanoo/Unity/Channel.png) |
| Amaterasu | [Idle](../../art/renders/Amaterasu/Motion/Idle.png) | 73 | 2.400 | 0.0007 | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Idle.png) |
| Amaterasu | [Run](../../art/renders/Amaterasu/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0067 | 0.0 | [Played](../../art/renders/Amaterasu/Unity/Run.png) |
| Amaterasu | [BasicAttack](../../art/renders/Amaterasu/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/BasicAttack.png) |
| Amaterasu | [H1](../../art/renders/Amaterasu/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/H1.png) |
| Amaterasu | [H2](../../art/renders/Amaterasu/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/H2.png) |
| Amaterasu | [Ultimate](../../art/renders/Amaterasu/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Ultimate.png) |
| Amaterasu | [HitReact](../../art/renders/Amaterasu/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/HitReact.png) |
| Amaterasu | [Death](../../art/renders/Amaterasu/Motion/Death.png) | 51 | 1.667 | — | — | -0.01 | [Played](../../art/renders/Amaterasu/Unity/Death.png) |
| Amaterasu | [Victory](../../art/renders/Amaterasu/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Victory.png) |
| Amaterasu | [Channel](../../art/renders/Amaterasu/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Amaterasu/Unity/Channel.png) |
| Inti | [Idle](../../art/renders/Inti/Motion/Idle.png) | 73 | 2.400 | 0.0007 | — | -0.0 | [Played](../../art/renders/Inti/Unity/Idle.png) |
| Inti | [Run](../../art/renders/Inti/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0067 | 0.0 | [Played](../../art/renders/Inti/Unity/Run.png) |
| Inti | [BasicAttack](../../art/renders/Inti/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/BasicAttack.png) |
| Inti | [H1](../../art/renders/Inti/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/H1.png) |
| Inti | [H2](../../art/renders/Inti/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/H2.png) |
| Inti | [Ultimate](../../art/renders/Inti/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/Ultimate.png) |
| Inti | [HitReact](../../art/renders/Inti/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/HitReact.png) |
| Inti | [Death](../../art/renders/Inti/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/Death.png) |
| Inti | [Victory](../../art/renders/Inti/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Inti/Unity/Victory.png) |
| Inti | [Channel](../../art/renders/Inti/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Inti/Unity/Channel.png) |
| Viracocha | [Idle](../../art/renders/Viracocha/Motion/Idle.png) | 73 | 2.400 | 0.0005 | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/Idle.png) |
| Viracocha | [Run](../../art/renders/Viracocha/Motion/Run.png) | 19 | 0.600 | 0.0021 | 0.0067 | 0.0 | [Played](../../art/renders/Viracocha/Unity/Run.png) |
| Viracocha | [BasicAttack](../../art/renders/Viracocha/Motion/BasicAttack.png) | 33 | 1.067 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/BasicAttack.png) |
| Viracocha | [H1](../../art/renders/Viracocha/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/H1.png) |
| Viracocha | [H2](../../art/renders/Viracocha/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/H2.png) |
| Viracocha | [Ultimate](../../art/renders/Viracocha/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/Ultimate.png) |
| Viracocha | [HitReact](../../art/renders/Viracocha/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/HitReact.png) |
| Viracocha | [Death](../../art/renders/Viracocha/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/Death.png) |
| Viracocha | [Victory](../../art/renders/Viracocha/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/Victory.png) |
| Viracocha | [Channel](../../art/renders/Viracocha/Motion/Channel.png) | 49 | 1.600 | 0.0005 | — | -0.0 | [Played](../../art/renders/Viracocha/Unity/Channel.png) |
| Supay | [Idle](../../art/renders/Supay/Motion/Idle.png) | 73 | 2.400 | 0.0007 | — | -0.0 | [Played](../../art/renders/Supay/Unity/Idle.png) |
| Supay | [Run](../../art/renders/Supay/Motion/Run.png) | 19 | 0.600 | 0.0026 | 0.0090 | 0.0 | [Played](../../art/renders/Supay/Unity/Run.png) |
| Supay | [BasicAttack](../../art/renders/Supay/Motion/BasicAttack.png) | 25 | 0.800 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/BasicAttack.png) |
| Supay | [H1](../../art/renders/Supay/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/H1.png) |
| Supay | [H2](../../art/renders/Supay/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/H2.png) |
| Supay | [Ultimate](../../art/renders/Supay/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/Ultimate.png) |
| Supay | [HitReact](../../art/renders/Supay/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/HitReact.png) |
| Supay | [Death](../../art/renders/Supay/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/Death.png) |
| Supay | [Victory](../../art/renders/Supay/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Supay/Unity/Victory.png) |
| Supay | [Channel](../../art/renders/Supay/Motion/Channel.png) | 49 | 1.600 | 0.0004 | — | -0.0 | [Played](../../art/renders/Supay/Unity/Channel.png) |
| Pachamama | [Idle](../../art/renders/Pachamama/Motion/Idle.png) | 73 | 2.400 | 0.0008 | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Idle.png) |
| Pachamama | [Run](../../art/renders/Pachamama/Motion/Run.png) | 19 | 0.600 | 0.0024 | 0.0067 | 0.0 | [Played](../../art/renders/Pachamama/Unity/Run.png) |
| Pachamama | [BasicAttack](../../art/renders/Pachamama/Motion/BasicAttack.png) | 28 | 0.900 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/BasicAttack.png) |
| Pachamama | [H1](../../art/renders/Pachamama/Motion/H1.png) | 34 | 1.100 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/H1.png) |
| Pachamama | [H2](../../art/renders/Pachamama/Motion/H2.png) | 41 | 1.333 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/H2.png) |
| Pachamama | [Ultimate](../../art/renders/Pachamama/Motion/Ultimate.png) | 57 | 1.867 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Ultimate.png) |
| Pachamama | [HitReact](../../art/renders/Pachamama/Motion/HitReact.png) | 18 | 0.567 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/HitReact.png) |
| Pachamama | [Death](../../art/renders/Pachamama/Motion/Death.png) | 51 | 1.667 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Death.png) |
| Pachamama | [Victory](../../art/renders/Pachamama/Motion/Victory.png) | 79 | 2.600 | — | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Victory.png) |
| Pachamama | [Channel](../../art/renders/Pachamama/Motion/Channel.png) | 49 | 1.600 | 0.0005 | — | -0.0 | [Played](../../art/renders/Pachamama/Unity/Channel.png) |

</details>

### Extended roster

Poseidon and Zeus share one camera and light rig in the [calibration render](../../art/renders/Roster/Calibration.png). The new prefabs add explicit grip curves and four AnimationEvents. The original four remain at the [MVP baseline](../decisions/2026-12-16-full-roster-art.md).

Frames start at zero. In Play Mode the Editor advances each Animator controller across the key in half-frame bounds, checks the effect reference and verifies exactly one callback with active emitters. A second mesh audit uses actual Unity BakeMesh samples at 30 Hz. Floor is the lowest observed height and turn is the largest per-frame rotation of the held attribute. The mesh audit uses a 1 mm ground tolerance.

| God | Run m/s | Basic s | Basic | H1 | H2 | Ult | Fired | Unity pairs | Floor mm | Turn ° |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Poseidon | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Poseidon-releases.json) | [Clear](../../art/evidence/Poseidon-skin.json) | -0.220 | 22.3 |
| Ares | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Ares-releases.json) | [Clear](../../art/evidence/Ares-skin.json) | -0.220 | 28.7 |
| Athena | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Athena-releases.json) | [Clear](../../art/evidence/Athena-skin.json) | -0.219 | 20.7 |
| Horus | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Horus-releases.json) | [Clear](../../art/evidence/Horus-skin.json) | -0.220 | 22.3 |
| Neith | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Neith-releases.json) | [Clear](../../art/evidence/Neith-skin.json) | -0.220 | 15.3 |
| Anubis | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Anubis-releases.json) | [Clear](../../art/evidence/Anubis-skin.json) | -0.219 | 20.7 |
| Tsukuyomi | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Tsukuyomi-releases.json) | [Clear](../../art/evidence/Tsukuyomi-skin.json) | -0.219 | 16.5 |
| Raijin | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Raijin-releases.json) | [Clear](../../art/evidence/Raijin-skin.json) | -0.220 | 23.9 |
| Susanoo | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Susanoo-releases.json) | [Clear](../../art/evidence/Susanoo-skin.json) | -0.220 | 28.7 |
| Viracocha | 5.0 | 1.067 | 16 | 17 | 23 | 36 | [4/4](../../art/evidence/Viracocha-releases.json) | [Clear](../../art/evidence/Viracocha-skin.json) | -0.220 | 28.5 |
| Supay | 6.0 | 0.800 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Supay-releases.json) | [Clear](../../art/evidence/Supay-skin.json) | -0.220 | 28.7 |
| Pachamama | 5.5 | 0.900 | 12 | 17 | 23 | 36 | [4/4](../../art/evidence/Pachamama-releases.json) | [Clear](../../art/evidence/Pachamama-skin.json) | -0.219 | 20.7 |

The following sheets group three consecutive Blender frames for Basic, H1, H2 and Ultimate in that order. The rule under the middle pose indicates the Unity release frame. Each sheet uses the timing report for the three champions listed from top to bottom.

| Review | Champion order |
| --- | --- |
| [Greek](../../art/renders/Roster/GreekReleases.png) | Poseidon, Ares, Athena |
| [Egyptian](../../art/renders/Roster/EgyptianReleases.png) | Horus, Neith, Anubis |
| [Japanese](../../art/renders/Roster/JapaneseReleases.png) | Tsukuyomi, Raijin, Susanoo |
| [Inca](../../art/renders/Roster/IncaReleases.png) | Viracocha, Supay, Pachamama |

Common-scale [lineup of sixteen](../../art/renders/Roster/All.png) and [four rows](../../art/renders/Roster/ByPantheon.png) use one Blender camera and light rig. The rows show Mage, Tank, Assassin and Support from left to right. The [portrait sheet](../../art/renders/Roster/Portraits.png) compares the 512 px portraits at half size. Expanding the roster did not change the four original prefabs.

Neith’s [draw](../../art/renders/Neith/Unity/BasicAttackDraw.png) and [release](../../art/renders/Neith/Unity/BasicAttackReleased.png) use an animated bowstring. The [Poseidon thrust](../../art/renders/Poseidon/Motion/BasicAttack.png) and [Susanoo sweep](../../art/renders/Susanoo/Motion/BasicAttack.png) are contact attacks. The [protected file check](../../art/evidence/Practice/Scope.json) covers original model sources, Unity assets, effects and icon sets.

## Arena

The [walkable surface bounds](../../art/evidence/Practice/PracticeOpen.txt) measure **160 × 160 m** across X and Z. The height span is 4.66 m. Horizons extend beyond that footprint. The [saved scene](../../art/evidence/Practice/Placements.json) has 854 placed modules, 856 active renderers and 490,995 active triangles. Including inactive objects gives 503,659 triangles. Actors spawn after selection.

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
| Greek | 207 | 95,321 | 95,321 | 195 |
| Japanese | 247 | 158,580 | 158,580 | 230 |
| Inca | 210 | 93,538 | 94,198 | 181 |
| Egyptian | 173 | 129,464 | 129,464 | 156 |
| Eclipse | 14 | 14,082 | 15,522 | 14 |
| Display layer | 5 | 10 | 10,574 | 0 |

### Navigation and sightlines

The [pre-change audit](movement-audit.md) records the old faults by position. The current [motor](../../client/Divine%20Eclipse/Assets/Scripts/Arena/ArenaFooting.cs) sweeps a 0.46 m radius, 2 m tall capsule. [3048 approaches](../../art/evidence/Practice/TraversalSolids.csv) stopped at 762 solids. [1067 passages](../../art/evidence/Practice/TraversalGaps.csv) passed both ways. Narrowest gap 1.561 m against a 1.5 m minimum. South Japanese path at (49, −42) measured 4.337 m. [No narrow pairs flagged](../../art/evidence/Practice/TraversalNarrow.csv).

The [mesh comparison](../../art/evidence/Practice/SolidAlignment.csv) found a renderer for each collider and checked 23,642 perimeter samples against triangles in the 2 m standing band. Seventeen overhead colliders clear the capsule. Seventy samples were inside other solid supports with no walkable point within one capsule radius. The largest exposed distance was 0.1742 m. The [castle review](movement-audit.md#visible-supports) keeps the raw outlier.

The [endpoint survey](../../art/evidence/Practice/Exits.csv) and [graph audit](../../art/evidence/Practice/Gameplay.json) show 152 connected trails through 100 nodes, zero unused ends and zero exitless platforms. The temple is the only single-connection destination. All 6 stairs have two ends. All 9 decks have at least 7 exits. [Terrain seams](../../art/evidence/Practice/Seams.csv) differ by at most 1.21 mm. [Thirty corner walks](../../art/evidence/Practice/CornerWalks.csv) passed across the three class speeds.

All 12 spawns reached the other 11 starts and every available site, including trail nodes, landmarks, camps and bosses. The two closed passes alone drop out while carved. All 5,016 paths also passed separate stepwise capsule traversal. Blocking the passes lengthened 50 routes by more than 0.1 m. The largest increase was 6.43 m. The restored navigation CSV matches the open one byte for byte.

| State | Nav triangles | Sites | Direct trails | NavMesh | Capsule steps | Issues |
| --- | --- | --- | --- | --- | --- | --- |
| Open | 8441 | 141 | 152 | [1680 paths](../../art/evidence/Practice/PracticeOpen.csv) | [415,406](../../art/evidence/Practice/WalkOpen.csv) | 0 flags |
| Closed | 8453 | 139 | 144 | [1656 paths](../../art/evidence/Practice/PracticeClosed.csv) | [409,490](../../art/evidence/Practice/WalkClosed.csv) | 0 flags |
| Restored | 8441 | 141 | 152 | [1680 paths](../../art/evidence/Practice/PracticeRestored.csv) | [415,406](../../art/evidence/Practice/WalkRestored.csv) | 0 flags |

Static sightline checks compare a white target in isolation and with its surroundings as occluders. The [19 pickups, markers and relics](../../art/evidence/Practice/Sightlines.json) retained 100% at rest. The least visible of [five dials](../../art/evidence/Practice/CaptureSightlines.json) retained 98.07%. The [Play Mode check](../../art/evidence/Practice/Field.txt) exposed [the player below the roof](../../art/renders/Practice/Field/Acropolis.png) and found no overlap among [clustered labels](../../art/renders/Practice/Field/Cluster.png) or with controls in the test view.

### Lighting

The [Progressive GPU bake](../../art/evidence/Practice/Lighting.json) covers 257 renderers with three non-directional BC6H lightmaps at 5 texels/m. The scene has 1,298 probes, 597 probe receivers, 9 baked lights, one real-time directional light and a 128 px reflection probe. [Eclipse sky](../../art/renders/Practice/Map/EclipseSky.png) · [baked files](asset-manifest.md#baked-lighting).

The last column measures the mean RGB difference on a 0–255 scale when toggling the local volume at the sample position.

| Region | Profile | Temperature | Tint | Mean change |
| --- | --- | --- | --- | --- |
| Eclipse | [DE_Eclipse_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Eclipse_Dawn.asset) | 0 | 0 | 4.390 |
| Greek | [DE_Greek_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Greek_Dawn.asset) | -12 | -3 | 6.468 |
| Japanese | [DE_Japanese_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Japanese_Dawn.asset) | 5 | 10 | 1.761 |
| Inca | [DE_Inca_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Inca_Dawn.asset) | -6 | -10 | 2.825 |
| Egyptian | [DE_Egyptian_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Egyptian_Dawn.asset) | 15 | 1 | 3.687 |

### Ambient motion

All [28 regional material groups](../../art/evidence/Practice/Ambient.csv) changed between paired captures. Each 384 × 240 comparison counts pixels whose summed RGB difference exceeded 12 between 0.23 s and 1.27 s. The [probe](../../client/Divine%20Eclipse/ArenaTools/AmbientReview.cs) isolates a representative mesh from each group.

| Region | Motion | Instances | Example | Changed pixels |
| --- | --- | --- | --- | --- |
| Greek | Banner | 4 | [DE_Greek_Pennant](../../art/renders/Practice/Ambient/GreekBanner.png) | 8712 |
| Greek | Cloud | 9 | [DE_Greek_CloudBank](../../art/renders/Practice/Ambient/GreekCloud.png) | 2890 |
| Greek | Flight | 9 | [DE_Greek_Swallow](../../art/renders/Practice/Ambient/GreekFlight.png) | 145 |
| Greek | Grass | 4 | [DE_Greek_Thyme3](../../art/renders/Practice/Ambient/GreekGrass.png) | 343 |
| Greek | Leaves | 107 | [DE_Greek_OliveTree](../../art/renders/Practice/Ambient/GreekLeaves.png) | 1138 |
| Greek | Pulse | 1 | [DE_Greek_StormMark](../../art/renders/Practice/Ambient/GreekPulse.png) | 227 |
| Greek | Smoke | 3 | [DE_Greek_Hearth](../../art/renders/Practice/Ambient/GreekSmoke.png) | 7579 |
| Japanese | Banner | 2 | [DE_Japanese_Pennant](../../art/renders/Practice/Ambient/JapaneseBanner.png) | 4082 |
| Japanese | Flight | 9 | [DE_Japanese_Swallow](../../art/renders/Practice/Ambient/JapaneseFlight.png) | 155 |
| Japanese | Grass | 11 | [DE_Japanese_Sedge3](../../art/renders/Practice/Ambient/JapaneseGrass.png) | 231 |
| Japanese | Koi | 1 | [DE_Japanese_Koi](../../art/renders/Practice/Ambient/JapaneseKoi.png) | 1647 |
| Japanese | Leaves | 151 | [DE_Japanese_Sakura](../../art/renders/Practice/Ambient/JapaneseLeaves.png) | 1839 |
| Japanese | Pulse | 13 | [DE_Japanese_Toro](../../art/renders/Practice/Ambient/JapanesePulse.png) | 4658 |
| Japanese | Smoke | 2 | [DE_Japanese_Hearth](../../art/renders/Practice/Ambient/JapaneseSmoke.png) | 8162 |
| Japanese | Water | 2 | [DE_Japanese_InlandSea](../../art/renders/Practice/Ambient/JapaneseWater.png) | 2329 |
| Inca | Banner | 4 | [DE_Inca_Pennant](../../art/renders/Practice/Ambient/IncaBanner.png) | 8088 |
| Inca | Flight | 9 | [DE_Inca_Swallow](../../art/renders/Practice/Ambient/IncaFlight.png) | 172 |
| Inca | Grass | 10 | [DE_Inca_Ichu2](../../art/renders/Practice/Ambient/IncaGrass.png) | 954 |
| Inca | Leaves | 108 | [DE_Inca_Quenua](../../art/renders/Practice/Ambient/IncaLeaves.png) | 1176 |
| Inca | Smoke | 2 | [DE_Inca_Hearth](../../art/renders/Practice/Ambient/IncaSmoke.png) | 7704 |
| Inca | Water | 1 | [DE_Inca_Urubamba](../../art/renders/Practice/Ambient/IncaWater.png) | 1653 |
| Egyptian | Banner | 2 | [DE_Egyptian_Pennant](../../art/renders/Practice/Ambient/EgyptianBanner.png) | 7023 |
| Egyptian | Flight | 9 | [DE_Egyptian_Swallow](../../art/renders/Practice/Ambient/EgyptianFlight.png) | 219 |
| Egyptian | Grass | 9 | [DE_Egyptian_OasisGrass2](../../art/renders/Practice/Ambient/EgyptianGrass.png) | 179 |
| Egyptian | Leaves | 73 | [DE_Egyptian_DatePalm](../../art/renders/Practice/Ambient/EgyptianLeaves.png) | 2824 |
| Egyptian | Smoke | 4 | [DE_Egyptian_Hearth](../../art/renders/Practice/Ambient/EgyptianSmoke.png) | 8807 |
| Egyptian | Water | 1 | [DE_Egyptian_Oasis](../../art/renders/Practice/Ambient/EgyptianWater.png) | 3789 |
| Eclipse | Pulse | 5 | [DE_Eclipse_Meridian](../../art/renders/Practice/Ambient/EclipsePulse.png) | 161 |

## Event previews

The [preview window](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaPreview.cs) drove [47 captures](../../art/evidence/Practice/EventPreviews.json) in the Mobile profile of the Mac Editor. CaptureMobile exercised the same controls on a temporary scene load outside Play Mode. The NavMesh closure tests ran in Play Mode. The visuals have no event schedule, damage, chance or scoring logic.

### Regional events

All four received a five-second warning. Lightning uses a one-second sample for art review. The other durations match [the event table](../05-map-and-eclipse.md#advanced-environmental-mechanics). The caller controls each transition. Only the two Inca obstacles were active during a collapse.

Motion change compares two samples while the effect plays. Stop change compares the final frame with the clear region. Both are mean absolute differences per RGB channel on a 0–255 scale.

| Region | Effect | Zones | Play input (s) | Telegraph | Active | Next | Coverage | Clear | Motion change | Stop change |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Greek | Lightning | 4 | 1 | [Warning](../../art/renders/Practice/Events/Greek_Warning.png) | [Play](../../art/renders/Practice/Events/Greek_Play.png) | [Motion](../../art/renders/Practice/Events/Greek_Motion.png) | [Coverage](../../art/renders/Practice/Events/Greek_Coverage.png) | [Stop](../../art/renders/Practice/Events/Greek_Stop.png) | 0.76 | 0.00 |
| Japanese | Fog | 4 | 20 | [Warning](../../art/renders/Practice/Events/Japanese_Warning.png) | [Play](../../art/renders/Practice/Events/Japanese_Play.png) | [Motion](../../art/renders/Practice/Events/Japanese_Motion.png) | [Coverage](../../art/renders/Practice/Events/Japanese_Coverage.png) | [Stop](../../art/renders/Practice/Events/Japanese_Stop.png) | 1.47 | 0.00 |
| Inca | Landslide | 2 | 15 | [Warning](../../art/renders/Practice/Events/Inca_Warning.png) | [Play](../../art/renders/Practice/Events/Inca_Play.png) | [Motion](../../art/renders/Practice/Events/Inca_Motion.png) | [Coverage](../../art/renders/Practice/Events/Inca_Coverage.png) | [Stop](../../art/renders/Practice/Events/Inca_Stop.png) | 1.15 | 0.00 |
| Egyptian | Sandstorm | 4 | 20 | [Warning](../../art/renders/Practice/Events/Egyptian_Warning.png) | [Play](../../art/renders/Practice/Events/Egyptian_Play.png) | [Motion](../../art/renders/Practice/Events/Egyptian_Motion.png) | [Coverage](../../art/renders/Practice/Events/Egyptian_Coverage.png) | [Stop](../../art/renders/Practice/Events/Egyptian_Stop.png) | 3.57 | 0.00 |

### Eclipse boundary

Each 1,536 px overhead image measures the brightest added radial band against the same view without the boundary. Interior change excludes the 0.85 m nearest the band. To isolate tint strength, a separate test held the radius at 33 m and measured mean RGB from 36 to 67 m for each tier. The exterior darkens at every step.

| Requested m | Tier | Peak m | Error m | m/px | Interior change | Exterior at 33 m | Overhead | Isometric |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 113 | 0 | 113.102 | 0.102 | 0.1611 | 0.002 | 112.30 | [Top](../../art/renders/Practice/Events/Radius_113m.png) | [Edge](../../art/renders/Practice/Events/Edge_113m.png) |
| 73 | 1 | 73.066 | 0.066 | 0.1041 | 0.003 | 107.15 | [Top](../../art/renders/Practice/Events/Radius_73m.png) | [Edge](../../art/renders/Practice/Events/Edge_73m.png) |
| 53 | 2 | 52.972 | 0.028 | 0.0756 | 0.005 | 101.38 | [Top](../../art/renders/Practice/Events/Radius_53m.png) | [Edge](../../art/renders/Practice/Events/Edge_53m.png) |
| 33 | 3 | 33.030 | 0.030 | 0.0471 | 0.008 | 94.87 | [Top](../../art/renders/Practice/Events/Radius_33m.png) | [Edge](../../art/renders/Practice/Events/Edge_33m.png) |
| 16 | 4 | 15.969 | 0.031 | 0.0228 | 0.006 | 87.41 | [Top](../../art/renders/Practice/Events/Radius_16m.png) | [Edge](../../art/renders/Practice/Events/Edge_16m.png) |
| 4 | 5 | 4.063 | 0.063 | 0.0076 | 0.061 | 78.56 | [Top](../../art/renders/Practice/Events/Radius_4m.png) | [Edge](../../art/renders/Practice/Events/Edge_4m.png) |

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

[Play the scene](../06-match-flow.md#playing-in-unity) · [check totals](../../art/evidence/Practice/Gameplay.json) · [serialized parameters](../../art/evidence/Practice/Tuning.json) · [simulation](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeSession.cs) · [scene and input](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeView.cs). The tests use local 30 Hz rules. This pass has no networked match, wallet, Gold, settlement or standings.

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

All ten concealment patches broke targeting from outside. Pursuers in the same patch could see the target. Attacks revealed champions through tick 59 and cover resumed at tick 60. AI retained the last sighting. In-flight projectiles kept their original direction. The player could target the 4.5 m terrace with zero measured aim error. [Bamboo](../../art/renders/Practice/Session/Bamboo.png) · [Terrace](../../art/renders/Practice/Session/Terrace.png) · [Warning](../../art/renders/Practice/Session/LandslideWarning.png) · [Blocked passes](../../art/renders/Practice/Session/Landslide.png).

### Creatures and encounters

Blender and the [Unity Animator measurements](../../art/evidence/Practice/Guardians.csv) agree on triangles, the single material and one 1,024 px atlas per creature. Idle and Run loop. Endpoint is the greater of the two measured loop displacements. Boss warnings locked the target 1.167 s before impact in the dodge tests. Standing in each marked area in the separate field test produced one 128 HP hit.

| Rig | Tri budget | Triangles | Materials | Atlas px | Clips | Endpoint mm | Idle | Attack | Special | In play |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| [Harpy](../../art/evidence/Practice/Guardians/Harpy.json) | 1.5–4k | 1,740 | 1 | 1024 | 5 | 0.001 | [Idle](../../art/renders/Practice/Guardians/Harpy_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Harpy_Attack.png) | — | — |
| [Cyclops](../../art/evidence/Practice/Guardians/Cyclops.json) | 8–15k | 10,040 | 1 | 1024 | 6 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Cyclops_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Cyclops_Attack.png) | [Special](../../art/renders/Practice/Guardians/Cyclops_Special.png) | [Warning](../../art/renders/Practice/Field/Cyclops.png) |
| [Kappa](../../art/evidence/Practice/Guardians/Kappa.json) | 1.5–4k | 1,820 | 1 | 1024 | 5 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Kappa_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Kappa_Attack.png) | — | — |
| [Oni](../../art/evidence/Practice/Guardians/Oni.json) | 8–15k | 8,402 | 1 | 1024 | 6 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Oni_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Oni_Attack.png) | [Special](../../art/renders/Practice/Guardians/Oni_Special.png) | [Warning](../../art/renders/Practice/Field/Oni.png) |
| [Condor](../../art/evidence/Practice/Guardians/Condor.json) | 1.5–4k | 1,716 | 1 | 1024 | 5 | 0.001 | [Idle](../../art/renders/Practice/Guardians/Condor_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Condor_Attack.png) | — | — |
| [Puma](../../art/evidence/Practice/Guardians/Puma.json) | 1.5–4k | 2,024 | 1 | 1024 | 5 | 0.001 | [Idle](../../art/renders/Practice/Guardians/Puma_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Puma_Attack.png) | — | — |
| [Amaru](../../art/evidence/Practice/Guardians/Amaru.json) | 8–15k | 8,976 | 1 | 1024 | 6 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Amaru_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Amaru_Attack.png) | [Special](../../art/renders/Practice/Guardians/Amaru_Special.png) | [Warning](../../art/renders/Practice/Field/Amaru.png) |
| [Scarab](../../art/evidence/Practice/Guardians/Scarab.json) | 1.5–4k | 1,558 | 1 | 1024 | 5 | 0.000 | [Idle](../../art/renders/Practice/Guardians/Scarab_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Scarab_Attack.png) | — | — |
| [Sphinx](../../art/evidence/Practice/Guardians/Sphinx.json) | 8–15k | 8,264 | 1 | 1024 | 6 | 0.001 | [Idle](../../art/renders/Practice/Guardians/Sphinx_Idle.png) | [Attack](../../art/renders/Practice/Guardians/Sphinx_Attack.png) | [Special](../../art/renders/Practice/Guardians/Sphinx_Special.png) | [Warning](../../art/renders/Practice/Field/Sphinx.png) |

Minor camps stayed cleared. Buff camps reduced cooldowns by 15% for 60 s, reappeared at 90 s and refreshed without more XP. Each boss stayed down. The killer received XP. The four 10% effects changed damage, resistance, healing or maximum HP for 90 s. Eligible allies shared the blessing during preparation. A nearer late projectile won the contested Amaru hit.

### Rival exploration

[Eight accelerated sessions](../../art/evidence/Practice/Journeys.csv) used normal progression, a stationary human slot and either three or eleven AI. Each ran until defeat or the time limit. All 56 [AI participants](../../art/evidence/Practice/JourneysActors.csv) visited all four regions and cast abilities. Longest observed idle interval was 3.97 s. Multiple attackers on the same boss count as a contest. Camp counts include returning buff camps.

| Player | AI | End s | Min prep HP | At 1 HP before combat | Clears | Boss kills | Contested | PvP hits | Hits on player | Top XP |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Zeus | 3 | 307.83 | 1.00 | 1 | 15 | 3 | 2 | 50 | 14 | 500 |
| Zeus | 11 | 309.30 | 1.00 | 3 | 21 | 4 | 4 | 221 | 10 | 480 |
| Athena | 3 | 304.20 | 1.00 | 2 | 18 | 3 | 1 | 37 | 12 | 570 |
| Athena | 11 | 315.73 | 1.00 | 5 | 21 | 4 | 3 | 195 | 15 | 460 |
| Supay | 3 | 305.27 | 1.00 | 1 | 13 | 2 | 3 | 48 | 11 | 530 |
| Supay | 11 | 312.90 | 1.00 | 6 | 22 | 4 | 3 | 235 | 11 | 520 |
| Horus | 3 | 345.43 | 1.00 | 1 | 16 | 3 | 3 | 26 | 13 | 690 |
| Horus | 11 | 312.17 | 1.00 | 3 | 20 | 4 | 4 | 294 | 19 | 580 |

Earlier five-second position traces cover [three](../../art/evidence/Practice/Roam3.csv) and [eleven](../../art/evidence/Practice/Roam11.csv) rivals. The initial [patrol audit](../../art/evidence/Practice/PatrolAudit.csv) found six to nine champions at the floor in the larger group. After withdrawal and healing changes, three to six still entered combat at 1 HP. [Human playtesting](../11-open-items.md) should address this before balance changes.

The survival runs ended before minute six. A separate [Eclipse probe](../../client/Divine%20Eclipse/ArenaTools/RingRetreat.cs) placed one full-health AI outside the ring with a stationary player at the relic. It advanced the clock to 9:00, 11:00, 13:00 or 14:45 before enabling simulation at a boss site, village, altar or spawn respectively. All 16 champions retreated on the first tick, took damage and reached safety in at most 5.433 s across [256 tests](../../art/evidence/Practice/RingRetreat.csv). In the 64 final approaches, every rival reached safety before hitting the player. The latest first hit came 3.167 s after placement.

### Unity UI review

The interface follows the project’s existing UI Toolkit setup. [Layout](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Practice.uxml) · [styles](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Practice.uss) · [controller](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/PracticeHud.cs) · [map and indicators](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Compass.cs) · [test fixture](../../client/Divine%20Eclipse/Assets/Scripts/Arena/Tests/ArenaHudStates.cs). The only package addition was the bundled UI Test Framework 6.7.0 for the fixture.

The [Play Mode UI test](../../art/evidence/Practice/UIStates.json) passed selection, both group sizes, interaction and layout checks, drag aiming, attack hold, map expansion, skip, pause, defeat and restart. The initial attempt exposed an incorrectly sized root. After fixing the hit bounds, the first visual pass introduced the star chart, larger type and pantheon selection cues. New images showed weak cooldown contrast and an unclear map. A second pass strengthened the controls and corrected the inverted map axis. Final captures aligned the map with camera-relative movement.

| Mock state | Dark | Light |
| --- | --- | --- |
| initial | [Dark](../../art/renders/Practice/HUD/initial-dark.png) | [Light](../../art/renders/Practice/HUD/initial-light.png) |
| choose | [Dark](../../art/renders/Practice/HUD/choose-dark.png) | [Light](../../art/renders/Practice/HUD/choose-light.png) |
| prepare | [Dark](../../art/renders/Practice/HUD/prepare-dark.png) | [Light](../../art/renders/Practice/HUD/prepare-light.png) |
| navigation | [Dark](../../art/renders/Practice/HUD/navigation-dark.png) | [Light](../../art/renders/Practice/HUD/navigation-light.png) |
| combat | [Dark](../../art/renders/Practice/HUD/combat-dark.png) | [Light](../../art/renders/Practice/HUD/combat-light.png) |
| defeat | [Dark](../../art/renders/Practice/HUD/defeat-dark.png) | [Light](../../art/renders/Practice/HUD/defeat-light.png) |

Actual Game views show [all 16 choices](../../art/renders/Practice/HUD/roster.png), [movement and XP controls](../../art/renders/Practice/HUD/local.png) and [the boundary](../../art/renders/Practice/HUD/eclipse.png). The final checks placed labels outside the controls and verified the cutaway above the player. Pointer tests cover touch-style input. A phone has yet to be tested.

Unity 6000.7 references consulted for the interface

[Panel Renderer component](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component.md) · [Panel Settings](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-panel-settings.md) · [Theme Style Sheet](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/uie-tss.md) · [USS properties reference](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/reference.md) · [USS custom properties](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/variables/custom-properties.md) · [Transitions](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uie-transitions.md)

[Set background images](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds.md) · [Visual elements](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-element-ref.md) · [Work with text](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-work-with-text.md) · [Events](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events.md) · [Manipulators](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-manipulators.md)

[Generate 2D visual content](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-generate-2d-visual-content.md) · [Radial progress](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-radial-progress-use-vector-api.md) · [USS selectors](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/selectors.md) · [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d.md) · [FillGradient](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/fillgradient.md)

## Editor rendering

[120 m baseline](../../art/evidence/Practice/BeforeFrames.json) and [160 m map](../../art/evidence/Practice/EditorFrames.json) used Apple M5 Pro and Metal in the multithreaded Editor. Each used the Mobile profile at 1920 × 1080 and 0.8 render scale. One isometric camera, eight warmups and sixteen sampled frames per view. A separate [Frame Debugger capture](https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/srpbatcher/srpbatcher-profile) per view confirmed that the count of SRP batches agreed with the SRPBatcher.Flush counter in all 352 frames.

[Paired measurements](../../art/evidence/Practice/Comparison.csv) report triangles and draw calls from the render counters. SRP columns count batches. The debugger reported zero static, dynamic, instanced and hybrid batches in these views. SetPass is a separate counter. Both scenes use the same gameplay framing at corresponding locations. Whole-map framing and ring radii scale with the arena. The old scene had four static champion previews and 324,802 active triangles. The new scene starts with no actors and 490,995 active triangles.

| Camera | 120 m tris | 160 m tris | 120 m draws | 160 m draws | 120 m SRP | 160 m SRP | 160 m SetPass |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Center | 172,541 | 124,848 | 191 | 125 | 6 | 11 | 15 |
| Greek altar | 129,085 | 123,516 | 161 | 119 | 8 | 10 | 14 |
| Japanese altar | 137,951 | 189,095 | 172 | 172 | 8 | 10 | 14 |
| Inca altar | 104,231 | 146,296 | 153 | 146 | 8 | 12 | 16 |
| Egyptian altar | 109,613 | 131,035 | 156 | 131 | 8 | 11 | 15 |
| Greek event and boundary | 90,075 | 138,492 | 146 | 129 | 8 | 8 | 16 |
| Japanese event and boundary | 126,295 | 160,408 | 163 | 167 | 8 | 8 | 15 |
| Inca event and boundary | 81,853 | 132,003 | 146 | 136 | 8 | 12 | 19 |
| Egyptian event and boundary | 81,911 | 130,750 | 143 | 119 | 8 | 10 | 17 |
| Final relic and boundary | 172,543 | 124,850 | 192 | 126 | 5 | 11 | 17 |
| Whole map | 326,485 | 492,678 | 590 | 879 | 11 | 14 | 19 |

Gameplay views ranged from 143–192 draws before and 119–172 afterward. The Inca event view rose from 146 to 167. Framing the entire scene increased the draw count from 590 to 879. The camera, region and visible actors all affect cost.

### Populated camera views

The [Play Mode probe](../../client/Divine%20Eclipse/ArenaTools/PopulationReview.cs) recorded [600 additional samples](../../art/evidence/Practice/Populated.csv) in an isolated Standalone Editor. The PC quality tier used Mobile_RPAsset, a 1,920 × 1,080 offscreen camera and ten warmups before each 120-frame run. A fixed 1/60 s capture step advances the 30 Hz simulation. The capture step is synthetic. These counters measure rendering work. The offscreen camera excludes the overlay interface.

The first run began at the normal spawn. In each stress run, a fresh Zeus and 11 AI started at level one, 4.35 m from one boss, then used normal AI and combat. The Actors column counts active Animators. Starts and damage count simulation events since entering the scene. SRP flushes and dynamic batches come from the Profiler Recorder. No device FPS was measured.

| Start | Frame 78 | Actors | Triangles | Draws | Median draws | SRP flushes | Dynamic batches | Starts | Damage events |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| [Spawn](../../art/renders/Practice/Populated/Spawn28.png) | [Later](../../art/renders/Practice/Populated/Spawn78.png) | 6–8 | 247,330–277,934 | 118–124 | 124 | 8 | 0 | 0 | 0 |
| [Greek](../../art/renders/Practice/Populated/Greek28.png) | [Later](../../art/renders/Practice/Populated/Greek78.png) | 13 | 402,930–404,214 | 163–220 | 187 | 8 | 1–61 | 33 | 23 |
| [Japanese](../../art/renders/Practice/Populated/Japanese28.png) | [Later](../../art/renders/Practice/Populated/Japanese78.png) | 13 | 443,229–444,513 | 186–243 | 210 | 9 | 1–61 | 33 | 23 |
| [Inca](../../art/renders/Practice/Populated/Inca28.png) | [Later](../../art/renders/Practice/Populated/Inca78.png) | 13 | 410,883–415,545 | 204–276 | 243 | 9 | 1–59 | 33 | 23 |
| [Egyptian](../../art/renders/Practice/Populated/Egyptian28.png) | [Later](../../art/renders/Practice/Populated/Egyptian78.png) | 13 | 409,029–410,313 | 163–220 | 187 | 8 | 1–61 | 33 | 23 |

The highest draw count was 276 near Amaru. The largest triangle count was 444,513 near the Oni. These are separate peaks in controlled encounters. Measure device performance with concurrent effects, health labels and the map before approving 30 or 60 FPS.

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
| Raijin | [Basic](../../art/evidence/VFX/DE_VFX_Raijin_Basic.json) | 2.500 | 24 | 11/11 | 8 | 7 | 2.736 | 0.042 | [Warning](../../art/renders/VFX/Japanese/Raijin/Basic_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/Basic_Impact.png) |
| Raijin | [H1](../../art/evidence/VFX/DE_VFX_Raijin_H1.json) | 3.000 | 30 | 13/14 | 6 | 5 | 2.422 | 0.256 | [Warning](../../art/renders/VFX/Japanese/Raijin/H1_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/H1_Impact.png) |
| Raijin | [H2](../../art/evidence/VFX/DE_VFX_Raijin_H2.json) | 1.050 | 32 | 17/18 | 12 | 10 | 2.962 | 0.038 | [Warning](../../art/renders/VFX/Japanese/Raijin/H2_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/H2_Impact.png) |
| Raijin | [Ultimate](../../art/evidence/VFX/DE_VFX_Raijin_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.555 | 0.752 | [Warning](../../art/renders/VFX/Japanese/Raijin/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Raijin/Ultimate_Impact.png) |
| Susanoo | [Basic](../../art/evidence/VFX/DE_VFX_Susanoo_Basic.json) | 2.500 | 24 | 10/10 | 7 | 6 | 2.642 | 0.042 | [Warning](../../art/renders/VFX/Japanese/Susanoo/Basic_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/Basic_Impact.png) |
| Susanoo | [H1](../../art/evidence/VFX/DE_VFX_Susanoo_H1.json) | 12.000 | 30 | 13/14 | 7 | 6 | 2.692 | 0.156 | [Warning](../../art/renders/VFX/Japanese/Susanoo/H1_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/H1_Impact.png) |
| Susanoo | [H2](../../art/evidence/VFX/DE_VFX_Susanoo_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.441 | 0.258 | [Warning](../../art/renders/VFX/Japanese/Susanoo/H2_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/H2_Impact.png) |
| Susanoo | [Ultimate](../../art/evidence/VFX/DE_VFX_Susanoo_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 5 | 2.545 | 0.751 | [Warning](../../art/renders/VFX/Japanese/Susanoo/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Susanoo/Ultimate_Impact.png) |
| Amaterasu | [Basic](../../art/evidence/VFX/DE_VFX_Amaterasu_Basic.json) | 7.000 | 24 | 11/12 | 7 | 6 | 2.744 | 0.064 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/Basic_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/Basic_Impact.png) |
| Amaterasu | [H1](../../art/evidence/VFX/DE_VFX_Amaterasu_H1.json) | 1.050 | 30 | 14/15 | 9 | 8 | 2.805 | 0.036 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/H1_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/H1_Impact.png) |
| Amaterasu | [H2](../../art/evidence/VFX/DE_VFX_Amaterasu_H2.json) | 1.050 | 32 | 17/18 | 12 | 10 | 2.967 | 0.038 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/H2_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/H2_Impact.png) |
| Amaterasu | [Ultimate](../../art/evidence/VFX/DE_VFX_Amaterasu_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.567 | 0.752 | [Warning](../../art/renders/VFX/Japanese/Amaterasu/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Japanese/Amaterasu/Ultimate_Impact.png) |
| Inti | [Basic](../../art/evidence/VFX/DE_VFX_Inti_Basic.json) | 8.000 | 24 | 10/11 | 7 | 6 | 2.924 | 0.070 | [Warning](../../art/renders/VFX/Inca/Inti/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/Basic_Impact.png) |
| Inti | [H1](../../art/evidence/VFX/DE_VFX_Inti_H1.json) | 3.000 | 30 | 12/13 | 6 | 5 | 2.428 | 0.256 | [Warning](../../art/renders/VFX/Inca/Inti/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/H1_Impact.png) |
| Inti | [H2](../../art/evidence/VFX/DE_VFX_Inti_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.448 | 0.258 | [Warning](../../art/renders/VFX/Inca/Inti/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/H2_Impact.png) |
| Inti | [Ultimate](../../art/evidence/VFX/DE_VFX_Inti_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 6 | 2.564 | 0.751 | [Warning](../../art/renders/VFX/Inca/Inti/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Inti/Ultimate_Impact.png) |
| Viracocha | [Basic](../../art/evidence/VFX/DE_VFX_Viracocha_Basic.json) | 2.500 | 24 | 10/10 | 7 | 6 | 2.642 | 0.042 | [Warning](../../art/renders/VFX/Inca/Viracocha/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/Basic_Impact.png) |
| Viracocha | [H1](../../art/evidence/VFX/DE_VFX_Viracocha_H1.json) | 1.050 | 30 | 13/14 | 8 | 7 | 2.786 | 0.036 | [Warning](../../art/renders/VFX/Inca/Viracocha/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/H1_Impact.png) |
| Viracocha | [H2](../../art/evidence/VFX/DE_VFX_Viracocha_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.441 | 0.258 | [Warning](../../art/renders/VFX/Inca/Viracocha/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/H2_Impact.png) |
| Viracocha | [Ultimate](../../art/evidence/VFX/DE_VFX_Viracocha_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 6 | 2.545 | 0.751 | [Warning](../../art/renders/VFX/Inca/Viracocha/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Viracocha/Ultimate_Impact.png) |
| Supay | [Basic](../../art/evidence/VFX/DE_VFX_Supay_Basic.json) | 2.500 | 24 | 10/10 | 7 | 6 | 2.804 | 0.042 | [Warning](../../art/renders/VFX/Inca/Supay/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/Basic_Impact.png) |
| Supay | [H1](../../art/evidence/VFX/DE_VFX_Supay_H1.json) | 12.000 | 30 | 13/14 | 7 | 6 | 2.719 | 0.156 | [Warning](../../art/renders/VFX/Inca/Supay/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/H1_Impact.png) |
| Supay | [H2](../../art/evidence/VFX/DE_VFX_Supay_H2.json) | 3.000 | 32 | 15/16 | 6 | 5 | 2.448 | 0.258 | [Warning](../../art/renders/VFX/Inca/Supay/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/H2_Impact.png) |
| Supay | [Ultimate](../../art/evidence/VFX/DE_VFX_Supay_Ultimate.json) | 5.000 | 38 | 19/20 | 8 | 6 | 2.564 | 0.751 | [Warning](../../art/renders/VFX/Inca/Supay/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Supay/Ultimate_Impact.png) |
| Pachamama | [Basic](../../art/evidence/VFX/DE_VFX_Pachamama_Basic.json) | 7.000 | 24 | 11/12 | 7 | 6 | 2.744 | 0.064 | [Warning](../../art/renders/VFX/Inca/Pachamama/Basic_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/Basic_Impact.png) |
| Pachamama | [H1](../../art/evidence/VFX/DE_VFX_Pachamama_H1.json) | 3.000 | 30 | 13/14 | 6 | 5 | 2.429 | 0.256 | [Warning](../../art/renders/VFX/Inca/Pachamama/H1_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/H1_Impact.png) |
| Pachamama | [H2](../../art/evidence/VFX/DE_VFX_Pachamama_H2.json) | 3.000 | 32 | 16/17 | 7 | 6 | 2.449 | 0.258 | [Warning](../../art/renders/VFX/Inca/Pachamama/H2_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/H2_Impact.png) |
| Pachamama | [Ultimate](../../art/evidence/VFX/DE_VFX_Pachamama_Ultimate.json) | 5.000 | 38 | 20/21 | 8 | 6 | 2.567 | 0.752 | [Warning](../../art/renders/VFX/Inca/Pachamama/Ultimate_Warning.png) | [Impact](../../art/renders/VFX/Inca/Pachamama/Ultimate_Impact.png) |

## Import and regression

A [fresh batch import](../../art/evidence/Practice/CleanImport.json) of dc39500 started without a Library folder. Unity refreshed 1,398 asset paths in 63.974 s, returned code 0 and reported zero import errors and zero art warnings. Sites, collision settings and open path measurements match the working Editor. The report preserves two existing PlayerAuthentication warnings, built-in shader notices and a licensing refresh notice. Local entitlements resolved.

The [batch check](../../art/evidence/Practice/ImportReview.json) opened both scenes with no missing scripts. It verified 74 shared kit modules, 223 materials, 10 custom shaders, 16 portraits, 64 icons and 64 effects with 423 Particle Systems. Each prefab loaded at a spawn in a temporary scene, with a valid Humanoid avatar, root motion disabled and ten played clips.

[Zeus](../../art/renders/Practice/InArena/Zeus.png) · [Poseidon](../../art/renders/Practice/InArena/Poseidon.png) · [Ares](../../art/renders/Practice/InArena/Ares.png) · [Athena](../../art/renders/Practice/InArena/Athena.png) · [Ra](../../art/renders/Practice/InArena/Ra.png) · [Horus](../../art/renders/Practice/InArena/Horus.png) · [Neith](../../art/renders/Practice/InArena/Neith.png) · [Anubis](../../art/renders/Practice/InArena/Anubis.png) · [Tsukuyomi](../../art/renders/Practice/InArena/Tsukuyomi.png) · [Raijin](../../art/renders/Practice/InArena/Raijin.png) · [Susanoo](../../art/renders/Practice/InArena/Susanoo.png) · [Amaterasu](../../art/renders/Practice/InArena/Amaterasu.png) · [Inti](../../art/renders/Practice/InArena/Inti.png) · [Viracocha](../../art/renders/Practice/InArena/Viracocha.png) · [Supay](../../art/renders/Practice/InArena/Supay.png) · [Pachamama](../../art/renders/Practice/InArena/Pachamama.png)

The [Sun Trial Play Mode run](../../art/evidence/Practice/TrainingRegression.json) covered 11 observations and paused for 18 frames. Start, movement, pickup, delivery, restart, timeout and retry passed. The existing best time was unchanged.

| Mac arm64 player | Revision | Scene list | Result | Seconds | Bytes | Errors | Warnings |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [SunTrial](../../art/evidence/Practice/TrainingBuild.json) | 678a919 | Default | Succeeded | 5.53 | 86,707,517 | 0 | 2 |
| [Arena_MVP](../../art/evidence/Practice/ArenaBuild.json) | dc39500 | Override | Succeeded | 105.24 | 244,917,218 | 0 | 2 |

The first arena-only build identified [four missing convex bake settings](../../art/evidence/Practice/OutcropAudit.json). The final build had [107 pre-baked mesh colliders](../../art/evidence/Practice/MeshBakes.csv) and packed 132 environment, 16 champion and nine creature FBXs plus 64 icons. The collision warning cleared. Only the four collision import flags and three Editor files changed in Unity after the frame and default build tests. Sun Trial remains the sole default scene.

In the [windowed Mac player](../../art/evidence/Practice/MacPlayer.json), Zeus entered Olympus, gained 40 XP and cast Chain Lightning with eleven AI. Pachamama started with three AI, reached high ground and retained 40 XP on the skip to 5:00. The map, pause and restart controls responded. Restart restored full HP and zero XP. The process exited normally with code 0 and no logged exceptions or errors. Unity printed thread-finalization notices at shutdown. The existing [project-wide sign-in](../../client/Divine%20Eclipse/Assets/PlayerAuthentication/PlayerAuthentication.cs) ran on startup. Local combat has no network dependency.

The [Git and metadata audit](../../art/evidence/Practice/Scope.json) found no changes in 628 protected champion files or 714 effects, icons and portraits relative to 5dd0f6c. The check found 1,455 distinct asset GUIDs and no missing metadata. The original design, economy, training assets, default scene list, telemetry registry, server and programs are untouched.

## Open issues and limits

- Device FPS, thermal behavior, memory and real touch input remain unmeasured. The PC and Mobile Editor profiles serve different checks.

- Each isolated Mac build reported two warnings about a missing Services project link and missing credentials for native symbol upload. The training test covers local behavior. Cloud delivery was outside this pass. The isolated populated probe also logged a Package Manager pipe error on shutdown after the complete samples and images were written.

- Review [low preparation HP and XP pace](../11-open-items.md) with human players. Additional ability tuning and presentation shapes are provisional. The local practice clock ends at defeat or 15 minutes. No competitive acceptance test is claimed.

- [Starting resources, Custodian selection and Neith’s class range](../11-open-items.md#art-integration-questions) retain their recorded status. Weapon length, hand grip and wrist motion remain for an art pass. Motion, collision and visibility checks cover sampled states.
