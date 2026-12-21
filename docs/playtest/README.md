# Playtest release candidate

Source branch `playtest-fixes`. These measurements describe local tests. See the [decision](../decisions/2026-12-21-playtest.md) for exact behavior.

## What players will notice

- Slide past rocks and trunks. Six tree prefabs use narrower capsules.
- Release Q/E/R or 2/3/4 toward the cursor. Tap for nearest visible assisted targets or drag to aim. A red ring marks a target under assisted aim.
- Edge arrows mark altars in gold, active contracts in cyan, sanctuary deliveries in green and the funded relic in pink. Each shows horizontal distance. Visible targets need no pointer.
- Recover between fights and on the first altar payment. Grouping up raises boss health and damage.
- Unpaid simulated seats give way to bots if at least one human has paid. Funded rooms close after the signing and verification windows. The refund path covers late receipts. Players choose when to queue again.

## Settings and results

| Setting or outcome | Before | Candidate |
| --- | ---: | ---: |
| Signing / conditional receipt grace | 60 / 60 s | 60 / 15 s |
| Trunk radii, local units | 0.20–0.3225 | 0.16–0.258 |
| Quiet time / recovery each second | Off | 10 s / 0.75% max HP |
| First altar tick heal | Off | 3% max HP |
| Ranged / melee PvP multipliers | 1 / 1 | 0.65 / 1.40 |
| Pachamama base basic damage against a champion before mitigation | 55 | 35.75 |
| Boss base HP | 1,375 | 1,525 |
| Extra HP / damage per extra champion within 10 m | 0 / 0 | 45% / 15% |
| Solo Inti, basic attacks from 2 m on a flat test surface | 18.5 s | 20.5 s, 89 HP left |
| Ranged wins, two ranged and two melee seats | 47/50 (94%) | 29/50 (58%) |
| Ranged wins, randomized | 44/50 (88%) | 34/50 (68%) |
| Pachamama wins per appearance | 19/29 (66%) | 12/29 (41%) |
| Highest champion win rate | Tsukuyomi 22/29 (76%) | Amaterasu 13/25 (52%) |

Run `dotnet run --project server/tools/MatchLab -c Release -- sanity` from the root. Compare [before](before.csv) and [after](after.csv) with seed 21122026. Each game uses four normal bots, one per pantheon, simulated tickets, zero stakes and local custody. MatchLab advances five batches of six physics steps per game second without waiting for wall time. Every pot must close. The baseline uses the new navigation bake before sliding and tuning. Other gameplay changes also affect these outcomes.

The controlled result misses the original 45–55% reference. The randomized sample still favors ranged champions and has unequal team compositions. The two samples together give 63/100 ranged wins. Keep this as a sanity check and revisit with human play. No extra cooldown penalty for Pachamama.

## Evidence

- [Sweep tests](../../server/tests/Divine.Tests/PlaytestSweep.cs) sample cardinal steps including tangents where an exit exists. They also walk 192 full routes per pass state at the slowest class speed. A stall is over one second without progress toward the next waypoint. [Measurements](checks.txt).
- [Combat tests](../../server/tests/Divine.Tests/PlaytestCombat.cs) check healing, boss scaling, assisted aim and Inti's area impact. A stationary cast at 6 m and a 24 m request capped to 12 m both had zero displacement from accepted point to impact. This is a fixed-step test. It does not measure Internet jitter or moving targets. The existing [mirror](../../client/Divine%20Eclipse/Assets/Scripts/Match/SnapshotMirror.cs) already consumes the server coordinates.
- [Funding tests](../../server/tests/Divine.Tests/Chain/FundingGraceTests.cs) cover partial signatures, grace expiry and delayed confirmation. [Simulation tests](../../server/tests/Divine.Tests/FundingBoundaryTests.cs) cover empty rooms and preserving paid seats. No on-chain transactions were used for this playtest.
- [Unity UI tests](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/PlaytestUiTests.cs) check the queue transition and arrow positions at 844×390, 1024×768 and 1920×1080.

## Release checks

The [test summary](checks.txt) covers 324 server tests in both Debug and Release, 151 Edit Mode, 4 graphical Play Mode, 58 Node and 34 Python tests. All passed in the working tree. A separate export of the staged server passed 317 tests. The difference comes from seven existing local tests. Prototype sync and UI string checks passed.

| Unity 6000.7.0f1 artifact under `client/Divine Eclipse/` | Errors | Warnings |
| --- | ---: | ---: |
| [Build/JourneyWeb](web-build.json) | 0 | 7 |
| [Build/Journey/Divine Eclipse.app](mac-build.json) | 0 | 50 |
| [Build/DivineEclipse.apk](android-build.json) | 0 | 43 |

The [local WebGL sessions](web-session.txt) used Edge with a loopback server and simulated tickets. Inti reached all four regions and earned two altar ticks in the [first build](web-initial.json). The second run used Poseidon after adjusting label placement. The 300.6 seconds included about four minutes alive and one minute checking elimination, resume and spectator controls. Across the two matches active control exceeded eight minutes. Rechecked marker clearance and observed HP return from 1,215 to 1,250 after retreat.

**Android hardware check deferred by request.** ADB returned an empty device list. Install the APK on a debug phone and play for five minutes, including touch targeting, objective indicators and obstacle sliding. The pending wallet integration, profile, movement and onboarding changes used for these tests were included in the release branch. The server and WebGL deployment does not certify the APK on a physical device.

## San Francisco deployment

The [hosted player](https://solareclipse.website/play/) and API were updated to 9d92c46b on December 21, 2026 at 04:20 UTC. The [final WebGL build](web-sfo3.json) includes the localized armor caption. All 11 public files and 49 server files matched their release checksums. [Public configuration](https://solareclipse.website/config) advertised both queues. Developers should reload the page before testing. Funded gameplay on this specific build awaits a new developer match.
