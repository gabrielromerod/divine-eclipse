# Repository working instructions

Divine Eclipse is a planned mobile 3D battle royale for Solana Blitz v11.  
The four-player MVP uses test Gold and a delegated match ledger on MagicBlock.  
Start with the [documentation index](docs/README.md) and [MVP checklist](docs/09-mvp-scope.md).

## Component map

| Path | Responsibility |
| --- | --- |
| `client/` | Unity C# training project in `client/Divine Eclipse/`. Solana Unity SDK integration is planned. |
| `server/` | Planned authoritative game server, initially at 30 Hz |
| `programs/` | Planned Rust/Anchor programs and tests for custody, delegation, and settlement |
| `docs/` | Design, source, glossary, decisions, and event reference |

Follow this layout as components land. Add a nested `AGENTS.md` in each component directory when it exists. Read the applicable nested instructions before editing a subtree.

## Before implementation

Read the relevant design section and [decision records](docs/README.md#decision-records). Record a short plan before implementation. Record every approved change in `docs/decisions/YYYY-MM-DD-topic.md` with context, decision, consequences, and source section.

## Rules to preserve

- The docs are the source of truth. Preserve the [Spanish original](docs/source/Divine_Eclipse.es.md) unchanged. Use it to resolve discrepancies in the English working copies.
- Change approved parameters only with team consensus. Record the decision and reflect it in [open items](docs/11-open-items.md).
- Use integer minimum units for all [Gold calculations](docs/07-economy.md#gold-precision-and-rounding). **1 G = 100 units.** Never use floating point. Apply largest remainders to cooperative splits, ties, and refunds.
- Give every economic event, payout, settlement, and refund a unique ID. Make each operation idempotent across retries and recovery.
- Close every pot at exactly zero. Follow the [cancellation rules](docs/10-reconnection-and-failures.md) on verified server failure.
- The client never awards rewards. Respect the [server and program validation rules](docs/08-architecture.md).
- Use Solana Devnet test tokens only.

## Maintenance and commands

When behavior changes, update the matching English design file and the README’s [Project status](README.md#project-status) in the same change. Keep the index and links current.

Follow the [client instructions](client/AGENTS.md) for Unity commands. Add verified server and program commands when those components land.
