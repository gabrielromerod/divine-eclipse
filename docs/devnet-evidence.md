# Devnet evidence

This handoff covers two WebGL rooms on macOS with the Phantom desktop extension. Only Solana Devnet test tokens are in scope. The [native Mac app](../art/evidence/online/blitz/mac-start.json) uses simulation. The [earlier test matrix](22-diagnosis.md#four-seat-network-acceptance) is historical.

**Before funding, December 20, 2026, 06:32 UTC.** [Finalized slot 535052800](../art/evidence/online/blitz/devnet-before.json) showed 0 SOL, 20.00 test USDC and no executable. [The local API](../art/evidence/online/blitz/config.json) returned the expected program, treasury, cluster and mint. The Unity deployment pin, Anchor ID, bridge constants and local signer identities agreed. [Deployment check](../art/evidence/online/blitz/installation-quote.json) used the reviewed binary.

## Verified

| Check | Evidence |
| --- | --- |
| Treasury funding | [Circle transfer on Solana Explorer](https://explorer.solana.com/tx/2skx12hEvyT1waNr3HWYHHfqni4vCdSSwEdtUpgqqTZMM7mR2HAJfcCYgX3tmvH8xFdyP51HnDzzNKVSeqjNYnkK?cluster=devnet) finalized in slot 534183695. The [treasury](https://explorer.solana.com/address/C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9?cluster=devnet) received 20.00 test USDC. |
| Browser wallet | [Phantom sign-in](22-diagnosis.md#blitz-webgl-approvals) passed on WebGL with [Solana Devnet selected](../art/evidence/online/blitz/phantom-devnet.png). The [signed challenge](../art/evidence/online/blitz/browser/auth.json) established a session. Signing a message moves no tokens. |

A read-only check at 04:46 UTC verified the Devnet genesis hash and [configured MagicBlock validator](../server/tools/chain/layout.mjs). Validator identity alone establishes no match receipt.

## Deployment

The [deployment tool](../server/tools/chain/deployment.mjs) uses the treasury as fee payer and upgrade authority. It creates the program account during installation. Send no SOL to the program ID.

| Role | Address or value |
| --- | --- |
| Treasury and deployer | `C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9` |
| Deployed program ID | `A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9` |
| Binary SHA-256 | `98c91ad549b0f33455b91c3117b06a4f918bdc54cc117e4d2bf7698c2efe12f7` |
| Installation budget | 1.179822975 Devnet SOL including 0.18 SOL held in reserve. Both roles use the same wallet. |

The December 20 CLI request for 2 Devnet SOL failed with a possible rate limit and returned no signature. A [manual transfer of 2.5 Devnet SOL](https://explorer.solana.com/tx/bBTJbwUz8qmiCc962srhDHzRZnqkfGqWg9GmDciHCuBc5VKcHTsZjVWNVa9uBrEdyHXB2yxytFrTqegW7Uq8VU3?cluster=devnet) finalized at slot 535053064. No further faucet request is needed. The [December 18 attempts](22-diagnosis.md#devnet-operations) are historical.

[Deployment transaction](https://explorer.solana.com/tx/fCLkk19wYC5ProY5Gbu4xJ2gsWiTMe1uR392xq18fzwGWXYxXBQRu7RoLMpvTJq9whTWxNZ8aeoRQbqctTJj4GK?cluster=devnet) finalized in slot 535057940. The [program account](https://explorer.solana.com/address/A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9?cluster=devnet) was executable. The verifier matched the loader, authority and all 386,336 program bytes, then checked [412 unique finalized receipts](../art/evidence/online/blitz/installation.json). Fees totaled 2,070,000 lamports. The treasury held 1,502,247,025 lamports immediately after installation.

[All loader operations](#loader-receipts) include the retried buffer allocation. The [expired first intent](../art/evidence/online/blitz/expired-buffer.json) never landed and incurred no charge.

**bots-first funding** · [bot1](https://explorer.solana.com/tx/wv6sf2EcHdAwGgMaiRimn2mYe86Kqo6N98Rf4pyDW5gFXCMrPv3BcM668PSJMs59EUEjxXj26QWnzfcDmRHePYh?cluster=devnet) · [bot2](https://explorer.solana.com/tx/5MWEhPCMe48LsZavrk8fgzwTmrLwN39VHXatnXbGQtTwBPWE8vhfgWCbVvzp1qLt8FWG4bJH4GKUYcuAKHWCzt1W?cluster=devnet) · [bot3](https://explorer.solana.com/tx/4d6XAUrzkaRWt9Y2tNZqMAvVrW55TwNKz2f8XYfhbt6ZRXm1QTP6vVR6cWAnCVqmtYesJ7iVbuZAdJfKp6Gb1XRa?cluster=devnet) · [bot4](https://explorer.solana.com/tx/4HsusoHFCkgqJY4YPMhitBwACHYYFCTk2AtLDBBhBL69ZYu5DzTfYWcG7YbecrH4FAGJhWJfRzQUzweiGGMFDjxm?cluster=devnet) [Verified amounts](../art/evidence/online/blitz/supply-bots-first.json).

**W01 funding** · [bot4](https://explorer.solana.com/tx/35kzeWLPa4MqQNWAZXWucoYtrAxJjozqYbtk7Kkd6W98b4ZQHedARJDXZFX3UanBW8ZaxpAXfdci4fwZvw6zVEPn?cluster=devnet) · [bot1](https://explorer.solana.com/tx/fpKscrKdfGXTV2ZQ4i3cbMfg4Uc8BCemDGFv8xZWutS7amZ6z5EBdcv6xGCjroKxkWmka9nuv2Tt2SgL9jKoZVg?cluster=devnet) · [browser](https://explorer.solana.com/tx/27tzZgGvSXbRP6tgC5ztjKRVGH7JWso32ZxqLc8SdJLq9gvANgnWizGwB4GNvqDBRrSJdkWb4owZDGR5zYJ5zP9X?cluster=devnet) [Verified amounts](../art/evidence/online/blitz/supply-w01.json).

**W02 funding** · [bot3](https://explorer.solana.com/tx/5btV3xRHTHWaqB6Nd9Jg8EiUSxfvEFUhuMoYcgTZjm334E2aqP1p9JNGm5QxZzb8aH3CMhh1wTE3AfRy2hMBusKt?cluster=devnet) · [bot1](https://explorer.solana.com/tx/4jbyTjB3wiWXCuHaNvHXXsxkMuGcKNuH7D4wR9h29wyRUBQzSUYqtoMJxVrQDyCeJT1oQwduwZhzeyidXP6GxGN3?cluster=devnet) · [bot2](https://explorer.solana.com/tx/3peCcGmFqvsrUVrJTPsgLCb68P3kYvykCWVGwCBMQXGNMVsGE9kUhtPz2J895xToYKQ2p2UvkrwDyEufzqT3JxbE?cluster=devnet) · [browser](https://explorer.solana.com/tx/47e7s5UqJRNbT2ZautFcwo1dEPRRKNE5TXB31fF7BDs8Mumfx3kzkuhRe5gNDbPm8aLn2JQnbwjJ65ZsUc5mJG4W?cluster=devnet) [Verified amounts](../art/evidence/online/blitz/supply-w02.json).

## Match receipts

**2 of 2 funded rooms verified.** All amounts use Devnet test USDC. [Phantom review and approvals](22-diagnosis.md#blitz-webgl-approvals) explain the independent transfer checks.

| Room | Verified result | Chain evidence |
| --- | --- | --- |
| W01 | Four funded entries, a returned 53-event MagicBlock journal and one settlement paying all four seats. | [Browser ticket](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet) · [Payouts](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet) · [Full trace](#w01-winner-payout) |
| W02 | The unpaid participant left during funding. The single paid entry went back to its payer. | [Browser ticket](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) · [Refund](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) · [Full trace](#w02-funding-refund) |

The [cross-check](../art/evidence/online/blitz/funded-rooms.json) matched five distinct deposits, five credits and two settlement transactions. The 55 event IDs were unique. All 17 ledger accounts closed at zero. Rooms m1, m2, m3 and m5 were unpaid diagnostics and do not count toward the two funded checks.

The [leave endpoint](../server/src/Divine.Api/Endpoints/MatchEndpoints.cs) cancels a room that is still funding. [Leaving after play begins](10-reconnection-and-failures.md#disconnections) forfeits earnings and does not refund an individual ticket. The [local settlement run](../art/evidence/online/unity-network.txt) and [offline cancellation exercise](../art/evidence/online/maintenance/operator-review.json) provide regression coverage only.

### W01 winner payout

The [Phantom player](../art/evidence/online/blitz/browser/W01.json) entered as Zeus. The [ticket](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet) and all three bot deposits finalized. The [delegation](https://explorer.solana.com/tx/V8jbt96db2sZ7MASNYg6QrseMPH64efDiNXLThg9Pwc8tGvgadzvYX2ZNYeBq1hjZf3VJ7R16Daw3NrpAvEL6MY?cluster=devnet) covered 53 economic events. Fourteen checkpoint commits at 30-second intervals and the [journal return](https://explorer.solana.com/tx/32oUXfnMAQgN8rjyaJQo4uFgZ6znurGyq7HTn98HSmd1ZK39MHpJkZeKuGsGUyYBAV9yfryShkTCTmsdtCxryTud?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) matched the replay. We verified all 22 base transactions, including the [single settlement](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet). The settlement signature covers all four payouts.

| Place | Champion | Seat | Ticket in test USDC | Payout in test USDC |
| --- | --- | --- | ---: | ---: |
| 1 | Ra | Server bot | 2.00 | 3.544997 |
| 2 | Zeus | WebGL on Mac | 2.00 | 1.394999 |
| 3 | Pachamama | Server bot | 2.00 | 1.485000 |
| 4 | Susanoo | Server bot | 2.00 | 0.425000 |

The 8.00 pot funded 6.849996 in payouts and 1.150004 retained in the treasury at close. All 15 ledger balances ended at zero. Compare the [results](../art/evidence/online/blitz/browser/W01ResultsFinal.jpg), [settlement](../art/evidence/online/blitz/browser/W01Settlement.jpg), [activity log](../art/evidence/online/blitz/browser/W01Transactions.jpg) and [wallet](../art/evidence/online/blitz/browser/W01Balance.jpg). The sponsor replenished the test cohort for W02 **after** measuring the W01 payout.

[Finalized balances before](../art/evidence/online/blitz/W01-before.json) · [Balances after](../art/evidence/online/blitz/W01-after.json) · [Token changes](../art/evidence/online/blitz/W01-deltas.json) · [Room m4 proof](../art/evidence/online/blitz/W01-proof.json)

| Operation | MagicBlock | Solana Devnet |
| --- | --- | --- |
| `open` | — | [Finalized](https://explorer.solana.com/tx/3Dn7gmnZDp2Z7M6JJMV9EVeyTihKZb3gm8Zw8Zws56ZAAXFbgSYjTLiNgKejE91ZKgg7N5sr2QVG9NimPYeDDifc?cluster=devnet) |
| `deposit:0` | — | [Finalized](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet) |
| `deposit:1` | — | [Finalized](https://explorer.solana.com/tx/aaUdUt9Jkm1qFWz1NGNhVJunWjYV8BU9TgwdYr9Ru3vtJkNFD6gERkCzdPTKs4dWusjXX71YabBYHuaGYifdpaH?cluster=devnet) |
| `deposit:2` | — | [Finalized](https://explorer.solana.com/tx/3Rp9uj4eixT572WDxxpppU1kyZx1X8qxhESPmBDZH4onpAgR4bCLNWZ2DFa1u5wbDBvdDzp5zegLaEGfc1qMb1JU?cluster=devnet) |
| `deposit:3` | — | [Finalized](https://explorer.solana.com/tx/1gB2pYArJPeF3MVvBFbSHpBpz5D9cY24j5sdL8GTYMS1zWu7bZzePkfyfYQfYDN4FnL4DNdsG8rcSHKREEUissu?cluster=devnet) |
| `delegate` | — | [Finalized](https://explorer.solana.com/tx/V8jbt96db2sZ7MASNYg6QrseMPH64efDiNXLThg9Pwc8tGvgadzvYX2ZNYeBq1hjZf3VJ7R16Daw3NrpAvEL6MY?cluster=devnet) |
| `write:0` | [View on rollup](https://explorer.solana.com/tx/2MpSBj71EfgM1gnQzZPNCRR8j5MyuAcL8X9x9mZcUAS22HFoYuLibtZ1VG5QMdMJe666s5ZvEQ2g9zAoANFiEAfG?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:4` | [View on rollup](https://explorer.solana.com/tx/5W87iAfrZxKe9J5Fy6gKgqRSYktwfbyt9TgnzrPt11GT3aFiP8JwgKPPKutGFLtjVGLUwm1XavaVRiJq9mpnB7Zu?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:8` | [View on rollup](https://explorer.solana.com/tx/2f6PeyebR5PRmCmwZvNX2tW6SXMsSinSJy3argWxozaxrcMzfF42EQbSV5x62QbHQgjYKA4w9BKeqMyZm1DyPkVy?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:1` | [View on rollup](https://explorer.solana.com/tx/3pihTxdsD5YQCwFcVLEMJhwzDbL1gmy5SkLn9rxabc81r7fJh1iE2NKBDPSP6UJZhb1Y1NgCNuBjGTvvGqktFFBH?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/RJnzcurYd1gfooPLZkPCymjNnb5NFoPDvFEL41Hg12N31TJgfAUCtaCZP71YEsyu3Fu7NUBAYzF1QLkiU4rLQ3k?cluster=devnet) |
| `checkpoint:2` | [View on rollup](https://explorer.solana.com/tx/3UJhpzkZEy6EaYaYFpTsqXz8Ba6EhpwB8kjkQM3WHDA1MzYtnxu2HZKuwFXZbRsbtzSqD9ZuvCunxvHuwtyfu9ji?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/3pLvDG183CqR9kwP6DU6GM71SW7pMcPiC6Ub4gqhWVysWNEkaX7cxn663LkZEuHJbbqC39ddzoU6smmqVu9fTKJw?cluster=devnet) |
| `write:9` | [View on rollup](https://explorer.solana.com/tx/56AmuVZ6GRSCtjk55xiodpmSjajNZ1RX6yUxB8Bzw7i2Kc8bbSXh1nu47k8SLFPGSZ2ooEJNa6MmXTkcS4ut3jgH?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:3` | [View on rollup](https://explorer.solana.com/tx/4DKN6BGvRz8AtTmeqZF6DQN4i3jx7SMoNakF7yH75mppsLoEobmwUVQUGvBeuTWH5YRjoiFPkgzuT6AeyfEMctC9?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/3orYJBaRpkwbME228FJZQtkQJm5w1vf7BR2zmPzL2cpZmajwQZw4Y2AkAhsi2bvov9qYmrJX4AfGo9VxQRmh6BV4?cluster=devnet) |
| `write:10` | [View on rollup](https://explorer.solana.com/tx/4JivjGaAEYfzdnahQyRAsG918YZFVT2P1AzSrZ1MPXxHE8p2GmYtPsa1U2hghNCFF8GQNCpTBken4uVxyN7JVyWm?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:11` | [View on rollup](https://explorer.solana.com/tx/3RMkpapsMQBx2otHShgQJGkw2d7FKnZMi7TUYGLqDzA2vrNj6Vu8pKHofpcRvFmPBXbywsrhp5SP7nNXHj9NsJzP?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:12` | [View on rollup](https://explorer.solana.com/tx/2nwaytN3RctxBotgkhqpyL2SDSw6aw9bvLK2XAka5MRcpZATZfwbJu6UwgWUBrFo6t5seeZAaMcJJakzTXeApnUN?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:4` | [View on rollup](https://explorer.solana.com/tx/2ovMQuEVaidpQbTbs6DGNVMAGHocs56zd2yPVK6X4ZpQpJukAHLwzkhxYVzz1XMcG6G7stXK9LBmch2MNREaRfFF?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/342YpY2sbgvgjVCHJFiKQ9sK92HtqDk8RA2GsY55avVknA9hiBsNNVdJN91nEu4Ag7cjMpoRUKsWaNe6eptJhSYG?cluster=devnet) |
| `write:13` | [View on rollup](https://explorer.solana.com/tx/2TdfjV9LKbSyeD5sFu2gG7uHsdNXKNdgMKqKpLuinn4PiqTs5nDZypaB3W5VVBY2hwC7q6Np4YzHYZcFmK9sf6SQ?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:16` | [View on rollup](https://explorer.solana.com/tx/27QyDpskjNTzcnLuwzNZYaNZYnBr73NzD156S7rvKE1XymSwNKMRFJmx3o3bpn1gVJinjNPvCQ9d8HNvsoW8Ej13?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:17` | [View on rollup](https://explorer.solana.com/tx/5q2V7fhY4n4j2ztar8hPRfPGMV1MbYTcKSWgRvzQS9hr6jZ1NmvE3sYWhYvKCvQBcEuNJM8XH4DuN4GjeaKTo4Hr?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:18` | [View on rollup](https://explorer.solana.com/tx/5tgWWGmuBGfXt7Fkno7CN9XotqjbReVSUgccpNoERHuHJD4K4pNfR6ZVAnUHPneTc3dixH42RLajqzHUGjF1tE7T?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:21` | [View on rollup](https://explorer.solana.com/tx/2ZyLTxDGEAUwfcP3GbVVmJj9Z8JPcZWqY4L6kuE9dMwT87H64CZBrUEANYAFYf3f7TMYXvAh6xL2i5CL1Pb9pwyp?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:22` | [View on rollup](https://explorer.solana.com/tx/3QhCqyWgzg5oTGamrmCH7bQrwVvE7kW73LT3cN7TUitg7tXhMhMzJ1f39R6uCYbG9zZ16Fup6Xyz6RAtCcii2Sug?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:5` | [View on rollup](https://explorer.solana.com/tx/4W2VEwWByNoUsXqcWLeCPVHNzxS64MXhRKMCJ1ehhj7wHRJRBULt8xcmVtro56gBWfsyXHbPW4U1m4vcRzJhihWK?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/4Fu2dYiBxsa6iqRueRQfXnA3wgWFCuunPojgh2wt9br3gvLPijT5X1jFV7i7fKDo3C63JbZNPk2KcBxyjFuubuPf?cluster=devnet) |
| `write:23` | [View on rollup](https://explorer.solana.com/tx/4sTTrrvsQtLCrt3JHa9ecY8fseari8buJhhy6bLDfV1RpWioNWGwrrNB9F1sKhz5nebKXmcHhnZgdt7Ad58Bjnr6?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:24` | [View on rollup](https://explorer.solana.com/tx/29knMQF2FVJjdb4xgX3CVdeE3KLDKJ5xR6DLkdZxb1KvBq5Fnf9yKBJcMqmXHVKVq7N7iEoJSAkCrtARVvc2GPV9?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:25` | [View on rollup](https://explorer.solana.com/tx/5XWcg3n5LqYKEjqUCuwtSA6m8YyPCmASWTcHQxQ4nXAoUaMPCFGzg9eAmCUQ2AdmJpAYxUFse86AfcbScswgZnC6?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:26` | [View on rollup](https://explorer.solana.com/tx/3Ln2s9L888K8oQwsEQhZh4HNBXvqpKpLdrem3TLicN1gL1c4jxr43wWait3LM7cWmXNecbLcS8jHJvDE6MrqVJAP?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:6` | [View on rollup](https://explorer.solana.com/tx/66C77m3h9sgwA5Q86UPQT4pQN3Npg7oCTNhCP6BXtJj8GFpYKck32XF8ch9dT75PR9eCHjS5SPrkWb7itpVrsDfS?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/2em3bRV5UtC7mLrQD3fWEWxS2Mqdc3iuZAEgv1XSGZcDjJCfsRsWbLPK2aqVHcRx3CoKM5QoSMCKitmxU7roz2eZ?cluster=devnet) |
| `write:27` | [View on rollup](https://explorer.solana.com/tx/3xgqkoJiT3rxLyyJSyZwb7hMoq4GRLfHaEDoEMgg3i6hpkt2z7Qa51cdP8NAS6T7qERWGEchYyUbFiPHYrVpSGDS?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:28` | [View on rollup](https://explorer.solana.com/tx/432KU818M9KG5aiEJHWqsWYajZbtaC1cFyQ8Qf2qKKvheAYRTLKP6xVjFxVNH8tL8H42pdbSFZ8ZNnwJXFEzrptA?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:29` | [View on rollup](https://explorer.solana.com/tx/4FyqKZHb1Q9oqg7YsWrgYBT8zUPFQHWCtJ6xX65wCtTZBKDwr3Cjh2pZyUv4TBh24z2WdaFmXPPuVuWjV5h61VX3?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:30` | [View on rollup](https://explorer.solana.com/tx/2n4bWNW7QCkofgWiyZAagCawZ3bdR5Lkytq23AKsLCgTGccpSg8wwmySk11fFNEu8FtkRPusTidEXgSTAiQfq8vH?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:7` | [View on rollup](https://explorer.solana.com/tx/3Dj1TNHvubPyi1d1eLsHoAmMjkmiVTAGAFMdFSNRkDFuLDDjsJpsxeUhVbVY1e1pdB2TZMegzgwWqQcxPWhDg9NN?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/3UcR2evWeb8nhfqobbfdaHyTNYVJLGSU1eVRAiqz3p4x4XGNz5uX3FQfJayg9htxjTdXHjAFfzzVzUQst13nABxj?cluster=devnet) |
| `write:31` | [View on rollup](https://explorer.solana.com/tx/67nXgAi7PSHepSYg4Wmd34tkcjXDHHLBpdFguCeRZm3AcDMbJRbuP2xX9Y9Rchh6MHfYjD9ivDtkFWbCxf2VGjLX?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:33` | [View on rollup](https://explorer.solana.com/tx/gPniKrxLUC5YTyLsUAgubTkrZ8zXuXcRPPgGjd68Wty5qs5XnU8otiZQzy1LwhD6GegdWSmLGXNuSV3xovvMpNP?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:34` | [View on rollup](https://explorer.solana.com/tx/pat5nKr2sCo1Gj26Qsv9e96amrtvE3N4pgTkSUKFyhQmYHjbAHG4J5wM9VU9mK4sk7iufut3Kk5NmS5Yj7Sw6t4?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:35` | [View on rollup](https://explorer.solana.com/tx/4Ry9dmbPTZ9Kgkzf4PL26LnzJqQZZjnYq2BmD3fvHJKGpS9e8WaJANdjTdUpo4CFm58rs7qWgXF9NrErkLXu9Xrz?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:8` | [View on rollup](https://explorer.solana.com/tx/3QQgdqHurZSxbTrcDP4MpMJC5o4RYwuJd1sx581TMo6XMrBZCnvUp1rFEVAsa4Z8wSZ998aDyYye3Ns5vPq9vuTJ?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/3FiQ2ZRCsSQRqt6SHWh4beqD4k3DrJgk2WPZT33ahj9Ug6RKRqvN5jQNopJ13itTfq6S85Hbdo5iazKL2BmRiesP?cluster=devnet) |
| `write:38` | [View on rollup](https://explorer.solana.com/tx/42vEcbK4nvwWZbckUKSQWwWjK1gqx11BTxWUGokSFPwuYd8iTZkjh4j6Soe6tGDXeTgxW8owKtM9rvNyXzg72qvV?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:39` | [View on rollup](https://explorer.solana.com/tx/2DNP4FJKLLDihtuqKMWxUXzrWPXJzPTmEim46Ekkrm9B19JK6wJ63m6nFuETXvYbcurckzA2rjSa5uf1cEn4miQd?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:42` | [View on rollup](https://explorer.solana.com/tx/4wyxj9814wFyrBBeZC72hN7REncfcaeS2tgQhFKGQmJ7R7QpDvzmGmH6Hejh4X1N6EwqD7BZkF49b5KU8cSeKpib?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:43` | [View on rollup](https://explorer.solana.com/tx/UNkMXf6BVEV4AEHdHYMzisnmY4RKL5wGFv1PDh59io9B57hiBUpGK8YcgePCxWReHCQy5PW2xLxRus9d89mMiH6?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:9` | [View on rollup](https://explorer.solana.com/tx/BnBzPXLHEQKbc3ymprRNjacnxvGJ78HMJdj412GDZ8pqFPVNNVUb7kmz6wYeYxgkhGtdnaXmgYu4chRcUfcFav9?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/54YM3jUBi7QzonEhw1UzR1hD3VeEATxJmic59TcHU7YtjytQ2BAiz3YofLej9taRRpjenyXQrosQXj4qEqZa9gD3?cluster=devnet) |
| `write:44` | [View on rollup](https://explorer.solana.com/tx/2AQQYrd7x8Yto4DFuSj6zdEPPuBhFcDVbBDQJsu2q4hWq8wfDLtyy4Yd4WU1n1AH4EYrB2UfSdDEvF1tJACPuZFx?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:10` | [View on rollup](https://explorer.solana.com/tx/4fo5rkitLpkx293HQC5VXyo5gzEGiSueKX2gddeHtTbtgF8ZEtVLSXjNLMQgz7TfQu9JJEypen1DeM3ragq7jmjW?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/4GkEe3t8JeyazkkkHjsNSh62QNfAHWLQjjcD73uSPXJwJTnZ9oSahRiEFhBMcjS6uCpbRyYKPDEjgs2EYysxWZfn?cluster=devnet) |
| `write:45` | [View on rollup](https://explorer.solana.com/tx/FVAxqq1E4BGnocWzACAgc4VvpDHBaHfGBexrGtvS8AbSxKKDco1WTN1uSBhFKsPcKus74gLvra5HVzeeXj4WxV3?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `checkpoint:11` | [View on rollup](https://explorer.solana.com/tx/39S4g796kPXxKf2suFnob9G93cjEQ4sxVtoPJZzipchGa57fwuoz3u4xiJqqrBjTkrZyanzpJpnSDuv1wZxoK5Zh?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/4JFyP7uyqr9AfGAj6qwLvT6gE7AZbMUryJwGC1CJmUG4V3RcY4FSsyaxE8VWq48fRkThDaRAeZq8f4H3RZh2WBTb?cluster=devnet) |
| `checkpoint:12` | [View on rollup](https://explorer.solana.com/tx/2y4mEBSwZKz6UKsYTZd858Fp8vhnvB3tgXSvCEtUbDmKeUbE7np7zTNVmbfziRmgFygJA42oauRaNh2dyP3uMFkr?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/5tVvzMExeoEdXPosZndCAbV8SgYQuJq62FqZqNv2dnrfoBZk7h36y86pfVLTTvFkxo76SedrBY4mZupEjUbsuLzz?cluster=devnet) |
| `checkpoint:13` | [View on rollup](https://explorer.solana.com/tx/2koeBBgy7P693wUmUnB9wqgHoBBLUGvf9q9qjF7Br5iQ2r228JyDk4hLSTZoSrusWLkT33edraqH93BTd4wh1wim?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/36Qnvv4f4PJt3RiHQSyod3Ak6FJeFtco1qnb9riQpddRjZsYexKj2sLxFGD7UmnQ91BV9FhhGfArvhzhsgwpGxVf?cluster=devnet) |
| `checkpoint:14` | [View on rollup](https://explorer.solana.com/tx/2no8X61STTnvdysn1Seu8nCxjL7q6brhfenWJvLSTFG8e2crtRxgANUzUbevNRHRUcUeW1hDrBSQzdd5ZzZVrdKx?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/4jqaPKReDPhQiVi8KXYZAEkPtEZeQsAqXKPe1FCJfDCyqwb18cSggaxXyG8p48YucJYQNmJKRGAKicxQ3zweKEqx?cluster=devnet) |
| `write:47` | [View on rollup](https://explorer.solana.com/tx/3yXX5DdGeuyULshTsXYP2MRhE1bXUm3cWXUMGBahWmCKkCVyTQCBBy8B2Fu3QoopxnNyomGYnodXtP17dDZftbSz?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:48` | [View on rollup](https://explorer.solana.com/tx/Fbiy5QjRqmKjspSuosAaGSPmq2pVNpEMP7jKZC9A2QCfLACBPrh4TWDM3Q6aJCToYw6FCnB8FDLns7HJcErLShG?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `write:51` | [View on rollup](https://explorer.solana.com/tx/4CMVtMiH13E1FZCAwt8XhwmBe1U3fA2UpWWDf25Zb5QNwjJpB5PFa7nXvdRNC3EV5WxpUNSMDF5k7DhdxwPVe84P?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `return` | [View on rollup](https://explorer.solana.com/tx/32oUXfnMAQgN8rjyaJQo4uFgZ6znurGyq7HTn98HSmd1ZK39MHpJkZeKuGsGUyYBAV9yfryShkTCTmsdtCxryTud?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/3FF2Btv9tsCbTmAyxmGMU8gUYfXWuyV6tag6L5zZ3gKDB7ckn4r5rTkDHqoTQencrfpJXzURLX29yCfRdqRTNojg?cluster=devnet) |
| `settle` | — | [Finalized](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet) |

### W02 funding refund

The [WebGL player](../art/evidence/online/blitz/browser/W02.json) paid one [2.00 test USDC ticket](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) with zero armor stake. A second, unpaid client left during Funding. The room cancelled before combat. After [delegation](https://explorer.solana.com/tx/5VnDmCU6Fmm7b6TDLmHANXuyrJap5jyPQSVkswSbaTFMh5CKAEgdMubpeJcUBb6gJwtVmWJK8jGEcKJSTQfC2u75?cluster=devnet) and [journal return](https://explorer.solana.com/tx/4Ax9sfQX3wyKVLAzG9RTJpKrANGyn2T2Ty8xsLHDJ1fAaaq3S8Qheo1p9mCtVSj5hR8NHVV4b2FeRoRoa44xdcqF?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app), the [refund](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) returned exactly 2.00 test USDC to the original payer. The reserve and residual were both zero. All 2 ledger balances closed. The token refund excludes the 0.00001 test SOL network fee.

WebGL went from [pending](../art/evidence/online/blitz/browser/W02Cancel.jpg) to [confirmed](../art/evidence/online/blitz/browser/W02Refund.jpg). The [settlement and payout links](../art/evidence/online/blitz/browser/W02Links.jpg) share one signature. [Activity](../art/evidence/online/blitz/browser/W02Transactions.jpg) shows one debit and one refund. [Wallet](../art/evidence/online/blitz/browser/W02Balance.jpg) shows 2.00 test USDC after settlement. The 26-second funding period ended before combat, so this room needed no periodic checkpoint.

[Finalized balances before](../art/evidence/online/blitz/W02-before.json) · [Balances after](../art/evidence/online/blitz/W02-after.json) · [Token changes](../art/evidence/online/blitz/W02-deltas.json) · [Room m6 proof](../art/evidence/online/blitz/W02-proof.json)

| Operation | MagicBlock | Solana Devnet |
| --- | --- | --- |
| `open` | — | [Finalized](https://explorer.solana.com/tx/3iJpxWS1sSCU1AS97YvfcavCj2UiDfe9YdBTaX3hLzdLMnaUrZ2TvnVmPzkCK7UXPCLuuzHd7NsXGrXqwXnZjVXS?cluster=devnet) |
| `deposit:1` | — | [Finalized](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) |
| `delegate` | — | [Finalized](https://explorer.solana.com/tx/5VnDmCU6Fmm7b6TDLmHANXuyrJap5jyPQSVkswSbaTFMh5CKAEgdMubpeJcUBb6gJwtVmWJK8jGEcKJSTQfC2u75?cluster=devnet) |
| `write:0` | [View on rollup](https://explorer.solana.com/tx/5ZFizb68Tr4CMowdift6LtDuqYf15L7udHCg5nyZPmja8rXD2DZFEtHdP3gTpWDnQ83B5iPKB8xwXtuQvRCdeo6E?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | — |
| `return` | [View on rollup](https://explorer.solana.com/tx/4Ax9sfQX3wyKVLAzG9RTJpKrANGyn2T2Ty8xsLHDJ1fAaaq3S8Qheo1p9mCtVSj5hR8NHVV4b2FeRoRoa44xdcqF?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) | [Finalized](https://explorer.solana.com/tx/4e39SqpuiEscChyw8GgTVzAsboKGZy9ddaYPxrPETbNPEoWxd2y56iywg3qjUqGAw4TnGKhFvEXr3tT1oiYKbnHC?cluster=devnet) |
| `settle` | — | [Finalized](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) |

### Unpaid diagnostic · m1

The player declined the wallet prompt after Phantom could not simulate it. No player or bot deposited tokens. The [returned journal](../art/evidence/online/blitz/m1-close.json), [player receipt](../art/evidence/online/blitz/browser/M1Settled.jpg) and [finalized wallet balances](../art/evidence/online/blitz/m1-after.json) show zero USDC moved. This exercise exposed a [version 1 receipt lookup issue](decisions/2026-12-20-validator-receipts.md) and counts toward neither funded check.

[open](https://explorer.solana.com/tx/5ewFegLkCxFgGTFZZjmAwr6xbKSY4CF1R8ae1Ks39ghxh5TSPAsRyhg8nPKPaTvWy71u6jMCEAWFQueUz2Yyzbjr?cluster=devnet) · [delegate](https://explorer.solana.com/tx/3a3njpWD9jb7WKLeZPY1BoAs9fF3jKWhajzBRwNEXoevgN1uAnZPcrUwGhkLrZiheEyiRxotDQ9QMWzVMq41ePB5?cluster=devnet) · [return](https://explorer.solana.com/tx/32R23ggwNxcKRCzfNfsfGs5svcXZBuuvT77zfkN5Zdv1JBb2uRmC8aiJvUk36PxpZdxmtaAFSybwL5eT64Vtec7?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) · [return:base](https://explorer.solana.com/tx/1RDvSDT8e22GPhUARiEWwRnHv7ssxrmLiTZWbtpsriRLFJBvvHGTrC4iCqgDa5a1rgHdqrXHXnnuXWL8Hj6YPzZ?cluster=devnet) · [settle](https://explorer.solana.com/tx/4upywiieKb5jNgTYL1uwn7X2uuLzJAn4qjxjm7Ms1dXmepLW9cdbMsavTjNbNSJcutR6TMUhFFiJBciL9iuUxmyS?cluster=devnet)

### Unpaid diagnostic · m2

The same [2.00 test USDC request](../art/evidence/online/blitz/browser/W01Request.jpg) passed independent Devnet simulation twice, at slots 535072053 and [535072127](../art/evidence/online/blitz/m2-simulation.json). Phantom required a separate risk acknowledgment, which was left unchecked. The [room](../art/evidence/online/blitz/m2-close.json) has four zero deposits. [WebGL](../art/evidence/online/blitz/browser/M2Closed.jpg) and [the wallets](../art/evidence/online/blitz/m2-after.json) confirm no USDC moved. The new reader recognized the commit without intervention. Neither unpaid room counts as a refund.

[open](https://explorer.solana.com/tx/2t4VcRyhcgv4CPmCffiggZW88Etc8znrokEZtr6hAhNdBGQJAu3nCWcoszqcS22Jv5jYWi5Gt41wemMy9W5inQ2w?cluster=devnet) · [delegate](https://explorer.solana.com/tx/64TQ1XwdUj6YEJ99imuSE7CjfwbA25d7ZFZuXGua6bDKhjamwad5jJHNr8xSUQ6ZSU8kso4EAt6XkhXhVq6Kfpn4?cluster=devnet) · [return](https://explorer.solana.com/tx/5beL6svtbdRjVVDGXqCT5YAVffFaR31eZzWpuowZEokTFxpA5QKmkRoKCi5mbXwB32ddpcimDvMk5G5YWZ8XUHN7?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) · [return:base](https://explorer.solana.com/tx/5rj2C6YvHdFCsVKjwHSpBToFE4K3TqGqubBe162UFDsC9HAMsNpZrgVCZiB5Wb8DeXfaHPuR1oEFPNW8nQDmTJvL?cluster=devnet) · [settle](https://explorer.solana.com/tx/Lz6Z9fEUZS1Qo7DE8Vnsf35K13FVfvtkYesTEANdsoko3NwnGDzsdB3Zz5VkbX2A8bMsmyptUTkTPdFn9qrLd31?cluster=devnet)

### Unpaid diagnostic · m3

The owner authorized Phantom’s extra risk acknowledgment for independently verified W01 and W02 tickets. The [Devnet preflight](../art/evidence/online/blitz/m3-simulation.json) matched, but the browser driver looked for a button where the wallet showed a text link. A fresh simulation failed before submission. There was [no signature or charge](../art/evidence/online/blitz/browser/M3Closed.jpg). The room [closed at zero](../art/evidence/online/blitz/m3-close.json). [All six balances](../art/evidence/online/blitz/m3-after.json) in test USDC were unchanged.

[open](https://explorer.solana.com/tx/4FBJ8amitAadF6ZcDxXNJuYciQ3xWjNGNKMQKupeQnPBEhM2kZbH1uu8WAxaP5c9Y9FWibPx5UE62KWHmnSYTEni?cluster=devnet) · [delegate](https://explorer.solana.com/tx/3S4VPYWZD5uVp5r8KU4fvSxqjVxncGCtsTNa1aaRX5FxyUS4SUBAduMxUAVyLy27KFtns9ujvc4ybQGZUNPdU5Ve?cluster=devnet) · [return](https://explorer.solana.com/tx/2MtibpyFEnQRoXKg6Ge3PW3ym9hPAkxh9kEnsF7JVwSeMzCJ7aa4CEFnnDigb8GymZicXD3R9TuFAN48Wphp5G1P?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) · [return to Devnet](https://explorer.solana.com/tx/4QQdyNLWmwB8pVcfj4UYEXUHfoEY6Z7Rw7z3C5yJCxWACp96TrAEZMtnwv6RYqzktMDPyhiG58U91GktaVFGsdc4?cluster=devnet) · [settle](https://explorer.solana.com/tx/AteUPowyoLbhXYQFunWNjoPJ82gPBzbgvFmQaLrFnrNKiK2YVgEhZnaFqvMoBFGaqjcUVXn7cZN3SwcWMxkurR9?cluster=devnet)

### Unpaid diagnostic · m5

The first W02 room closed before the test driver could finish the wallet review. The [preflight](../art/evidence/online/blitz/m5-simulation.json) was a simulation only. There was no Phantom signature. The program [closed with four zero deposits](../art/evidence/online/blitz/m5-close.json). The [cancellation screen](../art/evidence/online/blitz/browser/M5NoCharge.jpg) and [wallet balances](../art/evidence/online/blitz/m5-after.json) confirm there was no charge and no refund. We exclude this room from the funded count.

[open](https://explorer.solana.com/tx/18nbDFagjp2peR1U3SBA23BoRkV8vcgwgbbHrghNamapwqQWZvgEnFuuWcD7wBg7dL3BMuK6wa7grNDbusPHwFh?cluster=devnet) · [delegate](https://explorer.solana.com/tx/3CTEdS8izYqeYzW5qFN8MJtb29Ubg6y5cNCy9nCKkUXSzvvewFiZSFgXWxPo8DRdQsMdpDYhakjkWnQ8mJ4tQX9P?cluster=devnet) · [return](https://explorer.solana.com/tx/3x1BaYZFH1JUSxPsdn6AC4pzvRLCwGJfHDTUyo9J58nqdrEvdCJ9XCadBdX74Tpv6vWEi8gmFZNXfFeBA9N3DLWk?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app) · [return to Devnet](https://explorer.solana.com/tx/5MYvJvPwUAZbzpZSZZYBdQfafKDrEZgmHv6PshuyfN3mFDXcETRQgA72PD7Vqf3v3NWqJ4Sdupn4mP7iNyCGw2KF?cluster=devnet) · [settle](https://explorer.solana.com/tx/63fQ9VVjVwDNrLMbQpPiMov3jEd5EM5bt7FQR6Q7KTmCrZ1hZKPQHHQBH3igujsQtg7joZwsRdnjzPz1M4E7hAnH?cluster=devnet)

## Loader receipts

<details>
<summary>Show all confirmed Devnet writes, allocation and installation</summary>

| Operation | Finalized slot | Explorer |
| --- | ---: | --- |
| buffer | 535054426 | [Transaction 1](https://explorer.solana.com/tx/2de3cbswCMpKzSd9ciAar9U1u4CnErMvdXxSnUnW6VvxqdJ6MjTkPJNktSsoHjQRXjhKhwUE3MsKzqBj7KpksKcu?cluster=devnet) |
| write-0 | 535054433 | [Transaction 2](https://explorer.solana.com/tx/GEFRN7BgTt2wkbkTxCkTZPzsAga2YBzWp9b45Guce6vVtVW1MBRULomqVXajwXPw45aya9KZ7TA557pwKrrSnf1?cluster=devnet) |
| write-944 | 535054440 | [Transaction 3](https://explorer.solana.com/tx/3Xu7MMWSEahH9Zqa86M2eF9TgggTEVy2USG3BjnDjXgdEDHXTGgcxuH44nGx6HRqsic7G6PJiGsH5zHLeT3byrqZ?cluster=devnet) |
| write-1888 | 535054449 | [Transaction 4](https://explorer.solana.com/tx/2KGYaBPdUUrAgib8YjVgxnH9JekrhBihpiLz1m5u2hJjuwbSwrCxUUE7uPErsNEYE4RbgHGbr7jmRgUY5rzgpD47?cluster=devnet) |
| write-2832 | 535054873 | [Transaction 5](https://explorer.solana.com/tx/xtHDSCnbijxDqRz7723THTPdvAdUUHuapiVo5MwDSX4pYtVqGa3f7bHcxXthGhx1wK1bVksPNwsyW9GVrBzTc9p?cluster=devnet) |
| write-3776 | 535054880 | [Transaction 6](https://explorer.solana.com/tx/4TscBQvzqejHHpnMnDqfRPQu6gAU7b3NRuXX13vKZ8G4SqeCtAZ1cLhba2DUfYC15GykB3Voe7yxWUzGWnuZrojX?cluster=devnet) |
| write-4720 | 535054888 | [Transaction 7](https://explorer.solana.com/tx/5jnnSfgykGmY8FfriZc9wb68aY46g5ywtBZveqSMNjxXo9gUtQS7FDrpqQef13ZGhyUcc5q8dtxKmSSBLFAjiggG?cluster=devnet) |
| write-5664 | 535054896 | [Transaction 8](https://explorer.solana.com/tx/3pSjbsashC14M6TAk7w4cYbm65YwxoLspah1L4Udr3e8NEQhYSqMUBxFK9soAhWF7PAUE73f6Vs3bkfwvH3BoiMm?cluster=devnet) |
| write-6608 | 535054903 | [Transaction 9](https://explorer.solana.com/tx/3aCYemgda7gjkaxhmsCRbunMuPc31E9JhBiWREhzTTeBS9zLPx9f6x3AvbhS3R6jkJwDaRkhvKFP7PXrGmigTMRp?cluster=devnet) |
| write-7552 | 535054910 | [Transaction 10](https://explorer.solana.com/tx/5eJM1xHJ1NU3SVHcTB8sYPEg1gPH8ibzFZtGWZ8xeRvfPHSiGerd7zttAfsYweBXnajjyu6Cd2oY2EeoA4sCGWsH?cluster=devnet) |
| write-8496 | 535054918 | [Transaction 11](https://explorer.solana.com/tx/3yWBqD1dsamgZuCjRPxVYC5oeH1vxWHSPzzbDHAPLyT6f8AY5vo319w351cRjBRSddLn2BXiAPfDZ2wJTMyPyveK?cluster=devnet) |
| write-9440 | 535054925 | [Transaction 12](https://explorer.solana.com/tx/4hAp2V85qwf6h6ZrwWf7jBC6DtUFcC17h6sNwE2wVrWbBw6FDHfDbr8XQYmoN9iL9X4GKFDQXYhk7rE7dvDLcT9b?cluster=devnet) |
| write-10384 | 535054932 | [Transaction 13](https://explorer.solana.com/tx/3oF4mcCw7vuL69BQ3FTjxcKkhTmQWCzb5MadXeL8FvGoK54svZAWK5jrAUs9xAbB6GqMhuFbBkrxLTiXDkMZsJsz?cluster=devnet) |
| write-11328 | 535054940 | [Transaction 14](https://explorer.solana.com/tx/TY65uJfer1yrMznYy6qYZ3awBTNTVt6UF6Z4MtQaDPJJGtBfNu3JpStHonYR4wytSz1zL1Jsj29QVQ9WNzDEgQh?cluster=devnet) |
| write-12272 | 535054946 | [Transaction 15](https://explorer.solana.com/tx/4tBUqoNRK2C12tcr4DhQuGAgpMehVC9e3pNgDHeSdsB1NY9nsQHBdAMAQXa742W9VxB85x5f9sBRv5ebefAs7Mek?cluster=devnet) |
| write-13216 | 535054953 | [Transaction 16](https://explorer.solana.com/tx/3buNNhXtAbCBGiN8tSK1GNurPKejn5DXktrg4ZvTdxrfssHZf29JQPwfwk3s8Km8y2ZSQm5H9cXf6t5bmyPAay44?cluster=devnet) |
| write-14160 | 535054961 | [Transaction 17](https://explorer.solana.com/tx/kLJSVpvMr6vxc5wnsfSDo8fbDpGExydCpqx9HShHeLQbPAwzQhoTNkrM2Dj81HGbBUB5a95a1Ys9cbn94CY8j2x?cluster=devnet) |
| write-15104 | 535054968 | [Transaction 18](https://explorer.solana.com/tx/65L2A1RcJiUGuaE1UjLb2Dhvn8Y9FwYUWrwJyPDd3iK6h57mUJ7q2EhUyW2NS4CEieeDowoxjFr19SGtiGmxLn7k?cluster=devnet) |
| write-16048 | 535054975 | [Transaction 19](https://explorer.solana.com/tx/24zN6fduryKSYT8KsbsPm814yWf1dnuSMUjviNVH6fKAHQcr5pj1D9yosX8Pj47ezG6nuDP8uQJBC3QDJxRsBX4y?cluster=devnet) |
| write-16992 | 535054983 | [Transaction 20](https://explorer.solana.com/tx/4DkyK67g8kYdYejdGfGM8X8at9onnfiq2F2wG5knxw3UjK7LdWmkczBYiiuXjWZHjJBprdYSdPXxxqbowcqmp8Yn?cluster=devnet) |
| write-17936 | 535054990 | [Transaction 21](https://explorer.solana.com/tx/p5A5XydqhvRU4hr5FjdRBo85uChQQNAJn41T8XGsadyxS5R4FTq3s6pDzhmZheXQLfShryEAcDAi5PSBSmUVQkz?cluster=devnet) |
| write-18880 | 535054997 | [Transaction 22](https://explorer.solana.com/tx/b5XiDYMS6uGGSkAm15DCbyAq8M2WcMYanxZGXQcicCJTnviShxocxo9LhozmCYc7M9vXBMZDAnQrPN4hL1zVeYS?cluster=devnet) |
| write-19824 | 535055004 | [Transaction 23](https://explorer.solana.com/tx/382N5qRswpFZ9j7mMUwvKT7KW3ZPtwWxMNouNCZxncjtBuFRnHzPsa9KTKkdW2Xnnp2trQw3jRMDG3ABuH3EvEka?cluster=devnet) |
| write-20768 | 535055012 | [Transaction 24](https://explorer.solana.com/tx/3YCpE6gG3gWKvHEW5xM6hKC8YhNFqAVp1fWFtkGiZrPVRRW3cCh6rWP3xduwLh4YJynsqca9QCi8x2fZoy8iPUkR?cluster=devnet) |
| write-21712 | 535055019 | [Transaction 25](https://explorer.solana.com/tx/5BnUqHYz6V4r6dgu3LwVyE9jCM4JTheRehnWiKvTFY8nzny2TJnUTBapQVWfThgDpRyctPgCMN9wAmyawYDJqFdM?cluster=devnet) |
| write-22656 | 535055026 | [Transaction 26](https://explorer.solana.com/tx/2s46zhr8iCvyBB81qe1jVwLPPLBC5FkqmzSKrweTAFvKQWnGvw3SW1jFKRCJaJXxzCpKLw3X5yZjtoy8yG6cKMs3?cluster=devnet) |
| write-23600 | 535055033 | [Transaction 27](https://explorer.solana.com/tx/67V3xpGV6eHK3rxbQ1jewUF9b5k7nsSqLrKvv5aYixq2XPsirJLwuBgN3ez16m5iuh7ZhepTMxmJYsoCQbFQFjfV?cluster=devnet) |
| write-24544 | 535055040 | [Transaction 28](https://explorer.solana.com/tx/61NqKLoiHhTLwy4hmR5vDaCJrKKcg64p6HYZgnAf6FXvLRGDTeugSwfuydZSzz2RHFvjpyFu2ouFvNbf9whr4FzP?cluster=devnet) |
| write-25488 | 535055048 | [Transaction 29](https://explorer.solana.com/tx/545H9QiU9BYkLbs5XibjbZWJeHDXZuqgKqczYoKQLUvCVvSP9ypG73fxawiKp4XvjuJjQXhCNaN5RceRhtAcDDNb?cluster=devnet) |
| write-26432 | 535055054 | [Transaction 30](https://explorer.solana.com/tx/4Nu9BedZGoha7NoCLYja5P2nDnUiwy2zoDSV13DcLNLhCCahBUjXEUiySMb31hGZvQuQfNuPDfmWG7qExZomWsVT?cluster=devnet) |
| write-27376 | 535055062 | [Transaction 31](https://explorer.solana.com/tx/5RGTYqWgc3WMTfAMG858UCzUFjrAvxhD9h2Cdg9fJR2cJABW1BoBbrDjwX23SvEF8ofQX1J2XUxqNjKPLoryV8ec?cluster=devnet) |
| write-28320 | 535055068 | [Transaction 32](https://explorer.solana.com/tx/5M5RugiheqfSk5tU8qYpJDVikPvr1mqe8STUT1jm6yDjwjMz5wMceQbhzMQWc9kxCBTESYvAcwPitQdjqDonP1gv?cluster=devnet) |
| write-29264 | 535055076 | [Transaction 33](https://explorer.solana.com/tx/2QwsMqgQVMWBuAYvYreY9QP23cuhp1NX9N3nWWMtn2MUFRaKqE443ZnDzko4oTukB2nVWRGmZSn6WRY2pKXRvUpA?cluster=devnet) |
| write-30208 | 535055084 | [Transaction 34](https://explorer.solana.com/tx/39m4ovkpDsoUmQgNUXpxUVa5K28uFEpxVWLkAvwfZzWZMsSPeueCUrp6wFiMaqAiSxrCTzQhCm3kScJteixQQR3D?cluster=devnet) |
| write-31152 | 535055092 | [Transaction 35](https://explorer.solana.com/tx/Zjz4KFwhe57qhmtt7nFKVNoA2ZEWugRnCYCGseJQ8gc8SbFri4b4EgVpdnbkfdaucaVrHPaXGk42vLh6ZEPuics?cluster=devnet) |
| write-32096 | 535055099 | [Transaction 36](https://explorer.solana.com/tx/4WyYvcp5ira3UQfNBQccPQACcprnNBcYS197u8w6Mc8iH8Yce1WixiYJ4SQC8RREj1XEVkLj9odDdrtT6LefueXm?cluster=devnet) |
| write-33040 | 535055106 | [Transaction 37](https://explorer.solana.com/tx/5XNiVRnmxFGB2BJAXTF25bQtTjPKyHUmfKZZRts5VzE7xTJ4iTuT8YsNQg6yy7McEwMYCA8xq7eqTL8yA5LYPQze?cluster=devnet) |
| write-33984 | 535055113 | [Transaction 38](https://explorer.solana.com/tx/5zMnafmBX2hjDjZUcdvigVtcr2UGLYQGAXcBtCBRcm5mJwMcrSX4vC3CSoFJoisSXquuXQ1UUwFysiPRg39bqpSa?cluster=devnet) |
| write-34928 | 535055120 | [Transaction 39](https://explorer.solana.com/tx/2diF745z67aZ2nHzBH8hZ7im6NN1Kp1io9LxYPSgYbbi3vrv8HPnMBPhgJULjNApWv4KXckgGUeM6m4Fx36WEnHT?cluster=devnet) |
| write-35872 | 535055128 | [Transaction 40](https://explorer.solana.com/tx/2kSg7sFBszzKCh8bBfdrtJwtkenhGQRxd57JD5CP4M5w5xT7CCtZA3fRHoPztFK86VFxroGq61VF1F6HTQtVfmt2?cluster=devnet) |
| write-36816 | 535055135 | [Transaction 41](https://explorer.solana.com/tx/4hBS7jAygHkaC35p7Ee9y7mmNFWEjecKXLa1HwVggLnASdWAmhrkXGjeVaG5w3RTNnVwRnGydBAycPpSM7PX7mHZ?cluster=devnet) |
| write-37760 | 535055142 | [Transaction 42](https://explorer.solana.com/tx/5M8TCoefwS8iCLuB3hGht7Yeix1Kr1nts3pcLitTJPZvFf2dyiWwsg38VPKQ4d2NGEZLkkNxDNxmKa8Q4bHNgvrD?cluster=devnet) |
| write-38704 | 535055150 | [Transaction 43](https://explorer.solana.com/tx/4ng9dFnfX5pcUsiMG8PAvogDBLs5uG8VvxhsEKQ2a8Ry48SiycWmTVuGN9TJEi59sjeqWhwMiziNoubehRFWyUby?cluster=devnet) |
| write-39648 | 535055157 | [Transaction 44](https://explorer.solana.com/tx/3ajJ1AxhKtomChMnzUkHRqJvHVChkG7ty3mpWAzkoXm6XHTYaJq1atG1nB8FjTxeUep8S6xhZXFmbcx1KB55nbz7?cluster=devnet) |
| write-40592 | 535055164 | [Transaction 45](https://explorer.solana.com/tx/2mwJUBRGXNDcKVCDoCh5C5hV1YmKKWvUnVwW45hZMjZxuhd6XMfDxChBnN6XayQar2m1mLBXVQT296gQPh2FMFLi?cluster=devnet) |
| write-41536 | 535055171 | [Transaction 46](https://explorer.solana.com/tx/5xhiov1Fp1tup1wLKdMsFmeUkrzf2xUfjDYT38tP4iVeZnLBKwVy9EBZ4EoAw3rALYPe3kET72NN7BwgbHMfGqmT?cluster=devnet) |
| write-42480 | 535055178 | [Transaction 47](https://explorer.solana.com/tx/4tjD7rDNQJo2WLZZwM5Kwkp1XnxvU7x59UCdX87qk8cpYaabztEmTh8YAQESSynNkTewuaBXkZxkg7uWMAEt1raQ?cluster=devnet) |
| write-43424 | 535055185 | [Transaction 48](https://explorer.solana.com/tx/G3ADZ1UxeQBUE6w7ax7RaPfL75oraa1ihimju88djNxbue7xZJJ1MmeZKhWHF8LzqtpXcxr9s197TZ2MvHq4wfX?cluster=devnet) |
| write-44368 | 535055193 | [Transaction 49](https://explorer.solana.com/tx/2PGv9MGCdyosWCyBUYuLEC5VHZ2PGx5q1kJEHrkRAuLgoN78s6apmngYVNXmPb4wwXZ9EPQPs1ueW5qS3N5K59Qp?cluster=devnet) |
| write-45312 | 535055200 | [Transaction 50](https://explorer.solana.com/tx/5TRT7dpnUpamnw1GLH2gv4EHZenKakgg5i7AuzWPHKg27NgpBmwWFiVsasCSRjZDYfCpj17Y7cknM9FayGt2BQ3Y?cluster=devnet) |
| write-46256 | 535055208 | [Transaction 51](https://explorer.solana.com/tx/2vs87aEnKWSDWh2aL5r92FXYRKr62DycKb5GsCumoiEPYXFGCXmi25crgU6TbdcxamacXeyMgJnCh4t2gHQYJCJc?cluster=devnet) |
| write-47200 | 535055214 | [Transaction 52](https://explorer.solana.com/tx/2yW6FjgXg3xPLcWRWS8yfEAFof5Z2GFTD2Mi4ZsncCE9PEA1kGaFNVeTitocAUKApt566h26Pz1pYNYYx2wqdYof?cluster=devnet) |
| write-48144 | 535055221 | [Transaction 53](https://explorer.solana.com/tx/4eTSN61APadoRi6R6zhhwytxVJgAnwpHSA3JH7AyrqC1Wsff7JYTqjMXGugdotFx8kGAcbNNefcX1eCjM69SD4Nj?cluster=devnet) |
| write-49088 | 535055228 | [Transaction 54](https://explorer.solana.com/tx/4vzyzVDn6qD29rdLJnMthrsRaAU2FVr1xf7EEwT8sH9nUQQmfCuVsE6fCPyxiNYYV6ZS36YemN9X2AjzAC7QKmCV?cluster=devnet) |
| write-50032 | 535055236 | [Transaction 55](https://explorer.solana.com/tx/3WMJmuTHWEmZVTXEDogqkwDgKpo9sHJvH44YyD341Q7zPYmpVvbVEBTuzCca6P2VAp1vLCKY5cEqK5ev6xQkQ8YQ?cluster=devnet) |
| write-50976 | 535055243 | [Transaction 56](https://explorer.solana.com/tx/4uBpPGDNDGXT9jxYS4XrPg7mj8gQVMyomRiaHasBEguCAfa5aPiwdKvgsu8KAFaU56f7Wstfx6eupTmtWqMgccPq?cluster=devnet) |
| write-51920 | 535055250 | [Transaction 57](https://explorer.solana.com/tx/5exikArekSMJUs5LTJymyKg9Jsf87GnsEosn5cPoP5hadiSfLoXW6uauVkY9BSU4B7gwFywozrPnG3A83oMa22as?cluster=devnet) |
| write-52864 | 535055257 | [Transaction 58](https://explorer.solana.com/tx/sprzCUirZXsrBrJa9dohJs6jzZ8js2j9Nt9gqaCP2ZAsgPVUUv5GtpcK8it7khuMtmTZhyc5t1GBNZDRzRTNU1L?cluster=devnet) |
| write-53808 | 535055264 | [Transaction 59](https://explorer.solana.com/tx/3L449cykaSxC9R4MyNjRpBKJtumVbuhpiE9ithJw3p6YrmczmR7KY5n12J5cb6mEUfg6GmhGxMTW4oPTU2QxEFii?cluster=devnet) |
| write-54752 | 535055272 | [Transaction 60](https://explorer.solana.com/tx/3VXpJo4YtSHiLVN21ZwuaiJg7FvQT1TwKe8jJZnG3iDoyvYN3PdxwfzU4Z9iDwwhraSgTZdCGmTwY724Vju8vUCE?cluster=devnet) |
| write-55696 | 535055279 | [Transaction 61](https://explorer.solana.com/tx/3AheTNmWaSdGq2qUCuVDKDpQejPkWSHrCYMXRM5pyk1XPppT9pmeBVfe1vhaSNWkqQSGv1exVr4tor6Pw2UGFzHj?cluster=devnet) |
| write-56640 | 535055298 | [Transaction 62](https://explorer.solana.com/tx/121j4Az3RuPS47ing9EyE8JJyzU5uGQeSbwmgeQxD8Ee3vETQy8NUcZHQycgVJyf6DmTxxSjVQwRibSmVHFTnMHv?cluster=devnet) |
| write-57584 | 535055307 | [Transaction 63](https://explorer.solana.com/tx/z5Z7VDEjHbDpVinEA69h6afEngWa74xLi6eWDp4VfU4RPrN895hLHnn2bA8HnXLCc32XJ9TDGFCaZf9T1iT8Rrt?cluster=devnet) |
| write-58528 | 535055315 | [Transaction 64](https://explorer.solana.com/tx/496sZV8JyfZT85Ec9T7wLV8dYP2U1ZsRoTiiybUW5jcJzVnqiJn7kEzw2fNo5CePYSbyWjJY6RAJkYdMmGWR11xq?cluster=devnet) |
| write-59472 | 535055321 | [Transaction 65](https://explorer.solana.com/tx/3dRENAUAgtZx4CJRgQLqFEm4KvoR47gjv4JAEVoTUfQYeH5tjcz4dtSAgutSAJd2Huvofhr9pM5LMSVgab2gnnxd?cluster=devnet) |
| write-60416 | 535055329 | [Transaction 66](https://explorer.solana.com/tx/2sZ7PJXmt2KePBavcAAyB7ZnATnr8PQeP5hdoWpA98eaiavVKJt3Jdfcfa1fLi9nF4mN7n2ESPMob3FdJQKid6MU?cluster=devnet) |
| write-61360 | 535055336 | [Transaction 67](https://explorer.solana.com/tx/S3CcyMXYvRVXEWDe2321dcD5PfYzoUfRFbF9YcBqM2Jga3Yhcv3uTtFgk7fFgg1myJHw2fzywYXqYCjNPSEMv5a?cluster=devnet) |
| write-62304 | 535055344 | [Transaction 68](https://explorer.solana.com/tx/kymaENkaZ1kbSBUVGJpVkMX4WrCe2yGMXWxSMxLSgxuSnm2WSHu8KrnRYcSLiTN7A81x8DzosPAESRiyuAdcFtc?cluster=devnet) |
| write-63248 | 535055351 | [Transaction 69](https://explorer.solana.com/tx/5KJycfoH2eFUUWKZa1mSAU7rrmbXaXFMaE9cj2NXJcHTZxCXLZEEaAognyAhMP4GvCBG9xGkPDVffJ2C4fZyFBky?cluster=devnet) |
| write-64192 | 535055358 | [Transaction 70](https://explorer.solana.com/tx/3i5A9RsGhueqPYhgPHC45PKARkBLSuAQEdTW2dmTmMS3JhSVverYTk151fPA3P5U3qKwWJPptGU73ifxKdtQPzhn?cluster=devnet) |
| write-65136 | 535055365 | [Transaction 71](https://explorer.solana.com/tx/5K75EUX5zC3N1v5VMWX6RiWCGjTzvBteJcqBzVSa8NR2bYULFU7HnuX4wmsckn6MLzY59YuMYgaexz7mZ3j7duTU?cluster=devnet) |
| write-66080 | 535055372 | [Transaction 72](https://explorer.solana.com/tx/49gFfga3zVV9FcCVnTgJMVS3CeeMf7gtvL7sGAPKHVqjJ8aeKDAjm2YDJnCkinsRpPHKRzUAtG3bTm11CQ6QEFAn?cluster=devnet) |
| write-67024 | 535055379 | [Transaction 73](https://explorer.solana.com/tx/4TNeguYJFQNGiQGdsqru4UWYpynaYvUGda1EnxuqchwM3YBDKitb4DkuMBe1QdkCB99AnQhi1djoPz9eYfQDNQVA?cluster=devnet) |
| write-67968 | 535055386 | [Transaction 74](https://explorer.solana.com/tx/3CgiVLura5QcUjrEMKj2GcZocVEDU7BqgX5zBoCSvoHmZfkP2uYoT63qH7burqnDAE7CeYAxanMinq1aPEDtLzcr?cluster=devnet) |
| write-68912 | 535055393 | [Transaction 75](https://explorer.solana.com/tx/2vStEzWgFXXYqe8ofJ871c5disAud1TLCKdNd5jrr4ENAQ9zxpo2dby3Kaww2XkECkURXW97DX6q4tyZUoW6dPJE?cluster=devnet) |
| write-69856 | 535055401 | [Transaction 76](https://explorer.solana.com/tx/62gdUG2dcvbUn5kyDvWnJNhmbcxidWFVcF6m1jmvSZYL5m3uUsRL1xtoMZ8jzLBKppuCK57DXqYMz1Lhorkbjwab?cluster=devnet) |
| write-70800 | 535055409 | [Transaction 77](https://explorer.solana.com/tx/4a6E3WXynCEFcW5Y8i1166JBAwCgf2cwoyy5LJMMKAGufekaQFVbGLvTRcX5KZwaK9GeExowomshh8aPRaFoyF33?cluster=devnet) |
| write-71744 | 535055417 | [Transaction 78](https://explorer.solana.com/tx/E2tcHYKVhQZr3sRu3dZKsZGHiGp4nuxMWGAc9Ew8uWQKhxNQtKMyTkNCdRsqKVGjv4uBXfPkEDqNVDemjW5H7u5?cluster=devnet) |
| write-72688 | 535055424 | [Transaction 79](https://explorer.solana.com/tx/35PpiEhCrgXf6m75zh9xBEKNTMPQWYxKeN7BsnsMGgFSyWnT6qhuvJ29j6vL9D1HMUiDKZFzzZXJBhG7uGTDwCw9?cluster=devnet) |
| write-73632 | 535055431 | [Transaction 80](https://explorer.solana.com/tx/3qnbs2uaQLpMmcjUCkdyL6syBHv7yDs18njD5TJmSBJ6v5WH91j8KKv34gpE7YL7k5F7Pnh452UdWek8dkNbZZLx?cluster=devnet) |
| write-74576 | 535055438 | [Transaction 81](https://explorer.solana.com/tx/37ge6gDLDNERfngAdwNkheSUUgmvwWTXCc33R2sAQaBmmNM1K227HJ17KQMoLCvkVMdpQq6ydq3reznYm5SgnmWk?cluster=devnet) |
| write-75520 | 535055447 | [Transaction 82](https://explorer.solana.com/tx/4Latv39CFWvDCewJxxo4t57Y3buMy8Rd1oUcwcN1DmktBpWJptUrjnMYtxyKdHCkrkn6CcwiSCKEnDJjcXGA47yX?cluster=devnet) |
| write-76464 | 535055454 | [Transaction 83](https://explorer.solana.com/tx/3HsPzShCNDEo4qmc4JiSMQCrd7VLkS4MdecGEj497QqxUdLncJ4CjUrELrHoc2UbkiwGozLYXfwNHTYtaLLoiwcY?cluster=devnet) |
| write-77408 | 535055462 | [Transaction 84](https://explorer.solana.com/tx/3xsmYvu3yiBekMEU9ZZAcPSMwfQ6qNpH8z2NZn28qRmiW9dqEkKEJQVu3ed1Ds247jfpvHF8McmcrBK9u4jhQACh?cluster=devnet) |
| write-78352 | 535055469 | [Transaction 85](https://explorer.solana.com/tx/npobESThXsLXa6DMcDoC2wrg8nBy2qCy2aCQknfHGpYUvtudnrVQWUrjdADB3gptmGJFSir3XZvQ6cfQk4csXjf?cluster=devnet) |
| write-79296 | 535055476 | [Transaction 86](https://explorer.solana.com/tx/4Lb9PmXis8nuLPTMRLwwyJdpfwzTwCzXJreRamnRBpKG7umsBstD7C7SSRcAEkzSEDPx1zQWm2Dv1PKrfEpbCzM5?cluster=devnet) |
| write-80240 | 535055484 | [Transaction 87](https://explorer.solana.com/tx/4ioyRM4RVao6HmiR6kXxQgJnRbgksxN7hPn6GyDnf1eoWDtxnGsyEGjJx3LYFiaeempqy6fqvJdwW7ZhZ64zogS9?cluster=devnet) |
| write-81184 | 535055492 | [Transaction 88](https://explorer.solana.com/tx/fwM211uE1bmhUjh6rGoeSAMFJ1nehT4ZbsgUJQQEvQrepf47PDtFKpa5UywKwKCQLsMCb4fRW6nskezzJthHYh1?cluster=devnet) |
| write-82128 | 535055499 | [Transaction 89](https://explorer.solana.com/tx/5EfgXraL29ohZKU9QxtHG8YsuD9tkbEpnTndqGCE8F8mEVZTqHPFoFhCujJ5DbeNWShByDNNRRVT6Dvy767o5uvo?cluster=devnet) |
| write-83072 | 535055507 | [Transaction 90](https://explorer.solana.com/tx/hnsU8eNA6UYVFwLCBbbnUhG2MEhsCcZESughvdWA3wvnPGVFkdKrNsGfN1ExxrhYdYXUEA6WCcGtJE6Gi6Vbmq5?cluster=devnet) |
| write-84016 | 535055514 | [Transaction 91](https://explorer.solana.com/tx/37wfRLSWa2Das2BP9Ertwfntak5TRoXoit1TYn8CSX87ttp4T26fmkiZhK5FHN36iCyb8SZUieL7okFssEyQiB7r?cluster=devnet) |
| write-84960 | 535055521 | [Transaction 92](https://explorer.solana.com/tx/2Vn42okQRGMxv1PTYVSR3j4YmB6SjR64Btexwqbqc2QHH24DxXCAPxtwxfZ25Z5CyCUaueJzJJgXwJE3TpHHZcwd?cluster=devnet) |
| write-85904 | 535055528 | [Transaction 93](https://explorer.solana.com/tx/5QfY8y3GWkRd5tngqXx2tA3yt6dZDEUvDPdabD5HkHhzncRCWEDPL1hryJ23KUfKg3HZdEvJJs21sRxq3Q8n7D7P?cluster=devnet) |
| write-86848 | 535055538 | [Transaction 94](https://explorer.solana.com/tx/JZ6Px1CCHS5RR62mCS7nXVrGSbpM1TjuY2G97KS12QmBLHgpNfFzsoqaTLGFsVy4jso7aZPNWRX6eGAsgbueLBN?cluster=devnet) |
| write-87792 | 535055546 | [Transaction 95](https://explorer.solana.com/tx/4jsGwFcoipwJqCRv8kHSf7NxwrAzNRB95XJV8uDNafU3Qb7kr2UkN7sxXG6hvawbbvvxM5XPhp6qP9iTAB1GfWqy?cluster=devnet) |
| write-88736 | 535055553 | [Transaction 96](https://explorer.solana.com/tx/4jJW1Gd7A9aWj5AJ6U7cHgGRgfrtoTygn3QSVxr9kchXf9g8KE1S1tzANaKzC9L2uz4WEy8CxpnV4kBPMVL6yU6g?cluster=devnet) |
| write-89680 | 535055563 | [Transaction 97](https://explorer.solana.com/tx/3UQRHMknYgvZgKaKxqcWP6bKFSzhzvs6JkDY6A6PFS9SPibqMrrUSpKkk6xL34UuqK4zXhC3A3QkP3vA6CHznywH?cluster=devnet) |
| write-90624 | 535055571 | [Transaction 98](https://explorer.solana.com/tx/2E3z3umJCsbzLLZbXkTSc51GG4rZpCJKe2WSLhYBxKvLEDrv8fN1XJ7AYFvtuMzwLkdXwgD8VQ17w6mKxtFR5xAW?cluster=devnet) |
| write-91568 | 535055578 | [Transaction 99](https://explorer.solana.com/tx/2Wsg1aWXi75aLbZaYD9bdCZyBG3umiT3onfztJMhdYWEXtPyp6pTmHkoHQdpnat6CGXQMXogycJz5Q6k3dHcnoQh?cluster=devnet) |
| write-92512 | 535055585 | [Transaction 100](https://explorer.solana.com/tx/4GPWMKkRE4onQsXRrNc2Zh1qrCYsf9krgQqjgeHHFqEiKLQPx5JjgATTnx9uwk5Qz2aaJ1pdqSGevVLXYFge5CPs?cluster=devnet) |
| write-93456 | 535055593 | [Transaction 101](https://explorer.solana.com/tx/4h6VWc9ZT9X3nwuLZbvsJ8q2stztneyF79hrVsueqU1MnYnEKdW7xDwvX8zeQo6JTGkQqXEkvP3mBr4zduntEqz7?cluster=devnet) |
| write-94400 | 535055600 | [Transaction 102](https://explorer.solana.com/tx/3hczZCZfM3JjNEEZatnmwYwmyFRqyRkY8DtSTntst2XaderXnjm4Kw9ogaCUR94UTkALWJx98zEus4MFBoyt6cCh?cluster=devnet) |
| write-95344 | 535055608 | [Transaction 103](https://explorer.solana.com/tx/5ts192eyTLthoWLPU2UnychuVVJJe6rY37JKU24E557rRxsg6pUaBXwWRZLbtgP81PXE59XHwdxCY5EeCuNUwrsJ?cluster=devnet) |
| write-96288 | 535055615 | [Transaction 104](https://explorer.solana.com/tx/3ZhxuReY9TB2n5n7o5coiq75XAKxAVFAQoiVnv9Jphrus4k8tpjP5KiCP2oDEyjXA5sSBFwmXSzNpXHKXwJMZ4hh?cluster=devnet) |
| write-97232 | 535055622 | [Transaction 105](https://explorer.solana.com/tx/3rg7KBKCyiK7HbUQVZtcQc2tSWjWeySU772p1cHwtXzVkcohTzhZKAc2FKQUkD5vzn6K3C4Np3DoyYiaSMY5A2V1?cluster=devnet) |
| write-98176 | 535055630 | [Transaction 106](https://explorer.solana.com/tx/3iGtDBQH2XvWdBv9aCpyexBLFWiNv93b38wBjRXawrHNtzEZriigp2hc5pmRpqPPnyM3xg9YzHtWqDiKNHhpCq5y?cluster=devnet) |
| write-99120 | 535055637 | [Transaction 107](https://explorer.solana.com/tx/2KqbCRf9ofL9VSM8o1NnAwBrNxkUk2Ubmb8S8B4Se7kWAu5oWemPaD2kw79HP5aHeKGTarMsGPipTrunzAeh8DT2?cluster=devnet) |
| write-100064 | 535055644 | [Transaction 108](https://explorer.solana.com/tx/5obGMGvASCojAzgZyLewSVvG8eVvAsZTdMHCmPmDMYZGitkGUGYPo6QvovxcFoMGtpBRXbAAQ3g1fWJQgAaydsC8?cluster=devnet) |
| write-101008 | 535055652 | [Transaction 109](https://explorer.solana.com/tx/KjLhbS8JV6npwtDDqG4BtJZGDNCBrcai3Ww5gPbt4d9qiu4uqYER9tPHFBB64YaD5qbGKYjMdPh2qEVGSHJFRCe?cluster=devnet) |
| write-101952 | 535055658 | [Transaction 110](https://explorer.solana.com/tx/3TMcgaTxoqxGY7PJDAqGuvtSKy1eFFo8xMdigEfG4EisgYKV6TyhJ49ALa4UWc1nq6KCU3mLE8zM6wYiWoRbLhFk?cluster=devnet) |
| write-102896 | 535055668 | [Transaction 111](https://explorer.solana.com/tx/2NoU6YTfDBV58MZoKDLV7GusiMay8kzy1gosz119dSynPhif9qitSNJhpXrfDEsL1Ai3tCuFRj4je7hCLz8z7apW?cluster=devnet) |
| write-103840 | 535055676 | [Transaction 112](https://explorer.solana.com/tx/1PYzGTr1uZZk1br5VLwCydQG9q6jAvYFNwLwchKGw9RGcomWJsB162GmWntnMwjLFTmuEi8DaCWeGyR4CvYYFub?cluster=devnet) |
| write-104784 | 535055684 | [Transaction 113](https://explorer.solana.com/tx/3W4bv8pf7w88pLVTiCRjFgtViNeRuM1uaq8jiGRij3ij7G67jbPwtbrM4u6gEXwYcNznU2x8QcHAu5p4KwgsfHuJ?cluster=devnet) |
| write-105728 | 535055691 | [Transaction 114](https://explorer.solana.com/tx/NFCPB2ntzfgWYP9NzaaRTwpgkWHCnpxkYAdg51zVj7o3visGrd2UYquqEnAyHTj8XVVRw2ZFbU6FNJ5yCsQq95E?cluster=devnet) |
| write-106672 | 535055698 | [Transaction 115](https://explorer.solana.com/tx/ba6V9VrnGULR4pLWs6i17y8hTWbm8gqyUzbFikHZYKzxF1JWKQaw3UWoiBtsqeD7ewTD9c4Q41MqoYoNVpvCP1G?cluster=devnet) |
| write-107616 | 535055705 | [Transaction 116](https://explorer.solana.com/tx/5hXwJYTziFQM82iZ2BMFboMhwLwPhbKbBPFAhwNJ9BD8q5TqFv52i4Y5YsTGHT2FaeUawi7iCgtfutoPACLhgqsw?cluster=devnet) |
| write-108560 | 535055712 | [Transaction 117](https://explorer.solana.com/tx/ikvZ1JgpqwxvkieHphGwM2wvnWckntkYgt47AFELTeHGmuFpoiMdEy2QiYBB7QnZWNf1NFRYDG81D85BMvGzz5e?cluster=devnet) |
| write-109504 | 535055720 | [Transaction 118](https://explorer.solana.com/tx/62pMFNDdSS2Wm8KmgpCRrDNQkdpPNJ95wVYoMrvbgwrHBq7ZH5q3ss6NDackG8Y7Q7kdwrd355gq7sNyy5cQYhB2?cluster=devnet) |
| write-110448 | 535055727 | [Transaction 119](https://explorer.solana.com/tx/51GUcCwzU9X1n7dgdJu3tTSpRhghCZY8PAiJMDiFR63LVMSsLmQFvi4k6c7yNakxeiBXXvqoHQeS56s7KbK66ht6?cluster=devnet) |
| write-111392 | 535055735 | [Transaction 120](https://explorer.solana.com/tx/4mW4c8ogvUHQeMU1MTjCEFyMcjmStsPFDwg8jwVnEJwCy5Ssm9FGoB7Wx9pjyHuPwqDS1GjfDnnbxfyjQBhExuUo?cluster=devnet) |
| write-112336 | 535055742 | [Transaction 121](https://explorer.solana.com/tx/5PYKc3QTTmAVPwAZUsXNs6dPXSPJ9hUhR4db2mH55KxuSDYGEhKFD4wTKGAEnTmKZvnd5fq2nTXpYLdmdCkFxVgk?cluster=devnet) |
| write-113280 | 535055749 | [Transaction 122](https://explorer.solana.com/tx/2MTfarGsnsBBZ4NJtmEwHjPtaGTM7SD4j9u7zREj9SRRU1eUkNUdw3GhLZkUy4HhTTGbsMnmepKMh9QGDAwoPkWa?cluster=devnet) |
| write-114224 | 535055756 | [Transaction 123](https://explorer.solana.com/tx/4Ch6aBFn25w9kchGY8mcz4gWi2HsTRYcqnEzEXqS9DXDT5YRw6CTFVEfHKuDyKojzDuX1kyCeLrLi4tg2wyvsbcq?cluster=devnet) |
| write-115168 | 535055763 | [Transaction 124](https://explorer.solana.com/tx/62mrfmJyoetXVhWECiMwVbBB4DhBXsmCpbzFs1qgysNrgb6DvSyn1NvfnzznQJgiKPWxTbor3ubjKJuFVWC6mjNM?cluster=devnet) |
| write-116112 | 535055780 | [Transaction 125](https://explorer.solana.com/tx/qXzDsXmAL5AdMUQXESRGLWmXgkeJAsXLPULREDdxm7HGCiEVFaEMdFhsYYNYpNQFj6MAFTJMgUiw1dVrJntYBMx?cluster=devnet) |
| write-117056 | 535055791 | [Transaction 126](https://explorer.solana.com/tx/3QqDNuwB545y7nActFSXCopJJLn4eHELVCXNWgguAMZTBmjndPyXumrfrUhQ8Gr4EdXkwLDEJvMEfstr13ktHaFn?cluster=devnet) |
| write-118000 | 535055798 | [Transaction 127](https://explorer.solana.com/tx/4uVMTTDxJWAybFZTYzhKB4RRLPfBw31UvNfzQ7bZ5vnP9nHoiu6XxDmceBBGyA27fMuNngVJB5ZBnqZoi6BiWC7C?cluster=devnet) |
| write-118944 | 535055806 | [Transaction 128](https://explorer.solana.com/tx/4cMkKcLixDrq7MzAArCM9qc98v7XAncRmgNX5Z2paByae4ZcHGQT9Cu6NsiTKMXiLtcMHjRSvk5ayFd5XMDUYK39?cluster=devnet) |
| write-119888 | 535055815 | [Transaction 129](https://explorer.solana.com/tx/4EBMqLqneSM5Q8Jt27VVDvj9ikhCBFNN1gmpjFPpnFS1778k1zeYivhuw9W9VQkhtFAcbtUJGQTPPNesvaXGxb6F?cluster=devnet) |
| write-120832 | 535055824 | [Transaction 130](https://explorer.solana.com/tx/2ECo44XmjE8pzKaybNKj1MHviojUAbCJ18zgbeb93pK1CXidqDihPUmVMV3YnxmFjC5ZLkSXuviDdKpCfLBzf2Qp?cluster=devnet) |
| write-121776 | 535055831 | [Transaction 131](https://explorer.solana.com/tx/5X1m5j5fs2mMsDiYnchb9eQBMw1kaeqBp1UV9B72XXASb4PuoNQ5iv1VmbEfUNvwfC5oXtX6T6hVaE7kRppgKE4Y?cluster=devnet) |
| write-122720 | 535055838 | [Transaction 132](https://explorer.solana.com/tx/4RL2dzvnUnKHVpgzH8gdjXvtKroBgAgwR8LJwje5TMfnw2d96onBMELaauu4rB92624Vs3NWGQDEHYwTjtCuTbhy?cluster=devnet) |
| write-123664 | 535055845 | [Transaction 133](https://explorer.solana.com/tx/2rNBLhGzCwvZX6toYzxP7po3h7AQjxr9dduQ7wV38AFWx2AJh2zWhRG511iaSebK3jLBxaTwCbS3rWrB8KUAtFp7?cluster=devnet) |
| write-124608 | 535055853 | [Transaction 134](https://explorer.solana.com/tx/5AMdc113ky5WBVXo7FrZGVDa16BC2KDhy7BEQ5GiJzHYLyAmgybJUy5wv27tEKCB3uTz65otpz8mVLpGqtJU8tMn?cluster=devnet) |
| write-125552 | 535055861 | [Transaction 135](https://explorer.solana.com/tx/3xtW6YEhgz2z44BWVhWBFvLV6pw9K5ezxwCvTwyPNWUXj8okbQ7ESM1MNfv3Xc5svbk2F33XW1ffHDvJu1TGkBD6?cluster=devnet) |
| write-126496 | 535055868 | [Transaction 136](https://explorer.solana.com/tx/3z3r1PJtRD2VHQmfkF4jhjyNsE3JpAgvy8xSjm8MfGwfuEowwU1Hd2Ua8aiyEKN9aV9mD5LHciTsmbimByGX4YqD?cluster=devnet) |
| write-127440 | 535055876 | [Transaction 137](https://explorer.solana.com/tx/39Cak6mXReuuteBRtNy2JJpqGxR4e1afVqHYdQwSwAJQgmV5QLM4ykqD8oZtHPVyMVYh26Jzuzpw1RcEE6GKvYPd?cluster=devnet) |
| write-128384 | 535055886 | [Transaction 138](https://explorer.solana.com/tx/22rXMdLiy3NVtuhwcvAm6HwF93LK5Z4MTTaEBaLEf7FSd5RPK71CxWNWPhhLrB39oTT2DQ5yuQCLGihno8otA9DN?cluster=devnet) |
| write-129328 | 535055893 | [Transaction 139](https://explorer.solana.com/tx/2xSjNwr6zREpKj49rKMnSYcbm4isUwymkvfsguddsaAwpYsEgjYBqbB4ZmZ2SVQPuSsbSnYasfJgyejZ96cahUbS?cluster=devnet) |
| write-130272 | 535055900 | [Transaction 140](https://explorer.solana.com/tx/4JBLXe8TWZRD142x1gsbd6V4U2bbuqCxAsmnBn7rNVfCtd3Ti8LYX3RWYexGjrGkrHrhdhm9BfYqSCFCRRGxcjbY?cluster=devnet) |
| write-131216 | 535055908 | [Transaction 141](https://explorer.solana.com/tx/63mPbHBtSrdENLL4E33y1JtVDWg6f9bKtxH7SaiY8mKRH9bZzXpSqQtkDwMHSmPncFVz11EPwUd6tUvT9aM6n9Si?cluster=devnet) |
| write-132160 | 535055914 | [Transaction 142](https://explorer.solana.com/tx/nene6bExjtffwEwJ4E2KgPebtsBsnNdYSB9tv6EhntSfCYJPdcUFk1rPESMTzHBaWed1seAWroyENHHyMECnyUt?cluster=devnet) |
| write-133104 | 535055922 | [Transaction 143](https://explorer.solana.com/tx/5MHisWN9KJFwoMYLnCMpttEPempMHceqKeTPwQs5ivWLn23jSe2KVgLQsMTV7TvgL1RFPJTgpN3xQMo4gyUuQpN?cluster=devnet) |
| write-134048 | 535055929 | [Transaction 144](https://explorer.solana.com/tx/3RfkXq5hq7AsacorjM7R3ujEPpdWAAxGgkFqhQAGfrwNvFXrFsXxbnHoArmcBUSTzGyNvb5UxwVqrwjVSzUwVUDW?cluster=devnet) |
| write-134992 | 535055936 | [Transaction 145](https://explorer.solana.com/tx/3wEfXLjhxFLcGY6BrJ5V8C16h7CSTTDsxZue5FM2DHce6oEwkggnSCaL6Mf6Lcjw6b3V9v8DNrJsGh6htdf5W24u?cluster=devnet) |
| write-135936 | 535055944 | [Transaction 146](https://explorer.solana.com/tx/2pexwg48RDWAJ2GhYbLxGVirAhXU25j9FzWANNS85iyrBMvKYXAfSM7MzHBrmZR3BZr67PCwTurgMK9EmLRAmigz?cluster=devnet) |
| write-136880 | 535055951 | [Transaction 147](https://explorer.solana.com/tx/3GEaKsg9xH6LJKyCMRhfb4UNnPGSUopknCs3DURcKhagScX8AheVszF9arwAQoiTCvd5rrSZDNhS26eTsM7XSewF?cluster=devnet) |
| write-137824 | 535055958 | [Transaction 148](https://explorer.solana.com/tx/2uErtMjW3MHqakm29JNxSYvoAkMYFhxSEVbqio5i1fTqMMCRrBgCv6JWK9mJFZeUHvm9MABcYBSfQbYMkbJi1eWN?cluster=devnet) |
| write-138768 | 535055966 | [Transaction 149](https://explorer.solana.com/tx/5mP5SMbyjwGs1kADyPQRisgs6QJu4MxtW3vTKSqtfqfBMLNw3kWCa2ZCTW5oPcbgogkMi8RJM1c5yWU7tnDQ67fX?cluster=devnet) |
| write-139712 | 535055973 | [Transaction 150](https://explorer.solana.com/tx/4NRF7PRwnhgEVBiZq3Tmyt5DaVDp1XRhbeBjUtuGNCf4wB3NSnybXGwLdk9TVsr1LL3a8r8B5UvvFWNLtabWriHd?cluster=devnet) |
| write-140656 | 535055980 | [Transaction 151](https://explorer.solana.com/tx/4wL4LQpGKN6efAYBKs5QbGopoSGSKNezRQrWjuDS8EE67DcnAL7ZaMiaUPK6i7VmkCW8eWKtZco5B6M9nQGhsXkU?cluster=devnet) |
| write-141600 | 535055998 | [Transaction 152](https://explorer.solana.com/tx/3qLNBVTSpEJdRCQQ1qUs8rBUvXeccDwxKCMkv7Tg8QivGmQz9ekRZ4cQGeiUB9W5NRcYPfFACdBHBGNmKFjNduqh?cluster=devnet) |
| write-142544 | 535056007 | [Transaction 153](https://explorer.solana.com/tx/2mbVV891Ca2P7etetRNYGKu642evc1bdZchPFUsQLMPzCnyZmYigdvgD78fB3uSFFakCxpprR2z2omRU6Vmh1QKq?cluster=devnet) |
| write-143488 | 535056014 | [Transaction 154](https://explorer.solana.com/tx/474atg7Avgr3fMR5oSokkJNRqHw7qNmBqzQa7FJij3tQKUNPeaU3xkp8ctukwRC5nnBc41XDBDQjjNmsMcKe3N37?cluster=devnet) |
| write-144432 | 535056021 | [Transaction 155](https://explorer.solana.com/tx/2gexebsBQrtMRQKw28NmZPk1vDtmuwrzExt6d3S1HADTgEmM5MPptPdpNWXvFvaHLoTaSNA5ifHKNF748rWWgkPw?cluster=devnet) |
| write-145376 | 535056029 | [Transaction 156](https://explorer.solana.com/tx/3gGTT5Fc7bqtEisGtG5EFUumrsRU7Rvofic98uneANCurwStNZdNrcZbmwGgrVR24vcHV4PwwofAc9r6n4WMWUqu?cluster=devnet) |
| write-146320 | 535056036 | [Transaction 157](https://explorer.solana.com/tx/5QAmy47A7A31nZxZeLqbUqydjAuzANtYMAVWRf6bkWwLSxHeWyHSVFarvbp2EUkhfqDdoZkmB65v8pd2xEikacpw?cluster=devnet) |
| write-147264 | 535056044 | [Transaction 158](https://explorer.solana.com/tx/3HDc1JaKadi7figuHU5WrojXm8ML6WtWFtTF67y8rfAbfxDvaKeJ6prervdBSJsBFfk5GYJie9KGbaSjJxsLSHn4?cluster=devnet) |
| write-148208 | 535056052 | [Transaction 159](https://explorer.solana.com/tx/1uibT4aot21Eg8oB9Fri3ZSXKWxgwa5nvGyZYTdx1yf6ARYEuVBUkFT1KK5wUbNJa47912Tve8oaNbq9iWFsEvX?cluster=devnet) |
| write-149152 | 535056060 | [Transaction 160](https://explorer.solana.com/tx/2yhg9vPHnZ8ee1MTudq8UXJw9uF9bpaZQ1iisCaagseCC1nHdTndAud3vAs7FGCFCYWpPzKUpMujS2aDZEcCk2nf?cluster=devnet) |
| write-150096 | 535056068 | [Transaction 161](https://explorer.solana.com/tx/4GQEWcvjqJszh59nJ32aZRHHeEvA12cZTMyfoSNoRZVrSCkMVhR1PwCW1Qy5LWvgHpfqhjD68YDiB7pHU49bb3YD?cluster=devnet) |
| write-151040 | 535056075 | [Transaction 162](https://explorer.solana.com/tx/42V1fT2QkL7SJ9A5ZiyZcsWkvgDHboEeXzpARYreRusqWGzWiYcKPTazhdAic8bZk66akS5ThBHcMnW5Lh86JshR?cluster=devnet) |
| write-151984 | 535056083 | [Transaction 163](https://explorer.solana.com/tx/3RMhbxLgkmdoomu715ZLvycZeF4ZYYRWmxSVyw2yvTNat5Jb2dbcFSwaRgm8uwad89rU34vJcfJHmWAaxBubhnSr?cluster=devnet) |
| write-152928 | 535056090 | [Transaction 164](https://explorer.solana.com/tx/HuVqfTuCviU41B5XjxJxsMFC1275XKcCpfgYegXu5k9GwdRbcKVwRGofG247u1aZPkAbw8p4AhSLtdBoP9dLF6w?cluster=devnet) |
| write-153872 | 535056097 | [Transaction 165](https://explorer.solana.com/tx/5woyAanMnH8C7a7FYLD5dGUctNi8qeDySsZGTLxuuXGKjCt56eTALMw8B2eA6ErPNCsejCLQWWaBUd2JKrSCwGks?cluster=devnet) |
| write-154816 | 535056105 | [Transaction 166](https://explorer.solana.com/tx/3M1A7zQM6eVDbindTkmJciXMzWqHZLgAi4KMG4cRUXkwdgowbprKHwJpafZ5kMCtS6tdTbY5qs4dvc31cWp33dsR?cluster=devnet) |
| write-155760 | 535056112 | [Transaction 167](https://explorer.solana.com/tx/3ogR8Qbov8LfeC8brHAigJm5c2zFMckJgcQaCd17oP8JJuEvAq3XP8Kxe8RLi8sSg3wjqctGS1iiGqZe7MNJj4XL?cluster=devnet) |
| write-156704 | 535056120 | [Transaction 168](https://explorer.solana.com/tx/4ptrmgssyyU3csHktchQLT7sgr9e1tean7hhiP17mTJ3C9CWEutpcAr6p3frcftNFH1w7VTVMPo2RSf8bx56H3ao?cluster=devnet) |
| write-157648 | 535056127 | [Transaction 169](https://explorer.solana.com/tx/3wsLyXXmefUJ7Skj1HUQVkGDF6RDdtpb49BuC11p3M5edTjAqFRg6ypD3iLL587HYk6jpVWykywySyctWC2XP4Zp?cluster=devnet) |
| write-158592 | 535056134 | [Transaction 170](https://explorer.solana.com/tx/5F5xoVcEyXir9CY2PX6BXWUdcipG6AGGjtdWiMEFuvzAac53UoFPgVJVyWwciUWTGuQ4qYPQNUd62G35KZgaxdJQ?cluster=devnet) |
| write-159536 | 535056141 | [Transaction 171](https://explorer.solana.com/tx/2kPWTACWJ7e3eXysnHSoxoPmMPF9LBXEmzdQx1xySrmgijCnw6UJW3c3c8FS7Qai2kDMgwLgxyWpvJfVBpfU4REN?cluster=devnet) |
| write-160480 | 535056148 | [Transaction 172](https://explorer.solana.com/tx/3qgqPpwjkkfmgaENm8sPpPpRe7oAPuHRaak7oo83gk6irFjgnkEXYE5mQcUEs4kH3NAb8Rm8YygaHEPSRanraEaa?cluster=devnet) |
| write-161424 | 535056155 | [Transaction 173](https://explorer.solana.com/tx/3FRPgFe6JbkSpbEKdJnzSwZJPZyQvQBzwSXCCG16PkWVgVHGQ8vHhDQ3Ahy3ngxLJQ7DfPQhYwGubYd9qSQaDNLz?cluster=devnet) |
| write-162368 | 535056162 | [Transaction 174](https://explorer.solana.com/tx/2SRRXxS7rpY8bpHf5v3jzKJF3WE9DuVtAA252Cb9Ye3AddFH4fKdH1FKMwqmgG8W4rmBdqJABJVLG384FFoW2rJN?cluster=devnet) |
| write-163312 | 535056169 | [Transaction 175](https://explorer.solana.com/tx/M2uQ6jjN3CoFjJwY7X9nQgWPp4A2d7Sf7NpwY4CtN2oCcnNpit9RqhBzTEjbxcdUsnNMxR1rBY28FRgnQj4GaUy?cluster=devnet) |
| write-164256 | 535056176 | [Transaction 176](https://explorer.solana.com/tx/4swcALgugY4k47CcmKM5sZjP4Q3bv5XwXN4ULvTiLTcWD3Jm5QgGNbsni6E2MBUnznf7ews6APkDTqL2BeaETAzT?cluster=devnet) |
| write-165200 | 535056184 | [Transaction 177](https://explorer.solana.com/tx/5UAbMoTtDvzACmAi9VGDEQE92hLVqLj2Y4tAoVTGwCPst2TyGqrRgDpBdAUH5QWZ6F7XMqBqGq7Wz1zEpsh4GSgk?cluster=devnet) |
| write-166144 | 535056191 | [Transaction 178](https://explorer.solana.com/tx/42RYabZBZueDvPwyHNK3xvbu8kQdqqksSYCNQSnJL6hCp1KSV77rUpzfaLtsd7qJFXJuzhM1GXmnfsWxY4fa7mDW?cluster=devnet) |
| write-167088 | 535056198 | [Transaction 179](https://explorer.solana.com/tx/3zW5roRJve7Fph7E832qjhUjtaUAFrZkja2VRs2exFCYcLPfDKhhn5HipSgSQnztYBo14DbdMbQagu2jtvvPpNx9?cluster=devnet) |
| write-168032 | 535056204 | [Transaction 180](https://explorer.solana.com/tx/5Hnn86ny1hG8vspefoSQxXmtCYF6XEDCPsC45uMWT5Wz9RRpN3JUvY1rAeBBRAjSmrxeqQwu7ya1XEx2KWhg2jL2?cluster=devnet) |
| write-168976 | 535056211 | [Transaction 181](https://explorer.solana.com/tx/5CqLJYLJ8sHDnjmBJVV73EmVajssQFrBnJ2yoJAWF8QszJ2scE6xsfbrCBumhUayecG8qLfnGeq7MK6FSFa6Pgd6?cluster=devnet) |
| write-169920 | 535056218 | [Transaction 182](https://explorer.solana.com/tx/3BWNd6aX1pkS9krQLPkEyD73Q8JnbDN2QvBJei3v1EK7c7XnoAqWuXHQWeV5d316SYZYcPbUDJc6k4TTUw6VccSV?cluster=devnet) |
| write-170864 | 535056225 | [Transaction 183](https://explorer.solana.com/tx/5ATAYbcAk1j8uFRBqBNB3Q1mR97iRmLQxUVbyRRGMmB6PHvAhdp9weYpEjFAoRkpbpMR3aDeix4pJGpPWjQK5b1U?cluster=devnet) |
| write-171808 | 535056232 | [Transaction 184](https://explorer.solana.com/tx/3uEhJ5a5REHgCtFwMeajU1Utjm1oaxRHpNtfTm3nyeE22mg8Uy2qLQxDRBxFLD4hGtBewN9EZiz3mShJQSWHBy8Z?cluster=devnet) |
| write-172752 | 535056240 | [Transaction 185](https://explorer.solana.com/tx/3kvjrrvjBtoL5JxgtqYXdTVPUHi2DpMm13ee43jcGgTDBN6HMGqCNh8vYiiojeB3oGGYFB1nBbTQ6oKXLo9ugGCG?cluster=devnet) |
| write-173696 | 535056247 | [Transaction 186](https://explorer.solana.com/tx/4NKi3KEXUQLQ8xgxEvyZ4WoikZ3b85qot3hDea8heAkKG315X7grxX77fnTjuDCE4PBH8uFKaWnaeCuLcq4pAJ55?cluster=devnet) |
| write-174640 | 535056254 | [Transaction 187](https://explorer.solana.com/tx/4sTMznwaQto4QYRcmfq7zhacFyB1CcvbPPcRbazEtRTbLcArXdxb6nsSZXLdv515sC3HztC2HLeBeDWijrgWQhdz?cluster=devnet) |
| write-175584 | 535056262 | [Transaction 188](https://explorer.solana.com/tx/3mfLUizMAjNaTWATyGiWvvdkHvcGy7eK5anN3q4aEnoc1GzXZfw8nw7h2LWrrJGW16um1tm6UuuwtLBwRzAL9ABi?cluster=devnet) |
| write-176528 | 535056272 | [Transaction 189](https://explorer.solana.com/tx/8Yx4KmmSN1gLXux39xJrFckUAhmqpCwzviKfAtWa4iuyifi2JiYq3pRmhJNM6M938226HWQwzQ6VFoxQofZNWkg?cluster=devnet) |
| write-177472 | 535056279 | [Transaction 190](https://explorer.solana.com/tx/2pF6k2hbARhWKVuKZtyVPZRfu1JaxB7W3x1U4YQ3Kwzfzqf5aop9ct5y8bYyfmEf9Ws6Vv8a7QveZUCxHNc3Ey4t?cluster=devnet) |
| write-178416 | 535056287 | [Transaction 191](https://explorer.solana.com/tx/2Q4FsAVMXNKMBbgBMwwTLv4TRdoeKtTFKgVWjfAK4TDWxkDsVwAp2mUvrZ5Ti71nDdfLPGSYcLBxd4bZroGPvcmS?cluster=devnet) |
| write-179360 | 535056294 | [Transaction 192](https://explorer.solana.com/tx/DwaSQxLqgznsqRPY9mtSgQs3c8Z6mqJtRZ1iJS4msvEN3vFZbyU5efCSXUMEmtFA5tfpW9aiatL1VLsrNE5t8uh?cluster=devnet) |
| write-180304 | 535056302 | [Transaction 193](https://explorer.solana.com/tx/4wjCJS1ouAMmcgHQMMwra7QnHD3qDTou5RskoHnYMD9mHUYbuGA3dDPEfEQDF7mG6feBm7YknciYTVUuumHgftit?cluster=devnet) |
| write-181248 | 535056310 | [Transaction 194](https://explorer.solana.com/tx/5XgsLqtZrtfYT7NC5B5RjXcvtySt38NfH6PGf6wvfvPLU8dsLYsKFTkepYEANJ32Ze5osrT4r7wbtZAPprcwwBhe?cluster=devnet) |
| write-182192 | 535056318 | [Transaction 195](https://explorer.solana.com/tx/5VYbsVSEpXFH3SyoNzTxbH7tWV6QqNspuXooh9hgCHf19oVVUdCdmxCerEnU8VjNhmNPhw4H6hRSzvGhsFeJNRje?cluster=devnet) |
| write-183136 | 535056325 | [Transaction 196](https://explorer.solana.com/tx/65DNWtRFC5beEba1sNX4i7hwkhwe4A4GzNywHYaCav3Q5hM8XeFfFWpdEh98uRwDrqHvdWs7ZEsotpg9LoTn5SNL?cluster=devnet) |
| write-184080 | 535056332 | [Transaction 197](https://explorer.solana.com/tx/3s4BXm7uYeTFioVjXQJ2Rpvdhz9VDqMNYJjyDfJBU3UokpuS8f8DdLQyT4M1eLdXFLJ9M5bGeoyvAtdieohNpngz?cluster=devnet) |
| write-185024 | 535056340 | [Transaction 198](https://explorer.solana.com/tx/iULcH5oJxUPgptE5vwtnboznaABoRzX3nzBTdAeazsGSCmwrkDyBBkMqb5tyAZXaudWdpQ8NxGDUsHCv7Jkev7a?cluster=devnet) |
| write-185968 | 535056348 | [Transaction 199](https://explorer.solana.com/tx/5axgsUpnqpBNZaGknbcZSZwFnHVJWdGSC5DsTKVGTbWyUh2KeKk5Vjw9rTCYz8JDSMXQXS6x7B8UenF338rfp7vR?cluster=devnet) |
| write-186912 | 535056356 | [Transaction 200](https://explorer.solana.com/tx/7afwkHgZpxL2TRYGv4FSUVuXwcSKyC7p5Bc22U7jWSpQ4A5DoHPfx1qsM7DwTYvRnT9bY9o2nTUQ8hdMNp48ekh?cluster=devnet) |
| write-187856 | 535056368 | [Transaction 201](https://explorer.solana.com/tx/22DVCSCZAsCQTTGJ1rUp5C4oo1Su1yd1T48NEmUM8dnWxemGz9N9ApeFVo1YbETDdQwsEHCo5TfHJUJMmc8knyBC?cluster=devnet) |
| write-188800 | 535056378 | [Transaction 202](https://explorer.solana.com/tx/4UDLeVHZh4kzhF6T2wFV2KoB7Rerns45tXrySHVYmLpTnwe4uGjGN1d8QXAzxVxhwPL97uojocK5cy8Vy5jJWZ8W?cluster=devnet) |
| write-189744 | 535056385 | [Transaction 203](https://explorer.solana.com/tx/3Qi4ThCxdGFr3x65nyuezFcQYT99bSqbb7irrHYWR3Cq6THk7tvZZP9LisKqDgqjQaYi6DCRd3fAfoTp3mCnDPsK?cluster=devnet) |
| write-190688 | 535056392 | [Transaction 204](https://explorer.solana.com/tx/52DHwXm98a7iK1q7pHb3fxHwEeVZ5hBf3gNMxUxMGSMBdWg7awmF7vmFQU48WFBDYB8JyHn4m6FBkLUsroYg2fpG?cluster=devnet) |
| write-191632 | 535056400 | [Transaction 205](https://explorer.solana.com/tx/4VoNbB7HKShoaLRiCSmPLQMPua7kEd4qvFiRXbWRckg4h5djAxxtwnGN6W8dW3fKgsrMentEk1prmk3rNT2xsu4i?cluster=devnet) |
| write-192576 | 535056406 | [Transaction 206](https://explorer.solana.com/tx/3jCMwee6Jx3ej5Lj1PBZcgSbDwSPfedFjnvDSyGWYFC5i2PxbiMPgRBf2XuuBajr63QAXprty75aPacKrR5tKYtP?cluster=devnet) |
| write-193520 | 535056413 | [Transaction 207](https://explorer.solana.com/tx/3ruyr6EWu4vEUBrB2wapXxMXGN6xnRHtStN8xVbLC1yiFboFkDR24nQd2YwWee6XQ77GmAYagcsZvr3PR3tZwhey?cluster=devnet) |
| write-194464 | 535056420 | [Transaction 208](https://explorer.solana.com/tx/2R8vpZTA3V8Mv6VCdxMnfsbuMfHqmNfjYEpJMwHRSauzg1WLLuFrJ4Qo1Tr782igNCZDxgQkhy7kjsxtQYAH8qs3?cluster=devnet) |
| write-195408 | 535056428 | [Transaction 209](https://explorer.solana.com/tx/56ksWHonhPijqLK7untt1mRsadp15Yom5Guz26N4XcUBmEiULmhRzyaiAb8FiA9ktWr4oaJ1ae97HsgVGsfDk23r?cluster=devnet) |
| write-196352 | 535056435 | [Transaction 210](https://explorer.solana.com/tx/3ZdR7GuC9WxYRZxhAtx8pcTWmsuVADgtde5psUHTTGBgujDoPq33w3pu7dsxoXjyKKfc14dms67bgT626JjkeuAo?cluster=devnet) |
| write-197296 | 535056441 | [Transaction 211](https://explorer.solana.com/tx/3KiJbovz3PK5TafaG7k81rVMSuD7DNy2VM921rf1n3W4D8ighw4ByJoai2zzKBra2ChnedveSdnMWuiGNuQqhBoS?cluster=devnet) |
| write-198240 | 535056448 | [Transaction 212](https://explorer.solana.com/tx/3Zti5T7Y9bBFviSUAYxk65dQqpSzgzxRh7mataUhda92TFSfEWV61YY2CafXss9mGeaa27fUnV7FC1uNtSqw9K64?cluster=devnet) |
| write-199184 | 535056456 | [Transaction 213](https://explorer.solana.com/tx/25qeyhhFs9DzGAPhpQAKofE7R692U8oaikirnJVrqnwTcrr1qNYn6AHXRvrFycDfBXPiyKsuZ78w61d2TCaDtVE9?cluster=devnet) |
| write-200128 | 535056463 | [Transaction 214](https://explorer.solana.com/tx/nd1ZFbiqR8T7qxg6hnTEb1AxHGkij6g7faaGcQzp4imKqHjhizMxpszjT1HSuHBbhoQeEjRcCUhmnVthbySADXD?cluster=devnet) |
| write-201072 | 535056471 | [Transaction 215](https://explorer.solana.com/tx/5maAzRMHX6SEDdTnyetbdyVCucyegD7AZ8oMLDi4scaTycZx6hXPtQYVNK2wEeBueVkhGRzvme9KxB5nV3ngLCGF?cluster=devnet) |
| write-202016 | 535056478 | [Transaction 216](https://explorer.solana.com/tx/4HJnUUypttZgSCNb1aNhwGnsk8CEUdK9wYdcDUxuCAM3msofKNUeaT46pku3dwRXQoTc3yFLWTNLdp4QojyK2uE4?cluster=devnet) |
| write-202960 | 535056485 | [Transaction 217](https://explorer.solana.com/tx/1wuzrNTeBiAsHJkLSbGUkZDrbhvw9sLDffPZQmHTcUCXRbcaGy3x1dZLkRzTwxHMnYUWSHuhxnqPbGSPhaU1pKF?cluster=devnet) |
| write-203904 | 535056492 | [Transaction 218](https://explorer.solana.com/tx/2FsifroQEErWBwfkmGKKThwP781zGoCxc71C65p6EZifXGdPeeXmNjFeJXiKsjFpKgReNVU6MM4m3orXFwTZu4jx?cluster=devnet) |
| write-204848 | 535056500 | [Transaction 219](https://explorer.solana.com/tx/wDhSqmsdSCJ1g8tLbfPpUvPT1WAQMiXZcbEPer6PArFY3e1VZXiLMvAZZ3vTpUduzipvqCZiQAxSwQzRm3Msdp5?cluster=devnet) |
| write-205792 | 535056507 | [Transaction 220](https://explorer.solana.com/tx/5BeGybNjd6G9ViZkpsMC5UrDx5zWzn6U8hes8zTjnZ4AUiqpPY3XEjNoyg8CbpiZt3MKrmFLGhJYH6wcq7eQ51Uy?cluster=devnet) |
| write-206736 | 535056514 | [Transaction 221](https://explorer.solana.com/tx/3oKPHmAWDNqmYXQtfJ6bnnrQySTX1fGNFyskuLJJyk1wzeYbVnF4fGkWgNgRmitaQGtzhSR4iL4eGTfTMXASVpQd?cluster=devnet) |
| write-207680 | 535056520 | [Transaction 222](https://explorer.solana.com/tx/53QywRb77TRgLHF3jzoWAHZ2GFFQzKo6wcnPjHQEDYzRUrqwNsBEZQKgAdkaCfuhAShtRAce2iUnbEWwYSgjzEof?cluster=devnet) |
| write-208624 | 535056528 | [Transaction 223](https://explorer.solana.com/tx/z8E8f6o8joWvb9vvpswSgoLqBnMfQAivmGR7pUqR57rjwijcAZBEQPhEAYAiS2D26ZPvYcjZXEMZXDX7WyybSGH?cluster=devnet) |
| write-209568 | 535056535 | [Transaction 224](https://explorer.solana.com/tx/eC5wqqpWjRDvs3UpxnrXkW1xp6ofhAbBmQ55ZFxXeKvZfTN3NzpcktdPqtVQ5ChBjDhSy5GLWN2pHHDNY8QxqRi?cluster=devnet) |
| write-210512 | 535056543 | [Transaction 225](https://explorer.solana.com/tx/5Gygqt8rPDEKES5tBdCYUv12udCLVm2PkWrrWsy2d6kK9EHqKcsGWjGxz9ihCPce3gU6CCsLpfYwC3NfMYGDxjCn?cluster=devnet) |
| write-211456 | 535056550 | [Transaction 226](https://explorer.solana.com/tx/2srABhvR1iv9vgK5WnP9oxL5Hk6YWBB89Ewwnyr9QLUDi31PBthqK2E1knE9XWk27kebYWKLNZQ1pchLpCED8Ld1?cluster=devnet) |
| write-212400 | 535056557 | [Transaction 227](https://explorer.solana.com/tx/sPifrK8M3HpVPr1QmrXcVzrP2NQbe48RGcVY37QdhtSGZ5Fwhe4qap4CsKouFxSTis4RpozE23YreS7yeCkPpvo?cluster=devnet) |
| write-213344 | 535056564 | [Transaction 228](https://explorer.solana.com/tx/5GaxbYj8ASuUHiEnbAmyRtaXswXjEYV2hi2krjZJf29gtEK8bZFgZ2N7CtJQtFMgDNxW9XY1bganbdugWbzPqhJE?cluster=devnet) |
| write-214288 | 535056582 | [Transaction 229](https://explorer.solana.com/tx/2UjYZAALQJbdBG68BK7NJ8rFjWqtVex3ZGGGnxL4L5WoQXS4QsSBwhQY3WTaZ2VupN9K6aNpwvRGVAWcGVBDUTH4?cluster=devnet) |
| write-215232 | 535056591 | [Transaction 230](https://explorer.solana.com/tx/wm3U2uru6MWkSNQLZYZavuBhYW11fV9gmAmvdC8c9Q9mRZyNuNHhUKJQy7XyTUZPDBEgRh8rJyvnQH68oDHu2FW?cluster=devnet) |
| write-216176 | 535056598 | [Transaction 231](https://explorer.solana.com/tx/TuVhUgbBJeqXxRaQBFAx3L4xBJUvAfeehgu62unSENEJcS28go9yc52SdxMg12SqzXaeiWjjaKZe5NqhaeSQ8Ga?cluster=devnet) |
| write-217120 | 535056605 | [Transaction 232](https://explorer.solana.com/tx/2c6QTaYPVrv4ykdLUdUm7vusD3aeXLWktqfB1aoZPseYD7H41QQKbTh52r4W2QRRVBofqgGrSUoeTcswDCunx1iQ?cluster=devnet) |
| write-218064 | 535056612 | [Transaction 233](https://explorer.solana.com/tx/22W76MuaK7uQEm2UmYc3cq1qj9zHbEaBSxBC3xG1VZhwbVEcDkuUgZSd9tcW9cvkdCzJESfnfEXE5K6q15MjaYZg?cluster=devnet) |
| write-219008 | 535056620 | [Transaction 234](https://explorer.solana.com/tx/7CMHEju53qDB1Qe65zf9osqKJYJ8axgp4mg8UxrbEwDcBR5v39cRhdaDxEhYcgA3ps2WDa81eNyfBDG18cGZrt3?cluster=devnet) |
| write-219952 | 535056637 | [Transaction 235](https://explorer.solana.com/tx/5u3GJiaHJZGPEYrzavvDpagoMy2Sjim6PaHfaSG284MZVFL7JkAHTLPS1wga9xS7KCnNj9ybVQXFxuheDCGbYFXg?cluster=devnet) |
| write-220896 | 535056647 | [Transaction 236](https://explorer.solana.com/tx/3fM3QzdM4uSHrgSoeSC7huK7Mg2saCpURSDuJHcNVizUNSZnwuYjkqndnDeLNApPrcuAuTykSD2pPPN8hbNFxFTR?cluster=devnet) |
| write-221840 | 535056654 | [Transaction 237](https://explorer.solana.com/tx/2JniWkdfP2YEmvFz5K3YZGwUSitXEzEqnSM6Mno2Mnxyw122TazR1JurojA9Y9oN79j9EiHmvvSDYu5qacscAvBs?cluster=devnet) |
| write-222784 | 535056662 | [Transaction 238](https://explorer.solana.com/tx/2YcE6sEvWFZ5uWkF9i1gdsou9xymxG7yk7o19g5JcDyTBkqgVbGDQiiqhQA7k4KG5pcxe43vvF8iV466HTMEB3dz?cluster=devnet) |
| write-223728 | 535056668 | [Transaction 239](https://explorer.solana.com/tx/2tMM1kSchXJ89oXExxtm13d8HXTGUaC2R1NEbTPNDTbSAHbYPhhSbyjH1DpBJdx3Bw1z2xsgtXZY9kTZuCpbV26V?cluster=devnet) |
| write-224672 | 535056676 | [Transaction 240](https://explorer.solana.com/tx/jymCJiKNFbhG2TVqMc3jyCutqz7HqkXAg1QGhvdpqGsL7VmVohW1qXbhbuXZFJiQkr2U3ZsvZE6wNGS6yNhm71v?cluster=devnet) |
| write-225616 | 535056684 | [Transaction 241](https://explorer.solana.com/tx/4jv4LDbhGLSR1TzHtLBSXLiYcfdLzx17zrw9mg35Mv5tbNMopnc3KSTtKwHqkcpzjQgJyY9DfsKz2NhAv8NHqUiS?cluster=devnet) |
| write-226560 | 535056691 | [Transaction 242](https://explorer.solana.com/tx/5XoNwvQX1iiihkPhhcuCGub6gZsce4BzCaqLG4sD1YXvHo6FM1uWpkk9YGxYGfwjS27Q2APCHKMcvuStKUccuu8x?cluster=devnet) |
| write-227504 | 535056699 | [Transaction 243](https://explorer.solana.com/tx/5W4rwfJk1U47VwdBAzv2hM1mwLjuYTkCn4xnGdETpBET8x5GVwWWa5bbp6tcfU7uKPXqHAcocpxo6YhUwxastf6?cluster=devnet) |
| write-228448 | 535056706 | [Transaction 244](https://explorer.solana.com/tx/PTMMoY6W3Gr3MeZ8252xzWTfcz49jKvXSCg6a9aUijKykPJbS1GNpnSHeDh6265vZbg54hb3MiKEtqAdh43LUhx?cluster=devnet) |
| write-229392 | 535056713 | [Transaction 245](https://explorer.solana.com/tx/Fiue5tbeiaUxiuoxaPmNDSPFqFa4N55fYHguXqNFARcKLX2cX2ae2BY6Yar46fw7s4syEG8W6z7WucBQdcZ44DL?cluster=devnet) |
| write-230336 | 535056720 | [Transaction 246](https://explorer.solana.com/tx/4kmF1YT5ZxvoBuRbkWHiSzJevZQpQgxMpk31icUEYMteJrwaq2Ukf7kwxTVbwV8NsdjcacvNvzTK82QbU7uQ6Wn8?cluster=devnet) |
| write-231280 | 535056728 | [Transaction 247](https://explorer.solana.com/tx/5ydsKB8j5YYkmsmRcop3uyb9B2vHMhyk1As3FGjguHTR45YeW7PspsLQr4WrY1XGJ2f44bv43HwVmrfHZZGd8H1K?cluster=devnet) |
| write-232224 | 535056735 | [Transaction 248](https://explorer.solana.com/tx/2YUxRZEsqNxaaee5S6AXK3BKeSMZ9UJ4b4npKRUb22mGqAW3GJJmsjiV1kUDtctPZ7fjpHAc2tE5PPLAWGLCtFUr?cluster=devnet) |
| write-233168 | 535056742 | [Transaction 249](https://explorer.solana.com/tx/36MutxSZdMf48LKtUxrpuPBHY9Xf7rwuANo5zC2SHFbfjPCD3JrRLjci1jULgFWvwLNVq5gumkK1TEn9CVdiWxPq?cluster=devnet) |
| write-234112 | 535056749 | [Transaction 250](https://explorer.solana.com/tx/3t7yECjE5bY512GTyHSXAyyYiRZoDPqZhWs5kbfq5nk86etjpxATBQDeLU9xABBy5i6TjeAavZRutLf1LoKasgLa?cluster=devnet) |
| write-235056 | 535056757 | [Transaction 251](https://explorer.solana.com/tx/ammcshxFuiA4KLxLp3gA7AodZPQ3PikekjhvrVuPRLmJH7YmjKZ8E7b9zAS2WGhon1Jnj1WaErq6MvuTr5iJbnT?cluster=devnet) |
| write-236000 | 535056764 | [Transaction 252](https://explorer.solana.com/tx/5xXktnnppsNTCJ7S7nvRESe5TM1ikMiz91DB1wxkcnTCppyycDDVF1dFno6bw3bvojmuWRzrUdz1pujf6YH85YQk?cluster=devnet) |
| write-236944 | 535056771 | [Transaction 253](https://explorer.solana.com/tx/3fXv7abGLRxhZhguZn7FTnaCi1skJ96S5VDUDZSYvk54uZiWTyPLjdAMLwaZjP9wDsYE5uRgAyo2Pxf53ZNmrVVs?cluster=devnet) |
| write-237888 | 535056779 | [Transaction 254](https://explorer.solana.com/tx/2ZWdjvFtvqwLs2VFJxWLp5qdpqADKbJNYgBAESFJtBvhW4An9C9B5WGherHWoTgCPi9iba59rpvHtpyGLrmcqVPr?cluster=devnet) |
| write-238832 | 535056785 | [Transaction 255](https://explorer.solana.com/tx/3MDDUqA8N77aMG7Yecyg7Z4eWAiHzwvHrHifYkUW6GBT7sESfJFXgyUVDbBgeTnc7SNaGaU5RvC3gZB6PWGQhAGL?cluster=devnet) |
| write-239776 | 535056793 | [Transaction 256](https://explorer.solana.com/tx/4iU7TTmJqth1FiFP2wyrD3Pk1TqfYEf3HyxGcqydA3r1pxn4zQzMxpdTT87dURXYHjcVjZTgywYY9g4D7gjFCPnY?cluster=devnet) |
| write-240720 | 535056800 | [Transaction 257](https://explorer.solana.com/tx/3fBynGP5x7DrKSyqcYDDC1k3DCn2QDUTvnz1hjU5hgC5NDECQuW9Z2kWQkb8m1dWUNWYLEw9FfyoCdXh4iVTAkp9?cluster=devnet) |
| write-241664 | 535056808 | [Transaction 258](https://explorer.solana.com/tx/28mRSurzW5Ln4sqGA9LvryQgfEpLzydKeFF7sXF27bEw4aotdRTj4RRuyCoFSTuaH4TR434m5LN4GGJWLfFUCL6F?cluster=devnet) |
| write-242608 | 535056816 | [Transaction 259](https://explorer.solana.com/tx/5eg1HWNtdebM6cefiiRv9ZQeF3nQF4zD3wA6BNiVnXKedLktZpFVkvugdVwteXe9dZC3X2r3AnNXkuNwsB3KmjLM?cluster=devnet) |
| write-243552 | 535056823 | [Transaction 260](https://explorer.solana.com/tx/2VR4JwQP4msyy2ntzGCaBZxBJzeXtkDrCcgk71szDJZbQTEF2fyZLXYkYTMbGggtECdb732NwWprMRFa3GQv1xg4?cluster=devnet) |
| write-244496 | 535056830 | [Transaction 261](https://explorer.solana.com/tx/5dQucg8a6FDxPuqmqH3w3C1r9sarEy4jJQLzezY5tfU94B6a8UoriSkJhRRGsVYbbFFE315nWwSG8LAeHnVFnpfc?cluster=devnet) |
| write-245440 | 535056837 | [Transaction 262](https://explorer.solana.com/tx/a1xNeF1aufp6zR822zUHYqVp12qbMV3hWVkbFrUKV5FLGQKQTKjumCb6UhNzgw7p62HuckauncRZUNZaLCZ3rpE?cluster=devnet) |
| write-246384 | 535056844 | [Transaction 263](https://explorer.solana.com/tx/3UeV4shPND5DnhVaKkUMkzQt1wcY5WCjnUgucvkxySJZRnqRumTM4oFXpzi9Xe3yaAvnba754QxcvNdVK5HPfiJN?cluster=devnet) |
| write-247328 | 535056851 | [Transaction 264](https://explorer.solana.com/tx/8GYnYSiAobM9EpFtzNLnpDZeDxE5h8A4CriUCRPCKPjhvXZ1qxZNjRrb2oi64VtwN2TKhbBhWo6UiLAecRWLAy8?cluster=devnet) |
| write-248272 | 535056859 | [Transaction 265](https://explorer.solana.com/tx/HKK728UFZZgFJ72JzHWARnUqRLCLv128nVB4ZUdmw2bXnrL6dnpbMQ9BUc5RfVuTmY7N6tLSR7bkgNTc815K3eN?cluster=devnet) |
| write-249216 | 535056866 | [Transaction 266](https://explorer.solana.com/tx/8Gd3oNnFS6mRcUfyUecySh4Ehk6H2skPiYUAbLDSnLXQ83vyQ85yycMno2BMVRHMUR3Yq1H1uztkj5oq4vAcvS5?cluster=devnet) |
| write-250160 | 535056873 | [Transaction 267](https://explorer.solana.com/tx/33fMpj7GoLzvMMn4Ew4QiSz6Gxwg3eWxNBrwbwBC3h3o4bEsMNSGpPdTxwqVgzicjGppMsW2wW3bjB1FrsomUsUn?cluster=devnet) |
| write-251104 | 535056880 | [Transaction 268](https://explorer.solana.com/tx/2gEFf2M6XTTc5jeB55zj2ZxBMQwKCVqcRJKJafPCqGrCXBAkT1YwRXJTxcjYfZiNz5bbVLxQGGF3PsyKfonSxfXU?cluster=devnet) |
| write-252048 | 535056888 | [Transaction 269](https://explorer.solana.com/tx/36Vvrk4pWAjvKGPqgwesn43SjTM1H5YHqCXnNyXCpyZNUkodbDvfktwo9CVYdkha8eiq4Zsano3x6WRJWbJkdTig?cluster=devnet) |
| write-252992 | 535056896 | [Transaction 270](https://explorer.solana.com/tx/48hU9TbEPsSiT8DvZRvQ7bc92DuQ9wuPvH1DU9SXLWcoUx2164fLq1r6DG6VAGpVj7it9XxRYQwRZPE4xaxDUDB3?cluster=devnet) |
| write-253936 | 535056902 | [Transaction 271](https://explorer.solana.com/tx/46PAhq8HqXtVmCJn1kVGuZrcvUBu39aJQfSo8MNLvBvRU3nBpCgzCJKJAf8yTK62FyiYGtaGGsk2p5YyFbaRsHs7?cluster=devnet) |
| write-254880 | 535056909 | [Transaction 272](https://explorer.solana.com/tx/2cXUxTX3qrwjLmZjoBWLHtLD7Vsaq4XyacE6iL2p35oRbsp3fc7P1gPKdLVpD6bTjYzZZkuriUfyCEwePFHwLk1d?cluster=devnet) |
| write-255824 | 535056916 | [Transaction 273](https://explorer.solana.com/tx/45C6CN7fSasUrNgvEgjf1HBYU9u6VZD5cGsbuxtJhBu9xiU6MDvoppr7ir1YmPzUefL4H6JzzHrNxN2bLZ6KHamo?cluster=devnet) |
| write-256768 | 535056924 | [Transaction 274](https://explorer.solana.com/tx/2Egw3S4rsH1seMAdB6NwjHKSjgycetDjQU1WGxkn2ExVPf9uuiHCzSPL3t8cxWYiGMvTRhv1fBeZGrL1QTRBnqxj?cluster=devnet) |
| write-257712 | 535056930 | [Transaction 275](https://explorer.solana.com/tx/R5mHVxqdX2wz22u97BJTKQACr5hDwVp4NTqtZZ2GnbBRZyFY2KB8xdGJ7HYbtLSMuB5zC6AhMvdMPoKDrdVAvHK?cluster=devnet) |
| write-258656 | 535056937 | [Transaction 276](https://explorer.solana.com/tx/YYXmi7S4K4jCGLTuSs1Pex8tAqnhwqTK4C9jnChYLFGxhi8NMcR5hkUagbmcyu6gcd9tvFnrG1RcinwMN8o3SCu?cluster=devnet) |
| write-259600 | 535056945 | [Transaction 277](https://explorer.solana.com/tx/3fF9neV7YfM9G1zBmQELZjx2KTBb9c5xZNTgVVsQhLEDd5K36Tu5kT2cWJzJy4w58LBzTkixX2R523yQAVirb5JU?cluster=devnet) |
| write-260544 | 535056952 | [Transaction 278](https://explorer.solana.com/tx/eteqtta6cRxaMyZzhYLGWNCBUWYgNrmx1cb83WnZyhAYN3EwupRqTAL9eJJztTvBrgqvUPFWdVRspcWzx4i12UJ?cluster=devnet) |
| write-261488 | 535056960 | [Transaction 279](https://explorer.solana.com/tx/4qsKMChwpawsEp7zbkvGE4WrJFBgWb9TAPo5KKR98iJfEf3JurmaHY9KAq5nDQqvhxnjgRDJCyzxATBGypUyzU1o?cluster=devnet) |
| write-262432 | 535056967 | [Transaction 280](https://explorer.solana.com/tx/Bx2CMkdgo7rWCUMfR3hSs2H1btjsMfbdEUEjsyn3y8V1gA8FdkfZFi5sch3ee4EMRsHeyKVsagNF9eWhWDao2uU?cluster=devnet) |
| write-263376 | 535056974 | [Transaction 281](https://explorer.solana.com/tx/89X1foUwFgdfYTHajzKe624PQewDxEyksdmusQJS8KyLQzpQ39tNtLB3siquwTA4eVDdkKns1S9oZWgaPAJiXti?cluster=devnet) |
| write-264320 | 535056980 | [Transaction 282](https://explorer.solana.com/tx/2onAsZeL5GNuaajjUfQ5SwuCQXn8QXtTtXzUnVwbpQUhggnKJYEiAoeNHLZKmK2cGETYDnbMFoYcgiULhrAHKqxf?cluster=devnet) |
| write-265264 | 535056987 | [Transaction 283](https://explorer.solana.com/tx/5Aoub9TGZWv47DwrisbD1Hj8QKxSUvm7mGRmWSdkbGvBkaSxUVTQKy8LdZeMvamgMNSjzo1jWSZKTDBs7TnHGZaG?cluster=devnet) |
| write-266208 | 535056994 | [Transaction 284](https://explorer.solana.com/tx/5TsJSe8hfz6aCXvnfh8urGGGtTvZoAThEUeRkUFokGSPFXtjyy6dgE8rUfJzEBSECNPNqDFaDPdhWiZYHPfwYGih?cluster=devnet) |
| write-267152 | 535057001 | [Transaction 285](https://explorer.solana.com/tx/4Z6A4qNjQJXeFv5B9DvBr1MP1sgxbEfiNr4p6TtqefSwHra7aYfZNjxYpiy2KqTfU6URd2UzWF4fufPU8PLrpFWp?cluster=devnet) |
| write-268096 | 535057008 | [Transaction 286](https://explorer.solana.com/tx/5r9J8Exfjh82ZfAsosYMZoZf34vZGVJBbkgLc57vuh46xGWugiNquZrvV78Eer8QkCUv5fz6TXNRCWyiQwbXnLrV?cluster=devnet) |
| write-269040 | 535057028 | [Transaction 287](https://explorer.solana.com/tx/4UoHTruQXXpkUnqHzqGdMANrdkSqoBF5MToLPjjRcy6qC2Yn2CpN4mg3yX7ctZ58tVs1VT6LTbv3rwTXFjaSPDYx?cluster=devnet) |
| write-269984 | 535057036 | [Transaction 288](https://explorer.solana.com/tx/5eFmWwjtUyuPTdA7RPS2hfzAqEX1yULm6gMtnmgyxk15WjyZJRCaLVkrjDEeGcyEuCV6kcVXSxbJrPPmhSexfxeb?cluster=devnet) |
| write-270928 | 535057044 | [Transaction 289](https://explorer.solana.com/tx/2Ygz5RVHgp5b5xGmb6625rXQ99E2Jp3o3BJTiT677ikP2xoAVFMNomDhThFGABQfC1YuYBspjTavNNDGxauaKY7m?cluster=devnet) |
| write-271872 | 535057050 | [Transaction 290](https://explorer.solana.com/tx/MX33vtSWEM18q6oCwXtBAjQMXaegcTv6XG366yUCvTfmtVxVxy3GYitnTyKoXBs2CjGYUcLMVdWPiJL5YFkfeMm?cluster=devnet) |
| write-272816 | 535057057 | [Transaction 291](https://explorer.solana.com/tx/3Jcb8XkDDTeCDUN6ofqz8CB2KZSGQ3s66AboasdTLEDNCBd5KR9DkCVLrSrpGjokkfBxjzRzpNv1qvw7MHFBoPBW?cluster=devnet) |
| write-273760 | 535057065 | [Transaction 292](https://explorer.solana.com/tx/2XEN2o8cWDXjQxWo688mEfc5AR1V4dL2ctT3y7TZx3bT6vtssf2srMhufMzYVDb73gawgNysWz1WHFk1WVYnTT86?cluster=devnet) |
| write-274704 | 535057072 | [Transaction 293](https://explorer.solana.com/tx/2CNXbHQtPMBKBrsH3RvtauivfPBQNUshTA8ZeaFHf7MuMnn7CqVYo3HVG58hwKxXFABCJ5qp6xW5bP47ndzYM42v?cluster=devnet) |
| write-275648 | 535057080 | [Transaction 294](https://explorer.solana.com/tx/4wupSjopxjrwi3pzt2e7DDyHa9Weag5fHcEKvyoc8Z53FfMX3DsKgvTyaZp6QxB87yVYnRRSdyj3t3Uo4FYrZWVq?cluster=devnet) |
| write-276592 | 535057087 | [Transaction 295](https://explorer.solana.com/tx/5AWG9pKJg8LZeisJC4jHrEJwbXkyxiqebuWp6HPmJgfJee189uJoYkGYUZkxU7Y3mQMC8CXxarv1SvVUzjp1uArg?cluster=devnet) |
| write-277536 | 535057095 | [Transaction 296](https://explorer.solana.com/tx/3cVJwP3Uj3pYyosy63EwYBvHpKXbFrNa4DZtLZCKYEjGzWmRJjrfHm8f5Jz31ufe4pAJMuyxbbjgWBQ31Shwddjm?cluster=devnet) |
| write-278480 | 535057101 | [Transaction 297](https://explorer.solana.com/tx/5D2t8m4yVA3voG1iPxkEaZgHYV7mTkSRXARfj3EhcE5zPt3d3aXnksKfyXV86Do6uA8uxGzXdfz32BAjDTEcKLk5?cluster=devnet) |
| write-279424 | 535057107 | [Transaction 298](https://explorer.solana.com/tx/2oeeKzKhhDMGqRPF11s6YjCvgsaYbWtqgr1tVswX4RabP7VNPsyQ2EZjCNYtYJgHBakDoBLdMK8GrYG97Vr9VeLA?cluster=devnet) |
| write-280368 | 535057113 | [Transaction 299](https://explorer.solana.com/tx/26nD7t2RvddxX1E5rdytqs7QB22fxkABk9mWeSFKzxMgfYLgVhkQMWZx9kYV1Pi386ydg7Qzqy2wvDffRfUdP2X7?cluster=devnet) |
| write-281312 | 535057121 | [Transaction 300](https://explorer.solana.com/tx/5nthYf1KvYLFbSS1ox4U9oQb7XivFtGDiifSPxms4SDKwNaKegBRZWyKeAr5JefyDzcwQYY6mPfzZE5QhHKMizYP?cluster=devnet) |
| write-282256 | 535057128 | [Transaction 301](https://explorer.solana.com/tx/3RCNFGTZdKRuhvHd9xi3p1hK21CjP2DjLq59L1qd4zCMMSY2sXRdqDhuCUdpCtLF4ULHo5zndP3vUqACd6izmcDP?cluster=devnet) |
| write-283200 | 535057136 | [Transaction 302](https://explorer.solana.com/tx/4yKpgPopkmUGYLLyD68yLTadZjs1mJKYsE7BQdgSgYGGmkSrdz8jXg7sfssJQD4FrWTChpEe7mLCyKufCXscTGVL?cluster=devnet) |
| write-284144 | 535057144 | [Transaction 303](https://explorer.solana.com/tx/5fxLnw475JBQdHZeMPbj5PcbnqeJAvA2RdBQvT4VB2iR7umQeg9PhKz5TvaEZfRReLhN7pjSxB1hfZwyB5iwvQLx?cluster=devnet) |
| write-285088 | 535057150 | [Transaction 304](https://explorer.solana.com/tx/2E9rwc2uH2ZiL9fvxS7VrjQDPtqjwM4KS8Z5jc3CshJ6eCVYZ8UDvz1W7Jx2QJrewuSqUrbLgmwKeNubuLAYvgDv?cluster=devnet) |
| write-286032 | 535057158 | [Transaction 305](https://explorer.solana.com/tx/YFjQTEQZiQnMEqj5MA6QZpnqGJPtHPg2t3vcWGDTJ3oQdARWQW22RwFCC1dVeBzJhUBALszE8XNZZV1MGYzDqSB?cluster=devnet) |
| write-286976 | 535057165 | [Transaction 306](https://explorer.solana.com/tx/3g3PwddZ1K68EopsP3np7s5ZSuYzozsFcbsa9TqD8eCP2dyZFr9rojtxgAAWFpktkxHafibA2fwJdvqfq5qUHA4?cluster=devnet) |
| write-287920 | 535057172 | [Transaction 307](https://explorer.solana.com/tx/5PYtXGVZ24Lt7neNfyWWUJCZGzUzHqpVXWpNve1D3yjhRKyrmrwhzfKhxFNfv528CxpiE1S53nL5YKPKjykLjW6w?cluster=devnet) |
| write-288864 | 535057180 | [Transaction 308](https://explorer.solana.com/tx/3rcmhQFWigTztS6P7sAcTmC3o39XDo5HaKDBbsa9td6WuCuhs5XJymTPvv5CXdqDbjbqhfswqjVfbHBnYyYvCp7d?cluster=devnet) |
| write-289808 | 535057187 | [Transaction 309](https://explorer.solana.com/tx/678kwFrWy423dWf6tvSdKHbxbKJC2fBxkMLHLkJkw7qbEk7sQGgc3yVJ1mjp8ZWnkzP34QLnoS2USTxw5DVJpiFt?cluster=devnet) |
| write-290752 | 535057195 | [Transaction 310](https://explorer.solana.com/tx/5DyVMwSgq7Evm6T5QJR3k8Yctzy3E3GniVXx23rePu1cgJ7ui3dsNBXBXgwH4j8CmoksYvaroxQtKqboYNJvA5Ze?cluster=devnet) |
| write-291696 | 535057203 | [Transaction 311](https://explorer.solana.com/tx/22NU5osM4qYUtwnFYGr49dwkRttQWf62bDp3UFz5LwStB8uRdJs66sew8KJGUnhLACybaHxB74JvDem3AS6mE6au?cluster=devnet) |
| write-292640 | 535057210 | [Transaction 312](https://explorer.solana.com/tx/5DCBrsdXNkdRfdwhFoznFNV3AbmTe85qpQNEb6pGy1krvChAKffCEpteax2N48VeZXcd14C4Q5eFdtGeWrDvER1B?cluster=devnet) |
| write-293584 | 535057217 | [Transaction 313](https://explorer.solana.com/tx/4RG2rsRHTYEafBkwXiDD6qGnueEgqaarQz5GoC12rQ99tNvN6ZG7iSyQvBTZUvBFAYybdZAgoWHZv3Vf3SWVS5eH?cluster=devnet) |
| write-294528 | 535057224 | [Transaction 314](https://explorer.solana.com/tx/27v6wTqvGos6ozhjbYtQEg3ctKkNZukB1nfY5pLKa5NVy15iQ93DTwH6dvhLrqyRHiQpPKzsDYSLLBakZ4UR8rNd?cluster=devnet) |
| write-295472 | 535057232 | [Transaction 315](https://explorer.solana.com/tx/38RWV4AxvGmH8frj7PH7FAPSHHAh5CozVPku4GvmpSY46qxHhKd3NnJ6qnjWMiVFAvYA6XjA3Nm3mXANTPRVs5iR?cluster=devnet) |
| write-296416 | 535057239 | [Transaction 316](https://explorer.solana.com/tx/2WjcDsNg4tQAF25hRiH8g8eaSZNWmmTa8NuccV2Yw2MvYcq98nfkJ1MSzNceNpqXJcrUdXmUNwkxQZNb2W9TZGjB?cluster=devnet) |
| write-297360 | 535057246 | [Transaction 317](https://explorer.solana.com/tx/5zRfnAtPRWJ9wNdyphYTxQ3E5w8VANHGCcoDr16XoFiWvopXcQBWdDCXzhrRscuFsVhhYnNgiaWduzXeaDBLG5Pt?cluster=devnet) |
| write-298304 | 535057253 | [Transaction 318](https://explorer.solana.com/tx/3NMPYU6oRRTXYEvtWchcRZUrBoya6REPFPAZKhDz6ua3LY9CEcjoDDWBaaPsMFf7EkwPwpSL7W2PZJ2tztM4N14Y?cluster=devnet) |
| write-299248 | 535057260 | [Transaction 319](https://explorer.solana.com/tx/38WMTeNm9wxeyXah3CAGoYrt2P4GBBavgJYyvHCb5auLQCxs8ruo237tqMCuke2Bn78dJrXnmw652e96jHSEmuiQ?cluster=devnet) |
| write-300192 | 535057267 | [Transaction 320](https://explorer.solana.com/tx/3JrRju8PkA4nZsCgGC9x2YFwzka2ycBKYNzi7iF89oUvLuQsSLQ4DohQBPjQmbMfkLsdFinZufQudF61xMmUPkXB?cluster=devnet) |
| write-301136 | 535057275 | [Transaction 321](https://explorer.solana.com/tx/Fg7SLMVHHheMfri2g6PirVkwqpcaTVukcnwrUZnTmo3xYnE6BcYjYCZRwuPPxMjZPaoFqQwo19tFWNH9Reit7GU?cluster=devnet) |
| write-302080 | 535057282 | [Transaction 322](https://explorer.solana.com/tx/4KVxi5XTvNMoZUWkgUXQwtashnz1WC2XUHGqtG763b2y1PAs14B6L2rbiUu9M9RWRkhLG14LFvATGSwTWUCntrFP?cluster=devnet) |
| write-303024 | 535057289 | [Transaction 323](https://explorer.solana.com/tx/2nKYFdU1uQ6YUpMhu1bFWrgoUEd2VqtVbovQyCfMUhkp2eaC4arzEQXDSyxPnKwFcmzEoE49R5pCLBSJ6FwnGXgR?cluster=devnet) |
| write-303968 | 535057296 | [Transaction 324](https://explorer.solana.com/tx/9mZ1PJNestcL3Qner8NkSxQ8DpdtrfNvGtoi4BFY6DpNR3woT3dJ7F5DJHscm6eMvLxg1MNK9NEh4T5AcmDPKMF?cluster=devnet) |
| write-304912 | 535057303 | [Transaction 325](https://explorer.solana.com/tx/3mtb7rP1NTPcUPjWFpbkyFEpKqh5iNqD8Po8x1AcixwZ65zLWmf9GiujqqPLpMjT5oS8tKSVxJE8VgrAGTdp1J1w?cluster=devnet) |
| write-305856 | 535057311 | [Transaction 326](https://explorer.solana.com/tx/27a7Z3tNrFXfxuZaamGDoLNLnnNXGp7HTzdUXsQXoQFs54HjLAWYpukd8E3LbCoRw2iDrZw64bAZ1U1QFuWCHX7j?cluster=devnet) |
| write-306800 | 535057317 | [Transaction 327](https://explorer.solana.com/tx/4sYh2XuvuFVn4i4KyVshLRPm5ogHHPdNKix4bxV6q9vDVWYhadjk3vRsC497JwsWHGEwP84qhw2wC1vZEkHUvhAh?cluster=devnet) |
| write-307744 | 535057325 | [Transaction 328](https://explorer.solana.com/tx/vs4Svm8skXaHL8FUcxTHM21X7MqXx5M62A2RJmipMnubBnibkkWgThisQiXadz69BTan1Auy1NTt31ebAybLKPq?cluster=devnet) |
| write-308688 | 535057332 | [Transaction 329](https://explorer.solana.com/tx/2PRpbKxajnVmfB9mjdiWSxTk6BXEAUegC2UnnVW4bZn3AhPmQjN7R6vhkJ9yee2VDSxPwhdVSuJqyPA65rNoxCH3?cluster=devnet) |
| write-309632 | 535057339 | [Transaction 330](https://explorer.solana.com/tx/39xmRTTFshARbS8hNWBtPNQgCxEEL9xqYBtPTjmA4h3ztBJ8e2BUmSy3ZduWi3Y4uFm6oSqzt83r8qqSRcx13UkF?cluster=devnet) |
| write-310576 | 535057346 | [Transaction 331](https://explorer.solana.com/tx/QqzCWzHNdBcWzecTaVDKy6SecX3wehWTVzpRFffK1y558uvczDW6oPDfYn5orTDE5u2NK7bVydun7Ne7L9QgMJW?cluster=devnet) |
| write-311520 | 535057353 | [Transaction 332](https://explorer.solana.com/tx/4iuH1HmqyXSHmUPvb7FfmGx74SuNTNTCf2vJBbr7XWtyWFsCBqvC8qWxmKJskyBVimZgE8UhsvznR1a5EL3evXpR?cluster=devnet) |
| write-312464 | 535057360 | [Transaction 333](https://explorer.solana.com/tx/FKpC6N78roQQoTAjHtijyDUoPb8YVJ62mydy8Q75xUvQ1CBvYT7bzHyC8aCDkdQasz8MSX7xjHjcBMdN9fLEZA8?cluster=devnet) |
| write-313408 | 535057368 | [Transaction 334](https://explorer.solana.com/tx/3jPv6WJQgZS3tCMHgNGT5nmbcXgjZeVst758XqRcgJd7jgQ3WLTFqCKAqh2M2gNJKD9ixe7BYFevsacsbKZpM9Fs?cluster=devnet) |
| write-314352 | 535057374 | [Transaction 335](https://explorer.solana.com/tx/51ER8Lk4i3kR8sGf4vdRbBZXM2PJ83sinDso1egFVT8NyTaoyQkuJGphxVpLtmNduXbD1nzrnw7sCva2gWtpvKjh?cluster=devnet) |
| write-315296 | 535057382 | [Transaction 336](https://explorer.solana.com/tx/5qrnukFoLYDyqVpTZiYzSCp3Nt47Lg8KETG1wMq2GNDfx3hGhtP8ZBQTi5bfgzU8wrcrcvbn5nr3iLgJipDmBpwb?cluster=devnet) |
| write-316240 | 535057390 | [Transaction 337](https://explorer.solana.com/tx/37spoFkEC7QRDCNiYeR81hGjneWJabPh5vPCKyUAU4wsNhgKfNFmXB7HtmNV5R8e8Eob8gYJJfj8kdepdJo7mFu9?cluster=devnet) |
| write-317184 | 535057397 | [Transaction 338](https://explorer.solana.com/tx/55p8vAoKcknzGcVohYCj9snmtBM3JCyLEzGcgofYYEA7oUj3XQE34GdCD68HYevynsfNQLSi2VhWAmT49gxh5UTJ?cluster=devnet) |
| write-318128 | 535057404 | [Transaction 339](https://explorer.solana.com/tx/2QAxyK75NQFiuL22DFqFUog6W7FnE9uN8L1xV8JL65XBEbH7KTc1jWMXJ8PgGiuAXw4btYdJYtLUhPrnMBT9qjZS?cluster=devnet) |
| write-319072 | 535057411 | [Transaction 340](https://explorer.solana.com/tx/58FPUg134FuAYC2dRKziVRxQXWiVw7VLErA2REmeeRhdppFe3CRYC4tAxLt9W82nWatRSPU5n1UTJnYMqmWyzdLa?cluster=devnet) |
| write-320016 | 535057419 | [Transaction 341](https://explorer.solana.com/tx/4ivCuysXUP8Gq47N2F6T78Ch3nkAFBPeMnjbVPFkohYaVTG2Bu7kaR5pGobN7uCwgfAMbTjhNELyqqfRuAcS3dz9?cluster=devnet) |
| write-320960 | 535057426 | [Transaction 342](https://explorer.solana.com/tx/36TzQ4PMiyQVK8uej5ufTFYKeXVmvWgrjxSuwDCzK6DHgPjgdrobh3YWHvLCqz3y8gmjnyoRov6VTQNkGxTZ6hAQ?cluster=devnet) |
| write-321904 | 535057434 | [Transaction 343](https://explorer.solana.com/tx/4qm7KDaKJAEPkFiy3Kx7EfN72BDTnMfrbUAYwop2vvSqT7Ncawec3AhizuN4NWSvvZLDG8fVEzntYWtUtSCEL51Q?cluster=devnet) |
| write-322848 | 535057441 | [Transaction 344](https://explorer.solana.com/tx/VjUZado3cc4yPosQkbQZ7qATcXm3CcXcXS72xLaHu1i4hMFCKYGc6CFzdmMETu3xtiUZJ1ocoorN2pAEzhyKmSZ?cluster=devnet) |
| write-323792 | 535057448 | [Transaction 345](https://explorer.solana.com/tx/4s38J9FYysjn1VssqBhHhwzuixn17CLBPGxqLZWad263J3urU5MGkAdmL5on1B9xaqFJsrSdpS6UQZ8rWaF7RJgh?cluster=devnet) |
| write-324736 | 535057455 | [Transaction 346](https://explorer.solana.com/tx/KescUN6kP2u7EM9yQcoAa8A3Bh7yoLQnZsTyDFbbBs7RfKwcPwzitpMbBnwTaif4K76ut15iBJKY7toG7o6zt4v?cluster=devnet) |
| write-325680 | 535057462 | [Transaction 347](https://explorer.solana.com/tx/r9xNHAMAGE1BbwKGePqv8UaLfB4Hckg7n67YtTdK81VhHWdXPxLc86rrFGptVeVLFiZckzJ2E6UitpN7VCgNX6L?cluster=devnet) |
| write-326624 | 535057469 | [Transaction 348](https://explorer.solana.com/tx/5pXDsHchRLg73QuL6RrZMZxEzymY2db88QFAFfaWebQju5D1xn5K7vgTETVxZhDSF77wKawWUVHGTXLtnjPd6mh1?cluster=devnet) |
| write-327568 | 535057476 | [Transaction 349](https://explorer.solana.com/tx/bc6qF9odLbqdGP49gH9qk4pnsbEpmScuuryRa6za2zJsUi87ofzagM6kjPGQZf3EhauiHYgasPXNscdYt2zcG5Q?cluster=devnet) |
| write-328512 | 535057484 | [Transaction 350](https://explorer.solana.com/tx/4FjsNrn5pzgYx3TqdsSjBugGurKV3id5Byk7TXex5JKsomxH31FWzcxm9mL1f4Kp6EKhGnAnUTx93Fi7raAgpyXv?cluster=devnet) |
| write-329456 | 535057491 | [Transaction 351](https://explorer.solana.com/tx/446zL8isvD73f5Feja7g5foX3DcChHF6bMFQ4g1NQTbhTGgazMvHcHnZ2tn6FqxvwFCeg2hG1bGAFAHsKd7dc5cD?cluster=devnet) |
| write-330400 | 535057497 | [Transaction 352](https://explorer.solana.com/tx/4RvbmD3pVJhiS8SK8KasxRS6XC18C9CCQk6qe7PSC1SYEj2eiBKEMUKWBW7WxD3wYQQB7bRyVeQbQQBn1pWrLLa2?cluster=devnet) |
| write-331344 | 535057506 | [Transaction 353](https://explorer.solana.com/tx/2rMCn3ShcDSnZ68c8dmJthmUNZHBQfoNyXczM23BGLoUZzPXLpZ1piFZKjcargHTU1ZsF159V4xcde7Q2yoryHD2?cluster=devnet) |
| write-332288 | 535057512 | [Transaction 354](https://explorer.solana.com/tx/46NivJY4tzUWLgbHG5C69fiPFn7U7bcbqamsRiWiUX7CGbqSzVPCtiahKAfZv1Ratex8NmeHgcc62wnaz7X8DQpV?cluster=devnet) |
| write-333232 | 535057520 | [Transaction 355](https://explorer.solana.com/tx/4Qo7vymy3D4aRu45mDWBEXWTaVyDb52WPQwBy6J6SjwH1giBkJ8ZjpVCwubQdprgQWGJUuGr9JKgwTjW6pL586pp?cluster=devnet) |
| write-334176 | 535057527 | [Transaction 356](https://explorer.solana.com/tx/345xtemMEvpt4PUgz1MsEdLnFDo7aGX99DhqmbjjmzBwZBh83A3bvnqTY1VTawc8Tx9Bc2tvKBayD2gcMvJUsJhp?cluster=devnet) |
| write-335120 | 535057534 | [Transaction 357](https://explorer.solana.com/tx/2uvxScbV77ngDFwNxDxie8DtKxNp1wEGZWtzS5mnLTqquRyLzniuHvEzkVByb3NJ2R26X6XP3jp5tdpiLawDh2iU?cluster=devnet) |
| write-336064 | 535057541 | [Transaction 358](https://explorer.solana.com/tx/5UEyJoF3rZE1hpLeQAtLTjLdUpZ9N2osKrywRFq89EWH3Y6i7gGEq88icZLNTxFyN79DVRLLhFHyzJDkuHsA55Jm?cluster=devnet) |
| write-337008 | 535057548 | [Transaction 359](https://explorer.solana.com/tx/41aUVRqx7oSZdNDYhvazZady3w9ahFMA5BZcRo43zLU2qYDztsqjtcJ8bnLAwcbUNm3hDMgHKLjjtwP15TL5CHww?cluster=devnet) |
| write-337952 | 535057556 | [Transaction 360](https://explorer.solana.com/tx/2n1Tz2QnKkPCY8Xrw7wk4ZzQjh5aQ9zQ8F4vnn9PzvXRPtGhZPhxQsdWYo6pnuP5iKSCBDchtxqfz3dyzSR92W7k?cluster=devnet) |
| write-338896 | 535057563 | [Transaction 361](https://explorer.solana.com/tx/3TZjuXg9nSwPUS7KXR2xCjPU2SjXoEA9ZeqZaDkxnDexQefh4XCwKArWEdTaWF3WDToLRFkjqzsPYSrHMTfi4DYA?cluster=devnet) |
| write-339840 | 535057570 | [Transaction 362](https://explorer.solana.com/tx/3APVTBybJnvC94yye6VqkqnMSS6RAaNJsT4KDbKKxG4bCRLt9S9uqUFLM8PGk31ez54DgAPqM1nJZ5KrYHHwvq1e?cluster=devnet) |
| write-340784 | 535057577 | [Transaction 363](https://explorer.solana.com/tx/4cp96pxRUwSLiqEGq55MZp9Hv7jjXkLmohzh844uaRHNBKDTCjHGD6CMrk2zS44XekGA8FvTzszCh5rCuHKRf3YG?cluster=devnet) |
| write-341728 | 535057584 | [Transaction 364](https://explorer.solana.com/tx/2naGXZXyAA2kVWSvqtktX71eRPDNDySuNNKozCBbJADoFJbQFVVZHRVRMYeMUHRCp8E2m4pvLm7LTQRWP6i6xego?cluster=devnet) |
| write-342672 | 535057591 | [Transaction 365](https://explorer.solana.com/tx/3NsS8zB2SQazTyg2q7fcvnFb21SkaE57DwSQyJ7kvYEEBJEd2cBPsYnEeYjEPLDNBzWyUjhvLstJ8QsUmANqqaee?cluster=devnet) |
| write-343616 | 535057599 | [Transaction 366](https://explorer.solana.com/tx/4rw9WcpX5K1ou4K6HE4U3NEgwE3gEK3X1mpqSPQWPbWiEPTV2DjrJRoXMvbU2iy3DCEBTaSzAt1v9jknQJe1Mi2F?cluster=devnet) |
| write-344560 | 535057606 | [Transaction 367](https://explorer.solana.com/tx/3EmeZy2KymADV3d3UwS9bo4QqxGk2bumEP3icQMhghW93JeSojFnkGkbkSnq4xJZVYjHVhg9gb19nk7or6b4fQau?cluster=devnet) |
| write-345504 | 535057614 | [Transaction 368](https://explorer.solana.com/tx/3KKoPWcNVtEWBWdLvM2tEY4Uas7fJAfwQDziiot3QmpM4aLPqc9p1pMnYXp92nbo2hs6uQC8prMehytz5Y8t2D99?cluster=devnet) |
| write-346448 | 535057621 | [Transaction 369](https://explorer.solana.com/tx/Q8aRDogetqudpa1ntJGCdMt2Q8Jjrv124RjknfZX7Mq6gUKfm19HPMWzm626vcFM4dZw15uPiXJKDXdcfxebsP6?cluster=devnet) |
| write-347392 | 535057628 | [Transaction 370](https://explorer.solana.com/tx/4ZusHURRePtfQBV1neYDxwDuKNe2uVHj8A9he2JeZVfkftsckVbpLuQDPMuAA79i11zxFDKwDVwkH8SpZfqbR5YQ?cluster=devnet) |
| write-348336 | 535057636 | [Transaction 371](https://explorer.solana.com/tx/4PQiaB27FckNzgeHrvCgYbTYA41mGh9sFV5m8EE1ZZjHtsBRdXkdJ86nrAND6njYLST4RYTthogNXZDJ6TxKhsB2?cluster=devnet) |
| write-349280 | 535057642 | [Transaction 372](https://explorer.solana.com/tx/63XeF8SJn6Cpfzz6ce224cS6fJWX7wFMEzfbYriR1q674h1mmLg8KZnPonRmMfCqHME7DxPwJFWtGM4dka7gs2vZ?cluster=devnet) |
| write-350224 | 535057650 | [Transaction 373](https://explorer.solana.com/tx/CYmVdhvxKfjkDsiA64gQ1EeFy6kqTzKWhxdGQicwKyLE5vzpd5cyPC5Znwx2twrAcTXbF6GpNYKV1vDRCauGaLX?cluster=devnet) |
| write-351168 | 535057657 | [Transaction 374](https://explorer.solana.com/tx/3ZF5HvYccbH3KbsmhpZsXtqMmgErR5bkioWTscxpyoFHg7io1Fq5oizCrZefH8ca2SFvDq89Tdf8gRii8Hi7mwvJ?cluster=devnet) |
| write-352112 | 535057664 | [Transaction 375](https://explorer.solana.com/tx/2yWxDGRQntCd1CQuSA3kpXVr5Fo7Db261sneTh6SYmMbKyUdsPr2gFYP6VPyXeRceo3tvJnuxjvXToEhZuMz8E1D?cluster=devnet) |
| write-353056 | 535057672 | [Transaction 376](https://explorer.solana.com/tx/9GfaXsGrtmYsvj9BmrYmaGBNF2dH4pAMSig35v1UMNttDvXpvDW3BQEMouBJPLYNqeBfjQMFP7g6uZiiTxNs4vN?cluster=devnet) |
| write-354000 | 535057679 | [Transaction 377](https://explorer.solana.com/tx/39U6aUAMpKn42Wt9nCVJXYmTZAtmPUKokambLKr2e1CJ3vrVkCJgv4DV65rjXKdzLfhSQoda1s2fCBjtvaNQW1vi?cluster=devnet) |
| write-354944 | 535057685 | [Transaction 378](https://explorer.solana.com/tx/4Q5oyJQF9Guyuespu3EuUvzCaoBFK2TXupX8KpEBc5eWxyoEZYZ7gCPc6qyFWaBfggPbGMWk8gDnVtwxxBcSxGgK?cluster=devnet) |
| write-355888 | 535057693 | [Transaction 379](https://explorer.solana.com/tx/48KHv4C59kyApf8LQZoMhJAEXHNvm7UZzcXDZ55LiAsLxMi8bCkMyqfo4GKuwGDNTUEhbwAGUKPMDcgWsRo8NxHq?cluster=devnet) |
| write-356832 | 535057700 | [Transaction 380](https://explorer.solana.com/tx/5gs6eKLsKjXeJrHFnzh54szr7uAvtndCtAFNAh8UrymcvSJL6e9FhnoeLNDnpSM3usRXXyrmKhXjErV1RnnMH45?cluster=devnet) |
| write-357776 | 535057707 | [Transaction 381](https://explorer.solana.com/tx/52SCzBRS1djLn6tXkmwgA14DfFY5zefdB59ix9GA7sLFNWYW9RBTMM91AxPQAYn13F4ttX3ZqxXR6ioQKSx3Lc77?cluster=devnet) |
| write-358720 | 535057714 | [Transaction 382](https://explorer.solana.com/tx/DRo6GpQSVKLWCueEwMVrxgoQx98SGXzz7a7HL4mJU7iN2K89YzZy5pj47Wu9PYSCyafhj7bWXrrDJTJLWecggsC?cluster=devnet) |
| write-359664 | 535057720 | [Transaction 383](https://explorer.solana.com/tx/2sKgwr6w3jMsWwfyKzsgSjKRE4JXBLqMXXZJAq56yMow4hUWn68VEAy5R7XQ4W44rw511RFnnf1PFBdgKqrMCWs8?cluster=devnet) |
| write-360608 | 535057728 | [Transaction 384](https://explorer.solana.com/tx/4DaMPk5f5vidmMcgvkEYB2HwuY4hVCkBuKPCKFH5v2ZEWKxQc4uTZYX53quEM75Y3q32eg2rk1YCmDKmsf56aED7?cluster=devnet) |
| write-361552 | 535057736 | [Transaction 385](https://explorer.solana.com/tx/SckjFneaKdLwBSAgT3zmoAxxSeBkrKcdXYTNtXLe9JPHBe98Qcjv2Vm9iowxFTGGFJtXKpUkz89rJzMiyTigwcS?cluster=devnet) |
| write-362496 | 535057744 | [Transaction 386](https://explorer.solana.com/tx/34ZytUBzeRrjNkWvAhGgxgJYxeVKuLww1dLMs1v72n3aGV8JHjoqHMc9eesKXCMS2Umv2KahCaTsVP646xFPbdnR?cluster=devnet) |
| write-363440 | 535057751 | [Transaction 387](https://explorer.solana.com/tx/5baTA6F79NnZxe2wuAaTyMdJmqJ7jLTarBKJXjaJ8wAzD2L6YhE5Ex6WfyddWo2xLQ9yANWzQbpSZXRpDPo1qa87?cluster=devnet) |
| write-364384 | 535057758 | [Transaction 388](https://explorer.solana.com/tx/48R6QTqFKRoTVb47SprgCf5fvJRJ2enbxkjPYPc6Fu7vtLthVTLfRyrJPYYYfjR686sVnJvuPbqEGLGUStwM7YeR?cluster=devnet) |
| write-365328 | 535057765 | [Transaction 389](https://explorer.solana.com/tx/5F9wwQHVQQpZyKLkHeSFG349Y8hDWcNv4Tw58sqLSBwsehuJU5AjmYfG3b84MR18nxqAZ5RhdExqo1k2GWxzsoTf?cluster=devnet) |
| write-366272 | 535057772 | [Transaction 390](https://explorer.solana.com/tx/2VV9aWCvLCR21cXEzWHoXYHnScrSXLDZvCKi8FxLKJbj1rzkWRNsjq6YwKgutWZp2X65N6J2AbaLXX1qm5oEPSea?cluster=devnet) |
| write-367216 | 535057779 | [Transaction 391](https://explorer.solana.com/tx/xJ6XRV94QM5sQ1k77nNG69LBjFG4rDLKwRrSwDvc9z3YZ5stx4oUo1vykuUifkn956zbDDHuWoVdnYZCZswdXzn?cluster=devnet) |
| write-368160 | 535057787 | [Transaction 392](https://explorer.solana.com/tx/2z7afGizf4dDXAnFw1VvbeV2MJM7bgRC4FkkPtrN7pWRRRbDdRG9AnBhLbt2KwxPGLtAwmLvB4HWUFRP17NPyc75?cluster=devnet) |
| write-369104 | 535057793 | [Transaction 393](https://explorer.solana.com/tx/38o2cGvaNNitef6ACRwozsNLiFySNgbF2perY2pWEDR5i6jweg7BKfKtgbJv488tPmZXsxtJAt5oghPZ7YGLjdt?cluster=devnet) |
| write-370048 | 535057800 | [Transaction 394](https://explorer.solana.com/tx/44M8KeVABVkBXkbqgLSnxL7DTKYzcPYN9cuNabVtTpNbFJYVQx98XhZq9MX3ogZv3uog9FYew68Za6kASKzo8ozA?cluster=devnet) |
| write-370992 | 535057808 | [Transaction 395](https://explorer.solana.com/tx/XZ4K6tpK1xd77J5bpcw21CJmTJaXuaeazAuaHm5uEpHnrxaeU63ZyGYE1DugHVrJtrs5W5Fvai6L82iU65tuQrW?cluster=devnet) |
| write-371936 | 535057815 | [Transaction 396](https://explorer.solana.com/tx/AtpnMP9ywnykmfotKnQVRrqWsfEm5WxAty7eorPmTA4aNhNb21WMRCPgkMECsdv19AwnCe2R1tG58focZ3gJG5m?cluster=devnet) |
| write-372880 | 535057822 | [Transaction 397](https://explorer.solana.com/tx/Pc5sM7LrZpVg3EEUJB8phoDiyjRQDkSm3wvbbmuMsEon1MQrmn1SvjtbiYARU2VNqM6ZJ9uEBGKhgKJdLD5cTwk?cluster=devnet) |
| write-373824 | 535057828 | [Transaction 398](https://explorer.solana.com/tx/5SykWbMqaiGiQtN47PtzzbknzK9fCkFhS3GPLWyf92WVi45KJ3Etig5DhguihoyRj8DEBKYFtZ2NcJtr5Uau8t5x?cluster=devnet) |
| write-374768 | 535057836 | [Transaction 399](https://explorer.solana.com/tx/3fat22PbBLRmx3eAG9xRT2smsSmc8FQ2feQRkCHoGtpmmYvXa8Fj2fgYgy7aA2tib9vvdurEZDxJcvxWCGgY3iFu?cluster=devnet) |
| write-375712 | 535057844 | [Transaction 400](https://explorer.solana.com/tx/23Y7YNXqjLYnri4U6Pdwi667EQ2aPx6qZY6LiGdtASn88o5y7zF6BxDvNbx732heEUvsXBN4tV2XsiQNknJLk5rV?cluster=devnet) |
| write-376656 | 535057852 | [Transaction 401](https://explorer.solana.com/tx/4NphooxiRXuNSy9asc73RKzKH5scQrMRVSEJTjPv4vGoZd2zH6CBUwWGrGbfYNHiPDXVwMmzU8t4rMRfjkt1pR8L?cluster=devnet) |
| write-377600 | 535057860 | [Transaction 402](https://explorer.solana.com/tx/4BqBxL2p2MswAuGuCgJFGwp8rS5MGyt7j7idLg2wKNeX77v8zJ4Cjcvfau2NvQ6qL1WntcizS8M25rQvhYTzLQ6U?cluster=devnet) |
| write-378544 | 535057867 | [Transaction 403](https://explorer.solana.com/tx/5qZgJsm72GNcyUWwJqwrMdnzKD3pyKe3SEmfzGoWzNHPWKAQHWAbAfH6tbCKmpCQx6ruQUcYY28cryu6XEPQicFY?cluster=devnet) |
| write-379488 | 535057874 | [Transaction 404](https://explorer.solana.com/tx/2RbMydBpHJ3YnpkcrcxECYpLXiCCdC4aYmWs5ytfFbA3KajDReW7JNg8Sb8M7X679uGrLAewc9RJ99qGSKbM3EZd?cluster=devnet) |
| write-380432 | 535057891 | [Transaction 405](https://explorer.solana.com/tx/5RyscnNzVWN38gHxd1MQ8JmDcB3Vey7HdnFW6AouHz7qCoyVL8nKZxJQfab2p1A7avwkMaMj4eUVnbVYWopqQvMQ?cluster=devnet) |
| write-381376 | 535057896 | [Transaction 406](https://explorer.solana.com/tx/4D7WfztJnTiads3q7uTSQ4YMsno4VjpvQwEjweaLRBE5o2Vs8JipVDE4CGL7wfLLwPdX9dRHcSsgN6VkmffTzvkK?cluster=devnet) |
| write-382320 | 535057903 | [Transaction 407](https://explorer.solana.com/tx/22qnqq6pVoqo4W25yAuWhA17C6xM8nZFgRkhmNHKjuktErsvsNddwazC7xjv8zyDirVqaG8rDBMFmiZP79st6ZZP?cluster=devnet) |
| write-383264 | 535057910 | [Transaction 408](https://explorer.solana.com/tx/3kiAp5YaRXKNwnwYghyPaJS6MRKA54xuCDFonqWucskzja9KrAFJMnUBHGfs3bMt8WzQnBW2FmRZfoSZG2GGVCzT?cluster=devnet) |
| write-384208 | 535057917 | [Transaction 409](https://explorer.solana.com/tx/5L6T7YcCpNEd4hNKqE2Q52MM4bagoaDu7nc7VttP6i8C4gNhAbJ2TzaBQh8e5C2Z3fUviefFvzqFvRchU6EUvt5M?cluster=devnet) |
| write-385152 | 535057924 | [Transaction 410](https://explorer.solana.com/tx/3MjASrY17CGajFDpNY5E6BvEVVyTur2cCWKNPNSdUqsbXae4Y7JmG9p1HHUfdouxJXjpsFfcnLJ5YfHnpMQFQ3LP?cluster=devnet) |
| write-386096 | 535057932 | [Transaction 411](https://explorer.solana.com/tx/65C4PaoMQ4y6KRAzWMHfd9R87Sxn3weU3rBsKgLcLVem6wuJAFB2WLcefkgD4NBGR2mXxnXaQz7X9UL8MggNNywx?cluster=devnet) |
| install | 535057940 | [Transaction 412](https://explorer.solana.com/tx/fCLkk19wYC5ProY5Gbu4xJ2gsWiTMe1uR392xq18fzwGWXYxXBQRu7RoLMpvTJq9whTWxNZ8aeoRQbqctTJj4GK?cluster=devnet) |

</details>
