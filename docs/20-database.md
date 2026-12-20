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
| Recovery | `room_snapshots` | One room's immutable mode, picks, slot prices, payment order, clock, saved step, grace periods, checkpoint times and event counts, closure and recovery reason |
| Recovery | `room_actions` | Accepted actions by room, step, logical second and insertion sequence. No authentication payloads |
| Login | `challenges`, `sessions` | One-use sign-in texts and open sessions with expiry |
| Players | `profile_info` | Nickname and country |
| Players | `profiles`, `pantheons` | Wins per player and per pantheon (rankings) |
| Players | `player_stats` | Matches, wins, podiums, USDC won and staked, best place |
| Money | `wallets` | Balance of simulated wallets |
| Money | `ledger_events`, `ledger_balances` | Every economic event with its unique ID, UTC `recorded_at` second and ordered transfers, plus account balances |
| Money | `custody_ops` | Operation keys that make custody calls idempotent |
| Money | `chain_payments` | Each Devnet signature accepted as a ticket, usable once |
| Money | `chain_transfers` | One stable transfer ID per room and wallet. Every confirmed recipient in a room shares the atomic settlement signature. |
| Recovery | `room_backup`, `room_entries` | Checksummed snapshot copy and separate paid-entry manifest. The manifest can support a verified refund when both snapshots fail. |
| Audit | `ledger_witness` | Append-time payload digest and unique event ID at each sequence. Recheck against ordered entries and balances. |
| Proof | `chain_rooms` | Random 32-byte room key, mode, public account addresses, status, retry deadline, reason, proof root, cancellation request and optimistic version |
| Proof | `chain_quotes` | Fixed amount, wallet and seat. The first quote locks the selected armor. |
| Proof | `chain_jobs` | Purpose, immutable operation ID, request, pending signed bytes, height, state and signatures. Restrict access like the rest of the database. |
| Proof | `chain_attempts` | Every signature, validity height, operation, outcome and timestamps. Each attempt remains available after retries. A confirmed base commit has a separate `:base` receipt bound to the scheduled operation. |
| Proof | `chain_checkpoints` | Room, index, elapsed time and event count at the 30-second boundary. Compare with the checksummed room before sending. |
| Proof | `chain_alerts` | Held reasons and operator review decisions with server timestamps |
| Money | `grants` | Test coins given by the operator or the faucet |
| History | `matches` | Finished matches: state, pot, reserve, end time |
| History | `match_players` | The four seats: champion, pantheon, stake, place, payout |
| Catalog | `catalog_champions` | The 16 champions and the four starters |
| Catalog | `catalog_armor` | Twelve armor pieces, three per pantheon, with lore |
| Catalog | `catalog_plates` | Sixteen shop plates, four per pantheon, with price |

## How data moves

The [schema 6 release check](../art/evidence/online/blitz/funded-rooms.json) matched five distinct `chain_payments` rows with five paid `chain_transfers` rows across two rooms. W01 recorded 53 events and W02 recorded two. Each room had one completed settlement job. No ledger balance remained open. The four unpaid diagnostic rooms had no transfer.

1. Sign in writes `challenges` then `sessions`. The nickname goes to `profile_info`.
2. A ticket confirmation writes `chain_payments` and the match ledger (`ledger_events`).
3. At the end of play the authority closes the pot. Simulated wallet credits and the local result commit together. Devnet wins and stats wait for the verified settlement receipt.
4. The payout worker compares the room's receipts, every event, balances, closing amounts and returned journal. It confirms the whole `chain_transfers` group once. [Operator review](10-reconnection-and-failures.md#settlement-delays) cannot bypass those checks. A [signature conflict](decisions/2026-12-17-online-worker-conflicts.md) leaves the original row in `chain_attempts` intact and records the hold in `chain_alerts`.
5. `GET /me/stats` reads `player_stats` and the latest matches. `GET /catalog/...` reads the code catalogs.

## Demo data

`SeedDemo=true` in `server/.env` fills an empty database with twelve named players, thirty finished matches and pantheon wins. Their wallets start with `demo-`. Use a separate database for synthetic data. Preserve match databases, including the WAL, whenever receipts are outstanding.

## Versioned migrations and recovery

[`SchemaMigrations`](../server/src/Divine.Persistence/SchemaMigrations.cs) applies numbered migrations atomically at startup. Version 1 adopts the existing tables. Version 2 adds recovery state and a unique position per match ledger. Version 3 stores immutable mode and difficulty in `room_modes`, the session and challenge mode, a wallet registry in `identity_modes`, and the stake and reason per `bot_seats` row. Old sessions and challenges are invalidated. New tokens are stored as SHA-256 digests. Version 4 adds `bot_decisions`, keyed by match, simulation step and seat. It records the difficulty, role, intent, target, planned destination, ability slot and health fraction. Version 5 adds [proof and recovery tables](../server/src/Divine.Persistence/ProofSchema.cs). It seeds witnesses for pre-existing events once. It cannot retroactively anchor an old match. Version 6 adds [event timestamps](decisions/2026-12-17-online-history.md). `recorded_at` defaults to zero for legacy rows and records SQLite UTC seconds for new events. The timestamp is excluded from the transfer digest and cannot change during replay. A database newer than the server fails closed. Back up the database using SQLite's backup API before an upgrade. An active WAL can contain committed writes that are absent from the main file.

[MatchStore](../server/src/Divine.Persistence/MatchStore.cs) commits the room snapshot, normalized actions and economic writes together. Replay uses the recorded sequence, verifies each event and all balances, and never collects a second ticket. Cancelled rooms enter history without adding a competitive win or match to stats. [§10](10-reconnection-and-failures.md) defines the ten-minute recovery limit. Pre-migration in-memory matches cannot be reconstructed.

The waiting [queue seat](../server/src/Divine.Core/Matchmaking/QueueSeat.cs) holds a defensive copy of any selected head, torso and leg prices until matchmaking creates the room. A waiting queue is in memory. Once matched, the entry loadout belongs to the recoverable match state. Cache awards cannot change the entry cost during replay. See [the restart results](22-diagnosis.md#combat-recovery-through-settlement).
