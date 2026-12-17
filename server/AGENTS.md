# Server

C# on .NET 10, built hexagonally. The HTTP API and WebSocket match loop run against authoritative combat. Development signatures and SQLite balances simulate wallet operations. Check the [current coverage and gaps](../docs/16-gameplay-script.md) before claiming end-to-end support. Read the [fake-first decision](../docs/decisions/2026-12-16-fake-first-server.md), [interface contracts](../docs/12-interface-contracts.md) and [system map](../docs/13-system-map-and-endpoints.md) before editing. Preserve the [root rules](../AGENTS.md).

| Project | Responsibility |
| --- | --- |
| `src/Divine.Core` | Pure rules and ports. Targets `netstandard2.1` so Unity can reuse it. No network, files or Solana types. |
| `src/Divine.Combat` | The authoritative fight. It compiles the client's engine-free arena files unchanged, loads numbers from `data/*.json` (export them with `python server/tools/export_combat_data.py` after changing the Unity asset), and connects damage to armor and eliminations to the money rules. |
| `src/Divine.Persistence` | SQLite adapters for the ledger, the simulated wallet bank (custody and faucet), profiles and sessions. This is the simulated money side. |
| `src/Divine.Solana` | The real chain side: base58 addresses, ed25519 signatures, payment checks, and the custody key that builds and signs payouts. `Wallet=solana` requires `Ledger=magicblock`. The verified [worker](src/Divine.Api/Composition/PayoutWorker.cs) drives one [rollup runner](src/Divine.Api/Chain/RollupRunner.cs) and the [transfer queue](src/Divine.Persistence/ChainTransferLog.cs). Never enable the old single-transfer runner for a funded room. |
| `src/Divine.Fakes` | The manual test clock and the simulated wallet signature check (`dev:{wallet}:{message}`). |
| `src/Divine.Api` | ASP.NET Core minimal API: login, queue, matches, payment, results, rankings, operator tools, and the one-second tick service. |
| `tests/Divine.Tests` | xUnit tests for the rules, the SQLite adapters and the whole API through `WebApplicationFactory`. |

## Folder layout

`Divine.Core` has one folder per concern: `Money`, `Armor`, `Ledger`, `Ports`, `Economy`, `Match`, `Objectives` (contracts, altar, coop splits, loot, relic), `Matchmaking`, `Auth`. `Divine.Api` has `Composition` (the only place that picks adapters), `Endpoints`, `Http`, `Realtime` (the WebSocket channel) and `Infrastructure`.

## Commands

Run from `server/`.

- `dotnet test` builds everything and runs all tests.
- Logs: console, JSON files in `logs/`, `GET /operator/logs`, and Loki through `ops/docker-compose.yml` when `LokiUrl` is set. Add new lines with `ILogger`, and use `Tag()` to shorten wallets.
- Keep every file under 150 lines and one concern per class. Schema tables live in modules (`Schema*.cs`).
- `dotnet build` builds without running tests.
- `dotnet run --project src/Divine.Api` starts the API. It keeps data in `divine.db`. See the [setup guide](../docs/15-api-guide-for-unity.md#1-start-the-server) for `.env`, including `OperatorKey`, the host and port.

## Rules

- No source or test file is longer than 150 lines. One class per file, in the folder of its concern.
- Money is `long` base units only (1 USDC = 1,000,000). Never use `float`, `double` or `decimal` for money.
- Split every amount with `LargestRemainder` in stable match order.
- Every economic event has a deterministic ID built from the match and its source. A repeated ID must have no effect.
- Core code talks to the outside only through the ports in `Divine.Core/Ports`. Never reference an adapter from `Divine.Core`.
- Only the wallet and money adapters are simulated. Swapping them for Solana and MagicBlock changes `Divine.Api/Composition/ServiceRegistration.cs` and nothing else. A real adapter is accepted only when it passes the same tests as the SQLite one.
- Store the purpose, operation ID and prepared signature before sending. Check the prior attempt and returned program state before any retry. Verify the amount of every seat, ledger entry, checkpoint and net payout. A hold or unavailable proof never permits local-only token payment. Keep test wallets under ignored `server/secrets/` and the bridge private.
- Keep `Divine.Core` free of C# records, `init` setters and `Span`-only APIs that `netstandard2.1` or Unity cannot compile.

## Running for several computers

Copy `.env.example` to `.env`. `DIVINE_HOST=0.0.0.0` and `DIVINE_PORT` make the server reachable from other computers on the network. Players point their client at `http://<server computer address>:<port>`. `BotFillSeconds` fills empty seats with bots after that wait. A player can also send `fillBots: true` when joining the queue to start at once.
