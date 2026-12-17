# Database schema

The server keeps its data in one SQLite file (`divine.db`). Tables come in modules, one file each in `server/src/Divine.Persistence/`: money and login (`Schema.cs`), match history (`SchemaHistory.cs`) and catalogs (`SchemaCatalog.cs`). They are created on first start, and the catalogs are refreshed from the code at every start.

```mermaid
erDiagram
    profile_info ||--o| profiles : "same wallet"
    profile_info ||--o| player_stats : "same wallet"
    player_stats }o--o{ match_players : "summed from"
    matches ||--|{ match_players : "has four seats"
    matches ||--o{ ledger_events : "money events"
    matches ||--o{ chain_transfers : "payouts and refunds"
    matches ||--o{ chain_payments : "tickets paid"
    catalog_champions ||--o{ match_players : "champion played"
    catalog_armor }o--|| catalog_champions : "same pantheon"
    catalog_plates }o--|| catalog_champions : "same pantheon"
```

| Group | Table | What it holds |
| --- | --- | --- |
| Release | `schema_versions` | Applied migration numbers and timestamps |
| Recovery | `room_snapshots` | One room's immutable mode, picks, slot prices, payment order, clock, saved step, grace periods, closure and recovery reason |
| Recovery | `room_actions` | Accepted actions by room, step, logical second and insertion sequence. No authentication payloads |
| Login | `challenges`, `sessions` | One-use sign-in texts and open sessions with expiry |
| Players | `profile_info` | Nickname and country |
| Players | `profiles`, `pantheons` | Wins per player and per pantheon (rankings) |
| Players | `player_stats` | Matches, wins, podiums, USDC won and staked, best place |
| Money | `wallets` | Balance of simulated wallets |
| Money | `ledger_events`, `ledger_balances` | Every economic event of a match with a unique ID, and the account balances |
| Money | `custody_ops` | Operation keys that make custody calls idempotent |
| Money | `chain_payments` | Each Devnet signature accepted as a ticket, usable once |
| Money | `chain_transfers` | One payout or refund per match and wallet, with its state and signature |
| Money | `grants` | Test coins given by the operator or the faucet |
| History | `matches` | Finished matches: state, pot, reserve, end time |
| History | `match_players` | The four seats: champion, pantheon, stake, place, payout |
| Catalog | `catalog_champions` | The 16 champions and the four starters |
| Catalog | `catalog_armor` | Twelve armor pieces, three per pantheon, with lore |
| Catalog | `catalog_plates` | Sixteen shop plates, four per pantheon, with price |

## How data moves

1. Sign in writes `challenges` then `sessions`. The nickname goes to `profile_info`.
2. A ticket confirmation writes `chain_payments` and the match ledger (`ledger_events`).
3. When a match ends, `MatchDirector.Complete` settles it and then records it once: `matches`, `match_players`, `player_stats`, and the pantheon wins. Recording twice changes nothing.
4. Winnings and refunds are queued in `chain_transfers` and sent by the payout worker.
5. `GET /me/stats` reads `player_stats` and the latest matches. `GET /catalog/...` reads the code catalogs.

## Demo data

`SeedDemo=true` in `server/.env` fills an empty database with twelve named players, thirty finished matches and pantheon wins. Their wallets start with `demo-`. To remove them, stop the server and delete `divine.db`.

## Versioned migrations and recovery

[`SchemaMigrations`](../server/src/Divine.Persistence/SchemaMigrations.cs) applies numbered migrations atomically at startup. Version 1 adopts the existing tables. Version 2 adds recovery state and a unique position per match ledger. Version 3 stores immutable mode and difficulty in `room_modes`, the session and challenge mode, a wallet registry in `identity_modes`, and the stake and reason per `bot_seats` row. Old sessions and challenges are invalidated. New tokens are stored as SHA-256 digests. Version 4 adds `bot_decisions`, keyed by match, simulation step and seat. It records the difficulty, role, intent, target, planned destination, ability slot and health fraction. A database newer than the server fails closed. Back up the database using SQLite's backup API before an upgrade. An active WAL can contain committed writes that are absent from the main file.

[MatchStore](../server/src/Divine.Persistence/MatchStore.cs) commits the room snapshot, normalized actions and economic writes together. Replay uses the recorded sequence, verifies each event and all balances, and never collects a second ticket. Cancelled rooms enter history without adding a competitive win or match to stats. [§10](10-reconnection-and-failures.md) defines the ten-minute recovery limit. Pre-migration in-memory matches cannot be reconstructed.
