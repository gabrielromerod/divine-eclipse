# Interface contracts and hexagonal design

This section defines the services, ports and messages that connect the Unity client, the game server, the delegated ledger and the Solana programs.

The target interfaces remain under review. For the implemented subset see [server status](13-system-map-and-endpoints.md#10-implementation-status) and [client calls](15-api-guide-for-unity.md). This proposal extends [§8 · Architecture](08-architecture.md)

## What we build and what we reuse

The Solana Unity SDK is **not** a backend. It runs inside the player’s app, so a player could alter anything it does. Use it only for what belongs on the client: link a wallet, show balances and sign the payments that player authorizes. Everything that decides money must run elsewhere.

| Piece | Build or reuse | Why |
| --- | --- | --- |
| Wallet link and transaction signing in the app | Reuse the [Solana Unity SDK by MagicBlock](https://solana.com/news/solana-sdk-for-unity-by-magicblock) | Wallet adapters, Phantom and transaction building already exist. |
| Realtime networking | Reuse a networking library such as [Netcode for GameObjects with a dedicated server](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.4/manual/learn/sample-dedicated-server.html) | Do not hand-write sockets, interpolation or prediction. |
| Game rules server | **Build** | Combat, armor, contracts and the 30 Hz simulation are our rules. A headless Unity server can reuse the client’s C# rules. |
| Match ledger and delegation | Reuse MagicBlock’s [`ephemeral-rollups-sdk`](https://docs.magicblock.gg/pages/ephemeral-rollups-ers/how-to-guide/quickstart) in Rust | It provides delegate, commit and undelegate. |
| Custody and settlement programs | **Build** with Anchor | They hold test USDC and apply our payout rules. |
| Ledger and chain adapters | **Build** (thin) | They translate between our rules and the SDKs. |

Unverified: a secondary source claims the Unity SDK exposes delegate and undelegate calls. Treat this as unconfirmed. The design below does not depend on it, because only the server and programs delegate.

Hosting is open. A vendor blog says Unity ended its Multiplay hosting on March 31, 2026. Verify this before choosing a host.

## Hexagonal design

The game rules sit in the middle and know nothing about Unity, wallets or Solana. They talk only through **ports** (interfaces). **Adapters** plug into the ports. Replace an adapter and the rules do not change.

```mermaid
flowchart LR
    subgraph IN["Inbound adapters"]
      U["Unity client<br/>realtime channel"]
      H["Match HTTP API"]
      T["Test and practice driver"]
    end
    subgraph CORE["Game core · pure rules"]
      R["Combat · armor · contracts<br/>loot · phases · integer money math"]
    end
    subgraph OUT["Outbound adapters"]
      L["Ledger adapter<br/>MagicBlock rollup"]
      C["Custody adapter<br/>Anchor program on Devnet"]
      W["Wallet adapter<br/>verify signatures"]
      M["In-memory fakes"]
      K["Clock · random · event log"]
    end
    U --> R
    H --> R
    T --> R
    R --> L
    R --> C
    R --> W
    R --> K
    R -.tests.-> M

    classDef gold fill:#FAEECF,stroke:#916310,color:#392909;
    classDef indigo fill:#EAE9FB,stroke:#423A83,color:#221D49;
    classDef crimson fill:#FBE6EB,stroke:#982C46,color:#4A1424;
    class CORE,R gold;
    class U,H,T indigo;
    class L,C,W,M,K crimson;
```

| Port | Direction | Purpose | Production adapter | Test adapter |
| --- | --- | --- | --- | --- |
| `PlayerCommands` | In | Move, attack, use ability, pick up, forge | Realtime channel from Unity | Scripted bots, local practice |
| `MatchAdmin` | In | Create, join, quote stake, query status | HTTP API | Test driver |
| `Ledger` | Out | Record every credit, armor event, forfeit and checkpoint | MagicBlock rollup | In-memory ledger |
| `Custody` | Out | Hold tickets and stakes, delegate, settle, refund | Anchor program | In-memory vault |
| `Wallets` | Out | Prove that a player owns a wallet | Signature check | Fixed test wallets |
| `Clock`, `Random`, `EventLog` | Out | Time, seeded randomness, audit trail | System | Controlled |

Payoff: local arena practice exercises combat without payments. The server uses [SQLite adapters](../server/src/Divine.Persistence) for the simulated economy. The [Devnet adapters](19-solution-architecture.md) handled the [funded WebGL rooms](devnet-evidence.md#match-receipts). The core tests need no blockchain.

## Services and who talks to whom

| Link | Protocol | Carries |
| --- | --- | --- |
| Client ↔ wallet | Solana Unity SDK | Wallet link, signing the ticket and stake payment |
| Client ↔ match API | HTTPS | Lobby, join, stake quote, results |
| Client ↔ game server | Realtime channel | Inputs up, snapshots and events down |
| Game server ↔ ledger | Server only | Economic events during play |
| Game server ↔ custody | Server only | Delegate at start, undelegate and settle at end |
| Programs ↔ MagicBlock | Delegation program | Delegate, commit, undelegate |

The client never calls the ledger or custody. It only reads its own balance from the server’s events.

## Realtime messages (client and game server)

| Message | From | Meaning |
| --- | --- | --- |
| `Input` | Client | Movement and ability intent at tick rate. Never a result. |
| `Snapshot` | Server | Authoritative positions, health, armor durability |
| `Hit` | Server | Which piece took how much damage |
| `ArmorBroken` | Server | Piece, attacker shares and the credit that followed |
| `BalanceChanged` | Server | New live balance with the event ID that caused it |
| `ForgeStart`, `ForgeResult` | Client, Server | Request and outcome of buying armor |
| `ContractOffered`, `ContractProgress`, `ContractDone` | Server | Public or personal contract updates |
| `PhaseChanged`, `Eclipse`, `MatchEnded` | Server | Phase and result |

Every server message that changes money carries the event ID. A client that reconnects asks for events after the last ID it saw.

## Program instructions on Solana and the rollup

Terminology: [Divine Contracts](07-economy.md#divine-contracts) are in-game missions. The items below are Solana program instructions. The [complete catalog](13-system-map-and-endpoints.md#6-ledger-and-program-instructions) supersedes this summary table.

| Instruction | Where | Situation it handles |
| --- | --- | --- |
| `create_match` | Devnet | A match opens with its roster size, ticket and rules version. |
| `join_match` | Devnet | A signed wallet pays the 2.00 USDC ticket and its armor stake into custody. |
| `start_match` | Devnet | Roster is full. Delegate the match state and ledger to the rollup. |
| `credit_reward` | Rollup | A contract, altar tick or loot is validated. Credit once and reduce its reserve in the same step. |
| `reserve_contract` | Rollup | A contract is issued. Reserve its full reward from the contract budget. |
| `release_reserve` | Rollup | A contract expires. Return its unpaid reserve to the budget. |
| `buy_armor` | Rollup | A player spends credited balance at a forge. Move it into the armor account up to the cap. |
| `break_armor` | Rollup | A paid piece reaches zero. Split its value 70/20/10 and credit the attackers. |
| `eliminate_player` | Rollup | A player dies. Break all remaining pieces to the eliminator. |
| `forfeit` | Rollup | A player abandons. Return intact armor up to the stake and move earnings to a forfeit entry. |
| `checkpoint` | Rollup | Every 30 seconds, commit the ledger to Solana for recovery. |
| `end_match` | Rollup | Finalize standings and prizes, then commit and undelegate. |
| `settle_match` | Devnet | Pay each linked wallet its net amount once and close the pot at zero. |
| `cancel_match` | Devnet | A verified server failure. Refund by the cancellation rules. |

All instructions use integer base units. Each carries an event ID, and a repeated ID has no effect.

## Walkthrough: Zeus breaks Pachamama’s armor

Setup: Pachamama staked 15.00 USDC. Her torso piece holds 5.00 USDC of paid value. Zeus staked 3.00. It is minute 7.

1. Zeus’s client sends `Input` with an attack. It states only intent.
2. The game server runs the 30 Hz tick. It checks range, cooldown, line of sight and the hit zone, then applies damage to the torso piece.
3. The piece’s durability reaches zero. The server mints one event ID for this break.
4. The server calls `break_armor` through the ledger port. The rollup program checks that the ID is new and the piece is not already broken.
5. The program splits 5,000,000 base units into 3,500,000 to Zeus, 1,000,000 to the Ascension fund and 500,000 to the reserve. Each part is a ledger entry under the same event ID.
6. The server sends `ArmorBroken` and `BalanceChanged`. Zeus sees 3.50 USDC more at once.
7. Zeus walks to a forge. `ForgeStart` begins a 4-second channel. A hit cancels it.
8. If it finishes, `buy_armor` moves his credited balance into his armor account, up to the cap. His durability follows the curve.
9. At match end the program commits and undelegates. `settle_match` pays both wallets once, and the pot closes at zero.

During the match no tokens move between wallets on Solana. Only ledger entries change, which is why the display can update live. Wallets change once, at settlement.

If a retry repeats step 4, the same event ID makes it a no-op. If the server crashes after step 5, recovery replays from the last checkpoint and the IDs prevent double payment.

## Who validates what

| Decision | Client | Game server | Program |
| --- | --- | --- | --- |
| Where a player is and what they hit | Suggests | **Decides** | Never sees it |
| Whether armor broke | Never | **Decides** | Checks the event is new and the math sums to zero |
| How money splits | Never | Computes | **Enforces** |
| Who owns a wallet | Signs | Verifies | Verifies |
| Final payout | Never | Requests | **Pays** |

## Build order for the hackathon week

1. Core rules with the in-memory ledger and custody, and a bot driver. Prove that every economy scenario closes at zero.
2. Game server with the Unity client over the realtime channel.
3. Anchor program on Devnet: `create_match`, `join_match`, `settle_match`, `cancel_match`.
4. Wallet link and ticket payment through the Unity SDK.
5. Delegation and the rollup instructions. Start with `credit_reward`, then the armor instructions.
6. Checkpoints, forfeits and recovery tests.

If time runs out, keep the in-memory ledger for armor and still settle on Devnet. Say so in the demo.

## Open questions

- Which networking library and host will run the game server?
- Does the Unity SDK need to call the rollup, or only the server? This design assumes only the server.
- MagicBlock’s Rust helpers have changed between versions. Pin one version and read its current quickstart before writing instructions.

---

[Architecture](08-architecture.md) · [The Divine Treasury System](07-economy.md) · [Open items](11-open-items.md) · [Documentation index](README.md)
