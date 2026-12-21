# Latency netcode for 150–200 ms players · December 21, 2026

Branch `net/latency`. Deployed to SFO3 on December 21, 2026. See the [deployment log](../agent-log.md).

## Context

Players far from the San Francisco host reported stiff play at 150–200 ms (observed: ping 177 ms, socket 166 ms, 60 FPS). Hosting stays where it is. The [earlier client work](2026-12-20-responsive-combat.md) already predicted local movement and sent compact snapshots. Five gaps remained.

- Attack animation, sound and effects waited for the server's `Start`, a full round trip plus up to two timers.
- Movement was reconciled against "the last ping worth" of input, sampled every two seconds.
- Other units glided toward the newest sample. A 20 Hz frame of a 30 Hz simulation carries one step, then two, so their speed looked uneven.
- The client named the newest step it had received as the moment it aimed, not the step it was drawing.
- Every frame build and every ping reply opened a SQLite transaction and saved each room. The combat loop woke every 33 ms against a 33.33 ms step, so each step ran up to 33 ms late and that delay swept back and forth every few seconds.

## Decision

The server keeps full authority. Combat numbers, auto-aim rules, the 30 Hz simulation, the 200 ms aim window, the economy, the ledger, settlement, wallets and MagicBlock are unchanged. Every addition is optional on the wire, so older clients keep playing.

### Stage 1 · Responsiveness

- **Movement.** `Input` carries a sequence number. The server returns the last one it applied and the steps simulated since (`you.ack`, `you.held`). The client replays exactly the movement the server has not simulated yet, bounded by the measured round trip plus 100 ms and by the existing 200 ms cap. `you.pace` carries roots, slows and haste.
- **Ability prediction is cosmetic.** On press the client plays the windup animation and charge trail, and at the end of the windup the cast sound and release effect. [CastPrediction](../../client/Divine%20Eclipse/Assets/Scripts/Arena/CastPrediction.cs) is an overlay. It never writes to the mirrored fighter: cooldowns, aim, facing, the active slot, release time and concealment still come only from the server. Impact, damage, healing, death, XP and rewards are never predicted.
- **Cast confirmation is its own channel.** A request carries an id `c`. The server answers in `you.castId` and `you.castState` with buffered, started or rejected. The server's own `Start` and `Release` for a predicted cast are absorbed, so nothing plays twice. Only `rejected`, or silence for the round trip plus twice the jitter plus the buffer plus 150 ms, rolls the animation back. A movement acknowledgment never does.
- **Cast buffer, 3 steps (100 ms).** A request that fails only because the cooldown, recovery or current action ends within three steps is held and starts on the first step it is allowed. Range, sight and line are checked on that step. Nothing starts early. A held attack now sends one request per swing instead of eight a second.
- **Interpolation.** Other units are drawn from step-stamped samples at a delay of 71–100 ms: the 67 ms gap between two samples plus the 95th percentile of frame lateness. Playback speed changes by at most 5%. A late frame is covered by at most 100 ms of extrapolation through the same movement rules.
- **Lag compensation inside 200 ms.** The client sends the step and fraction it was drawing and the unit the player picked. The server interpolates its history to that moment. The picked unit is a hint: it is used only when the cursor is within formation distance of that unit's position then, the unit was visible then and is now, and it is a rival in range with a clear line. Otherwise the cursor search runs as before. Rewinds that hit the 200 ms limit are counted.
- **Recovery.** The buffer and the hint change the simulation. Each room journals the values it started with and [recovery](../10-reconnection-and-failures.md) replays it with those. A room journaled before this change replays with the earlier rules.

### Stage 2 · Infrastructure

