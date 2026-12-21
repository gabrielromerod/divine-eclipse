# Divine Eclipse global latency proposal

December 20, 2026 · WebGL, simulated and Phantom Devnet play

**Keep San Francisco for the demo. Measure Santiago and Tokyo before buying regional capacity.** Pick the match host using measurements from the actual players before anyone pays. Keep a single authoritative host for the life of each room.

## What the numbers mean

Cristian reported 185 ms in Divine Eclipse and 75–90 ms in other games. That is a difference of 95–110 ms. We do not know his actual route, the other games' host cities, his frame rate or how each game averages samples. His reported 185 ms cannot be attributed entirely to geographic distance.

- [Fortnite](https://www.epicgames.com/help/c-37371353/a22355516?lang=en-US) can assign different servers across matches. [Age of Empires](https://support.ageofempires.com/hc/en-us/articles/360049026631-How-do-I-read-the-Connection-Quality-indicator-and-what-does-it-mean) shows expected ping by region. Divine Eclipse currently has one match destination, SFO3.
- The simulated room overlapping the report ran from 22:49:34 to 22:53:14 UTC with one human and three bots. The 218 one-second intervals in its journal advanced 29–31 simulation steps each. That rules out sustained simulation slowdown in this room. It does not rule out short stalls, frame drops or a slow network route.
- A separate 602-frame headless test from the Mac to SFO3 measured median application round trip 25.4 ms, p95 45.0 ms, 20.0 snapshots/s and a worst gap of 158.1 ms. Those measurements belong to that Mac and route. They cannot predict a Peruvian or Japanese player's experience.
- [Unity ping](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/LiveFeed.cs) measures the time from sending an Ack to reading its reply in the game loop. [Socket](../client/Divine%20Eclipse/Assets/Plugins/WebGL/JourneyWebSocket.jslib) measures send to browser message callback for the same probe. Both include the gateway, [server command handling](../server/src/Divine.Api/Realtime/MatchSession.cs) and browser scheduling. The difference approximates Unity queue and processing delay. Neither isolates raw internet transit. Jitter is a smoothed change in intervals between snapshots as processed by Unity. It includes frame pacing. The 20 Hz snapshot interval does not impose a fixed 50 ms delay on Ack replies.

## Changes in this client

1. Move, face and start running locally on input. Preserve attack facing during a cast and let the server resolve hits.
2. Replay the last measured round trip of actual movement, capped at 200 ms. Preserve turns and stops instead of extrapolating one direction across the entire interval. Ignore corrections under 2.5 cm and converge faster on larger errors. Snap on large discontinuities.
3. Blend moving heroes back to running after release. Keep the original release events, cooldowns and damage timing.
4. Smooth the camera separately with a 65 ms smoothing parameter. Reset it on a focus change or large jump.
5. During WebGL matches, reduce URP render scale by 0.1 per level and shadow distance by 15% of the initial setting per level. Two consecutive one-second windows below 86% of the selected 30 or 60 FPS target lower quality. Ten windows at or above 96% recover one level. The Web preset goes from 0.8 to 0.7 to 0.6. At the lowest tier the rendered 3D pixel count is about 44% lower than at 0.8. This is a pixel budget, not a measured FPS gain. Restore settings on exit.

These changes reduce perceived input delay. They cannot shorten a physical network path. No combat speed, ticket, wallet, settlement or server tick change is required.

## Retest with Cristian

Hard-refresh [Play](https://64.23.177.184/play/). Use Play online, Simulated, Normal and Find a match. Avoid bot fill for the four-client test. Use the same champion, browser, quality preset and network for comparisons. Keep the tab in front.

1. Record FPS, Ping, Socket and Jitter for 60 seconds standing still, then 60 seconds of quick reversals, diagonal turns and stop-start attacks. Sample every two seconds. Record country, ISP, Wi-Fi or cable and device type with consent. Do not collect wallet names or IP addresses.
2. Repeat on a different connection if available. A large change in Socket on the same computer points to routing or last-mile congestion. A large Ping minus Socket gap or low FPS points to client scheduling. If both rise together, compare against server processing and gateway timing before drawing conclusions.
3. Repeat with players in Lima and Tokyo during two peak periods. Compare median and p95 per player. Report local response time from input to the first visible turn separately from confirmation of damage. Use a high-frame-rate camera or timestamped capture to verify visible response. A headless connection cannot test animation.

| Observation | Next check |
| --- | --- |
| Socket near 185 ms with steady FPS | Compare ISPs and regional probes. Test a nearer host first. |
| Socket near 80 ms and Ping near 185 ms | Profile browser long tasks, Unity frame times and packet backlog. |
| All clients spike together | Measure host CPU, GC pauses, director lock waits, database writes and WebSocket send queue times. |
| Ping steady but turns still feel stiff | Inspect animation blend, surface collision correction and camera frame by frame. |

## Region strategy

Approximate great-circle distances between city centers give a planning baseline. At roughly [5 microseconds per kilometre each way in optical fiber](https://www-file.huawei.com/-/media/CORPORATE/PDF/white%20paper/huawei_optical_network_low_Latency_solution_white_paper_en.pdf#page=12), 7,280 km between Lima and San Francisco means about 73 ms for an ideal round trip. Tokyo to San Francisco is about 8,272 km or 83 ms. Lima to Santiago is about 2,466 km or 25 ms. Actual cables, peering, access networks and processing add delay. These estimates are not measured pings or promises.

| Group | Probe first | Decision |
| --- | --- | --- |
| Players in Peru | Santiago, São Paulo, Los Angeles and SFO3 | Compare actual ISP routes. Test a Lima provider if Santiago traffic detours. |
| Players in Japan | Tokyo, Osaka, Los Angeles and SFO3 | Favor a measured Japanese location for local groups. |
| Peru and Japan in the same party | SFO3 and Los Angeles alongside the local candidates | Minimize the slowest player's p95. Break ties using median latency across the party. |
| Other regions | Start with the most common player locations | Add capacity only where traffic and measured benefit justify it. |

[DigitalOcean's region list](https://docs.digitalocean.com/platform/regional-availability/) does not offer Santiago or Tokyo Droplets. [Google Cloud's region list](https://docs.cloud.google.com/compute/docs/regions-zones) includes Santiago, Tokyo, Osaka, São Paulo and Los Angeles. These are candidates for a temporary trial. No new infrastructure has been purchased. A CDN can help the WebGL download. A relay that forwards every input back to SFO3 still has to traverse that route.

## Implementation order and proposed acceptance criteria

| Work | Engineering estimate | Exit check |
| --- | --- | --- |
| Measure | 4–8 hours | Deploy isolated, rate-limited WSS echo probes without wallet keys or match data. Use identical TLS and gateway settings. Warm each connection, then collect at least 30 samples per region, counting timeouts. Repeat from two networks per country. |
| Simulated regional pilot | 1–2 days | Use one shared queue and assign the entire room to one host before funding. Pin reconnects and results to the same host. Target local median under 100 ms and p95 under 140 ms. Require at least 30 ms median improvement over SFO3 on intended routes to justify another region. |
| Cross-region groups | 1–2 days | Prefer rooms below 120 ms for every player. Relax the ceiling to 160 ms after 15 seconds. Show expected latency and ask before accepting a slower match. Offer local bot fill instead. Never split a party or mix funding modes. |
| Devnet rollout | 2–4 days plus independent review | Keep one owner of custody, routing, match IDs and settlement. Use signed room assignments and a single writer for a room. Never clone a writable SQLite ledger or distribute treasury keys to probes. Verify authentication, ticket confirmation, reconnect, restart, refunds and exactly-once payouts before enabling regional funded play. |

Estimates assume one engineer and access to test hosts. Compare hourly compute, public IP, outbound traffic and operating costs against the measured improvement before approval. Price the pilot separately from an always-on deployment. No additional monthly spend is approved here.

Use [PlayFab's regional QoS guidance](https://learn.microsoft.com/en-us/xbox/playfab/multiplayer/servers/using-qos-beacons-to-measure-player-latency-to-azure) and [GameLift latency policies](https://docs.aws.amazon.com/gameliftservers/latest/developerguide/queues-design-latency.html) as design references. Use browser-compatible WebSockets for these tests. Keep probes separate from the funded flow. A player-provided latency estimate may guide placement but never authorizes gameplay, eligibility or payment.

**Rollback.** Disable a failing region for new rooms and drain existing matches. Never move a paid room to another server on an unverified snapshot. Keep the current server as the fallback for new matches. If the WebGL update regresses, restore the previous static build without restarting the API.

## Deployment verification

The WebGL build used Unity 6000.7.0f1. It completed with zero errors and eight warnings. The live compressed WASM matched SHA-256 `00da621796dbfaa78c184c35003be7693efd51726ae85834db7508692ff272ce`. The deployed framework includes the WebSocket timer. Node checks injected 75, 90, 185 and 230 ms responses followed by a 25 ms read delay. The socket timer excluded that delay and left snapshots intact.

All 146 Unity Edit Mode tests passed, including reversal at 185 ms, correction convergence and 30/60 FPS graphics recovery. Simulated and signed Devnet authentication and profile reads passed against SFO3. The browser extension, a fresh paid Devnet match and regional RTT improvements have not been verified in this run.

Three local simulated clients joined the shared queue after deployment. The queue timed out without a fourth player and the clients withdrew. Cristian’s new FPS and latency are unmeasured.

## Software update · December 21, 2026

The [latency netcode](decisions/2026-12-21-latency-netcode.md) hides more of the round trip without moving the host. It adds local ability animation, exact movement replay, step-timed interpolation and frames sent right behind each step. The [measurements](playtest/latency/README.md) separate network time from what the player feels. A region closer to the player is still the only way to lower the round trip itself. The December 21 SFO3 deployment includes the new client and server. A retest with Cristian is pending.
