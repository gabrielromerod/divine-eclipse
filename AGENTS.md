# Repository working instructions

Divine Eclipse is a planned mobile 3D battle royale for Solana Blitz v11.  
The current [four-player server](docs/15-api-guide-for-unity.md) uses simulated signatures and SQLite balances by default. The optional [phone wallet flow](docs/17-wallet-and-solana-sdk.md) uses Devnet test tokens. The planned MVP will use test USDC and a delegated match ledger on MagicBlock.<br>
Start with the [documentation index](docs/README.md) and [MVP checklist](docs/09-mvp-scope.md).

## Component map

| Path | Responsibility |
| --- | --- |
| `client/` | Unity C# menu, connected matches, arena practice and Sun Trial in `client/Divine Eclipse/`. The embedded Solana Unity SDK uses [runtime wallet options](docs/17-wallet-and-solana-sdk.md#wallet-initialization). Phone verification is pending. |
| `server/` | Authoritative game server in C# on .NET 10. The money core, matchmaking, login and HTTP API exist, with a SQLite simulated wallet. Run `dotnet test` from `server/`. See [server instructions](server/AGENTS.md). |
| `programs/` | [Devnet Anchor receipts and delegated ledger](programs/README.md). Follow [program instructions](programs/AGENTS.md). |
| `landing-gods/` | React and Vite landing page. Its wallet modal only simulates entry. |
| `docs/` | Design, source, glossary, decisions, and event reference |

Follow this layout as components land. Add a nested `AGENTS.md` in each component directory when it exists. Read the applicable nested instructions before editing a subtree.

## Before implementation

Read the relevant design section and [decision records](docs/README.md#decision-records). Record a short plan before implementation. Record every approved change in `docs/decisions/YYYY-MM-DD-topic.md` with context, decision, consequences, and source section.

## Rules to preserve

- The docs are the source of truth. Preserve the [Spanish original](docs/source/Divine_Eclipse.es.md) unchanged. Apply later approved decisions wherever they supersede the historical source.
- Change approved parameters only with team consensus. Record the decision and reflect it in [open items](docs/11-open-items.md).
- Use [integer USDC base units](docs/07-economy.md#usdc-precision-and-rounding) only. **1 USDC = 1,000,000 units.** Never use floating point. Apply largest remainders in stable match order for cooperative splits, ties, forfeits and refunds.
- Give every economic event, payout, settlement, and refund a unique ID. Make each operation idempotent across retries and recovery.
- Close every pot at exactly zero. Follow the [cancellation rules](docs/10-reconnection-and-failures.md) on verified server failure.
- The client never awards rewards. Respect the [server and program validation rules](docs/08-architecture.md).
- Use [Solana Devnet test USDC only](docs/decisions/2026-12-16-wallet-usdc.md). Take tickets from linked wallets into program custody. Mobs never award USDC.
- Record credits and idempotent forfeits on the live rollup ledger with unique IDs. Checkpoint every 30 seconds. Settle once per match to wallet token accounts after undelegation.

## Maintenance and commands

When behavior changes, update the matching English design file and the README’s [Project status](README.md#project-status) in the same change. Keep the index and links current.

Follow the [client instructions](client/AGENTS.md) for Unity commands. Add verified server and program commands when those components land.
