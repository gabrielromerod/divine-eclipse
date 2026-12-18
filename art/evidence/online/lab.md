# Devnet match harness safeguards

Checked locally on 2026-12-17. These checks never request funds, sign a Devnet transaction or launch a production API with test flags.

| Check | Result |
| --- | --- |
| `dotnet build tools/MatchLab/MatchLab.csproj` | 0 warnings, 0 errors |
| Standalone test assembly in API output | Absent |
| Invalid host flags, no test environment | Rejected |
| `node lab.test.mjs` in `server/tools/chain/` | 8 recorded journals recomputed, altered values detected, duplicate IDs rejected, 4 malformed launch attempts refused |
| `node wire.test.mjs` | Wrong mode, wrong signature, duplicate entry, reordered events detected. Transactions fit the 1,232-byte packet limit. |
| Serialized bytes | Open 471, deposit 457, delegate 467, four sample writes 973, checkpoint 351, return 351, settlement 592 |

The [lab](../../../server/tools/chain/devnet-lab.mjs) keeps one plan and a single attempt per automated slot under the ignored secrets directory. Running a plan checks Devnet, validator, executable, reserve, fee and token balances first. Only the existing API worker broadcasts. A separate read-only check compares the receipt, commitments, token changes and event hashes. The [clients](../../../server/tools/chain/headless-players.mjs) use independent test signers. A09–A12 require all four clients. A13–A15 require easy, normal and hard respectively in a private four-bot process with no mapped player or operator endpoints. A failed run requires review of its saved database, prior attempts and on-chain receipts. Never delete the attempt marker to retry.

[Receipt checks](receipt-audit.txt) replay the confirmed local evidence independently. [The export tool](../../../server/tools/chain/audit-phone.mjs) checks both on-chain modes when a confirmed receipt exists. It does not send transactions or certify phone use.

[The acceptance checks](maintenance/acceptance.txt) and [phone control tests](maintenance/phone-guard.txt) passed offline. The [20-match allocation](../../../docs/decisions/2026-12-17-online-acceptance.md) counts A01–A07. A08 remains a supplemental journal. Thirteen anchored matches are outstanding.
