# Devnet program and receipts

The [Anchor program](divine-ledger/src/lib.rs) uses one immutable room PDA and one delegatable journal per four-seat match. The program ID is `A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9`. This is a development address. [Deployment status](../docs/22-diagnosis.md#program-verification) is tracked separately.

- A treasury-signed `open_room` fixes the room key, mode, player order and validator. Use a fresh random 32-byte match identifier per database room. Simulated seats are pseudonyms.
- A Devnet deposit requires both the player and treasury signatures. A checked token transfer between their canonical Circle test USDC accounts sets exactly one room receipt. The amount includes the three-slot loadout, with a 2,000,000-unit ticket. Once delegated, the receipts freeze.
- The journal keeps a constant-size commitment to ordered events. Start with SHA-256 over the UTF-8 bytes of `divine:journal:v1`, the 32-byte match ID and one byte (1 for simulated, 0 for Solana). Each append hashes the previous 32-byte root, one-based sequence, UTF-8 byte length of the ID, ID bytes and 32-byte economic payload digest. Both integers are little-endian u32. Every event emits the ID, payload commitment, sequence and new root. Reconstruct from the durable ordered server log. The sequence and expected previous root reject stale writes.
- The delegated journal signs the scheduled commit CPI with the [validator fee vault](https://docs.magicblock.gg/pages/ephemeral-rollups-ers/introduction/fees-and-commit-economics). The final checkpoint seals and requests undelegation. A terminal instruction checks the exact returned program-owned journal, room, mode, sequence and root. A terminal room cannot reopen.
- Solana settlement reconciles the four wallet amounts and reserve against all receipts, then transfers in one atomic instruction. A failed transfer rolls back all four. The simulated terminal instruction has no token program or token accounts. Both return the unused native fee buffer and retain the journal.

## Local checks

Use the [pinned toolchains](../docs/references/sdk-versions.md) and [key handling instructions](AGENTS.md). From this folder run `cargo test --locked`, build the SBF binary, then run `npm ci --ignore-scripts` and `node offline.test.mjs` in [server/tools/chain](../server/tools/chain). The in-process VM uses the compiled SBF binary, fixtures for signer flags and returned rollup state, and synthetic SPL accounts. It cannot prove live delegation, Phantom prompts or Devnet receipt finality. Never supply personal keys.
