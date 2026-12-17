# Screens, operator console and replaceable services

This section defines every player screen, a small operator console for testing, and the plan to swap fake services for real ones.

The screen catalog is a proposal. The [Unity menu](../client/Divine%20Eclipse/Assets/Scripts/Menu) and [match HUD](../client/Divine%20Eclipse/Assets/Scripts/Match/MatchHud.cs) implement part of this flow. The operator API exists and the console UI remains planned. See [current coverage](16-gameplay-script.md). This proposal addresses [G16, G23, G24 and G28](13-system-map-and-endpoints.md#8-gaps-the-rules-do-not-yet-cover)

## Can fakes replace the real providers?

Yes, that is the point of the [hexagonal design](12-interface-contracts.md). The game core only knows ports. The [current server](08-architecture.md#current-implementation) uses SQLite for profiles, sessions, the ledger and simulated balances. The replacement table below describes the original proposal. Later the real adapter answers it, and the core does not change.

The swap is safe only if the fake behaves like the real thing. Each fake must reproduce these real behaviors:

- Delays. A payment confirms after a wait, not instantly.
- Failures. Payments time out, are rejected or arrive twice.
- Ordering. Events can arrive late or repeated.
- Limits. Balances cannot go below zero and caps hold.

The design calls for one **contract test suite** per port. It runs against the fake and, later, against the real adapter. A real adapter is accepted only when it passes the same suite.

What fakes cannot prove: real confirmation times, real network fees, MagicBlock commit behavior and wallet app quirks on phones. Test those when each real service arrives.

## Ports and their replacements

| Port | Fake now | Real later | The fake must imitate |
| --- | --- | --- | --- |
| `Wallets` | Dev login with named test wallets | Solana Unity SDK and signature check | Challenge, signature, expiry, rejected signatures |
| `Custody` | In-memory vault with per-wallet test USDC | Anchor program on Devnet | Payment pending then confirmed, double payment, wrong amount, refund, settlement once |
| `Ledger` | In-memory ledger with checkpoint files | MagicBlock rollup | Unique event IDs, replay ignored, 30 s checkpoint, crash recovery |
| `Faucet` | Operator grants a balance | Devnet faucet or airdrop script | Daily limit, failure when empty |
| `FeePayer` | Always has enough | Platform wallet holding Devnet SOL | Runs out, rejects when empty |
| `ProfileStore` | JSON file or memory | Database, or Unity Cloud Save as in Sun Trial | Missing profile, concurrent writes |
| `Matchmaker` | Fixed room of four | Queue service | Wait, timeout, mismatch |
| `Clock`, `Random` | Controllable | System | Time jumps, seeded draws |
| `Notifier` | Console log | Push service | Lost delivery |

## Money rules that resolve the practical gaps

**G23 · Test USDC for players.** The operator console grants test USDC to a wallet. Later a Devnet faucet or script does the same. The grant is a ledger entry outside any match and never touches a pot.

**G24 · Network fees.** Solana charges fees in SOL, not USDC. The operating reserve is USDC, so it cannot pay them directly. A separate platform **fee payer** wallet holds Devnet SOL and pays for program calls and settlement. Players pay only for their own ticket transaction, and the app must show when a player needs SOL. The console shows the fee payer’s balance and warns when it is low. The reserve USDC stays as income and the console reports it per match.

**G28 · Late or missing payment.** In `Funding`, each player has 60 seconds. If any payment is missing, refund everyone in full and cancel the match. No reserve is charged.

**G16 · Where the global pantheon score lives.** The `ProfileStore` holds each player’s wins and history, and the Match API computes the pantheon score from it. The fake is a file now. The real one is a database or Unity Cloud Save.

## Operator console

The proposed web page is for the team only. It would run in test builds and would never ship to players. It signs in with an operator key and never uses a player wallet.

| Screen | What the operator does |
| --- | --- |
| Players | List test wallets, balances, open match. Create a test player. |
| Grant money | Give test USDC to a wallet with a note and a daily limit. Every grant is recorded. |
| Matches | See every match by state, roster, pot and deadlines. |
| Match detail | Live ledger feed, balances, armor per player, contracts, zone and phase. |
| Ledger audit | Search events by ID, player or type. Check that the pot closes at zero. |
| Simulate | Drop a connection, force an abandonment, fire a duplicate event, delay a payment, crash the server. |
| Cancel | Trigger a verified server cancellation and watch the refund. |
| Fee payer | Show SOL balance, spend per match and low-balance alerts. |
| Reserve | Show the platform’s share earned per match and in total. |
| Config | View and pin the rules version, curve constants and timings. |
| Bots | Start a match with scripted players to fill the roster. |

Guards: operator actions need a separate key, carry their own event IDs, and appear in the same audit trail. The console never reads a player’s private keys, because it never has them.

## Player screens

The existing Unity practice and Sun Trial scenes already cover part of combat and training. Everything else below is new.

| # | Screen | Purpose | Data and endpoints | States and errors |
| --- | --- | --- | --- | --- |
| 1 | Launch and version check | Confirm the build matches the server rules | `GET /config` | Update required, maintenance |
| 2 | Terms and test notice | State that funds are Devnet test USDC | None | Declined |
| 3 | Login | Connect a wallet or choose a dev wallet | `POST /auth/challenge`, `POST /auth/verify` | Bad signature, expired challenge |
| 4 | Home | Start training, enter a match, see profile | `GET /me` | Open match found, offer to resume |
| 5 | Wallet | Show USDC and SOL, address, history, **Get test USDC** | Wallet SDK, `Faucet` | Faucet limit, no SOL |
| 6 | Stake picker | Choose 0.00 to 15.00 with the durability preview and curve | `GET /stake-quote` | Out of range, insufficient funds |
| 7 | Matchmaking | Wait for four players, cancel | `POST /queue`, `DELETE /queue` | Timeout, already in a match |
| 8 | Payment | Sign ticket and stake, show 60 s countdown | `payment-intent`, `payment-confirm` | Rejected, expired, mismatch |
| 8b | Champion pick | Four champions, one per pantheon, locked champions greyed out, skip keeps the assigned one. Comes before payment. | `GET /matches/{id}/champions`, `POST /matches/{id}/pick` | Taken, already picked, match started |
| 9 | Champion reveal | Show assigned champion and rivals | Realtime `Welcome` | None |
| 10 | Match HUD | Health, armor pieces, abilities, minimap, live balance, phase clock | `Snapshot`, `BalanceChanged` | Lag, low frames |
| 11 | Forge | Buy armor, 4 s channel, shows new durability and cap | `ForgeStart`, `ForgeResult` | Balance short, cap reached, interrupted |
| 12 | Contracts panel | Public and personal contracts, progress, timers | `Contract*` messages | Expired, limit reached |
| 13 | Cooperative negotiation | Propose and answer splits in 10% steps with a 30 s expiry | `Coop*` messages | Rejected, expired |
| 14 | Loot and sanctuary feedback | Carry, secure, drop | `Loot*` messages | Dropped on death |
| 15 | Relic capture | Progress ring and interruption | `Relic*` messages | Reset by damage |
| 16 | Armor break feedback | Show piece broken and the credit earned | `ArmorBroken` | None |
| 17 | Reconnecting | 60 s countdown, resume | `Resume` | Window expired, abandoned |
| 18 | Eliminated | Show standing, balance preserved, stay to watch or leave | `PlayerEliminated` | None |
| 19 | Results | Places, prizes, armor returned, forfeits, balance **provisional** | `GET /matches/{id}/result` | Not ended |
| 20 | Settlement status | Pending, confirmed with transaction link | `GET /matches/{id}/settlement` | Delayed, failed, retried |
| 21 | Match history | Past matches and payouts | `GET /me`, ledger | Empty |
| 22 | Rankings | Global pantheon wins | `GET /rankings/pantheons` | Empty |
| 23 | Settings | Sound, quality, 30 or 60 FPS, language, sign out | Local | None |
| 24 | Error and cancellation | Explain a cancelled match and the refund | Realtime `Error`, status | Verified failure |

Screens 1 to 8 and 19 to 22 need no gameplay, so they can be built and tested first with fakes.

## Build and swap plan

| Step | Work | Services |
| --- | --- | --- |
| 1 | Core rules, matchmaking, login, HTTP API, SQLite money and wallet, tests | Only money and wallet fake. Built. |
| 2 | Operator console on the fakes, bot matches, zero-pot checks | All fake |
| 3 | Player screens 1 to 8 and 19 to 24 against the fake Match API | All fake |
| 4 | Game server with realtime channel and gameplay screens 9 to 18 | All fake |
| 5 | Replace `Wallets` with the Solana Unity SDK | Real wallets, fake rest |
| 6 | Replace `Custody` with the Anchor program on Devnet, add `FeePayer` | Real custody |
| 7 | Replace `Ledger` with the MagicBlock rollup and checkpoints | Real ledger |
| 8 | Replace `Faucet` and `ProfileStore` | Real services |

Each swap passes its contract suite first, then 20 four-player matches with zero payment errors, as the [MVP checklist](09-mvp-scope.md#mvp-acceptance-criteria) requires.

## Open questions

- Which hosting and database will run the Match API and operator console?
- Where does the operator key live, and who may hold it?
- How much daily test USDC can one wallet receive?

---

[System map and endpoints](13-system-map-and-endpoints.md) · [Interface contracts](12-interface-contracts.md) · [MVP scope](09-mvp-scope.md) · [Documentation index](README.md)
