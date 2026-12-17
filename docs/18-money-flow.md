# Money flow, from entry to payout

This page maps every movement of USDC in the current build, who signs it, which endpoint carries it, and what is still missing. Amounts are in USDC base units (1 USDC = 1,000,000). The cluster is Devnet, and the coins are test coins.

```mermaid
flowchart LR
    W["Player wallet<br/>Phantom"] -->|"1. signs 2.00 + armor stake"| T["Treasury<br/>server custody"]
    T -->|"2. server confirms on chain"| M["Match pot"]
    M --> L["Game ledger<br/>(server, no chain)"]
    L -->|"3. contracts, loot, armor, prizes"| L
    L -->|"4. settlement JSON"| S["payouts + reserve"]
    S -->|"5. queued, signed by custody key"| P["Payout worker"]
    P -->|"6. USDC transfer"| W
    S -->|"reserve stays"| T
```

## The steps

| # | Step | Who signs | Carried by | Status |
| --- | --- | --- | --- | --- |
| 0 | Fund the wallet with USDC and a little SOL | Player, in the wallet app | Wallet app (buy) or faucets on Devnet | Outside the game |
| 1 | Sign in with the wallet | Player's wallet | `POST /auth/challenge`, `POST /auth/verify` | Server done and tested. Phantom on a phone untested |
| 2 | Quote the armor stake | Nobody | `GET /stake-quote`, `POST /matches/{id}/pick` | Done |
| 3 | Pay ticket plus stake to the treasury | Player's wallet | `POST /matches/{id}/payment-intent`, then `payment-confirm` | Server confirms by chain balances and accepts each signature once. Never run with a real transfer |
| 4 | Play: contracts, loot, shop, armor breaks | Nobody. The server moves ledger entries | `GET /matches/{id}/ledger`, `/shop`, `/contracts` | Done, simulated ledger, no chain involved |
| 5 | Close the pot and compute who gets what | Server | `GET /matches/{id}/settlement` | Done. The pot closes at exactly zero |
| 6 | Queue one payout per winner and refund | Server custody key | `chain_transfers` table, `GET /operator/transfers` | Done and tested with a fake chain |
| 7 | Send the transfer on Devnet | Custody key | `PayoutWorker` every 5 seconds | Written. Off until `PayoutKeyFile` is set. Never sent for real |

## The output contract

The game ledger hands the chain exactly this. Everything inside the match stays on the server, so the chain only sees entry and exit.

```json
{
  "id": "match-id",
  "state": "Settled",
  "standings": ["walletA", "walletB", "walletC", "walletD"],
  "payouts": { "walletA": 2650000, "walletB": 1840000, "walletC": 1500000, "walletD": 2210000 },
  "platformReserve": 800000
}
```

The payouts and the reserve add up to the pot (8,000,000 in the four-player build). Each payout gets a unique transfer ID (`match_id` and wallet), so a retry never pays twice.

## Who holds which key

- Each player's key stays in their own wallet app. The game and the server never see it.
- The server needs its own **custody key** to send payouts. It is created with `dotnet run --project server/src/Divine.Api -- new-payout-key server/payout-key.key.json`, which prints only the public address. The file is ignored by git.
- The address the team pasted from Phantom is public. It can receive tickets, but nothing can send from it without that wallet's key. For payouts, the custody key's address is the treasury instead.
- This is an interim design. The plan in [architecture](08-architecture.md) moves custody to a program. See the [interim treasury decision](decisions/2026-12-17-interim-devnet-treasury.md).

## What is missing to close the cycle

1. Create the custody key and fund its address with Devnet SOL and Devnet USDC.
2. Set `PayoutKeyFile` in `server/.env`. This makes the key's address the treasury.
3. Prove Phantom: connect, sign in, and sign the ticket transfer on a phone.
4. Run one real match: four tickets in, payouts out, and compare the balances with `/operator/transfers`.
5. Persist match state in the database. Today a match lives in memory.
6. Refunds on a cancelled match: the code queues them like payouts, but they have not been tried on chain.
