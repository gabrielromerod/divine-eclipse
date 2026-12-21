# 15 · API guide for the Unity team

Use this guide for the current prototype. The [Live adapter](17-client-states-and-screens.md#switch-to-livebackend) wraps the [HTTP and WebSocket clients](../client/Divine%20Eclipse/Assets/Scripts/Net). Unity defaults to the offline simulation. The [target catalog](13-system-map-and-endpoints.md) also describes future integrations.

## 1. Start the server

1. Install the .NET 10 SDK.
2. If `server/.env` does not exist, copy [the example](../server/.env.example) there. For same-machine tests set `DIVINE_HOST=127.0.0.1`. It sets `DIVINE_HOST`, `DIVINE_PORT` (5199), `OperatorKey` and `BotFillSeconds`.
3. From `server/` run `dotnet run --project src/Divine.Api --no-launch-profile`.
4. Use `http://127.0.0.1:5199` on the same computer or through Android USB port reversal. Use HTTPS and WSS on other machines. Keep operator endpoints private.

Open [Menu](../client/Divine%20Eclipse/Assets/Scenes/Menu.unity) and press **Play**. Choose **Play online**, check the address, connect and choose **Simulated** for a local server. On first use set a nickname, country and portrait and complete training. In Wallet select **Get 20.00 test USDC**, choose a stake, then **Play now with bots** for a bot match. The default server uses development signatures and a SQLite bank.

### Remote player gateway

For a demo, start with 2 vCPUs, 4 GB RAM and 30 GB persistent SSD. Keep SQLite on persistent storage. Review the [server measurements and limits](22-diagnosis.md#server-sizing) before selecting a larger plan. Extract the [release WebGL ZIP](../README.md#run-the-release-on-a-mac) first.

Keep the API bound to `127.0.0.1`. From the repository root with Node 24, run `node server/tools/online/gateway.mjs "client/Divine Eclipse/Build/Blitz/JourneyWeb"` to serve the compiled player, HTTP and WebSocket together at `http://127.0.0.1:8174`. Omit the build path for API access alone. The API port defaults to 5199. Override it with `DE_API_PORT`.

To open a temporary public test URL, run `node server/tools/online/tunnel.mjs "client/Divine Eclipse/Build/Blitz/JourneyWeb"` with [cloudflared installed](references/sdk-versions.md). This starts its own gateway on an ephemeral port. Share the printed HTTPS URL with testers. Web uses that origin. Native players enter the same URL. Ctrl+C ends the tunnel. Use a fresh address after a restart.

The [gateway](../server/tools/online/gateway.mjs) checks the assigned host and browser origin, limits bodies to 16 KiB and [lists the permitted player routes](../server/tools/online/routes.mjs). Never expose port 5199, the operator API, the test host or signing tools. A [Quick Tunnel](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/) is temporary and has no uptime guarantee. Use a disposable database and development identities for public simulated tests.

## 2. Sign in

Every call after sign-in sends `Authorization: Bearer <token>`. Send `mode` on challenge, verification and queue requests. `/config.modes` lists the choices. A session cannot switch modes. Simulated aliases use letters, digits, periods, underscores or hyphens and cannot be a Solana address or start with `bot-`.

```text
POST /auth/challenge   {"wallet":"renzo"}                       -> {"challenge":"..."}
POST /auth/verify      {"wallet":"renzo","challenge":"...",
                        "signature":"dev:renzo:<challenge>"}    -> {"token":"..."}
```

The `dev:` signature is the stand-in for a real wallet signature. For a server in Solana mode, follow the [Devnet wallet flow](17-wallet-and-solana-sdk.md#the-flow) instead.

### Signing in with a real Solana wallet

The [WebGL player](22-diagnosis.md#blitz-webgl-approvals) signed in and paid two [verified Devnet tickets](devnet-evidence.md#match-receipts). Start the server with the setting `Wallet=solana` and `Ledger=magicblock` after the [Devnet setup](../programs/README.md). This adds a second queue to the same endpoint. For `mode: "solana"` the server accepts only signed Devnet challenges.

- `wallet` is the wallet's public key in base58 (32 bytes, 43 or 44 characters).
- `challenge` is the exact text the server returned. Sign its UTF-8 bytes with the wallet's message signing (`signMessage` in the Solana Unity SDK), with no prefix and no added characters.
- `signature` is the 64-byte ed25519 result in base58.

In a Solana room check the `chain` fields against `GET /config`. Wait for an `offered` intent. [Validate](../client/Divine%20Eclipse/Assets/Scripts/Chain/TicketPayment.cs) the payer, treasury, mint, program, seat, token accounts, amount, expiry, match and server signature before asking Phantom to sign that deposit. Submit the base58 player signature to `payment-confirm`. The server reconstructs and broadcasts the transaction. Do not send a second transfer. Repeat confirmation with the same signature after a 202 `Pending` response. Only 200 `Collected` counts. A stale offer can return `PAYMENT_EXPIRED`. [Confirmation retries](decisions/2026-12-17-online-payment-retries.md) must use the original signature or the same signed transaction. Sending both requires agreement. Missing or changed proof returns `PAYMENT_MISMATCH`, including after collection. Use the [official Devnet faucets](17-wallet-and-solana-sdk.md#the-flow) for test funds.

The challenge lasts 5 minutes, works once and is tied to that wallet. Wrong keys, changed text and malformed values all return `401`. A simulated name such as `renzo` stays in the simulated economy even when Devnet is available.

## 3. Player and menu calls

| Call | Use |
| --- | --- |
| `GET /config` | Rules version, ticket, stake and armor limits |
| `GET /me` | Balance, wins, queue state, `openMatchId`, `openMatchAbandoned`, match history |
| `POST /me/faucet` | Grants 20 test USDC when the balance is below 20 |
| `GET /stake-quote?amount=3000000` | Durability and piece values for a stake |
| `GET /rankings/pantheons` | Wins by pantheon, as a bare JSON list |

All amounts are integer USDC base units: **1 USDC = 1,000,000**.

## 4. From queue to match

```text
POST /queue   {"stake":3000000,"pieces":[3000000,0,0],"fillBots":false,"mode":"simulated","difficulty":"normal"}     -> {"status":"queued"} or {"status":"matched","matchId":"m7"}
DELETE /queue                                           leave the queue
GET  /matches/m7                                        state and the four players (paid or not)
GET  /matches/m7/champions                              the 16 champions, who locked each pantheon, yours
POST /matches/m7/pick  {"champion":"Ra"}                lock one of the 16; swaps pantheons with another player (409 CHAMPION_TAKEN, ALREADY_PICKED)
POST /matches/m7/payment-intent                         -> {"reference","ticket","stake","amount"}
POST /matches/m7/payment-confirm {"signature":"sim:<reference>"}   -> {"payment":"Collected","state":"..."}
POST /matches/m7/leave-reviewed                         check a voluntary cancellation or abandonment
POST /matches/m7/leave                                  legacy exit without amount checks
```

- `TREASURY_RESERVE` on a fresh payment intent means new Devnet entries are paused. Check the [reserve policy](decisions/2026-12-17-online-reserve.md). The [headless lab](decisions/2026-12-17-online-quote-readiness.md) allows a short grace period while the server gets its first observation. Keep any signed deposit pending until reconciled. Never change its mode or sign a substitute for a missing receipt.
- `pieces` selects the head, torso and leg tiers from `GET /config`. Supply three integer prices whose sum equals `stake`. If omitted, the [default split](decisions/2026-12-17-online-queue-pricing.md) must itself consist of legal tiers. For a 1.00 torso item send `[0,1000000,0]`. Invalid selections return `BAD_LOADOUT` before joining either queue.
- With `SimulatedPair=true`, exactly two players waiting in the simulated queue receive two bots after the two-second queue threshold. The setting defaults to false. The separate `DevnetPair` reservation still requires both configured wallets and eligible funded bots. Use standard matchmaking for pairs.
- A room holds four. Players on different platforms can share a queue for the same mode. The first waiting player selects the bot difficulty (`easy`, `normal` or `hard`). The roster includes the bot flag and each bot’s `stakeReason`. A funded room cannot substitute simulated tickets. If there are too few eligible wallets, immediate fill returns `BOTS_UNAVAILABLE`. With `fillBots:true` the server fills empty seats at once; otherwise it waits, and after `BotFillSeconds` it starts with bots anyway.
- Poll `GET /matches/{id}` once a second while the state is `Open` or `Funding`. It becomes `Preparation` when all four paid, or `Cancelled` after 60 s with refunds.
- Pick **before** paying: the match starts the moment the last player pays and picking closes then.
- Match states: `Open → Funding → Preparation (2 min) → Combat → SuddenDeath → Ending → Settled`, or `Cancelled`.

### Reviewed departure

Send `{"kind":"cancel"}` to cancel an unpaid seat in Funding. If payment has completed or the match has started, refresh the room. This request can never turn into an abandonment.

During play, send the exact values in the confirmation to `POST /matches/{id}/leave-reviewed`. For example, a player who will lose 0.55 and keep up to 1.00 test USDC sends the following body.

```json
{"kind":"abandon","loss":550000,"protectedArmor":1000000,"ticket":2000000,"pickups":0}
```

Use integer base units for all amounts. Count unsecured pickups separately. The [server](../server/src/Divine.Api/Http/DepartureReview.cs) compares the review and applies the exit in one critical section. A 409 `EXIT_CHANGED` leaves the room unchanged. Refresh the roster, consume the latest balance and world updates and ask the player again if still alive. A combat death keeps its normal treatment. Never resend automatically or switch to the legacy HTTP or WebSocket exit. After a lost response, check the seat's `abandoned` flag before taking further action.

## 5. Playing over the WebSocket

Connect to `ws://<host>:5199/ws/matches/{id}` and send the first message at once:

```json
{"type":"Resume","token":"<bearer token>","lastSeq":0}
```

`"compact":true` asks for 20 Hz delta frames. `"net":2` also asks for the smaller [protocol 2 frames](#latency-features).

| Client sends | Fields |
| --- | --- |
| `Input` | `mx`, `mz` movement, -1 to 1 on each axis (send `0,0` to stop). Optional `seq`, a growing number the server returns in `you.ack`. |
| `Attack` | `x`, `z` world point to attack toward. Optional `tick`, `tf`, `target` and `c`, described under [latency features](#latency-features). |
| `Ability` | `slot` 1 to 3, `x`, `z` aim, `assist`. The same optional fields as `Attack`. |
| `ForgeStart` | `purchaseId` (unique), `amount` to turn earnings into armor |
| `ContractAccept`, `CoopPropose`, `CoopRespond` | Contract and split negotiation |
| `Leave` | Legacy exit without an amount check. Unity uses [reviewed departure](#reviewed-departure). |

The server sends `Welcome` and then full snapshots at 10 Hz by default. The online Unity client requests `"compact":true` and `"net":2` in `Resume` for 20 Hz updates over the ordered WebSocket. Simulation stays at 30 Hz.

Start from a full snapshot on every connection and replace the baseline whenever `delta` is false. For a delta, replace each changed unit **in full** by ID, including masked rows. Keep all other rows. Reuse the last world only when `reuseWorld` is true. The server refreshes world data every fourth update and sends a full snapshot every 40 updates. Process events on every update. Never reuse a previous socket's baseline.

Full snapshot fields

- `units`: every visible unit with total remaining armor `durability`, `id`, `x`, `z`, `hp`, `max`, `shield`, `alive`, `hero`, `level`.
- `armor`: intact armor pieces (0 to 3) per unit.
- `you`: your unit id, cooldowns, unlocked abilities, XP and armor durability left.
- `world`: loot, altars, sanctuaries, the lost relic and the relic (position and state), plus `carrying`.
- `events`: new combat and objective events, each with a growing `n`. Process each `n` once.
- `zone`: the closing Eclipse radius.

`LedgerEvent.recordedAt` and the HTTP ledger's `recordedAt` use UTC Unix seconds. Old entries without a known time return zero. Display them as unavailable. Never replace the original timestamp with the reconnect time.

Other messages include `BalanceChanged` (live earnings), `PhaseChanged`, `LedgerEvent`, contract, loot and relic events, and `MatchEnded` with the standings and your payout. Coordinates are metres on the arena ground; x and z are the horizontal axes.

Walking over loot picks it up and entering a sanctuary secures it. Use **Contracts** to accept an offer or negotiate a split. The current world checks can also accept Altar of Faith and Lost Relic on contact. Stay alone at the center to capture the funded relic.

Send as `tick` the step the player was shown when they attacked. A client that draws the newest snapshot sends the last `Snapshot.step`. A client that interpolates sends the step it is drawing, with `tf` for the thousandths of a step past it. Aim tracking uses at most six observed steps (200 ms). The target must still be visible and the cast must obey the current range, line of sight and cooldown. A `masked` unit has no position, health or animation data. Hide it immediately until a later unmasked sample.

### Latency features

The [latency decision](decisions/2026-12-21-latency-netcode.md) added the fields below. Every one is optional, so an older client keeps working unchanged. `Welcome.net` lists what this room offers: `ack`, `casts`, `target`, `v2` and `buffer` (steps). Use a feature only when its entry is true.

| Field | Meaning |
| --- | --- |
| `you.ack`, `you.held` | The last `Input.seq` the server applied and the steps simulated since. Replay local movement for the time the server has not simulated yet. This acknowledges movement only. |
| `you.castId`, `you.castState` | The answer to the last `Attack` or `Ability` that carried `c`. State 1 is buffered, 2 started, 3 rejected. Roll a predicted animation back only on 3. |
| `you.pace` | The player's current speed as a share of normal speed, so local movement honors roots, slows and haste. |
| `target` | The unit the player picked. The server uses it only when the cursor is within formation distance of that unit's position at `tick`, the unit was visible at every sample used for interpolation and is visible now, and it is a rival in range with a clear line. Otherwise the server searches near the cursor as before. |
| `Welcome.net.buffer` | A request that arrives up to this many steps before its cooldown, recovery or current action ends is held and starts on the first step it is allowed. Range, sight and line are checked on that step. Nothing starts early. |

The client may show its own windup animation, sound and first effect when the player presses. Damage, impact, healing, death, XP, cooldowns and rewards come only from the server.

Add `"net":2` to `Resume` for protocol 2. Frames then carry `"v":2` and leave out everything that did not change for this viewer.

- Each unit row has `id` and a mask `f`. The row carries only the groups in the mask: 1 `x`, `z`. 2 `dx`, `dz`. 4 `hp`, `shield`. 8 `slot`, `moving`, `hidden`, `alive`. 16 `max`, `level`, `durability`. 32 `name`, `hero`, `team`. Keep the earlier value of every field that is absent.
- Mask 64 means the unit is concealed. The row has only `hero` and `alive`. Drop everything else you knew about it. A unit that comes back into view arrives whole (mask 63).
- `zone`, `armor`, `you.cooldowns` and `you.armorLeft` are sent when they change and in every whole frame. Count cooldowns down locally in between. `events` is absent when empty. `shots` and `you.unlocked` are not sent.
- Whole frames, `reuseWorld` and the 40-update cadence work as in the first protocol.

The server sends a frame right behind two of every three simulation steps, which is still 20 a second, and behind the third when it carries an event for that viewer. Expect gaps of 33 and 67 ms and time movement by `step`, never by arrival.

Operators switch each feature in the `Netcode` configuration section: `InputAck`, `CastStatus`, `CastBufferSteps` (0 turns the buffer off), `TargetHint`, `Protocol2`, `StepAlignedPump` and `ReadPath`. A room journals its buffer and target-hint values when its fight starts and keeps them through [recovery](10-reconnection-and-failures.md). The other switches apply at the next start of the API.

## 5b. Shop

`GET /shop` lists the armor plates for sale. `GET /matches/{id}/shop` tells one player what they can buy right now: `atShop`, `earnings`, each item's `canBuy` and `why` (`NOT_AT_SHOP`, `BALANCE_SHORT` or `CAP_REACHED`) and the shop `locations` (four villages and four sanctuaries). Buy with `POST /matches/{id}/armor/buy` `{"purchaseId":"<unique>","amount":250000}` or with the `ForgeStart` socket message. Only earnings can be spent: loot, altar ticks and contract rewards count, but armor from caches does not. Weapons are not sold; champions keep their own abilities.

## 6. Results

A nonempty `openMatchId` still occupies a queue seat. When `openMatchAbandoned` is true, show **Check settlement**. Fetch the ledger to reconstruct the forfeit and protected armor after sign-in. An armor transfer to `returned:<wallet>` records a pending return. A confirmed wallet credit depends on settlement. Once the room closes, refresh `/me` and open the result from history.

A replacement `Resume` acquires a new socket lease. Wait for `Welcome` before showing a successful return. Reuse the prior event sequence. `RESUME_EXPIRED` means the 60-second window elapsed or the player already abandoned. Server downtime freezes deadlines. Use `match.now` with `phaseEndsAt` for a restored room. [Recovery](10-reconnection-and-failures.md) explains cancellation after more than ten minutes.

`GET /matches/{id}/result` returns `payouts` for every seat and `rows` for the ranked players. Read each player's `place`, `wallet`, `champion`, `pantheon` and `payout`. Read `GET /matches/{id}/proof` for anchoring, pending amount, delay reason, ticket, settlement and payout evidence. `pendingAmount` applies to funded seats only. Simulated matches report zero pending wallet units even when an [outage delays the proof](decisions/2026-12-17-online-clock-checkpoints.md). A placement or a local balance alone cannot prove payment. [Recovery rules](10-reconnection-and-failures.md#settlement-delays) apply to delayed and held rooms. `GET /me` includes history with `endedAt`, champion, pantheon, mode, abandonment, place and payout. An abandoned seat or a cancelled room has place zero in history. The [exit fixture](22-diagnosis.md#physical-voluntary-exit) has four payouts and three ranked seats. Use `rows[].place` for shared positions. Match end and wallet confirmation are separate milestones.

For a funded receipt, read the proof before fetching the final outcome. A [review](decisions/2026-12-17-online-receipt-refresh.md) can replace an earlier WebSocket result. A change in amount, ticket, status or reason triggers a fresh settlement and ledger read. At confirmation, require zero pending units. For a positive transfer, the ID must be `{id}:payout:{wallet}` for the signed-in player and the payout signature must match the settlement. A zero credit has no individual payout signature. See [the operator exercise](22-diagnosis.md#cancellation-after-a-provisional-result).

While the server awaits a result, `NOT_ENDED` means keep waiting. The player checks `GET /matches/{id}/settlement` after the result and re-reads the wallet. Both `/result` and `/settlement` include `transactions`, a map from wallet to its paid Devnet signature. Preserve an existing verified settlement when this wallet is absent. Only the validated proof can mark a funded payment final. See the [receipt decision](decisions/2026-12-20-blitz-receipts.md). A wallet appears only after the chain paid it, so the map is empty in simulated mode and while payouts are queued. See the [simulated loopback test](../art/evidence/ui/live-api.txt).

## 7. Errors

Failures return `{"code":"...","message":"..."}` with a stable code (list in [§13](13-system-map-and-endpoints.md#7-error-codes)). Show a friendly sentence per code: see `ApiException.Friendly` in the client.

## 8. Test the server without Unity

`POST /operator/...` calls drive a match by hand with the `X-Operator-Key` header (the value in `.env`). Run `dotnet test` from `server/` to exercise the whole flow, including four players over HTTP and WebSocket.

The [isolated test executable](../server/tools/MatchLab/Program.cs) is separate from the player API. Its local simulation can run at ten times normal speed. Both funded test paths use the standard game clock. The four [network clients](../server/tools/chain/headless-players.mjs) resume over WebSocket and compare their final messages with `/settlement` and `/proof` on the same room. The private four-bot process exposes no player or operator routes.

Use [the offline recovery checks](22-diagnosis.md#two-crashes-with-outstanding-credits) for interrupted transfers. A recorded [acceptance receipt](22-diagnosis.md#independent-slot-checks) requires its own evidence. The offline VMs cannot issue one.

## Catalogs, armor screen, stats and logs

- `GET /catalog/armor` lists the 12 armor pieces (three per pantheon: id, pantheon, piece, name, lore). `GET /catalog/plates` lists the 16 shop plates named by pantheon, with price. Both are public.
- `GET /matches/{id}/armor` is the equipment screen of the caller: `pantheon`, `champion`, `stake`, `cap`, `paid`, `pieces` (what is worn) and `slots`: for Head, Torso and Legs, the `chosen` tier and four `options` (`tier`, `name`, `lore`, `value`, `durability`). `POST /matches/{id}/loadout` with `{"pieces":[head,torso,legs]}` chooses the item of each slot before paying; each value must be 0, 1, 3 or 5 USDC in base units, otherwise `BAD_LOADOUT`. After paying it answers `ALREADY_PAID`. See the [decision](decisions/2026-12-17-armor-items-per-slot.md). `GET /matches/{id}/shop` now also returns the caller's `pantheon` and themed item names.
- `GET /me/stats` returns `matches`, `wins`, `podiums`, `totalWon`, `totalStaked`, `bestPlace` and the ten latest matches (`recent`, with every seat and payout). The data is kept in the database across restarts. See [database schema](20-database.md).
- `GET /operator/logs?take=100&level=Warning&contains=payment&after=0` (operator key) returns the newest server log lines. Every answer carries `X-Request-Id`, and the same id tags the log lines of that call. Set `LokiUrl` in `server/.env` and start `server/ops/docker-compose.yml` to search logs in Grafana at http://localhost:3000.
- `GET /rankings/players?take=10` and `GET /rankings/countries?take=10` (public) rank players by wins then USDC won, and countries by total wins. Only players with a nickname and at least one finished match appear.
