# MagicBlock token payments: research on Devnet (proposal, not approved)

Status: **proposed.** No parameter changes until the team agrees. Checked on December 17, 2026 by reading the MagicBlock documentation, the hosted API's `/doc` and the MagicBlock dev skill. No transaction was sent and no wallet was used.

## Context

The [wallet USDC decision](2026-12-16-wallet-usdc.md) puts tickets in program custody, records credits on a delegated MagicBlock ledger and settles once per match to wallet token accounts. It states that Ephemeral SPL Token remains out of scope. The server currently simulates the money in SQLite. This note asks whether MagicBlock can move the real tokens.

## Findings

- **The two commands a teammate shared do not send transactions.** `npx skills add magicblock-labs/magicblock-dev-skill` installs written guidance for coding agents. The MCP server `build.magicblock.app/api/mcp` lists ideas and projects of the MagicBlock Build program. Neither touches a wallet.
- **Transactions are possible through the Ephemeral SPL Token program** (`SPLxh1LVZzEkX99H6rqYizhytLWPZVV296zyYDPagv2`, same ID on Devnet and mainnet). Deposit tokens into a per-mint vault, delegate the balance to an Ephemeral Rollup, transfer there with no base fee, then withdraw or undelegate to the owner's token account.
- **Devnet is supported.** The hosted Private Payments API at `https://payments.magicblock.app` answers `/health` with `ok`. One deployment serves every network and the request chooses `cluster`: `devnet`, `devnet-private`, `mainnet` or `mainnet-private`. The public Devnet rollup is `devnet-as.magicblock.app` and answers RPC calls.
- **The test USDC matches.** The API's Devnet mint is `4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU`, the same mint the wallet decision lists. The live `/doc` names it.
- **The API builds unsigned transactions.** The owner's wallet signs and the client or the server submits through `POST /v1/transaction/send`. Auth is a challenge the wallet signs, exchanged for a bearer token.
- **Fees on Devnet.** Gasless deposits and withdrawals need an amount of at least 0.5 USDC and charge a 0.2 USDC relay fee, taken from the owner's token account. A 2.00 USDC ticket fits, but the player needs 2.20 on Devnet. Without gasless mode the player pays SOL fees. Private transfers also pay 0.1%.
- **Privacy needs a `-private` cluster.** Plain `devnet` runs on a publicly readable rollup.

## Open questions

- **Does the hosted API fit our custody rule?** Its flow moves tokens from a wallet into MagicBlock's own vault. Our rule asks for a vault owned by our program with PDA-signed transfers. The documentation has a guide for custody from a Solana program, but we have not read it through or tested it.
- **Who owns the match ledger?** The server's ledger decides amounts. MagicBlock would move tokens only. The split between the two needs a design before the first transfer.
- **Unity.** The documentation targets TypeScript, Rust and Anchor. From Unity the hosted API plus the Solana Unity SDK for signing should work, but nothing has been tried.
- **The 0.2 USDC relay fee** is outside the ticket budget table. Who pays it?

## Consequences

Using the Ephemeral SPL Token program reverses the line "Ephemeral SPL Token remains out of scope" and needs team consensus before any code. Until then the simulated wallet stays. The suggested first step is a small Devnet test with a throwaway wallet: deposit, transfer and withdraw 1 USDC, to measure latency and fees.

Source sections: [§7 Economy](../07-economy.md), [§8 Architecture](../08-architecture.md).
