# Art QA report

[Champions](#character-budgets) · [Motion](#motion-review) · [Releases](#extended-roster) · [Arena](#arena) · [Lighting](#lighting) · [Event previews](#event-previews) · [Rendering](#editor-rendering) · [Particles](#effect-budgets) · [Regression](#import-and-regression) · [Limits](#open-issues-and-limits)

Recorded December 16, 2026 on Apple Silicon with Blender 5.2.2 LTS, Unity 6000.7.0f1 and URP 17.7.0. Arena captures and frame measurements used the Mobile quality tier. [Pipeline](pipeline.md) · [asset paths](asset-manifest.md) · [production log](PROGRESS.md).

All 16 Humanoid prefabs loaded in Arena_MVP. The [batch review](../../art/evidence/ImportReview.json) played 160 states and verified 48 releases on the twelve additions. [Unity lineup](../../art/renders/Roster/UnityArena.png) · [Arena overview](../../art/renders/Arena/Isometric.png) · [Four events](../../art/renders/Arena/Events/Weather.png). Device frame rates remain unmeasured.

## Character budgets

![The sixteen champions at their spawn points in Arena_MVP](../../art/renders/Roster/UnityArena.png)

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

Neith’s [draw](../../art/renders/Neith/Unity/BasicAttackDraw.png) and [release](../../art/renders/Neith/Unity/BasicAttackReleased.png) use an animated bowstring. The [Poseidon thrust](../../art/renders/Poseidon/Motion/BasicAttack.png) and [Susanoo sweep](../../art/renders/Susanoo/Motion/BasicAttack.png) are contact attacks. The [protected file check](../../art/evidence/Scope.json) covers original model sources, Unity assets, effects, icon sets and review images.

## Arena

![Four regional approaches and the central sanctuary beneath the eclipse](../../art/renders/Arena/Isometric.png)

[Unity measurement](../../art/evidence/Arena.json) · 120.000 × 120.000 m · 74 kit parts · 557 instances · 278,604 environment triangles. The scene contains 4 regional altars, 4 regional sanctuaries, 1 central sanctuary, 1 central relic and 8 gates. Four MVP prefabs instantiated.

[TopDown](../../art/renders/Arena/TopDown.png) · [Isometric](../../art/renders/Arena/Isometric.png) · [Gameplay](../../art/renders/Arena/Gameplay.png) · [Greek](../../art/renders/Arena/Greek.png) · [Japanese](../../art/renders/Arena/Japanese.png) · [Inca](../../art/renders/Arena/Inca.png) · [Egyptian](../../art/renders/Arena/Egyptian.png)

See [all overhead, oblique and close views](asset-manifest.md#regional-dressing) and the [map checklist and positions](asset-manifest.md#map-checklist).

A 0.5 m flood fill uses floor raycasts and a capsule to test structure approaches, access points and spawns from the center. This physics test is independent of pathfinding.

| Configuration | Reachable cells | Missing floor cells | Routes |
| --- | --- | --- | --- |
| [open](../../art/renders/Arena/PathsOpen.png) | 41,744 | 0 | 44 |
| [landslides](../../art/renders/Arena/PathsBlocked.png) | 41,576 | 0 | 44 |

### Navigation and sightlines

Unity AI Navigation 2.0.17. DE_Eclipse_Arena uses the Humanoid profile with 0.5 m radius, 2 m height and 0.75 m climb. Its NavMeshSurface collects child colliders at 0.125 m per voxel in tiles of 128 voxels. Two stationary box obstacles carve the terraces. No movement agents or links are needed for the art pass.

Each of four spawns reached the other three and every designated objective and route sample. Tested 220 paths per state in Play Mode. The nearest walkable point must be within 0.24 m horizontally. [Open](../../art/evidence/NavMeshOpen.json) had 2,257 navigation triangles. [Blocked](../../art/evidence/NavMeshClosed.json) had 2,265. 8 routes lengthened by more than 0.1 m. The longest detour added 12.72 m. Reopening restored both terrace centers.

[Visibility](../../art/evidence/Sightlines.json) compares 256 px white silhouettes before and after restoring surrounding geometry as black occluders. View angle matches gameplay. Lowest retained area across 19 active pickups, markers and relics was 99.99%. Moving a Gold pickup along its lane and reducing a tree restored the Japanese sightlines. This measures static geometry at rest.

The four spawns sit 5.98 m from center at 90° intervals. Each state contains exactly 55 complete paths from each spawn, including both Gold positions per region. The [restored path report](../../art/evidence/NavMeshReopened.json) matches the original open report, including lengths and corner counts.

The least visible of the five [capture indicators](../../art/evidence/CaptureSightlines.json) retained 99.00% of its projected area after reducing and lowering the floating part of the relic. The relic pivot stayed fixed.

### Lighting

The [reloaded bake](../../art/evidence/Lighting.json) uses one real-time directional light, 9 baked point lights, 902 light probes and a 128 px reflection probe. 351 static surfaces map to 4 non-directional lightmaps. 206 mesh renderers and the four champion skins use blended probes. See [lighting paths](asset-manifest.md#baked-lighting) and the [eclipse sky](../../art/renders/Arena/EclipseSky.png).

Each reading samples upward incident RGB at 1.6 m above the center or regional altar. The last column measures mean absolute 8-bit RGB change with that volume toggled. The camera samples each grade at its ground focus.

| Profile | Temperature | Tint | Probe RGB | Mean change / 255 |
| --- | --- | --- | --- | --- |
| [Eclipse](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Eclipse_Dawn.asset) | 0 | 0 | 0.414, 0.353, 0.886 | 3.02 |
| [Greek](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Greek_Dawn.asset) | -12 | -3 | 0.212, 0.390, 0.702 | 6.20 |
| [Japanese](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Japanese_Dawn.asset) | 5 | 10 | 0.568, 0.203, 0.319 | 1.28 |
| [Inca](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Inca_Dawn.asset) | -6 | -10 | 0.180, 0.542, 0.450 | 2.68 |
| [Egyptian](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Egyptian_Dawn.asset) | 15 | 1 | 0.593, 0.298, 0.197 | 3.08 |

## Event previews

The [preview window](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaPreview.cs) drove [47 captures](../../art/evidence/EventPreviews.json) in the Mobile profile of the Mac Editor. CaptureMobile exercised the same controls on a temporary scene load outside Play Mode. The NavMesh closure tests ran in Play Mode. The visuals have no event schedule, damage, chance or scoring logic.

### Regional events

All four received a five-second warning. Lightning uses a one-second sample for art review. The other durations match [the event table](../05-map-and-eclipse.md#advanced-environmental-mechanics). The caller controls each transition. Only the two Inca obstacles were active during a collapse. [Four-state comparison](../../art/renders/Arena/Events/Weather.png) · [Regional coverage](../../art/renders/Arena/Events/Landmarks.png).

Motion change compares two samples while the effect plays. Stop change compares the final frame with the clear region. Both are mean absolute differences per RGB channel on a 0–255 scale.

| Region | Effect | Zones | Play input (s) | Telegraph | Active | Next | Coverage | Clear | Motion change | Stop change |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Greek | Lightning | 4 | 1 | [Warning](../../art/renders/Arena/Events/Greek_Warning.png) | [Play](../../art/renders/Arena/Events/Greek_Play.png) | [Motion](../../art/renders/Arena/Events/Greek_Motion.png) | [Coverage](../../art/renders/Arena/Events/Greek_Coverage.png) | [Stop](../../art/renders/Arena/Events/Greek_Stop.png) | 0.81 | 0.00 |
| Japanese | Fog | 4 | 20 | [Warning](../../art/renders/Arena/Events/Japanese_Warning.png) | [Play](../../art/renders/Arena/Events/Japanese_Play.png) | [Motion](../../art/renders/Arena/Events/Japanese_Motion.png) | [Coverage](../../art/renders/Arena/Events/Japanese_Coverage.png) | [Stop](../../art/renders/Arena/Events/Japanese_Stop.png) | 1.65 | 0.00 |
| Inca | Landslide | 2 | 15 | [Warning](../../art/renders/Arena/Events/Inca_Warning.png) | [Play](../../art/renders/Arena/Events/Inca_Play.png) | [Motion](../../art/renders/Arena/Events/Inca_Motion.png) | [Coverage](../../art/renders/Arena/Events/Inca_Coverage.png) | [Stop](../../art/renders/Arena/Events/Inca_Stop.png) | 1.23 | 0.00 |
| Egyptian | Sandstorm | 4 | 20 | [Warning](../../art/renders/Arena/Events/Egyptian_Warning.png) | [Play](../../art/renders/Arena/Events/Egyptian_Play.png) | [Motion](../../art/renders/Arena/Events/Egyptian_Motion.png) | [Coverage](../../art/renders/Arena/Events/Egyptian_Coverage.png) | [Stop](../../art/renders/Arena/Events/Egyptian_Stop.png) | 5.42 | 0.00 |

### Eclipse boundary

Each 1,536 px overhead image measures the brightest added radial band against the same view without the boundary. Interior change excludes the 0.85 m nearest the band. To isolate tint strength, a separate test held the radius at 25 m and measured mean RGB from 28 to 53 m for each tier. The exterior darkens at every step. [Six radii](../../art/renders/Arena/Events/Radii.png) · [Edge views](../../art/renders/Arena/Events/Edge.png).

| Requested m | Tier | Peak m | Error m | m/px | Interior change | Exterior at 25 m | Overhead | Isometric |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 85 | 0 | 85.076 | 0.076 | 0.1212 | 0.002 | 103.93 | [Top](../../art/renders/Arena/Events/Radius_85m.png) | [Edge](../../art/renders/Arena/Events/Edge_85m.png) |
| 55 | 1 | 55.049 | 0.049 | 0.0784 | 0.004 | 99.06 | [Top](../../art/renders/Arena/Events/Radius_55m.png) | [Edge](../../art/renders/Arena/Events/Edge_55m.png) |
| 40 | 2 | 39.979 | 0.021 | 0.0570 | 0.006 | 93.69 | [Top](../../art/renders/Arena/Events/Radius_40m.png) | [Edge](../../art/renders/Arena/Events/Edge_40m.png) |
| 25 | 3 | 25.022 | 0.022 | 0.0356 | 0.009 | 87.69 | [Top](../../art/renders/Arena/Events/Radius_25m.png) | [Edge](../../art/renders/Arena/Events/Edge_25m.png) |
| 12 | 4 | 11.959 | 0.041 | 0.0171 | 0.003 | 80.80 | [Top](../../art/renders/Arena/Events/Radius_12m.png) | [Edge](../../art/renders/Arena/Events/Edge_12m.png) |
| 3 | 5 | 2.960 | 0.040 | 0.0076 | 0.032 | 72.73 | [Top](../../art/renders/Arena/Events/Radius_3m.png) | [Edge](../../art/renders/Arena/Events/Edge_3m.png) |

### Capture areas

Each [dial](../../art/renders/Arena/Events/Dials.png) has nine walkable samples, one at its center and eight at 76% of its displayed radius. The visual radius follows the dais. The [relic](../07-economy.md#the-final-eclipse-and-pot-closure) represents a 20-second capture. The four [Altar of Faith](../07-economy.md#divine-contracts) displays accept the same normalized fill input. Only the caller determines eligibility, elapsed time and ownership. Resetting fill preserved the given owner. Restoring the neutral color then reproduced the initial frame.

| Region | Visual m | Walkable | Swatch | Empty | Half | Full | Reset change |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Greek | 1.93 | 9 | 1 | [0%](../../art/renders/Arena/Events/Greek_Claim_000.png) | [50%](../../art/renders/Arena/Events/Greek_Claim_050.png) | [100%](../../art/renders/Arena/Events/Greek_Claim_100.png) | 0.00 |
| Japanese | 1.93 | 9 | 2 | [0%](../../art/renders/Arena/Events/Japanese_Claim_000.png) | [50%](../../art/renders/Arena/Events/Japanese_Claim_050.png) | [100%](../../art/renders/Arena/Events/Japanese_Claim_100.png) | 0.00 |
| Inca | 1.93 | 9 | 3 | [0%](../../art/renders/Arena/Events/Inca_Claim_000.png) | [50%](../../art/renders/Arena/Events/Inca_Claim_050.png) | [100%](../../art/renders/Arena/Events/Inca_Claim_100.png) | 0.00 |
| Egyptian | 1.93 | 9 | 0 | [0%](../../art/renders/Arena/Events/Egyptian_Claim_000.png) | [50%](../../art/renders/Arena/Events/Egyptian_Claim_050.png) | [100%](../../art/renders/Arena/Events/Egyptian_Claim_100.png) | 0.00 |
| Eclipse | 2.68 | 9 | 2 | [0%](../../art/renders/Arena/Events/Eclipse_Claim_000.png) | [50%](../../art/renders/Arena/Events/Eclipse_Claim_050.png) | [100%](../../art/renders/Arena/Events/Eclipse_Claim_100.png) | 0.00 |

## Editor rendering

At gameplay zoom, the ten sampled views took **143–192 draw calls**. The whole-map review took 590. The [scene inventory](../../art/evidence/Placements.json) has 324,802 active mesh triangles at rest. That includes 278,604 triangles for the environment, 46,188 for four champions and 10 for five capture indicators. All enabled and disabled geometry totals 337,466 triangles. Submitted triangles below vary with culling and render passes.

Unity 6000.7.0f1 on Apple M5 Pro with Metal, Mobile_RPAsset, render scale 0.8, one 1920 × 1080 camera target and SRP Batcher enabled. The [Editor sampler](../../client/Divine%20Eclipse/Assets/Editor/Art/FrameReview.cs) skipped 8 warm-up frames and recorded 16 frames per view. Each cell gives the peak for that counter. Event views include a boundary at 40 m. The final view at play scale includes a half-filled relic and the 3 m boundary.

Batch columns use the Render profiler category. SRP draws count calls handled by the SRP Batcher. Flushes count occurrences of the SRPBatcher.Flush marker. S / D / I gives static, dynamic and instanced batches separately. The editor reported zeros for those three counters. 535 renderers carry the static batching flag. The Batches Count counter in this Editor belongs to UI Toolkit. It cannot measure scene batches.

| View | Draws before | Draws now | Triangles | SRP draws | Flushes | S / D / I | SetPass before | SetPass now |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Center | 291 | 191 | 172,541 | 187 | 6 | 0 / 0 / 0 | 8 | 10 |
| Greek altar | 264 | 161 | 129,085 | 157 | 8 | 0 / 0 / 0 | 8 | 12 |
| Japanese altar | 280 | 172 | 137,951 | 168 | 8 | 0 / 0 / 0 | 8 | 12 |
| Inca altar | 254 | 153 | 104,231 | 149 | 8 | 0 / 0 / 0 | 8 | 12 |
| Egyptian altar | 256 | 156 | 109,613 | 152 | 8 | 0 / 0 / 0 | 8 | 12 |
| Greek event and boundary | 244 | 146 | 90,075 | 135 | 8 | 0 / 0 / 0 | 15 | 19 |
| Japanese event and boundary | 264 | 163 | 126,295 | 152 | 8 | 0 / 0 / 0 | 11 | 15 |
| Inca event and boundary | 241 | 146 | 81,853 | 138 | 8 | 0 / 0 / 0 | 11 | 15 |
| Egyptian event and boundary | 242 | 143 | 81,911 | 134 | 8 | 0 / 0 / 0 | 11 | 15 |
| Final relic and boundary | 292 | 192 | 172,543 | 186 | 5 | 0 / 0 / 0 | 9 | 11 |
| Whole map | 965 | 590 | 326,485 | 585 | 11 | 0 / 0 / 0 | 12 | 16 |

Combining the stone and inlay finish on 50 modules brought the [original](../../art/evidence/BeforeAtlas.json) 241–292 gameplay draws down to the [current counts](../../art/evidence/EditorFrames.json). SetPass calls increased. Across [87 camera pairs](../../art/evidence/MaterialComparison.json) the mean absolute RGB difference averaged 0.94/255 per view and reached 1.59/255 in the most changed view. These samples do not establish mobile FPS.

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

A [fresh batch import](../../art/evidence/CleanImport.json) of 65998f7 started without a Library folder. Unity rebuilt the asset database in 48.642 s, returned code 0 and reported zero asset import errors and zero art warnings. Its [integration report](../../art/evidence/ImportReview.json) and open path report matched the working Editor byte for byte. The clean copy emitted two existing compiler warnings in PlayerAuthentication. The import record lists the licensing refresh and unsupported built-in shader notices.

The test opened both scenes with no missing scripts. It checked 74 modules, 167 materials, 7 custom shaders, 16 portraits, 64 icons and 64 effects with 423 Particle Systems. It loaded and exercised each prefab in a temporary copy of the arena. The saved scene retains the four original models.

The [SunTrial Play Mode run](../../art/evidence/TrainingRegression.json) covered 11 observations. The UI pause held movement and the clock for 18 frames. Start, movement, pickup, delivery, restart, timeout and retry passed. The existing best time was unchanged.

| Mac arm64 player | Scene list | Result | Seconds | Bytes | Errors | Warnings |
| --- | --- | --- | --- | --- | --- | --- |
| [SunTrial](../../art/evidence/MacBuild.json) | Default | Succeeded | 26.99 | 86,613,676 | 0 | 2 |
| [Arena_MVP](../../art/evidence/ArenaBuild.json) | Override | Succeeded | 21.15 | 125,782,180 | 0 | 2 |

The first arena-only build flagged [28 missing collision bake settings](../../art/evidence/CollisionReview.json). The importer now pre-bakes those triangle meshes. The repeat build packed all 77 environment FBXs, five arena shaders, baked maps, navigation and display scripts with no collision warning. The default build still ships only SunTrial. Neither player was distributed.

The [Git and metadata audit](../../art/evidence/Scope.json) compared 2,104 protected champion files and 879 effect and icon files with the MVP art baseline. No protected files changed. The audit found 1,053 unique Unity asset IDs and no missing metadata. The training scene, build list, gameplay, services code, server, programs and design tables remain unchanged. The sole dependency addition was AI Navigation 2.0.17.

## Open issues and limits

- Physical Android and iOS testing at 60 and 30 FPS is deferred by agreement. Profile concurrent casts, thermal behavior and memory on hardware before claiming those targets.

- Both Mac builds reported a Unity Services project-link warning and a native symbol upload warning. Training Play Mode also reported inactive Engine Diagnostics in the batch process. The regression covers local behavior. It does not verify Cloud or telemetry delivery.

- [Starting resources, Guardian selection and Neith’s class range](../11-open-items.md#art-integration-questions) retain their documented status. Presentation radii, inferred ability shapes and visual timing are configurable previews. Game code must supply transitions and progress.

- Motion checks sampled rendered frames and selected surface pairs. They cannot guarantee every possible transition or camera angle. No unresolved art defect was observed in the tested states.
