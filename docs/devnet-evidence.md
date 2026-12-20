# Devnet evidence

This handoff covers two WebGL rooms on macOS with the Phantom desktop extension. Only Solana Devnet test tokens are in scope. The [native Mac app](../art/evidence/online/mac/check.json) uses simulation. The [earlier test matrix](22-diagnosis.md#four-seat-network-acceptance) is historical.

**Before funding, December 20, 2026, 06:32 UTC.** [Finalized slot 535052800](../art/evidence/online/blitz/devnet-before.json) showed 0 SOL, 20.00 test USDC and no executable. [The local API](../art/evidence/online/blitz/config.json) returned the expected program, treasury, cluster and mint. The Unity deployment pin, Anchor ID, bridge constants and local signer identities agreed. [Deployment check](../art/evidence/online/blitz/installation-quote.json) used the reviewed binary.

## Verified

| Check | Evidence |
| --- | --- |
| Treasury funding | [Circle transfer on Solana Explorer](https://explorer.solana.com/tx/2skx12hEvyT1waNr3HWYHHfqni4vCdSSwEdtUpgqqTZMM7mR2HAJfcCYgX3tmvH8xFdyP51HnDzzNKVSeqjNYnkK?cluster=devnet) finalized in slot 534183695. The [treasury](https://explorer.solana.com/address/C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9?cluster=devnet) received 20.00 test USDC. |
| Browser wallet | [Phantom sign-in](22-diagnosis.md#phantom-browser-sign-in) passed on WebGL with [Solana Devnet selected](../art/evidence/online/web/Devnet.png). The [signed challenge](../art/evidence/online/web/web-auth-001.json) established a session. Message signing generates no on-chain transaction. |

A read-only check at 04:46 UTC verified the Devnet genesis hash and [configured MagicBlock validator](../server/tools/chain/layout.mjs). Validator identity alone establishes no match receipt.

## Deployment

The [deployment tool](../server/tools/chain/deployment.mjs) uses the treasury as fee payer and upgrade authority. It creates the program account during installation. Send no SOL to the program ID.

| Role | Address or value |
| --- | --- |
| Treasury and deployer | `C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9` |
| Reserved program ID | `A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9` |
| Binary SHA-256 | `98c91ad549b0f33455b91c3117b06a4f918bdc54cc117e4d2bf7698c2efe12f7` |
| Installation budget | 1.179822975 Devnet SOL including 0.18 SOL held in reserve. Both roles use the same wallet. |

The December 20 CLI request for 2 Devnet SOL failed with a possible rate limit and returned no signature. A [manual transfer of 2.5 Devnet SOL](https://explorer.solana.com/tx/bBTJbwUz8qmiCc962srhDHzRZnqkfGqWg9GmDciHCuBc5VKcHTsZjVWNVa9uBrEdyHXB2yxytFrTqegW7Uq8VU3?cluster=devnet) finalized at slot 535053064. No further faucet request is needed. The [December 18 attempts](22-diagnosis.md#devnet-operations) are historical.

## Match receipts

**0 of 2 funded rooms verified.** The [loader buffer and first writes](../art/evidence/online/blitz/buffer-verified.json) are confirmed. There are no deployment, ticket, MagicBlock, winner payout or refund transaction links yet.

| Room | Required check | Chain evidence |
| --- | --- | --- |
| W01 | Confirm the 2.00 test USDC Phantom ticket and bot entries. Finish the match, verify the returned MagicBlock ledger, zero residual and the winner's token credit. | No ticket issued. |
| W02 | Confirm a Phantom ticket, abandon the room during funding and verify the paid seat's refund. | No ticket issued. |

The [leave endpoint](../server/src/Divine.Api/Endpoints/MatchEndpoints.cs) cancels a room that is still funding. [Leaving after play begins](10-reconnection-and-failures.md#disconnections) forfeits earnings and does not refund an individual ticket. The [local settlement run](../art/evidence/online/unity-network.txt) and [offline cancellation exercise](../art/evidence/online/maintenance/operator-review.json) provide regression coverage only.

## Resume with the authorized test wallet

From the prepared release checkout, recheck the shared payer and [deployment quote](22-diagnosis.md#deployment-checks) before signing anything.

```sh
export PATH="$PWD/art/.scratch/online/solana-release/bin:$PATH"
solana balance C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9 --url devnet
python3 -B server/tools/chain/ops.py deployment check
```

Only a confirmed transaction with matching account changes belongs in the receipt table. Keep the private send journal for recovery. Run a single sender and check previous signatures before any retry.
