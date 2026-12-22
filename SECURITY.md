# Security

Use GitHub private vulnerability reporting under Security → Report a vulnerability if available.
If unavailable, contact the maintainer privately through [GitHub](https://github.com/gabrielromerod).
Keep reports, tokens, wallet recovery material, private keys and operator settings out of public issues.

Run the local demo on loopback using simulated balances. Never use mainnet or a personal funded wallet.
Use a private gateway for player traffic. Do not forward the API, database or log services to the internet.
Grafana requires a fresh password. Loki is single-tenant and must remain on a trusted local machine.

Run python3 tests/release_guard.py and gitleaks git --staged --redact=100 before committing.
If a credential was ever exposed, revoke it even if the file is now ignored.
Changes to money, recovery or wallet code require peer review and offline integration tests.

## Before enabling a funded environment

Keep the local demo in simulated mode. Review the locked dependency tree with
`npm audit --prefix server/tools/chain` after a clean install. Investigate transitive
findings even when a severity threshold passes. Require independent review of
wallet, journal and settlement changes. A historical receipt cannot validate a
new build. Verify a new ticket, payout and cancellation on Devnet in isolation
before using a changed signing path.

Keep private evidence and full recordings outside Git. Only publish selected
gameplay stills after checking the visible UI and file metadata for personal
information. Never include operator screens or wallet approvals.
