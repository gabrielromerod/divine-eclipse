# Follow a match from ticket to payout

These are historical hosted transfers of **test USDC on Solana Devnet**. You can inspect them without a wallet. The [hosted match report](https://solareclipse.website/evidence.html) gives the gameplay context.

## W01 · Four tickets, one settlement

1. Open each deposit below. In token balance changes, check that each of four distinct payers lost 2,000,000 base units and the same treasury received them.
2. Follow the delegation, first checkpoint and return. The MagicBlock links use a custom explorer endpoint. The corresponding Devnet entries let you inspect the base chain separately. This is a sample of checkpoints.
3. Open settlement at slot 535079470. Match the four recipients to the original payers. Their increases were 1.394999, 3.544997, 1.485000 and 0.425000 test USDC. The treasury decrease was 6.849996. The difference from the deposits was 1.150004.

The transfer arithmetic accounts for the entire 8.000000. The hosted match report separately records 15 internal ledger balances closing at zero. Token deltas alone cannot prove that the server judged each action correctly.

## W02 · Funding cancellation

The room closed before play. Compare the payer on deposit 1 with the recipient at settlement slot 535087717. Their token changes were −2.000000 and +2.000000. Ignore accounts with unchanged token balances and account for test SOL network fees separately.

## Explorer index

| Run | Operation |
| --- | --- |
| W01 | [deposit 0](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet) |
| W01 | [deposit 1](https://explorer.solana.com/tx/aaUdUt9Jkm1qFWz1NGNhVJunWjYV8BU9TgwdYr9Ru3vtJkNFD6gERkCzdPTKs4dWusjXX71YabBYHuaGYifdpaH?cluster=devnet) |
| W01 | [deposit 2](https://explorer.solana.com/tx/3Rp9uj4eixT572WDxxpppU1kyZx1X8qxhESPmBDZH4onpAgR4bCLNWZ2DFa1u5wbDBvdDzp5zegLaEGfc1qMb1JU?cluster=devnet) |
| W01 | [deposit 3](https://explorer.solana.com/tx/1gB2pYArJPeF3MVvBFbSHpBpz5D9cY24j5sdL8GTYMS1zWu7bZzePkfyfYQfYDN4FnL4DNdsG8rcSHKREEUissu?cluster=devnet) |
| W01 | [delegate](https://explorer.solana.com/tx/V8jbt96db2sZ7MASNYg6QrseMPH64efDiNXLThg9Pwc8tGvgadzvYX2ZNYeBq1hjZf3VJ7R16Daw3NrpAvEL6MY?cluster=devnet) |
| W01 | [checkpoint 1 · MagicBlock](https://explorer.solana.com/tx/3pihTxdsD5YQCwFcVLEMJhwzDbL1gmy5SkLn9rxabc81r7fJh1iE2NKBDPSP6UJZhb1Y1NgCNuBjGTvvGqktFFBH?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) |
| W01 | [checkpoint 1](https://explorer.solana.com/tx/RJnzcurYd1gfooPLZkPCymjNnb5NFoPDvFEL41Hg12N31TJgfAUCtaCZP71YEsyu3Fu7NUBAYzF1QLkiU4rLQ3k?cluster=devnet) |
| W01 | [return · MagicBlock](https://explorer.solana.com/tx/32oUXfnMAQgN8rjyaJQo4uFgZ6znurGyq7HTn98HSmd1ZK39MHpJkZeKuGsGUyYBAV9yfryShkTCTmsdtCxryTud?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) |
| W01 | [return](https://explorer.solana.com/tx/3FF2Btv9tsCbTmAyxmGMU8gUYfXWuyV6tag6L5zZ3gKDB7ckn4r5rTkDHqoTQencrfpJXzURLX29yCfRdqRTNojg?cluster=devnet) |
| W01 | [settle](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet) |
| W02 | [deposit 1](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) |
| W02 | [delegate](https://explorer.solana.com/tx/5VnDmCU6Fmm7b6TDLmHANXuyrJap5jyPQSVkswSbaTFMh5CKAEgdMubpeJcUBb6gJwtVmWJK8jGEcKJSTQfC2u75?cluster=devnet) |
| W02 | [return · MagicBlock](https://explorer.solana.com/tx/4Ax9sfQX3wyKVLAzG9RTJpKrANGyn2T2Ty8xsLHDJ1fAaaq3S8Qheo1p9mCtVSj5hR8NHVV4b2FeRoRoa44xdcqF?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) |
| W02 | [return](https://explorer.solana.com/tx/4e39SqpuiEscChyw8GgTVzAsboKGZy9ddaYPxrPETbNPEoWxd2y56iywg3qjUqGAw4TnGKhFvEXr3tT1oiYKbnHC?cluster=devnet) |
| W02 | [settle](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) |

## Trust boundary

The [program](https://explorer.solana.com/address/A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9?cluster=devnet), treasury and mint are distinct. Compare them with the [public addresses](../server/tools/chain/layout.mjs). The server supplies game outcomes. The [journal](../programs/README.md) binds their order and payload commitments. Simulated sessions can run entirely locally. These receipts do not establish the health of a new deployment.

[Back to the game](../README.md)