- **Read path.** Building a frame, checking the socket lease and polling room news take the match lock once and open no transaction. A ping reply is sent without the lock. Commands still run in a transaction and are journaled as before.
- **On-time steps.** The combat loop wakes on the fight's own clock, one millisecond behind each step. With several rooms the first sets the phase and the others keep a fixed offset to it. If one room fails, or no loop is running, sessions still wake within 100 ms.
- **Frames behind steps.** A frame leaves right behind two of every three steps, still 20 a second. The third is sent too when it answers that player's input or cast or carries an event.
- **Protocol 2** (`"net":2` in `Resume`). Frames are written straight to UTF-8 and carry only what changed for that viewer, by field group. Maximum health, level and armor durability are sent whenever they change. Identity is sent in whole frames and when a unit returns to view. Concealment is still decided per viewer. `shots` and `you.unlocked`, which Unity never read, are gone. The [API guide](../15-api-guide-for-unity.md#latency-features) has the format.
- **Client.** Frames are recognized by their first bytes and parsed once. Movement and cast commands are written without a JSON tree. The WebGL socket reads its queue by index. The statistics line is one retained label and shows **Network**, **Felt** and **Confirmed** apart.
- **Gateway.** Both relay legs disable Nagle's algorithm. Kestrel already does by default.

### Switches

Server, in the `Netcode` section: `InputAck`, `CastStatus`, `CastBufferSteps`, `TargetHint`, `Protocol2`, `StepAlignedPump`, `ReadPath`. Client, in `GameSettings`: `predictMovement`, `predictAbilities`, `adaptiveInterpolation`, `protocol2`. Each is independent and off means the earlier behavior. The server lists what it offers in `Welcome.net` and the client uses a feature only when both sides allow it, so a server switch needs no new build.

## Consequences

Measured at 50, 100, 150, 200 and 250 ms on one Mac, each steady, with jitter and with jitter plus loss. The [measurements](../playtest/latency/README.md) hold every table. At 200 ms with jitter:

| | Before | After | Target |
| --- | ---: | ---: | ---: |
| Network round trip, p50 | 201 ms | 203 ms | Unchanged, as expected |
| Press → windup animation | 272 ms | 17 ms | ≤ 33 ms, met |
| Own-position correction, p95 | 17.5 cm | 9.6 cm | < 20 cm, met |
| Press → server start, p50, steady | 243 ms | 213 ms | Bounded by the round trip |
| Bytes down per second, steady | 20,341 | 6,381 | — |

- **In a real WebGL build** at a simulated 177 and 200 ms the screen showed 60 FPS and 17 ms from press to windup. The server confirmed the same casts after 204 and 227 ms. All 49 casts that were shown early were accepted.
- **Keyboard aim works with prediction.** A quick Q, E or R from the [laptop targeting change](2026-12-21-keyboard-aim.md) is shown at once and names the rival it picked, which the server then validates. A held key is shown toward the cursor and names nobody.
- **Two targets are missed under packet loss.** A lost packet stalls a TCP stream for 200 ms or more. Own-position correction p95 passes 20 cm from 150 ms up, and the worst movement response passes 33 ms from 100 ms up because prediction still pauses when no frame has arrived for 200 ms.
- **At 250 ms the correction stays at 25 cm** because the 200 ms replay cap applies.
- **Server CPU did not fall.** One room used 6.8% of a core before and 9.1% after in the steady rows. The bench also landed more casts after the change, so the cause is not isolated. A pass over the fight averages 0.7 ms and a frame takes 0.09 ms to build.
- An attack at 200 ms or more is still rewound by at most 200 ms, so a player there must lead a fast target slightly. Rewinds that hit the limit are counted.

## Not done, and why

- **The 200 ms movement replay cap stays.** It is an approved parameter. The simulator shows the own-position correction p95 at 250 ms falling from 24.9 cm to 12.5 cm with a 300 ms cap. Raising it needs team consent and a look at how far a predicted player may run ahead.
- **`permessage-deflate` stays off.** Offline, 90 protocol 2 frames of a duel shrink from 335 to 41 bytes each with a shared window. A frame already fits in one packet, so compression would save bandwidth and add memory and processor time per player without lowering delay.
- **The WebGL socket does not close on a backlog.** The plan was to reconnect when a hidden tab had queued about six seconds of frames. A phone wallet handoff hides the tab for that long, and a forced reconnect there could not be tested on a device.
- **Frame parsing still allocates.** `JsonUtility` creates the frame and its changed rows. The merge adds nothing to that, and the commands no longer build a tree, but a garbage-free parser was not written.

## Not verified

Physical Android and iPhone, real routes from Lima or Tokyo, loss in the WebGL player, and managed garbage per frame.

## Source

Player reports, the [global latency proposal](../global-latency-proposal.md) and the approved request to improve latency in software only. See [architecture](../08-architecture.md#multiplayer-synchronization), the [API guide](../15-api-guide-for-unity.md#5-playing-over-the-websocket) and [client states](../17-client-states-and-screens.md).
