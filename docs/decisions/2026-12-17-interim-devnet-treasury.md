# Interim Devnet treasury for ticket payments (proposal, not approved)

Status: **proposed.** It is a stand-in for the program custody the [wallet decision](2026-12-16-wallet-usdc.md) asks for.

## Context

The Anchor custody program does not exist yet, but the team wants to test real Devnet payments now. The [MagicBlock research](2026-12-17-magicblock-token-research.md) lists the open questions about custody.

## Decision (proposed)

- With the setting `Wallet=solana`, a player pays the 2.00 USDC ticket plus stake as a Devnet test USDC transfer to one **treasury address** set in `Treasury`. The treasury is any wallet the team controls on Devnet.
- The server confirms the payment by reading the transaction from a Solana node: the payer's balance of the mint must fall by the exact amount and the treasury's must rise by it. A transaction signature can pay for one player in one match only.
- Without a custody key the server holds no key and winnings are only queued. With `PayoutKeyFile` it holds one Devnet **custody key** (made with `new-payout-key`, kept in a git-ignored file): tickets go to that key's address, and winnings and refunds are sent from it by the payout runner. This is for test coins only; the key controls every ticket in custody, so it is another reason to replace this with the program custody.
- Simulated wallets, such as the bots, keep using the SQLite bank in the same match.

## Consequences

- It moves real Devnet tokens for tests only. It does not satisfy "program custody": the treasury holder can move the funds. Replace it before any match with value.
- Every payout is queued in `chain_transfers` with a unique match and wallet pair. Its signature is stored before it is sent, so after a crash the runner asks the chain about that signature and pays once. A transfer that never lands is retried only after its blockhash expired.
- A confirmed payment is read from the node while the match lock is held, so a slow node slows other requests.
- The player's wallet needs test SOL for fees and for creating the treasury's token account, plus at least the ticket in test USDC.

Source sections: [§7 Economy](../07-economy.md), [§8 Architecture](../08-architecture.md).
