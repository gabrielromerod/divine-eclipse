# Divine Eclipse · War of the Pantheons

**Hold the altar for another 0.05 test USDC, or leave now to secure the loot you're carrying?**

Four players pick from 16 gods in an isometric battle royale. An opponent can interrupt your next altar payment, steal your dropped loot, or offer you a share of a contract. You can earn a payout even if someone else wins the fight.

[Play in your browser](https://solareclipse.website/) · [Run locally](#play-locally) · [Check the receipts](docs/devnet.md) · [Security](SECURITY.md)

![Inti faces the Amaru serpent in the Andean region during local practice](docs/gameplay/AmaruBattle.jpg)

*Local practice · Inti fights Amaru in the Andes. Bosses grant XP and temporary blessings. They never pay USDC.*

## One match, three decisions

| Hold the altar | Carry the loot | Negotiate a split |
| --- | --- | --- |
| ![Zeus holding the altar after four ticks](docs/gameplay/W01FourTicks.jpg) | ![Zeus carrying unsecured loot toward a sanctuary](docs/gameplay/W01Carrying.jpg) | ![Zeus and Ra agreeing to split a contract evenly](docs/gameplay/W01Agreed.jpg) |
| [Hold for 15 seconds](server/src/Divine.Core/Objectives/Contract.cs) to earn 0.05 per tick, up to eight times. | [Reach a sanctuary](server/src/Divine.Core/Objectives/LootBook.cs) to secure the pickup before you fall. | [Agree on shares](server/src/Divine.Core/Objectives/CoopNegotiation.cs) before completing the objective. Here each player stands to earn 0.40. |

*Hosted WebGL match W01. All amounts are Solana Devnet test USDC with no real value. In-match balances are provisional.*

## Why MagicBlock

A single ticket can lead to eight separate payments at one altar. Asking them to sign a wallet prompt every 15 seconds would interrupt the fight.

1. **Fund the room.** Each player pays a 2.00 test USDC ticket plus any optional armor stake. The [Anchor program](programs/divine-ledger/src/lib.rs) records each seat's deposit.
2. **Play.** The authoritative [.NET server](server/src/Divine.Api/Composition/CombatLoop.cs) schedules combat updates every 33 ms. The [rollup runner](server/src/Divine.Api/Chain/RollupRunner.cs) records an ordered commitment to economic events in a MagicBlock Ephemeral Rollup. The server still decides who hit whom.
3. **Settle.** After undelegation, the program checks the returned journal against the room and expected event sequence and root. One instruction pays the seats together. [See the protocol](programs/README.md).

## What you can verify

| Hosted run | What happened | Check it |
| --- | --- | --- |
| W01 · Full match | One WebGL player and three server bots paid 8.00 in total. Four payouts totaled 6.849996, leaving 1.150004 in the treasury. | [Delegation](https://explorer.solana.com/tx/V8jbt96db2sZ7MASNYg6QrseMPH64efDiNXLThg9Pwc8tGvgadzvYX2ZNYeBq1hjZf3VJ7R16Daw3NrpAvEL6MY?cluster=devnet) · [MagicBlock return](https://explorer.solana.com/tx/32oUXfnMAQgN8rjyaJQo4uFgZ6znurGyq7HTn98HSmd1ZK39MHpJkZeKuGsGUyYBAV9yfryShkTCTmsdtCxryTud?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) · [Settlement](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet) |
| W02 · Cancelled room | Only one seat paid. The same wallet received its entire 2.00 ticket back. | [Ticket](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) · [Refund](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) |

These historical runs document the hosted build. The source snapshot defaults to local simulation. [Reconcile each transfer](docs/devnet.md) without connecting a wallet.

## Play locally

Use Python 3.10+, Git, Unity 6000.7.0f1, .NET SDK 10 and Node 24. Run these commands from the repository root before opening Unity.

```sh
python3 client/Tools/restore_sdk.py
npm ci --prefix server/tools/chain --ignore-scripts
DIVINE_PORT=5199 Wallet=simulated Ledger=local Clock=system BotFillSeconds=10 \
  dotnet run --project server/src/Divine.Api --no-launch-profile
```

Open `client/Divine Eclipse` in Unity and let Package Manager restore the locked packages. Open Assets/Scenes/Menu.unity. Choose Live adapter with http://127.0.0.1:5199 and Play online → Simulated. For offline practice open Assets/Scenes/Arena_MVP.unity.

Choose **Simulated** for a wallet-free game. The local setup makes no token transfers. Keep funded signing disabled in this checkout. See [release limits](#project-status).

## Verify

```sh
python3 tests/release_guard.py
python3 client/Tools/sync_prototype.py --check
python3 client/Tools/audit_ui.py
dotnet test server/DivineServer.slnx
cargo test --workspace --locked --manifest-path programs/Cargo.toml
node --test server/tools/online/*.test.mjs client/Tools/*.test.mjs
```

Run Edit Mode and Play Mode in the Unity Test Runner with graphics enabled. To build the browser player install WebGL support and use the Unity Editor command line below. Set UNITY to the Editor executable.

```sh
"$UNITY" -batchmode -quit -projectPath "$PWD/client/Divine Eclipse" -buildTarget WebGL -executeMethod DivineEclipse.Tools.JourneyBuild.Web
node server/tools/online/gateway.mjs "client/Divine Eclipse/Build/JourneyWeb"
```

Visit http://127.0.0.1:8174/. Keep the API and log services on loopback. The optional offline [program integration tests](programs/README.md) need separately compiled SBF binaries. No network signing keys belong in a source checkout.

## Project status

The local demo includes the Unity client, authoritative server and bot opponents. Wallet signing currently works with Solana devnet coins (SOL) and devnet USDC, though a local run does not validate hosted latency or settlement. The chain dependencies require security review before funded use. This snapshot excludes production configuration, credentials, private logs, raw recordings and protected films.

## How we made the arena

Our [Blender scripts](art/blender/scripts/) build the characters and terrain. The [art guide](docs/art/style-guide.md) shows how the team used silhouettes, terrain and color to distinguish the four pantheons. The Unity project includes the exported game assets. Master files, private test records and video exports stay outside this release.

## Team

| Member | Connect |
| --- | --- |
| **Renzo Josimar Felix Aponte** | [LinkedIn](https://pe.linkedin.com/in/renzo-josimar-felix-aponte-85b858352) · [GitHub](https://github.com/RenzoFelixAponte) |
| **Christian Maxim Ricardo Frisancho Mayorga** | [LinkedIn](https://pe.linkedin.com/in/christian-frisancho-41198428b) · [GitHub](https://github.com/ChristianFrisancho) |
| **Gabriel Eduardo Romero Diez** | [LinkedIn](https://www.linkedin.com/in/gabriel-eduardo-romero-diez) · [GitHub](https://github.com/gabrielromerod) |
| **Juan Aquino Espinoza** | [LinkedIn](https://pe.linkedin.com/in/juan-aquino-espinoza-300319315) · [GitHub](https://github.com/Lavacacharles) |

**AI assistance** — OpenAI Codex assisted with documentation, Unity setup, procedural art, gameplay, networking, narration tools, interface design, testing and release preparation.

## Licensing

The team's source code is [MIT licensed](LICENSE). Original game art and recordings retain their creators' rights. No permission for standalone asset redistribution is implied by the code license. Fonts and other third-party components keep their own [notices](docs/art/licenses.md). The Unity Editor and engine are obtained separately under Unity's terms.
