# From entry to payout

All token amounts are **Devnet test USDC**. One unit in the API is one millionth of a test USDC. The four-seat server uses integers throughout. See the [economy](07-economy.md), [wallet path](17-wallet-and-solana-sdk.md) and [current evidence](22-diagnosis.md).

## Two ways to play

| Match mode | Entry and custody | Ledger and payment |
| --- | --- | --- |
| `simulated` | Development sign-in and a simulated balance. No token transfers. | SQLite closes the pot. The judge configuration can request a simulated MagicBlock journal. The [verified local runs](22-diagnosis.md#four-seat-network-acceptance) used SQLite alone. |
| `solana` | Each human signs in and pays from Phantom. Each bot uses its own server test wallet. The treasury holds the tickets and stakes. | The worker verifies the returned ledger, closes the match once and sends all funded payouts in a single program transaction. [Both funded rooms](devnet-evidence.md#match-receipts) closed on Devnet. |

A room has one mode. A missing wallet or a low treasury cannot convert a funded seat to a simulated one. Native desktop offers simulated play. [WebGL on macOS](devnet-evidence.md#verified) passed the wallet challenge. A successful login moves no tokens. An [unpaid room](devnet-evidence.md#unpaid-diagnostic--m2) can have a finalized settlement signature even when every deposit is zero. Verify the individual token amounts before reporting any payout or refund.

```mermaid
flowchart TD
    P["Player or bot<br/>2.00 plus armor"] -->|Signed deposit| T["Treasury test USDC account"]
    T -->|Receipt per seat| S[".NET match and SQLite event log"]
    M["Simulated entry<br/>No tokens"] --> S
    S -->|Event IDs and mode| E["Delegated MagicBlock journal"]
    E -->|30 second commits| C["Solana Devnet checkpoints"]
    C -->|Sealed return| V{"Entries agree and pot is zero?"}
    V -->|Funded and verified| A["One settlement transaction"]
    V -->|Simulated and verified| D["Record anchor only"]
    V -->|No| H["Retry or hold payouts"]
    A --> W["Players receive net amounts"]
    A --> R["Reserve stays in treasury"]
    classDef base fill:#201B40,stroke:#D3A960,color:#FFF2D9
    classDef pause fill:#541E32,stroke:#DF8798,color:#FFF2D9
    class T,S,E,C,V,A,D,W,R,P,M base
    class H pause
```

## The steps

| Step | Who acts | What the player or operator can check |
| --- | --- | --- |
| Sign in | The player signs a one-use challenge with Phantom or a development identity in simulated mode. | `GET /config`, `POST /auth/challenge`, `POST /auth/verify`. The Devnet cluster, test mint and treasury come from the server. |
| Choose a loadout | The player picks a champion and armor. The server validates the three prices and [available funds](decisions/2026-12-17-online-reserve.md). | `GET /stake-quote`, `POST /matches/{id}/pick` and `/loadout`. A zero stake still costs a 2,000,000-unit ticket. |
| Pay | The treasury countersigns an expiring quote. The player signs the exact deposit. Only the private worker submits it. | `POST /matches/{id}/payment-intent` and `/payment-confirm`. A [checked SPL transfer](../programs/divine-ledger/src/seats.rs) between the two associated accounts and the seat receipt succeed together. A pending response still needs confirmation. |
| Play | The authoritative server records transfers by event ID. The worker writes the ordered journal and commits every 30 seconds. | `GET /matches/{id}/ledger?after=0`, `/checkpoints` and `/proof`. Rewards, armor, forfeits and refund entries are provisional. No per-tick wallet transaction occurs. |
| Close | The server computes payouts and the reserve. The worker checks event order, checkpoint receipts, undelegation, balances and transfer IDs. | `GET /matches/{id}/result` and `/settlement` give the accounting outcome. `/proof` separately reports the chain status and pending amount. |
| Settle | The server custody key signs the [program settlement](../programs/divine-ledger/src/settlement.rs). | Each positive payout goes to the recorded player's associated token account. A shared transaction signature is expected. Each recipient keeps a distinct durable transfer ID. A credit becomes final when the transaction confirms. |

## The output contract

For example, four tickets with zero stake produce 8,000,000 units. This illustrative subset of [the response](../server/src/Divine.Api/Http/MatchViews.cs) sums to 7,200,000 in payouts and 800,000 in reserve.

```json
{
  "id": "match-id",
  "state": "Settled",
  "mode": "solana",
  "standings": ["walletA", "walletB", "walletC", "walletD"],
  "payouts": { "walletA": 2650000, "walletB": 1840000, "walletC": 1500000, "walletD": 1210000 },
  "platformReserve": 800000
}
```

The separate [proof response](../server/src/Divine.Api/Chain/ProofView.cs) gives the ticket, the anchor link for a verified match, the settlement and the caller's payout. A match with local evidence only stays unanchored. A simulated journal never authorizes token movement.

## Delays and cancellation

During a rollup outage, play continues on the durable server ledger. The worker retries with backoff and reconciles each attempt against the on-chain receipts. It requires a verified event history and returned journal before token settlement. It cannot pay from local records alone.

A mismatch or 15 minutes without verification places the room on hold. An operator checks `GET /operator/settlements/alerts` and can request `POST /operator/settlements/{id}/release` or `/cancel`. Release repeats verification. Resolve an ambiguous settlement signature before cancellation. A fully unpaid cancellation returns each confirmed deposit with zero platform reserve under [§10](10-reconnection-and-failures.md).

## Who holds which key

Players keep their own keys in their wallets. Only the server has the Devnet custody key. The treasury address belongs to that key. Keep all lab keypairs, passwords and the program key in the ignored `server/secrets/` directory. No client file should supply a treasury, mint or private key. See the [program instructions](../programs/README.md) and [recovery decision](decisions/2026-12-17-online-reconciliation.md).

## Verified money flow

The [treasury and deployment payer](devnet-evidence.md#deployment) received 20.00 test USDC and 2.5 Devnet SOL. [W01](devnet-evidence.md#w01-winner-payout) verified all four deposits, the MagicBlock journal, 14 checkpoints, return, one settlement and the winner's wallet credit. [W02](devnet-evidence.md#w02-funding-refund) returned one paid entry after an unpaid participant left during funding. One [transaction list](../art/evidence/online/blitz/browser/W02Transactions.jpg) shows the most recent operations from both rooms. Each room has one settlement signature.
