# Devnet program and receipts

The [Anchor program](divine-ledger/src/lib.rs) uses one immutable room PDA and one delegatable journal per four-seat match. The program ID is `A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9`. This is a development address. See the [Devnet deployment](../docs/devnet-evidence.md#deployment) and [funded WebGL receipts](../docs/devnet-evidence.md#match-receipts) for the winner payout and cancellation refund.

- A treasury-signed `open_room` fixes the room key, mode, player order and validator. Use a fresh random 32-byte match identifier per database room. Simulated seats are pseudonyms.
- A Devnet deposit requires both the player and treasury signatures. A checked token transfer between their canonical Circle test USDC accounts sets exactly one room receipt. The amount includes the three-slot loadout, with a 2,000,000-unit ticket. Once delegated, the receipts freeze.
- The journal keeps a constant-size commitment to ordered events. Start with SHA-256 over the UTF-8 bytes of `divine:journal:v1`, the 32-byte match ID and one byte (1 for simulated, 0 for Solana). Each append hashes the previous 32-byte root, one-based sequence, UTF-8 byte length of the ID, ID bytes and 32-byte economic payload digest. Both integers are little-endian u32. Every event emits the ID, payload commitment, sequence and new root. Reconstruct from the durable ordered server log. The sequence and expected previous root reject stale writes.
- The delegated journal signs the scheduled commit CPI with the [validator fee vault](https://docs.magicblock.gg/pages/ephemeral-rollups-ers/introduction/fees-and-commit-economics). The final checkpoint seals and requests undelegation. A terminal instruction checks the exact returned program-owned journal, room, mode, sequence and root. A terminal room cannot reopen.
- Solana settlement reconciles the four wallet amounts and reserve against all receipts, then transfers in one atomic instruction. A failed transfer rolls back all four. A cancellation returns every deposited ticket and stake to the original seat with zero reserve, including when fewer than four players paid. The simulated terminal instruction has no token program or token accounts. Both return the unused native fee buffer and retain the journal.

## Local checks

Use the [pinned toolchains](../docs/references/sdk-versions.md) and [key handling instructions](AGENTS.md). From this folder run `cargo test --workspace --locked --offline`. Build the reviewed target only after verifying the ignored program key. These commands assume the pinned Agave platform tools are already installed.

```sh
export PATH="$HOME/.cache/solana/v1.54/platform-tools/rust/bin:$PATH"
export RUSTC="$HOME/.cache/solana/v1.54/platform-tools/rust/bin/rustc"
cargo build-sbf --arch v3 --tools-version v1.54 --no-rustup-override --offline \
  --manifest-path divine-ledger/Cargo.toml --sbf-out-dir ../server/secrets/sbf -- --locked
cargo build-sbf --arch v3 --tools-version v1.54 --no-rustup-override --offline \
  --manifest-path fixtures/checkpoint-probe/Cargo.toml --sbf-out-dir ../server/secrets/checkpoint-probe -- --locked
```

The second build is a local schedule receiver. Never deploy it. Run the following from [server/tools/chain](../server/tools/chain) with Node 24.14.1.

```sh
npm ci --ignore-scripts
node --experimental-test-module-mocks --test *.test.mjs
```

To repeat the [two-VM replay](../docs/22-diagnosis.md#delegation-replay), point `DLP_SNAPSHOT` at a new temporary file ending in `.so` outside the repository. The first command only reads public accounts on Devnet. Keep that file out of version control. Reuse a verified copy offline for the second command. If the hash changes, review the upgrade before updating the pin.

```sh
node snapshot-delegation.mjs "$DLP_SNAPSHOT"
node delegation-replay.mjs "$DLP_SNAPSHOT"
```

The following optional process tests require a local Release build of Divine.Api and three unused JSON paths outside the repository. Set `PROBE_DIR` to a private, existing temporary directory. Run one command at a time. The [test setup](../docs/22-diagnosis.md#outages-in-the-release-process) isolates the database, signers and adapter from the release operator.

```sh
node outage-lab.mjs "$DLP_SNAPSHOT" "$PROBE_DIR/short.json"
node outage-lab.mjs "$DLP_SNAPSHOT" "$PROBE_DIR/reconnect.json" --realtime
node tickets-lab.mjs "$DLP_SNAPSHOT" "$PROBE_DIR/tickets.json"
```

The replay checks real compiled instructions against synthetic accounts. It disables transaction signatures and replaces the native scheduler with a test receiver. It cannot verify live validator scheduling, fees, Phantom prompts or Devnet finality.
