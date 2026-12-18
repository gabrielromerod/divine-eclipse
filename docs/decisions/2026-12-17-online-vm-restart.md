# Verify Devnet settlement recovery offline · December 17, 2026

## Context

The Huawei rehearsal tested a killed game server with local simulated credits. Earlier offline ticket tests simulated lost network replies without restarting the corresponding game process. Either test alone can miss a duplicate payout across that boundary.

## Decision

Keep two test VMs running outside the [disposable API process](../../server/tools/chain/disposable-host.mjs). Use only disposable identities, a different signing authority, an unusable blockhash and a private Unix socket. The production bridge, player configuration and live ledger have no test switch. Kill only the process launched for the rehearsal.

Compare four independent client observations of the WebSocket result and the two HTTP responses for settlement and proof. Check ticket identity, final amount, transfer ID and the links for ticket, ledger, settlement and payout. A zero payout has no wallet transfer or payout URL. A pending reply can be polled. A hold needs operator review.

## Consequences

[Crash checks](../../server/tools/chain/reboot-checks.mjs) compare the clock, remaining reconnect time and ordered event witnesses at combat recovery. For settlement recovery, the independent VM applies the transaction but withholds its reply before the process stops. Require the restored API to recognize the existing transaction, reconcile the exact transfer IDs once and leave no residue. Never publish the test wires or synthetic explorer URLs. These tests cannot fill D06 or confirm a Devnet transfer.

## Source section

[Restart rules](../10-reconnection-and-failures.md) · [Ledger recovery](2026-12-17-online-reconciliation.md) · [Client evidence](../../server/tools/chain/seat-receipts.mjs)
