# Android acceptance preflight · December 17, 2026

## Context

A rehearsal server can offer the same ticket and phase rules as the release server with only local accounting. The [six phone scenarios](2026-12-17-online-acceptance.md) all require MagicBlock evidence.

## Decision

Check the target server before opening ADB. The [controller](../../client/Tools/android_run.py) asks the [server tool](../../server/tools/chain/phone-policy.mjs) for the scenario mode and public deployment addresses. For funded sessions the tool checks the isolated test account against the private `android-ready.json` marker. Only record this marker after verifying the dedicated wallet, a fresh install and Devnet mode on a separate test installation. Leave any existing wallet alone.

The [configuration check](../../client/Tools/android_preflight.py) rejects local ledgers, incompatible rules, unsupported modes, redirects and unexpected deployment addresses. A simulated-only API advertises no token accounts. D04 uses the HTTPS player gateway. Check it again before typing the address and before any radio interruption. The other five scenarios require the USB route to port 5199. Handset rehearsals can still use local accounting.

## Consequences

Save the scenario, approved timing values, advertised program and route alongside the installed APK hash. A compatible configuration establishes eligibility to **start** a test. Count a completed run only after the [ledger check](../../server/tools/chain/audit-phone.mjs) and separate review of the scenario, recording and phone measurements. Keep a fallback run in the rehearsal record if the rollup goes offline.

## Source section

Approved Android allocation, wallet isolation and simulated ledger policy. See [actual preflight results](../22-diagnosis.md#phone-admission).
