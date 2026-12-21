# Latency measurements · December 21, 2026

Branch `net/latency`. The [decision](../../decisions/2026-12-21-latency-netcode.md) explains each change. Every cell reads **before → Stage 1 → Stage 2**.

Two harnesses and one browser session ran on one Mac. None used a real long-distance route.

- **End to end.** [latency-bench.mjs](../../../server/tools/online/latency-bench.mjs) plays against the real Release API through a [loopback link shaper](../../../server/tools/online/lag.mjs), 25 seconds per row. Data: [before](before.csv), [Stage 1](stage1.csv), [Stage 2](stage2.csv).
- **Client.** The Unity [LinkSimulator](../../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/LinkSimulator.cs) drives the client's own prediction and interpolation code on a virtual clock at 60 FPS. Each row is the mean of three seeds of 36 seconds. Data: [unity-simulated.csv](unity-simulated.csv).

*Jitter* is ±15% of the delay. *Loss* adds 2% packet loss, which over TCP is a stall that holds back everything behind it.

## Network latency

Software did not change this.

| Set RTT | Ack p50, steady (ms) | Ack p95, jitter (ms) |
| ---: | ---: | ---: |
| 50 | 51 → 51 → 51 | 56 → 57 → 56 |
| 100 | 101 → 101 → 101 | 112 → 113 → 110 |
| 150 | 151 → 152 → 151 | 165 → 167 → 166 |
| 200 | 201 → 202 → 201 | 217 → 226 → 219 |
| 250 | 251 → 251 → 251 | 273 → 277 → 271 |

## Perceived responsiveness

Client simulator, with jitter. Movement response was already one frame (16.7 ms) before this work and still is.

| Set RTT | Press → windup animation (ms) | Own-position correction p95 (cm) | Enemy speed variation | Enemy view age (ms) | Late frames, Stage 2 |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 50 | 118 → 17 → 17 | 13.5 → 11.2 → 9.6 | 0.45 → 0.02 → 0.01 | 70 → 92 → 62 | 0.0% |
| 100 | 159 → 17 → 17 | 14.0 → 11.0 → 11.8 | 0.39 → 0.02 → 0.01 | 91 → 121 → 96 | 0.0% |
| 150 | 224 → 17 → 17 | 17.1 → 11.8 → 11.3 | 0.46 → 0.02 → 0.01 | 117 → 140 → 128 | 0.2% |
| 200 | 272 → 17 → 17 | 17.5 → 15.9 → 9.6 | 0.52 → 0.02 → 0.01 | 143 → 162 → 146 | 0.2% |
| 250 | 307 → 17 → 17 | 31.6 → 31.6 → 24.9 | 0.52 → 0.02 → 0.01 | 169 → 188 → 176 | 0.1% |

Enemy speed variation is the standard deviation of a steadily walking unit's drawn speed over its mean. Zero is perfectly even.

With loss the picture is worse and two targets are missed.

| Set RTT | Movement response, worst (ms) | Press → windup (ms) | Correction p95 (cm) | Late frames, Stage 2 |
| ---: | ---: | ---: | ---: | ---: |
| 50 | 44 → 44 → 33 | 118 → 17 → 17 | 22.6 → 16.9 → 14.2 | 5.5% |
| 100 | 33 → 33 → 50 | 159 → 17 → 17 | 21.9 → 16.3 → 17.8 | 5.7% |
| 150 | 44 → 44 → 61 | 224 → 17 → 17 | 26.0 → 24.0 → 21.4 | 7.2% |
| 200 | 89 → 89 → 83 | 272 → 17 → 17 | 29.6 → 30.2 → 27.2 | 9.1% |
| 250 | 144 → 144 → 133 | 307 → 17 → 17 | 44.4 → 45.2 → 45.9 | 10.6% |

## Authoritative confirmation

End to end, steady. The round trip bounds this. Stage 2 removes server waiting only.

| Set RTT | Input → server movement p50 (ms) | Press → server start p50 (ms) |
| ---: | ---: | ---: |
| 50 | 108 → 104 → 87 | 99 → 96 → 67 |
| 100 | 158 → 151 → 136 | 146 → 145 → 117 |
| 150 | 207 → 209 → 180 | 193 → 193 → 173 |
| 200 | 247 → 247 → 218 | 243 → 248 → 213 |
| 250 | 310 → 306 → 276 | 295 → 295 → 266 |

These medians come from 17 movements and 3 to 14 casts per row. Differences under about 10 ms are noise.

## WebGL player

A release WebGL build of this branch, played with scripted keys in the desktop app's built-in Chromium at 1280×720 through the same link shaper with 15% jitter. After only: no WebGL build of the earlier code was measured the same way.

| Measure | 177 ms | 200 ms |
| --- | ---: | ---: |
| Network shown on screen (ms) | 166–201 | 200–217 |
| Felt, press → windup shown (ms) | 17–25 | 17 |
| Press → server start p50, from the socket (ms) | 204 | 227 |
| Casts shown at once and then refused by the server | 0 of 22 | 0 of 27 |
| Game frame rate shown on screen | 60 | 60 |
| Browser frames over 17.5 ms | 1 of 5,529, 64 ms | 0 of 4,689 |
| Frame bytes per second | 7,218 | 7,585 |

- At 177 ms another 19 requests were refused. They had no target in range or were heals pressed during their cooldown, so nothing had been shown for them.
- At 177 ms one attack was not predicted because no target was in range when it was pressed. The server found one, and the player saw that attack a round trip later. The readout showed 180 ms Felt for it.
- At 200 ms the socket was closed by hand. The client resumed by itself and had a whole frame 1.2 seconds after the cut.
- Browser frames were timed with `requestAnimationFrame` on a 120 Hz display. They show stalls of the page, not the garbage Unity allocates per frame, which was not measured.

### Keyboard aim at 200 ms

Zeus, Chain Lightning on Q, with the pointer parked away from every rival.

| Press | Casts | Sent to the server | Accepted |
| --- | ---: | --- | ---: |
| Quick tap, 80 ms | 4 | Nearest rival, by position and target | 4 |
| Hold, 650 ms, rivals in range | 3 | Cursor point, no target | 3 |

After merging `main`, a second build repeated this with Q and the 2 key: three taps went to the nearest rival, three holds went to the cursor, and the server accepted all six.

## Cost

| Measure, steady rows | Before | Stage 1 | Stage 2 |
| --- | ---: | ---: | ---: |
| Bytes down per second | 20,232 | 21,269 | 7,046 |
| Frames per second | 20.0 | 20.0 | 20.9 |
| API process CPU, one room (% of one core) | 6.8 | 8.5 | 9.1 |
