# 15 · API guide for the Unity team

Use this guide for the current prototype. The [Live adapter](17-client-states-and-screens.md#switch-to-livebackend) wraps the [HTTP and WebSocket clients](../client/Divine%20Eclipse/Assets/Scripts/Net). Unity defaults to the offline simulation. The [target catalog](13-system-map-and-endpoints.md) also describes future integrations.

## 1. Start the server

1. Install the .NET 10 SDK.
2. If `server/.env` does not exist, copy [the example](../server/.env.example) there. For same-machine tests set `DIVINE_HOST=127.0.0.1`. It sets `DIVINE_HOST`, `DIVINE_PORT` (5199), `OperatorKey` and `BotFillSeconds`.
3. From `server/` run `dotnet run --project src/Divine.Api --no-launch-profile`.
4. For a same-machine test use `http://localhost:5199`. For a trusted LAN, bind to the server’s LAN address and enter `http://<server IP>:5199` on the other computer. Cross-computer play still needs verification.

Open [Menu](../client/Divine%20Eclipse/Assets/Scenes/Menu.unity) and press **Play**. At the title screen press F8 or tap **LOCAL SIMULATION** five times. Enter the server address in Developer tools, select **Live adapter**, then sign in. On first use set a nickname, country and portrait and complete training. In Wallet select **Get 20.00 test USDC**, choose a stake, then **Play now with bots** for a bot match. The prototype uses development signatures and a SQLite bank.

## 2. Sign in

Every call after sign-in sends `Authorization: Bearer <token>`. Wallet names are lower-case, 3 letters or more.

```text
POST /auth/challenge   {"wallet":"renzo"}                       -> {"challenge":"..."}
POST /auth/verify      {"wallet":"renzo","challenge":"...",
                        "signature":"dev:renzo:<challenge>"}    -> {"token":"..."}
```

The `dev:` signature is the stand-in for a real wallet signature. Only the signing line changes when the Solana wallet lands.

## 3. Player and menu calls

| Call | Use |
| --- | --- |
| `GET /config` | Rules version, ticket, stake and armor limits |
| `GET /me` | Balance, wins, queue state, open match, match history |
| `POST /me/faucet` | Grants 20 test USDC when the balance is below 20 |
| `GET /stake-quote?amount=3000000` | Durability and piece values for a stake |
| `GET /rankings/pantheons` | Wins by pantheon, as a bare JSON list |

All amounts are integer USDC base units: **1 USDC = 1,000,000**.

## 4. From queue to match

```text
POST /queue   {"stake":3000000,"fillBots":false}     -> {"status":"queued"} or {"status":"matched","matchId":"m7"}
DELETE /queue                                           leave the queue
GET  /matches/m7                                        state and the four players (paid or not)
GET  /matches/m7/champions                              champions on offer, who locked each, yours
POST /matches/m7/pick  {"champion":"Ra"}                lock one (409 CHAMPION_TAKEN, ALREADY_PICKED)
POST /matches/m7/payment-intent                         -> {"reference","ticket","stake","amount"}
POST /matches/m7/payment-confirm {"signature":"sim:<reference>"}   -> {"payment":"Collected","state":"..."}
POST /matches/m7/leave                                  leave before or during the match
```

- A room holds four. With `fillBots:true` the server fills empty seats at once; otherwise it waits, and after `BotFillSeconds` it starts with bots anyway.
- Poll `GET /matches/{id}` once a second while the state is `Open` or `Funding`. It becomes `Preparation` when all four paid, or `Cancelled` after 60 s with refunds.
- Pick **before** paying: the match starts the moment the last player pays and picking closes then.
- Match states: `Open → Funding → Preparation (2 min) → Combat → SuddenDeath → Ending → Settled`, or `Cancelled`.

## 5. Playing over the WebSocket

Connect to `ws://<host>:5199/ws/matches/{id}` and send the first message at once:

```json
{"type":"Resume","token":"<bearer token>","lastSeq":0}
```

| Client sends | Fields |
| --- | --- |
| `Input` | `mx`, `mz` movement, -1 to 1 on each axis (send `0,0` to stop) |
| `Attack` | `x`, `z` world point to attack toward |
| `Ability` | `slot` 1 to 3, `x`, `z` aim, `assist` |
| `ForgeStart` | `purchaseId` (unique), `amount` to turn earnings into armor |
| `ContractAccept`, `CoopPropose`, `CoopRespond` | Contract and split negotiation |
| `Leave` | Abandon the match |

The server sends `Welcome` first, then a **`Snapshot` 10 times a second**:

- `units`: every unit with `id`, `x`, `z`, `hp`, `max`, `shield`, `alive`, `hero`, `level`.
- `armor`: intact armor pieces (0 to 3) per unit.
- `you`: your unit id, cooldowns, unlocked abilities, XP and armor durability left.
- `world`: loot, altars, sanctuaries, the lost relic and the relic (position and state), plus `carrying`.
- `events`: new combat and objective events, each with a growing `n`. Process each `n` once.
- `zone`: the closing Eclipse radius.

Other messages: `BalanceChanged` (live earnings), `PhaseChanged`, `LedgerEvent`, contract, loot and relic events, and `MatchEnded` with the standings and your payout. Coordinates are metres on the arena ground; x and z are the horizontal axes.

Walking over loot picks it up and entering a sanctuary secures it. Use **Contracts** to accept an offer or negotiate a split. The current world checks can also accept Altar of Faith and Lost Relic on contact. Stay alone at the center to capture the funded relic.

## 5b. Shop

`GET /shop` lists the armor plates for sale. `GET /matches/{id}/shop` tells one player what they can buy right now: `atShop`, `earnings`, each item's `canBuy` and `why` (`NOT_AT_SHOP`, `BALANCE_SHORT` or `CAP_REACHED`) and the shop `locations` (four villages and four sanctuaries). Buy with `POST /matches/{id}/armor/buy` `{"purchaseId":"<unique>","amount":250000}` or with the `ForgeStart` socket message. Only earnings can be spent: loot, altar ticks and contract rewards count, but armor from caches does not. Weapons are not sold; champions keep their own abilities.

## 6. Results

`GET /matches/{id}/result` returns places, payouts and armor returned once the match ends. `GET /me` then shows it in `history`. While the server awaits a result, `NOT_ENDED` means keep waiting. The player checks `GET /matches/{id}/settlement` after the result and re-reads the wallet. See the [loopback test](../art/evidence/ui/live-api.txt).

## 7. Errors

Failures return `{"code":"...","message":"..."}` with a stable code (list in [§13](13-system-map-and-endpoints.md#7-error-codes)). Show a friendly sentence per code: see `ApiException.Friendly` in the client.

## 8. Test the server without Unity

`POST /operator/...` calls drive a match by hand with the `X-Operator-Key` header (the value in `.env`). Run `dotnet test` from `server/` to exercise the whole flow, including four players over HTTP and WebSocket.
