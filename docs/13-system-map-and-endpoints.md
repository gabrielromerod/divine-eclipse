# System map and endpoint catalog

This section lists every system the competitive match needs, the endpoints and messages that connect them, and what the design does not yet say.

The catalog describes the target design. See [implementation status](#10-implementation-status) for the current subset and [the API guide](15-api-guide-for-unity.md) for example requests. This design builds on [§12 · Interface contracts](12-interface-contracts.md)

Rules checked: [§3](03-game-mode.md), [§4](04-pantheons-and-champions.md), [§5](05-map-and-eclipse.md), [§6](06-match-flow.md), [§7](07-economy.md), [§8](08-architecture.md), [§9](09-mvp-scope.md), [§10](10-reconnection-and-failures.md), the [paid armor decision](decisions/2026-12-16-paid-armor.md) and the [wallet decision](decisions/2026-12-16-wallet-usdc.md).

## 1. Match lifecycle

One state machine drives every endpoint. Each state names who may act and what is locked.

| State | Entered when | Money state | Leaves to |
| --- | --- | --- | --- |
| `Open` | Match created | None | `Funding`, `Cancelled` |
| `Funding` | Roster full | Players sign ticket and stake payments | `Delegating`, `Cancelled` |
| `Delegating` | All payments confirmed | Custody holds pot and stakes | `Preparation`, `Cancelled` |
| `Preparation` | Ledger delegated, minutes 0–2 | Live ledger. No player-to-player transfers | `Combat`, `Cancelled` |
| `Combat` | Minute 2 | Armor breaks pay attackers | `SuddenDeath`, `Ending` |
| `SuddenDeath` | Several survive at minute 15 | Same, up to 60 s | `Ending` |
| `Ending` | Winner or tiebreak decided | Prizes computed, ledger frozen | `Settling` |
| `Settling` | Undelegated | One settlement in flight | `Settled` |
| `Settled` | Settlement confirmed | Pot at zero | none |
| `Cancelled` | Verified server failure or funding timeout | Refund rules | `Settled` |

The Final Eclipse at minute 12 is an event inside `Combat`, not a state.

## 2. Systems and what each needs

Columns: **Owner** decides the outcome. **Money** says whether it touches USDC. **Gaps** point to section 8.

| # | System | Rules it carries | Owner | Money | Gaps |
| --- | --- | --- | --- | --- | --- |
| 1 | Identity and wallet link | One wallet per player, signed proof | Match API | No | G17 |
| 2 | Lobby, matchmaking, roster | 4 players in the MVP, each picks one champion before paying (unpicked players keep a random one), no duplicates, no late joins | Match API | No | G15, G22 |
| 3 | Entry payment | 2.00 USDC ticket plus optional stake 0–15 | Program on Devnet | Yes | G23, G24, G28 |
| 4 | Match lifecycle | State machine above | Game server | Indirect | |
| 5 | Movement and vision | Speeds by class, terrain slow, concealment, reveal for 2 s | Game server | No | G19 |
| 6 | Combat | Basic attack range and damage, abilities with cooldowns, shields, slows, roots, blind, healing | Game server | No | G3, G4, G19 |
| 7 | Preparation floor | No elimination, HP never below 1, no player-to-player money before minute 2 | Game server | No | |
| 8 | Progression | XP table, five levels, Ultimate at level 4, stat bonuses at 3 and 5 | Game server | No | |
| 9 | Inventory and equipment | Three slots: attack, defense, utility | Game server | No | G1 |
| 10 | Materials and crafting | Free plating up to 60 durability | Game server | No | G2 |
| 11 | Paid armor | Stake, three pieces, curve, forge, break split, elimination break | Game server and ledger | Yes | G3–G6, G9 |
| 12 | Neutral encounters | Minor and buff camps, boss, last-hit reward, mobs never pay USDC | Game server | No | |
| 13 | Environment | Four regional events every 90 s with 5 s warning, terrain damage and slow | Game server | No | |
| 14 | Safe zone | Radius and damage schedule from minute 5 | Game server | No | |
| 15 | Divine Contracts | Issue every 90 s, 3 active, 180 s expiry, six types, public, personal and cooperative | Game server and ledger | Yes | G13, G20 |
| 16 | Divine Loot | 8 drops of 0.10, carry, secure at sanctuary, drop on death | Game server and ledger | Yes | |
| 17 | The Final Eclipse | Relic funded by unclaimed funds, 20 s capture | Game server and ledger | Yes | G12 |
| 18 | Results and prizes | Last survivor, sudden death, three tiebreakers, 70/20/10 prizes | Game server and ledger | Yes | G10, G9 |
| 19 | Ledger | Unique event IDs, live balances, 30 s checkpoints | Rollup | Yes | G14 |
| 20 | Reconnection and abandonment | 60 s window, forfeit, intact armor back up to the stake | Game server and ledger | Yes | G11 |
| 21 | Cancellation and refund | Proportional refund, stakes returned in full | Programs | Yes | G14 |
| 22 | Settlement | One payout per match, pot closes at zero | Program on Devnet | Yes | G24 |
| 23 | Integrity monitoring | Pair detection, abandonment patterns | Game server | Indirect | G18 |
| 24 | Profile and rankings | Pantheon global score, two rankings per match | Match API | No | G16 |
| 25 | Config and versioning | Tunable balance values pinned per match | Match API | No | G21 |
| 26 | Audit trail | Every economic event replayable | Ledger and event log | Yes | |

## 3. Event record

Every message that changes money or standing carries this record.

| Field | Meaning |
| --- | --- |
| `event_id` | Unique and deterministic: built from the match, the event type and its source key, such as the piece and break count. A retry produces the same ID. |
| `match_id`, `seq` | Match and a gapless sequence number for ordering and gap detection |
| `type` | One of the event types in section 6 |
| `tick` | Server tick at which the rule fired |
| `actor`, `target` | Player identifiers. Empty when none applies |
| `amount` | Integer base units. Never fractional |
| `rules_version` | Balance and rules version pinned when the match started |

## 4. Match API over HTTPS

The client calls these. The caller must hold a session token unless noted.

| Endpoint | Purpose | Main inputs | Main outputs | Errors |
| --- | --- | --- | --- | --- |
| `POST /auth/challenge` | Start wallet login. No token needed. | Wallet address | One-time challenge text, expiry | `RATE_LIMITED` |
| `POST /auth/verify` | Finish login. No token needed. | Challenge, wallet signature | Session token, expiry | `BAD_SIGNATURE`, `CHALLENGE_EXPIRED` |
| `GET /me` | Profile | None | Wallet, balance, wins, queue, `openMatchId`, `openMatchAbandoned` and match history | `UNAUTHORIZED` |
| `GET /config` | Current rules | None | `rulesVersion`, `modes`, `ledger`, cluster, treasury, mint, program, caps and timings | None |
| `POST /queue` | Join matchmaking | `mode`, `stake`, `pieces` in head, torso, legs order ([optional for legal equal splits](decisions/2026-12-17-online-queue-pricing.md)), `fillBots`, `difficulty` | `queued` or `matched` with `matchId` | `ALREADY_IN_MATCH`, `STAKE_OUT_OF_RANGE`, `BAD_LOADOUT` |
| `DELETE /queue` | Leave matchmaking | None | Confirmation | `NOT_QUEUED` |
| `GET /stake-quote` | Preview a stake | Stake amount | Durability, piece values, cap | `STAKE_OUT_OF_RANGE` |
| `GET /matches/{id}` | Match status | None | State, roster, deadlines | `NOT_FOUND`, `FORBIDDEN` |
| `GET /matches/{id}/champions` | Champions on offer and who locked each | None | State, your champion and the four with `takenBy` | `FORBIDDEN` |
| `POST /matches/{id}/pick` | Lock a champion while the match is open or being paid | `champion` name | Same view as above | `CHAMPION_TAKEN`, `ALREADY_PICKED`, `CHAMPION_NOT_FOUND`, `WRONG_STATE` |
| `GET /matches/{id}/shop` | What is for sale and whether you can buy now | None | `atShop`, `earnings`, `armor`, items with `canBuy` and `why`, and shop `locations` | `FORBIDDEN` |
| `POST /matches/{id}/armor/buy` | Buy armor at a village or sanctuary | `purchaseId`, `amount` | New armor and earnings | `NOT_AT_SHOP`, `BALANCE_SHORT`, `CAP_REACHED` |
| `POST /matches/{id}/payment-intent` | Lock the loadout and request a quote | Signed-in seat | Reference, deadline, amount and optional `chain` object with state and countersigned wire when offered | `WRONG_STATE`, `STAKE_OUT_OF_RANGE`, `TREASURY_RESERVE` |
| `POST /matches/{id}/payment-confirm` | Report a signed payment | `signedTransaction` or player `signature`, [same proof on retry](decisions/2026-12-17-online-payment-retries.md) | 202 pending or 200 collected | `PAYMENT_NOT_FOUND`, `PAYMENT_MISMATCH` |
| `POST /matches/{id}/leave-reviewed` | [Unity exit](15-api-guide-for-unity.md#reviewed-departure) | `kind` and, for abandonment, `loss`, `protectedArmor`, `ticket`, `pickups` | State after cancellation or abandonment | `EXIT_CHANGED` |
| `POST /matches/{id}/leave` | Legacy exit without amount review | None | Refund before start, abandonment after | `WRONG_STATE` |
| `GET /matches/{id}/ledger` | Audit view | After `seq` | Event records | `FORBIDDEN` |
| `GET /matches/{id}/result` | Standings and payouts | None | Places, prizes, forfeits, armor returned and paid transaction signatures | `NOT_ENDED` |
| `GET /matches/{id}/settlement` | Local allocation | None | Per-wallet amounts, reserve and paid transaction signatures | `NOT_SETTLED` |
| `GET /matches/{id}/proof` | Settlement progress | Session | Status, pending amount, reason, ticket, ER, settlement and wallet proof links | `FORBIDDEN` |
| `GET /rankings/pantheons` | Global score | None | Wins by pantheon | None |

The client reports a payment signature, but the server and program verify it on chain. A client claim never counts as payment.

## 5. Realtime channel

One connection per player during a match. The server owns all outcomes.

### Client to server

| Message | Meaning | Validated against |
| --- | --- | --- |
| `Resume` | Join or rejoin with token and last `seq` seen | Roster, 60 s window |
| `Input` | Movement vector and facing, tick number | Speed, terrain, state |
| `Attack` | Assisted basic attack intent | Range, cooldown |
| `Ability` | Slot (H1, H2, Ultimate), aim point | Unlock level, cooldown, shape limits |
| `Interact` | Altar, sanctuary, forge, relic, loot, camp object | Distance, state, ownership |
| `ForgeStart`, `ForgeCancel` | Begin or stop buying armor | Sanctuary, balance, cap |
| `ContractAccept` | Take a public or personal contract | Eligibility, active limit |
| `CoopPropose`, `CoopRespond` | Offer and answer a split in 10% steps | Sums to 100%, all parties agree |
| `Ack` | Last `seq` processed | None |
| `Leave` | Legacy voluntary exit | Starts abandonment without an amount review |

### Server to client

| Message | Meaning |
| --- | --- |
| `Welcome` | Rules version, roster, champion, full state on join or resume |
| `Snapshot` | Positions, health, shields, effects, armor durability, at the negotiated snapshot rate |
| `Hit`, `ArmorBroken`, `PlayerEliminated` | Combat outcomes with event IDs |
| `BalanceChanged` | Live balance, with the cause event ID. Marked provisional until settlement. |
| `ForgeResult` | Purchase outcome and new durability |
| `ContractOffered`, `ContractProgress`, `ContractDone`, `ContractExpired` | Contract updates. Personal ones go only to the recipient. |
| `CoopProposed`, `CoopLocked`, `CoopRejected` | Negotiation state |
| `LootSpawned`, `LootCarried`, `LootSecured`, `LootDropped` | Loot state |
| `PhaseChanged`, `ZoneUpdate`, `RegionalWarning`, `RegionalEvent` | Time, zone and hazards |
| `RelicAppeared`, `RelicProgress`, `RelicCaptured` | Final Eclipse |
| `PlayerDisconnected`, `PlayerReconnected`, `PlayerAbandoned` | Presence |
| `MatchEnded` | Standings and amounts due |
| `Error` | Code and the message it answers |

On resume the server replays events after the client’s last `seq`, then sends a fresh snapshot.

## 6. Ledger and program instructions

The game server is the only caller. Every instruction takes an `event_id` and ignores repeats.

| Instruction | Layer | Preconditions | Effect | Errors |
| --- | --- | --- | --- | --- |
| `create_match` | Base | Authorized creator | Match account with rules version and roster size | `ALREADY_EXISTS` |
| `join_match` | Base | State `Funding`, signed payment | Move ticket to the pot and stake to the armor account | `WRONG_STATE`, `ROSTER_FULL`, `STAKE_OUT_OF_RANGE` |
| `refund_before_start` | Base | `Funding` timeout or leave | Return ticket and stake in full | `WRONG_STATE` |
| `start_match` | Base | All paid | Delegate match state and ledger | `NOT_ALL_PAID` |
| `reserve_contract` | Rollup | Budget available, under 3 active | Reserve the full reward | `BUDGET_SHORT`, `LIMIT_REACHED` |
| `release_reserve` | Rollup | Contract expired | Return the unpaid reserve to budget | `NOT_RESERVED` |
| `credit_altar_tick` | Rollup | Reserve left, under 8 ticks | Credit 0.05 USDC | `CAP_REACHED` |
| `credit_contract` | Rollup | Completion verified, not yet paid | Credit the reward, or the locked split | `ALREADY_PAID` |
| `lock_coop_split` | Rollup | All parties agreed, 10% steps | Freeze shares until resolved | `SPLIT_INVALID` |
| `secure_loot` | Rollup | Carrier at sanctuary | Credit the pickup value | `NOT_CARRIED` |
| `drop_loot` | Rollup | Carrier eliminated | Return the pickup to the map pool | `NOT_CARRIED` |
| `fund_relic` | Rollup | Minute 12 | Reserve unclaimed contract and loot funds | `NOTHING_TO_FUND` |
| `credit_relic` | Rollup | 20 s capture complete | Credit the relic | `ALREADY_PAID` |
| `buy_armor` | Rollup | Balance enough, under 20.00 cap | Move balance to the armor account | `BALANCE_SHORT`, `CAP_REACHED` |
| `break_armor` | Rollup | Combat, piece at zero, not yet broken | Split 70/20/10 across attackers, Ascension, reserve | `ALREADY_BROKEN`, `NOT_COMBAT` |
| `eliminate_player` | Rollup | Combat, player at zero HP | Break all remaining pieces to the eliminator | `ALREADY_ELIMINATED` |
| `forfeit` | Rollup | Abandonment | Return intact armor up to stake, move earnings to the forfeit entry | `ALREADY_FORFEITED` |
| `checkpoint` | Rollup | Every 30 s | Commit the ledger to Solana | `COMMIT_FAILED` |
| `end_match` | Rollup | Result decided | Compute prizes and ties, freeze, commit and undelegate | `NOT_DECIDED` |
| `settle_match` | Base | Undelegated | Pay each wallet its net amount once, close at zero | `ALREADY_SETTLED`, `NOT_UNDELEGATED` |
| `cancel_match` | Base | Verified failure | Refund by the cancellation table, return stakes | `NOT_VERIFIED` |

Every split uses largest remainders in the stable roster order. Every account closes at exactly zero.

## 7. Error codes

| Code | Meaning | Client action |
| --- | --- | --- |
| `UNAUTHORIZED`, `FORBIDDEN` | No session or not allowed | Sign in again |
| `RATE_LIMITED` | Too many calls | Back off |
| `WRONG_STATE` | Action not allowed in this state | Refresh status |
| `CHAMPION_TAKEN`, `ALREADY_PICKED` | Another player locked that champion, or you already locked yours | Show the other champions |
| `STAKE_OUT_OF_RANGE` | Outside 0.00 to 15.00 | Pick another stake |
| `BALANCE_SHORT`, `CAP_REACHED` | Cannot buy more armor | Show the limit |
| `OUT_OF_RANGE`, `ON_COOLDOWN`, `LOCKED` | Combat rule refused the action | Ignore, show feedback |
| `STALE_INPUT` | Input older than the accepted window | Resync |
| `DUPLICATE_EVENT` | Already processed. Treated as success internally | None |
| `RESUME_EXPIRED` | Past 60 s | Match abandoned |

## 8. Gaps the rules do not yet cover

Each gap has a proposed default, so work can start. Items marked **decide** need a team answer.

| ID | Gap | Proposed default |
| --- | --- | --- |
| G1 | The three inventory slots have no item list. | **Decide.** Without items, drop equipment from the MVP. |
| G2 | Materials, sources and crafting recipes are undefined. | **Decide.** Two materials per region, one recipe, plating capped at 60. |
| G3 | The mapping from hit zone to head, torso or legs is undefined in an isometric view. | Assign by the angle and height of the hit relative to the target. Tune with hitboxes. |
| G4 | Armor versus health: how much damage armor absorbs and how area damage splits across pieces. | Armor absorbs 100% of damage until its piece breaks. Area damage splits equally across intact pieces. |
| G5 | Armor repair after damage. | No repair. Buying armor adds value to the pieces with least durability. |
| G6 | Variable stakes versus the fixed pot tables. | Keep stakes in a separate account. They never enter the 50/10/30/10 split. |
| G9 | Elimination by the safe zone or terrain has no attacker. | **Decide.** The last damager within 10 s, else the Ascension fund. |
| G10 | Simultaneous eliminations ranking. Already open in [§11](11-open-items.md). | Use the cumulative damage dealt as the tiebreak. |
| G11 | All players abandon. Already open. | Return all stakes and intact armor, send the remainder to the reserve. |
| G12 | Whether carried loot funds the relic. Already open. | Count only secured and unclaimed funds. |
| G13 | Altar interval after control breaks. Already open. | Pause the unfinished interval and resume it on regain. |
| G14 | The exact moment a credit becomes final if settlement is interrupted. Already open. | Final at the confirmed settlement transaction. |
| G15 | Matchmaking rules: waiting time, stake mismatch, filling a match. | MVP: fixed room of four, the first four who accept. Stakes may differ. |
| G16 | Where profile and the pantheon score are stored. | A small database owned by the Match API. |
| G17 | Session tokens, one wallet per account, multiple accounts per person. | Wallet signature login, one open match per wallet. |
| G18 | Rate limits, speed checks and input validation numbers. | Reject inputs faster than the class speed plus a small tolerance. |
| G19 | Lag compensation for hits. It decides money, so it must be fair. | Server rewinds a short window, capped, and applies the shooter’s view. **Decide** the cap. |
| G20 | UI and timing of cooperative negotiation. | Offer expires after 30 s. One open offer per contract. |
| G21 | Config pinning. | Copy the rules version at match start. It never changes mid-match. |
| G22 | Joining after start. | Not allowed. |
| G23 | How players obtain Devnet test USDC. | Operator console grants now, a faucet later. See [§14](14-screens-operator-console-and-fakes.md). |
| G24 | Who pays Solana network fees. | A platform fee payer wallet holds Devnet SOL. Players pay their own ticket transaction. See [§14](14-screens-operator-console-and-fakes.md). |
| G28 | A player who does not pay in time. | Funding timeout of 60 s, then refund everyone and cancel. |

## 9. Implication for the hexagonal build

The ports in [§12](12-interface-contracts.md) cover sections 4 to 6 above. The match lifecycle is the core’s first test target, then money events, then combat. Resolve the **decide** items before writing the matching core module. Pick the server language before starting.

## 10. Implementation status

The [.NET 10 server](../server/src/Divine.Api/Program.cs) defaults to a simulated wallet and local ledger. The [Devnet configuration](15-api-guide-for-unity.md#signing-in-with-a-real-solana-wallet) also exposes a separate funded queue. The [combat simulation](../server/src/Divine.Combat/Match/MatchCombat.cs) is authoritative. The [test project](../server/tests/Divine.Tests) covers API and game rules. Two local clients passed [restart recovery](22-diagnosis.md#recovery-checks). [WebGL, Mac and Huawei clients](22-diagnosis.md#physical-three-client-rehearsal) finished a shared simulated match. The two [funded WebGL runs](devnet-evidence.md#match-receipts) verified a winner payout and a refund during funding.

**HTTP (section 4).** The [client guide](15-api-guide-for-unity.md) covers login, profile, queue, champion picks, payments, shop and results. Additional routes include `POST /matches/{id}/armor/buy`, `GET /matches/{id}/contracts`, `POST .../contracts/{cid}/accept`, `POST .../contracts/{cid}/coop/propose` and `/coop/respond`, `GET /matches/{id}/loot`, `/relic` and `/checkpoints`. `GET /me` includes match history with champion, pantheon, abandonment, mode and `endedAt`. History and result timestamps are Unix seconds. HTTP and WebSocket events expose the same `recordedAt` field, with zero for an unknown time. See the [history decision](decisions/2026-12-17-online-history.md). Simulated payments echo the intent reference with a `sim:` prefix. Devnet players sign the offered deposit and the server verifies the signature before broadcast (`PAYMENT_NOT_FOUND`, `PAYMENT_MISMATCH`). Login challenges are limited to 10 per wallet per minute (`RATE_LIMITED`) and expire (`CHALLENGE_EXPIRED`).

**Ledger instructions (section 6).** All are built as idempotent core rules: `join_match`, `refund_before_start`, `start_match`, `reserve_contract`, `release_reserve`, `credit_altar_tick`, `credit_contract`, `lock_coop_split`, `secure_loot`, `drop_loot`, `fund_relic`, `credit_relic`, `buy_armor`, `break_armor`, `eliminate_player`, `forfeit`, `checkpoint`, `end_match`, `settle_match` and `cancel_match`. `lock_coop_split` and `drop_loot` change state only, because they move no money. The server snapshots the ledger every 30 seconds. The [Anchor instructions](../programs/README.md) are `open_room`, `deposit`, `delegate_room`, `write_events`, `checkpoint`, `settle` and `attest_simulation`. The [worker](../server/src/Divine.Api/Chain/RollupRunner.cs) drives the journal and settlement. [Worker tests](22-diagnosis.md#verified-worker) passed offline. The [two journal returns](../art/evidence/online/blitz/funded-rooms.json) each preceded a single confirmed Devnet settlement.

**Objectives.** [World rules](../server/src/Divine.Combat/World/WorldRules.cs) check caches, loot and sanctuary delivery once per second. [Altar and central relic control](../server/src/Divine.Combat/World/WorldRules.Contracts.cs) run each simulation step. Operator routes can also drive test scenarios. The [Unity HUD](17-client-states-and-screens.md#screen-to-backend-map) accepts contracts and negotiates Divine Alliance splits. The [server completes Divine Alliance](../server/tests/Divine.Tests/OnlineRuleTests.cs) when every partner in the locked split is alive and within the same altar ring.

**Realtime.** Connect to `/ws/matches/{id}` with `Resume`. The server sends `Welcome` and [compact snapshots at 20 Hz or full snapshots at 10 Hz](15-api-guide-for-unity.md#5-playing-over-the-websocket). The [message handler](../server/src/Divine.Api/Realtime/ClientMessages.cs) accepts `Input`, `Attack`, `Ability`, `Ack`, `Leave`, `ForgeStart`, `ForgeCancel`, `ContractAccept`, `CoopPropose` and `CoopRespond`. Generic `Interact` still returns `NOT_IMPLEMENTED`. Position checks handle automatic pickups. The 30 Hz simulation and the snapshot stream use different rates.

**Defaults chosen where the rules were silent.** Contracts issue every 90 seconds from the match start until minute 12, cycling Altar, Lost Relic and Alliance, all public. The relic funds itself at minute 12 from the unreserved contract and loot money, and an uncaptured fund is shared equally at the end. A contract must be accepted before its reward can pay. Buying armor spreads equally across the three pieces.

---

[Interface contracts](12-interface-contracts.md) · [Architecture](08-architecture.md) · [The Divine Treasury System](07-economy.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
