# Online release diagnosis

The release branch starts at `42474a78` on 2026-12-17. All token amounts refer to Solana Devnet test tokens. No production wallet or mainnet transactions are authorized.

## Release handoff

**December 20 status.** [The release summary](README.md#release-status) tracks playable builds and the funded browser tests. [Program installation](devnet-evidence.md#deployment) and [validator identity](../art/evidence/online/blitz/validator.json) are verified. See [current test counts](../art/evidence/online/blitz/final.json) and the [release log](agent-log.md). The [two-room release decision](decisions/2026-12-17-online-web-release.md) replaces the earlier 20-room target. The [two funded WebGL checks](devnet-evidence.md#match-receipts) passed with one Phantom account and zero armor stake. The earlier counts below describe the tests that ran.

The December 18 [release checks](../art/evidence/online/release-checks.txt) passed both .NET configurations and the two Unity suites. The offline bridge suite also passed the [browser-only funding case](../server/tools/chain/supply.test.mjs). The December 18 players were in `Build/OnlineRelease/`. Use [the Blitz players](handoff-presentation.md#local-players) for the current build.

### Published players

The [GitHub release](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz) contains three players and their checksum manifest. See the [release record](decisions/2026-12-20-blitz-publication.md) for the Git LFS files, access restrictions and version boundaries.

### Server sizing

For a small demo, start with **2 vCPUs, 4 GB RAM and 30 GB persistent SSD**. No GPU is needed. This is a provisioning estimate for one game server with SQLite and the Node gateway. Keep space for the OS, logs, database growth and the optional Devnet worker. The test did not establish minimum hardware or maximum capacity.

On December 20, 2026, a Release build of `1caa5810` ran on an Apple M5 Pro Mac with 24 GiB RAM, .NET SDK 10.0.405 and Node 24.14.1. [Headless players](../server/tools/online/network.mjs) used HTTP and WebSocket through the [gateway](../server/tools/online/gateway.mjs), with [automated movement and combat](../server/tools/online/headless.mjs). The server used a real-time clock, simulated payments and an isolated SQLite database.

| Rooms | Network clients | Server bots | Sample duration | Peak combined RSS | Average CPU cores | Simulation steps/s |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 4 | 0 | 13.22 s | 210.88 MiB | 0.12 | 29.96 |
| 5 | 11 | 9 | 14.21 s | 336.34 MiB | 0.15 | 30.00 |
| 10 | 25 | 15 | 16.18 s | 339.66 MiB | 0.22 | 30.02 |
| 10 | 25 | 15 | 21.34 s | 219.59 MiB | 0.33 | 30.04 |

The first three windows ended in preparation. By the end of the last window all 25 clients reported combat. The [nine recorded windows](references/server-sizing-2026-12-20.json) include startup and the intervening samples. No client reported a failed connection or protocol error.

The measurements sum the API and gateway processes only. Peak resident memory was sampled about twice per second. CPU cores are the change in total CPU seconds divided by elapsed seconds. [Setting the processor count](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/6.0/environment-processorcount-on-windows) to two told .NET how many processors to expect. The Mac had no CPU quota.

Before promising capacity, repeat the test on the target VM through complete matches. Include HTTPS, simultaneous WebGL downloads, the Devnet worker and settlement. Monitor memory, tick delays and database writes. [Combat updates](../server/src/Divine.Api/Composition/CombatLoop.cs) share a [match lock](../server/src/Divine.Core/Matchmaking/MatchDirector.cs), so adding cores alone may not remove delays.

### Blitz builds

Unity 6000.7.0f1 built Menu, SunTrial and Arena_MVP from separate copies of the December 20 client. Compared [4,233 tracked inputs](../art/evidence/online/blitz/inputs.json) against b17b0f02. All player scripts matched. Unity changed generated render settings in each copy, connection settings for WebGL and player settings for Android during import. Those local changes stay outside Git.

| Player | Build errors / warnings | Verification |
| --- | --- | --- |
| [WebGL](../art/evidence/online/blitz/web-build.json) | 0 / 44 | 1,606 matched imports. The [gateway](../art/evidence/online/blitz/gateway.json) served the exact six requested files and the configured Devnet program. |
| [Mac](../art/evidence/online/blitz/mac-build.json) | 0 / 50 | 1,599 matched imports. The app passed deep, strict code signature verification. The [startup check](../art/evidence/online/blitz/mac-start.json) ran the same binary with Metal for 25.65 seconds. It exited cleanly on request. No player inputs or match in this check. |
| [Android](../art/evidence/online/blitz/android-build.json) | 0 / 43 | The debug APK passed v2 signature validation and the IL2CPP, ARM64 and cleartext policy checks. |

[Package inspection](../client/Tools/audit_player.py) found no matching plaintext keys in 11 Web files, 248 Mac files or 1,373 APK entries. This scan covers the encodings in the script. All three build reports record the default offline simulation.

### Release history check

Gitleaks 8.30.1 reported zero findings across the first 15 release commits in `5b1a50da..0b6c5f63`. The same range contained no co-author trailers. Three earlier commits on main already carried trailers (`e3036ee2`, `c9790de3`, `f250881e`). The [release integration](agent-log.md) preserved that history. A separate scan of all 203 commits through `a81c90ca` flagged nine older values. The four [lab outputs](../art/evidence/online/maintenance/lab-before.json) store [API assembly checksums](../server/tools/chain/lab-build.mjs). The four simulated phone audits store [public room identifiers](../server/tools/chain/audit-db.mjs) under `exitJournal.modeKey`. The [ticket fixture](../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/OnlineWalletTests.cs) supplies a public [room address seed](../client/Divine%20Eclipse/Assets/Scripts/Chain/TicketPayment.cs). None of these nine values is a signing credential. No exclusions were added.

### Blitz on the Huawei

The [MNA-LX9](../art/evidence/online/android-devnet/recheck.json) authorized USB debugging on Android API 31. `adb install -r` returned a failure before the phone finished updating. [Rechecking the installed SHA-256](../art/evidence/online/android-devnet/install.json) established that the debug build landed, so the controller skipped a second install. The phone used a dedicated local simulation on port 5299 behind the USB relay. No wallet prompt was approved on this phone.

In [the new draft](../art/evidence/online/android-devnet/Draft.jpg) the player locked Amaterasu. The [simulated entry](../art/evidence/online/android-devnet/SimTicket.jpg) charged 2.00 test USDC and zero armor stake. The controller cut the game relay for [5.698 seconds](../art/evidence/online/android-devnet/index.json). The [countdown](../art/evidence/online/android-devnet/Interrupted.jpg) returned to the [same arena](../art/evidence/online/android-devnet/Rejoined.jpg) and [play continued](../art/evidence/online/android-devnet/ReturnToFight.jpg). The debug overlay reported an empty HTTP reply during the deliberate cut. Unity shut down ADB when the WebGL build finished. The controller restored only its own USB route and returned to the spectator view.

At 07:15:40 UTC the [elimination screen](../art/evidence/online/android-devnet/AfterDuel.jpg) showed third place. The player [watched the remaining fight](../art/evidence/online/android-devnet/Spectate.jpg). A later loss of the USB route outlasted the spectator reconnect window. The [expired session](../art/evidence/online/android-devnet/Reviewed.jpg) could no longer watch. The Home resume button persisted until the next server check. **Check from Home → History** showed [third place and the correct credit](../art/evidence/online/android-devnet/History.jpg) after the match finished. This seat had already been eliminated in combat. There was no abandonment or forfeit.

The [SQLite replay](../art/evidence/online/android-devnet/room.json) verified the 864-second room with three normal bots. It matched 71 distinct event IDs and digests, including eight altar ticks and eight secured pickups. All 16 accounts closed at zero. Of the 8,000,000 simulated units paid in, 6,349,998 went to players and 1,650,002 closed to the reserve, including unallocated rewards. Amaterasu received [624,347 simulated units](../art/evidence/online/android-devnet/Settlement.jpg). The [receipt](../art/evidence/online/android-devnet/Receipt.jpg) correctly read **Not anchored** and the [wallet](../art/evidence/online/android-devnet/Finish.jpg) showed 18.624347 test USDC after a 2.00 ticket.

The [device sample](../art/evidence/online/android-devnet/capture.json) covers 216.027 seconds, with seven missing or disjoint windows. It measured 59.4 mean presented FPS, a 16.71 ms 95th-percentile frame interval, peak PSS of 887,780 KiB and battery readings of 32–34 °C. This sample covers part of one match on one phone. The [package log check](../art/evidence/online/android-devnet/logcat.json) used `adb logcat --pid` after resolving `com.divineeclipse.game`. The narrow Unity filter returned zero lines. A second pass over the main, system and crash buffers returned 32 lines for the process, none from the Unity tag. The screenshots, API and database establish the result.

The existing phone installation of Phantom had previously been opened. It stayed closed. The four [Android foreground tests](../art/evidence/online/blitz/final.json) check session and callback handling. A dedicated phone wallet must still prove sign-in, ticket signing and return to the game.

### Blitz WebGL approvals

The [verified gateway](../art/evidence/online/blitz/gateway.json) served the [WebGL player](../art/evidence/online/blitz/browser/Menu.jpg) at `http://127.0.0.1:8174`. The isolated Chromium profile held only the project’s Devnet test identity in Phantom 26.48.0. [Testnet Mode](../art/evidence/online/blitz/phantom-devnet.png) was rechecked after restart. The game independently checked the Solana Devnet genesis hash. The [notice](../art/evidence/online/blitz/browser/Notice.jpg) identified the selected queue and test currency. The profile allowed only the game and Devnet endpoints. Phantom could not load its own asset list or simulate the sign-in request. The challenge was plain text, matched the local API exactly and had no spending authority.

| UTC, December 20 | Project action | Evidence |
| --- | --- | --- |
| 07:29:22 | Connect the [dedicated account](../art/evidence/online/blitz/browser/Connecting.jpg) to the localhost player | [Expected public address](../art/evidence/online/blitz/browser/auth.json) returned. No transaction. |
| 07:29:35 | Sign the one-time Divine Eclipse Devnet challenge | [Message signature digest and HTTP 200 responses](../art/evidence/online/blitz/browser/auth.json) for challenge, verification and profile. No transaction. |
| 07:41 | Decline the first ticket request in m1 | [No player signature or charge](devnet-evidence.md#unpaid-diagnostic--m1). After restart, all four base receipts finalized. |
| 07:50 | Review the m2 ticket and stop before the final risk acknowledgment | [Two successful independent simulations, no wallet signature](devnet-evidence.md#unpaid-diagnostic--m2). The server closed the empty room automatically. |
| 08:09 | Check the additional warning for m3 after the owner approved two verified test tickets | The final control was a text link. [The first attempt expired](devnet-evidence.md#unpaid-diagnostic--m3) without a signature. |
| 08:11:34 | Verify m4 and accept the warning for W01 | Three simulations of the same message agreed on a 2.00 test USDC deposit and a 0.00001 test SOL fee. [Checks](../art/evidence/online/blitz/m4-simulation.json) and [finalized ticket](https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet). |
| 08:47–08:48 | Check the first W02 offer in m5 | The browser guard stopped before approval. [All four deposits stayed at zero](devnet-evidence.md#unpaid-diagnostic--m5). |
| 08:51:38 | Verify m6 and accept the warning for W02 | Three Devnet simulations of the same transaction matched. [Checked amount and fee](../art/evidence/online/blitz/m6-simulation.json) · [Finalized ticket](https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet) · [Refund](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) |

The test profile blocked external services beyond the two Devnet endpoints and the game. [Phantom’s preview warning](https://help.phantom.com/articles/43483612411411) remained visible. Owner approval applied only to W01 and W02 on this dedicated test wallet. Each check validated the website, wallet, selected network, genesis hash, installed program, treasury, mint, one-instruction transaction, co-signature, 2,000,000-unit change on both token accounts, room state and 10,000-lamport fee. Auto-confirm stayed off.

### Browser rehearsal and W01

A separate browser context [connected to the local simulation](../art/evidence/online/blitz/browser/SimConnected.jpg) on a second port. The [notice](../art/evidence/online/blitz/browser/SimNotice.jpg) restricted that server to simulated play. The session reached [map training](../art/evidence/online/blitz/browser/SimMap.jpg), then closed without joining a room.

The funded player [drafted Zeus](../art/evidence/online/blitz/browser/W01Draft4.jpg) with [zero stake](../art/evidence/online/blitz/browser/W01Entry4.jpg). WebGL showed [a balance refresh error alongside the confirmed ticket](../art/evidence/online/blitz/browser/W01Paid.jpg). The server retried its chain reads and all four entries finalized. The browser received HTTP 202 followed by 200 for the same deposit. No second charge. After [arena entry](../art/evidence/online/blitz/browser/W01Arena.jpg), the [altar contract](../art/evidence/online/blitz/browser/W01OpenContract.jpg) paid [one tick](../art/evidence/online/blitz/browser/W01Tick.jpg) every 15 seconds. Zeus earned [0.20](../art/evidence/online/blitz/browser/W01FourTicks.jpg) of [0.40 test USDC across all players](../art/evidence/online/blitz/browser/W01TicksFinal.jpg). [Carrying loot](../art/evidence/online/blitz/browser/W01Carrying.jpg) left that amount unchanged. [Delivery at Olympus](../art/evidence/online/blitz/browser/W01Shrine.jpg) increased it to 0.30. These in-game credits were provisional.

The [confirmed W01 result](../art/evidence/online/blitz/browser/W01ResultsFinal.jpg) ranked Zeus second. The [settlement](https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet) paid the winner Ra 3.544997 test USDC. All four transfers and the retained treasury amount matched the [six wallet balances](../art/evidence/online/blitz/W01-deltas.json). The verifier checked 22 finalized base transactions, including 14 checkpoints. The first bulk read failed without a preserved RPC code. Pacing transaction reads at 1.25 seconds succeeded against the same signatures without submitting anything again.

### W02 cancellation before play

The first room expired while waiting for the browser. [The empty receipt](devnet-evidence.md#unpaid-diagnostic--m5) established that there was no ticket to refund. The second run synchronized the [WebGL player](../art/evidence/online/blitz/browser/W02Entry6.jpg) with an unpaid network client. Server bots waited for both human payments. The test client left at 08:51:43 UTC when only the browser had paid. [Payment confirmation](../art/evidence/online/blitz/browser/W02.json) returned three 202 responses and one 200 for one signature.

The worker retried after `CHAIN_UNAVAILABLE`. While waiting for the validator the [screen showed 2.00 test USDC pending](../art/evidence/online/blitz/browser/W02Cancel.jpg). The [returned journal](../art/evidence/online/blitz/W02-proof.json) matched the join and cancellation entries. A single [settlement](https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet) returned 2.00 test USDC to the browser. [WebGL](../art/evidence/online/blitz/browser/W02Balance.jpg) and [finalized balances](../art/evidence/online/blitz/W02-deltas.json) agree. The browser paid exactly 10,000 lamports in network fees. Both ledger accounts closed at zero.

The [release audit](../art/evidence/online/blitz/funded-rooms.json) found no duplicate deposit, transfer or economic event in the two funded rooms. These checks used no initial armor stake. They do not cover refunds following a failure during combat or an Android wallet approval.

## Baseline

The server passed 168 tests with two NU1903 advisories for System.Text.Json 11.0.0. Unity 6000.7.0f1 built the macOS player. The [Menu loopback](../art/evidence/online/baseline/baseline-menu.txt) moved a champion, rejoined a session and closed 16 accounts after an operator finished the match. These checks do not count toward the online acceptance suite.

| Observation | Cause and repair |
| --- | --- |
| [Two simulated clients](../art/evidence/online/baseline/two-client.txt) joined one room and moved. Resume still succeeded after 62 seconds. | The socket handler only verifies roster membership. Track the active connection per seat and enforce the remaining grace time on the server. |
| Restarting the API with the same SQLite database returned `NOT_FOUND`. | The director keeps active rooms in memory. Persist match state, ordered inputs and financial state together. |
| Finishing with several survivors requires the operator. | Apply the combat tiebreak and finish through the regular settlement path. |
| Altar credit can occur on entry and every five seconds. | Replace the world scan timestamp with 15 seconds of accumulated control. |
| One server setting selects a wallet implementation. Bots use a simulated faucet and copy the first stake. | Bind the mode at admission. Separate queues, wallets and payment eligibility. Reserve funded bot seats before accepting human payments. |
| Ticket signatures are remembered only in memory. The payout worker forgets uncertain signatures on retry. | Store durable intents, collect receipts and retain attempted signatures across restart. Check prior results before broadcasting. |
| Active app only calls Phantom on phones. | Configure the SDK for Android and iOS and use a separate browser adapter. Prove actual receipts before claiming support. |
| [Static scan](../art/evidence/online/baseline/scan.txt) found no matching private key JSON in Unity or the inspected history. | No wallet file to move. The scan checks recognizable plaintext formats. Recheck each player build. Keep runtime keys under ignored `server/secrets/`. |

## Environment

The [toolchain inventory](references/sdk-versions.md) covers installed versions and integration sources. Android, iOS, WebGL and macOS modules are present on this Apple Silicon Mac with Xcode 27.3. At baseline, the Huawei MNA-LX9 exposed no ADB interface. Its owner authorized USB debugging at 00:02 UTC on December 18. Android API 31, ARM64 and wired power were verified. No iPhone was listed. The initial Android build uses a disposable copy of the baseline. The initial inventory inspected no wallet. Later sign-in used only the [isolated browser](#phantom-browser-sign-in).

## Player builds

The [receipt revision](decisions/2026-12-17-online-receipt-refresh.md) passed [130 Unity Edit Mode tests](../art/evidence/online/phone/refund/edit-mode.json), [four Play Mode tests](../art/evidence/online/phone/refund/play-mode.json) including Arena practice, and [the English audit](../art/evidence/online/phone/refund/strings.json) with 1,403 entries. The [final Editor console](../art/evidence/online/phone/refund/console.json) reported zero errors and zero warnings.

The [reviewed exit](decisions/2026-12-17-online-exit-review.md) passed [266 server tests](../art/evidence/online/phone/review/api-tests.txt), [109 Unity Edit Mode tests](../art/evidence/online/phone/review/edit-mode.json) and [three Play Mode tests](../art/evidence/online/phone/review/play-mode.json). A changed amount reopened the decision at [phone](../art/evidence/online/phone/review/ExitConflict-1560.png), [tablet](../art/evidence/online/phone/review/ExitConflict-960.png) and [desktop](../art/evidence/online/phone/review/ExitConflict-1280.png) sizes. These captures use the mock adapter. That revision checked 1,398 English entries and 563 literal references. The reconnect panel prioritizes the server check when the local counter reaches zero.

The [exit warning](decisions/2026-12-17-online-exit-warning.md) passed [106 Edit Mode tests](../art/evidence/online/phone/warning/edit-mode.jsonl) and [three Play Mode layout tests](../art/evidence/online/phone/warning/play-mode.json). The checks cover an armor break during the prompt and an update just before a tap.

The [exit and recovery revision](decisions/2026-12-17-online-abandoned-seats.md) passed [260 server tests](../art/evidence/online/phone/exit/profile-tests.txt) and [105 Unity Edit Mode tests](../art/evidence/online/phone/exit/edit-mode.jsonl). That revision checked 1,394 English entries. Home now uses an authenticated per-seat flag for players who have left. Opening a pending exit reloads the protected amount from the ledger. This also works after the original game process has closed.

The [mobile earnings fix](decisions/2026-12-17-mobile-earnings.md) separates an entry shortfall from a Forge shortfall and labels the whole altar contract. All [102 Unity Edit Mode tests](../art/evidence/online/phone/updated/edit-mode.jsonl) passed after this change. The [UI audit](../art/evidence/ui/strings.json) includes the updated English labels.

The earlier release players used the same 4,227 [project inputs](../art/evidence/online/web/inputs.json), with SHA-256 `f408db6f57f463f572155843e4af0037e6f1bb72a90b953d348b8ab890026568`. The [earlier unsigned iOS check](../art/evidence/online/iphone/inputs.json) is historical. Only the APK, Mac app and WebGL player are included in this handoff. Each build includes Menu, SunTrial and Arena_MVP. The offline mock is the default. Use **Play online** for the server. Build warnings remain. A package scan covers known plaintext encodings and cannot rule out every possible secret.

| Platform | Unity errors / warnings | Release verification |
| --- | --- | --- |
| Android ARM64 | 0 / 7 | [APK signature, SDK and package](../art/evidence/online/android/build.json) · [1,369 entries](../art/evidence/online/android/scan.txt) |
| WebGL | 0 / 6 | [WebAssembly artifact](../art/evidence/online/web/check.json) · [11 entries including Brotli](../art/evidence/online/web/scan.txt) |
| macOS | 0 / 5 | [Native player](../art/evidence/online/mac/check.json) · [248 entries](../art/evidence/online/mac/scan.txt) |
| iPhone | 0 / 8 | [Unity export](../art/evidence/online/iphone/build.json) · [Xcode device build](../art/evidence/online/iphone/check.json) · [47 entries](../art/evidence/online/iphone/scan.txt) |

Xcode 27.3 compiled the Unity framework and player in Release for generic ARM64 iOS, minimum iOS 16.0. The [product check](../client/Tools/inspect_iphone.py) confirms the registered `divineeclipse` callback, bundle ID and transport settings. Signing and provisioning were disabled. Xcode reported device-discovery and simulator plug-in warnings. No signed iPhone installation, wallet callback or iPhone prompt has been verified.

## Android release build

The [release APK](../art/evidence/online/android/build.json) was built in a byte-checked [project copy](../art/evidence/online/android/inputs.json) with Unity 6000.7.0f1. Menu, SunTrial and Arena_MVP are enabled in that order. [Package inspection](../client/Tools/inspect_android.py) checks the actual ARM64 IL2CPP library, signature, manifest and network resource using SDK Build Tools 36.0.0. The [plaintext scan](../art/evidence/online/android/scan.txt) looks for recognizable private key formats. Neither check can verify an approval, a frame rate or a phone connection.

Build with `DivineEclipse.Tools.JourneyBuild.Android` in Android batch mode. Keep the build and local logs outside version control. Verify the APK checksum before installation. Set up `adb reverse tcp:5199 tcp:5199` for the private development API and use `http://127.0.0.1:5199` in **Play online**. Only the specified loopback hosts allow HTTP. Remote servers require HTTPS and WSS. See the [transport decision](decisions/2026-12-17-online-transport.md).

## Rule checks

[173 .NET tests](../art/evidence/online/rules.txt) passed after the initial fixes. [OnlineRuleTests](../server/tests/Divine.Tests/OnlineRuleTests.cs) exercise 450 active steps per altar payment, interruptions and contests, split expiry, alliance completion at an altar, sanctuary delivery, simultaneous deaths and shared prizes. [ForfeitTests](../server/tests/Divine.Tests/ForfeitTests.cs) cover the final abandonment. Combat and money tests use local adapters. They do not prove a token transfer.

[Android baseline](../art/evidence/online/baseline/android.txt) covers the APK built from the starting revision. [Editor captures](art/online-visuals.md) show the revised training map and draft. The wallet animation fixture injects phase names for visual checks. It cannot prove a signature.

## Recovery checks

### Simulated play while proof is unavailable

[HTTP regressions](../server/tests/Divine.Tests/Api/SimulatedOutageTests.cs) ran against the dual-mode API, SQLite and an in-memory receipt adapter with its outbound worker disabled. In both trials the four simulated wallets settled locally during an outage. The API returned no rollup link or pending token amount until recovery. A short failure retried automatically. At 900 seconds the second room entered a hold and alerted the operator. A player could not release it. After authorized release, verification resumed without adding another credit, win or history record.

The first run exposed two issues. A 120-second manual jump skipped three checkpoints. The delayed proof also listed an already credited local payout as pending. The [clock change](decisions/2026-12-17-online-clock-checkpoints.md) preserved every checkpoint and kept pending token amounts specific to funded seats. A comparison of one 121-second jump against 121 individual ticks matched checkpoint times, event counts, event IDs and a 60-second expiry. [269 server tests](../art/evidence/online/maintenance/clock-tests.txt) passed. These are isolated regressions and supply no Devnet receipts.

[Two network clients](../art/evidence/online/process-restart.json) moved in a four-seat simulated room. The [probe](../server/tools/restart_probe.mjs) disconnected one client, terminated its private API with SIGKILL and opened the same SQLite file in a new process. It compared the entire prior event prefix, ticket count, position and wallet balance after both clients returned. The [clock and corruption tests](../server/tests/Divine.Tests/RoomRestoreTests.cs) verify an expired socket lease, 41 seconds left after a 19-second absence, a fresh 60 seconds for connected players, restoration at exactly 600 seconds and cancellation after 601 seconds or an event mismatch. No cancellation counts as a completed acceptance match.

The [combat restart](../art/evidence/online/combat-restart.json) reached Combat at normal speed. Both players returned after a forced process kill. Ten prior events matched, including four tickets. The first resumed frame had the same position for the observed seat. No payout was triggered by the restart. This is a recovery probe, separate from the completed-match suite.

### Outages in the release process

The [private test host](../server/tools/chain/disposable-host.mjs) starts the Release API on loopback with a fresh database. It uses the real HTTP, WebSocket, 200 ms worker and private process boundary. Two local VMs run the game binary and the pinned delegation program. The test adapter replaces RPCs and uses local labels for receipts. No project signing key, Devnet submission, browser, phone or real funds are involved.

| Local exercise | What happened |
| --- | --- |
| [Simulated, short](../art/evidence/online/maintenance/outage-manual.json) | The operator advanced the clock and eliminated three players. The four clients received all 22 events and settled before proof recovery. The worker restored four checkpoints and returned the journal. |
| [Simulated, normal speed](../art/evidence/online/maintenance/outage-natural.json) | One client reconnected. Six failed observations preceded automatic recovery in preparation. All four clients saw the same 41 events. Fourteen timed checkpoints and the terminal return reconciled. All 15 ledger accounts closed at zero. |
| [Disposable signed tickets](../art/evidence/online/maintenance/outage-tickets.json) | Four independent logins, a 1.00 armor stake, two signature formats and eight confirmation retries yielded four deposits. A manual clock advance took the room through combat and sudden death. During the outage, each player saw their pending amount. After 31 timed checkpoints and one return, four transfer IDs shared a single local settlement. The payout total of 8.20 and reserve of 0.80 matched the 9.00 in entries. All 16 accounts closed at zero. |

All three trials dropped the terminal reply after execution. No second settlement occurred. The [ticket fixture](../server/tools/chain/tickets-fixture.mjs) uses a disposable second signer and a zero blockhash. The release verifier rejects these envelopes. After checking the two local signatures, the fixture replays the instructions separately in LiteSVM with signer flags. No fixture signature or link is valid on Devnet. These runs do not count toward the 20 matches.

The first ticket trial exposed a [cold-start race](decisions/2026-12-17-online-quote-readiness.md). The lab now waits briefly for the first treasury observation. A continuing shortage still stops admission. [Focused tests](../server/tools/chain/lab.test.mjs) cover startup, insufficient reserves, loss of connectivity, expiration and a failure after acknowledgment.

## Mode checks

[180 server tests](../art/evidence/online/modes.txt) passed. [ModeTests](../server/tests/Divine.Tests/Api/ModeTests.cs) interleaves simulated aliases with signed Ed25519 challenges on one server, rejects wallet impersonation and cross-room access, and checks all three stake tiers, eligibility and weights. This test exercises no external payment. [Payment API tests](../server/tests/Divine.Tests/Api/ApiChainPaymentTests.cs) sign fresh challenges and use a substitute receipt reader. Without fresh reserve checks no Solana bot can be admitted. The service on loopback advertises simulated mode only.

## Navigation and visibility

The original server used an unobstructed square and an older layout. The [Unity export](../client/Divine%20Eclipse/AgentScripts/ExportSurface.cs) samples walkability, millimeter floor height, obstructions and two closing passes on a 0.25 m grid. Its header binds the grid to the SHA-256 of the map. Regenerate with `python3 server/tools/export_combat_data.py --layout-only` at the repository root, then `unity command script run --file AgentScripts/ExportSurface.cs --entry ExportSurface.Export --timeout 180` in the Unity project with Menu open. Recheck the [routes](../server/tests/Divine.Tests/NavigationTests.cs) after any geometry change. This is a sampled approximation of Unity collision.

[187 tests](../art/evidence/online/navigation.txt) passed after switching smoothing to cell traversal. Each of the four primary spawns reached 48 destinations in both pass states. The [visibility tests](../server/tests/Divine.Tests/VisibilityTests.cs) check concealed carriers, visible targeting, the six-tick cap and the 300/301-step last-hit boundary. Unity compiled the mirror with zero errors. The [handset tests](#physical-android-rehearsal) cover movement during play. The exhaustive sweep ran on the development machine.

## Bot calibration

The [accelerated four-role fixture](../server/tests/Divine.Tests/BotTests.cs) uses the same GameEngine, map, normal orders, progression, shops and SQLite settlement as online simulation. [259 server tests](../art/evidence/online/bots/verification.txt) passed in both Debug and Release. The 27 recordings matched byte for byte. In the first pass, contracts and deliveries paid correctly but did not grant their documented XP. The revised tests assign 120 XP once on contract completion and 30 per secured loot item. Damage or a contested frame resets central capture, including partial seconds.

| Difficulty | Steps at 30 Hz | Logged decisions | Loot secured | Altar ticks | Armor breaks | Residue in base units |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Easy | 6,655 | 348 | 2 | 8 | 12 | 0 |
| Normal | 7,668 | 504 | 4 | 8 | 18 | 0 |
| Hard | 15,445 | 926 | 5 | 8 | 21 | 0 |

[Replay](../art/evidence/online/bots/index.html) · [Recorded data](../art/evidence/online/bots/runs.js) · [Browser review](../art/evidence/online/bots/preview.png). Each recording includes engagement, flanking, protection, kiting, retreat and objective pursuit. These are local tests with no external clients or tokens. They do not count toward the twenty required matches.

In [the first Huawei cross-play run](#physical-three-client-rehearsal), Pachamama spent over six minutes switching targets at two Inca camps. Three starting positions reproduced the problem with 17 creature health resets and zero clears in 75 seconds. The [new movement rule](decisions/2026-12-17-online-camp-tactics.md) keeps attack positions inside the leash. Across [24 starts](../art/evidence/online/bots/camp-recovery.json), Pachamama and Inti cleared six to seven camps in 75 seconds. The two minor camps had zero health resets and the longest uninterrupted pursuit was 11 seconds.

## Simulated network pilot

Two independent HTTP and WebSocket players and two server bots [finished a local match](../art/evidence/online/two-client-pilot.json) without an operator. One player disconnected and resumed. The match recorded 61 unique events, zero rejected orders and zero residual balance in each account. The HTTP receipt was final before one socket received the last two events. The [network suite](../server/tools/online/simulated.mjs) now waits for every socket’s final sequence before closing. The local mode of this [test host](../server/tools/MatchLab/Program.cs) never signs or transfers tokens. The pilot is separate from the acceptance matrix.

## Four-seat network acceptance

**Historical simulation results.** Seven allocated runs passed. The [current WebGL checks](devnet-evidence.md#match-receipts) are tracked separately. The original [allocation](decisions/2026-12-17-online-acceptance.md) counts A01–A07. The [local proof](../art/evidence/online/automated/local-proof.json) records the source commit, file digests, participants and final balances. [Replay it](../server/tools/chain/local-proof.mjs) with Node from the project root. The [camp change](#bot-calibration) affected match outcomes. A fresh run of these seven slots at `b5ae7ff8` verified 345 events and 60,000,000 units collected, with 52,524,976 paid and 7,475,024 in reserve. The earlier A08 remains supplemental. All eight local matches ran through HTTP, WebSocket and SQLite on the [isolated host](../server/tools/MatchLab/Program.cs) using the [simulated runner](../server/tools/online/simulated.mjs). Each simulated match ran at 10× wall speed with 30 simulation steps per match second. The first client disconnected and rejoined in A01, A04 and A07. Four seats finished, every client received the last event, each event ID was unique and every account closed at zero. A05 tested 4,000,000 extra units in paid armor. All amounts below are base units. No Devnet or phone run counts toward this table.

| Run | Network clients + bots | Difficulty | Events | Collected | Paid | Reserve |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [A01](../art/evidence/online/automated/A01.json) | 2 + 2 | Normal | 56 | 8,000,000 | 6,724,998 | 1,275,002 |
| [A02](../art/evidence/online/automated/A02.json) | 1 + 3 | Easy | 54 | 8,000,000 | 6,849,996 | 1,150,004 |
| [A03](../art/evidence/online/automated/A03.json) | 3 + 1 | Hard | 53 | 8,000,000 | 6,999,996 | 1,000,004 |
| [A04](../art/evidence/online/automated/A04.json) | 4 + 0 | Normal | 50 | 8,000,000 | 6,999,996 | 1,000,004 |
| [A05](../art/evidence/online/automated/A05.json) | 2 + 2 | Easy | 41 | 12,000,000 | 11,049,997 | 950,003 |
| [A06](../art/evidence/online/automated/A06.json) | 1 + 3 | Hard | 58 | 8,000,000 | 6,899,997 | 1,100,003 |
| [A07](../art/evidence/online/automated/A07.json) | 3 + 1 | Normal | 33 | 8,000,000 | 6,999,996 | 1,000,004 |
| Extra [A08](../art/evidence/online/automated/A08.json) | 4 + 0 | Easy | 39 | 8,000,000 | 6,999,996 | 1,000,004 |

An independent forced restart caught a shared-array bug after cache awards. The [entry armor fix](decisions/2026-12-17-entry-armor.md) and [test](../server/tests/Divine.Tests/LoadoutSnapshotTests.cs) preceded all eight runs above. The [server checks](#bot-calibration) now pass in both configurations. The same Unity rules snapshot still matches the server.

The [Devnet lab safeguards](../art/evidence/online/lab.md) passed offline. A09–A12 reserve four runs for separately authenticated clients with a forced reconnect. A13–A15 reserve three for four server-funded test bots, one per difficulty. The standalone executable checks a fresh database, a loopback address and a test-only environment. Its bot seed has no route or reference in the demo server. These slots have no network results yet.

[Seven offline allocation and budget tests](../art/evidence/online/maintenance/acceptance.txt) enforce the funded cohorts, attacker credit, forfeit split and phone identity checks. [Seventeen Android tool tests](../art/evidence/online/maintenance/phone-guard.txt) include checks for USB routing and restoration after a failed airplane-mode capture. No physical network setting changed during these tests. D04 requires the actual HTTPS and WSS gateway and a server-observed reconnect. The [USB rehearsal](#physical-four-seat-recovery) cannot fill this slot.

### Independent slot checks

[The 20-slot ledger report](../art/evidence/online/acceptance.json) replays the seven allocated local journals. It accounts for **345 events** and **60,000,000 simulated base units** paid in, with zero left over in each room. The other 13 slots were retired without audited MagicBlock receipts. None of the handset rehearsals or private VM runs appear in these totals.

Run `node server/tools/chain/acceptance-report.mjs` from the root. The [read-only report](../server/tools/chain/acceptance-report.mjs) checks the saved local proof and known slot records. After a successful network audit, pass `--devnet` to verify the original receipts again. The tool checks for reused program addresses and signatures, including between the automated and handset groups. Compare physical proof separately for each D slot.

### Standalone match clock

[Ten checkpoints in the baseline](../art/evidence/online/maintenance/lab-before.json) spanned 135 wall seconds. A funded test runner accelerated combat after collecting four seats. The [timing correction](decisions/2026-12-17-online-lab-clock.md) keeps the regular tick service and combat loop for both network paths. Unanchored simulation can still advance ten game seconds per wall second. The public API and game settings were unchanged.

The [first four-client run](../art/evidence/online/maintenance/lab-players-before-route.json) used the regular game clock. The worker completed 26 checkpoints over 750 seconds from first to last. The four clients saw 50 events. The VM settled once after a lost reply. All accounts closed at zero.

Two surviving clients made few decisions late in that run. The [saved commands](../art/evidence/online/maintenance/lab-actions-before.json) show a 144.73-second stop and 141.37 seconds moving on a fixed bearing without an attack or ability input. These intervals measure commands. They cannot prove the players' positions.

The [navigation tests](../server/tools/online/headless.test.mjs) cover 143 static sites, including safe approaches to the two closed Inca passes. They also exercise concealed targets, return to the safe zone, sanctuary delivery, a blocked route and holding the relic. The [steering decision](decisions/2026-12-17-online-test-routes.md) applies only to automated clients.

The [second network run](../art/evidence/online/maintenance/lab-players.json) drew the same four champions. All four saw all 39 events, agreed on the one confirmed settlement and reported zero client errors. The first seat reconnected. Eight checkpoints spanned 210 seconds. All 15 accounts closed at zero.

| Longest uninterrupted input or observation | Earlier run | After routing |
| --- | ---: | ---: |
| Stop without an attack or ability | 144.73 s | 30.00 s |
| Same movement direction without an attack or ability | 141.37 s | 1.30 s |
| Requested travel without at least 0.6 m of movement | Unmeasured | 2.6 s |

The command audit splits intervals at an attack, ability or missing input stream. A stop can include guarding an objective. The new clients detected seven instances of stalled travel and tried a detour. These two matches differed in length and combat, so they do not measure a general performance gain.

The [four-bot run](../art/evidence/online/maintenance/lab-bots.json) used the same executable with no public configuration or operator endpoint. Four zero-stake seats generated 520 decisions and 51 events. Eleven checkpoints spanned 300 seconds. Payouts totaled 6,949,998 units and the reserve received 1,050,002. The worker recovered one lost settlement reply and all 15 accounts closed at zero. These are offline VM results.

### Two crashes with outstanding credits

In the [isolated restart test](../art/evidence/online/maintenance/restart-vm.json) the four HTTP clients used disposable keys. A second signer and a zero blockhash kept the envelopes unusable on Devnet. The release verifier rejected them. The [test host](decisions/2026-12-17-online-vm-restart.md) checked their signatures before the offline VMs executed them without signature verification.

| Kill point | Observation after the restart |
| --- | --- |
| Combat, two seconds after one player lost connection | The match clock stayed at 122 and the first ten event digests matched. The absent player retained 58 seconds. The three interrupted players received 60 seconds each. All four reconnected. |
| The VM had applied the transfer and the API had received no reply | All four transfers were pending on disk. Recovery found the signed job, matched the original tickets, ledger and payout IDs, and closed all four payments with one settlement. |

The test advanced the phase clock manually. The worker replayed 31 checkpoints and reconciled 27 events. The four clients checked their results and receipts against the database. Four tickets and one stake contributed 9,000,000 test units. Payouts totaled 8,200,000 and the reserve received 800,000. The residual was zero. This exercises recovery only. Physical D06 still needs a Devnet transaction, a MagicBlock receipt and phone evidence.

### Funding expired with two deposits

One of the four players bought a 2.00 ticket with 1.00 of armor in test USDC. A second 2.00 ticket landed in the test VM before the deadline, but the worker had no receipt at expiry. The third seat obtained a quote and left it unsigned. The last seat requested no quote.

At second 60 the room cancelled. The first player saw a pending 3.00. The worker sent nothing until it reconciled the second receipt. The [offline result](../art/evidence/online/maintenance/refund-vm.json) records one settlement, two transfers of 3.00 and 2.00, zero for both unpaid seats, no reserve and zero left in all four accounts. The worker recovered a lost settlement reply. All four HTTP views agreed with the transfer queue and history. The [independent check](../server/tools/chain/refund-report.mjs) recomputed the three-event root and rejected six altered records. The [test](decisions/2026-12-17-online-late-refund.md) used disposable signers and in-memory token accounts. It cannot count as a completed match.

### Phone admission

The [controller](decisions/2026-12-17-online-phone-preflight.md) refused the running local-ledger API for all five USB acceptance routes before any phone access. The D04 test used a mocked HTTPS gateway and refused a change to local accounting before entering the address. [Preflight evidence](../art/evidence/online/maintenance/phone-preflight.json) covers 32 Android tool tests and 27 offline Node tests. No D slot was started or counted.

## Combat recovery through settlement

In a [four-seat combat run](../art/evidence/online/complete-restart.json), one of the two network clients disconnected before SIGKILL. The first recovered frame was step 3,659 after the last observed step 3,651. Both clients resumed. The original 13 entries and four tickets were preserved. Automatic settlement closed all 15 accounts, with 56 distinct events and one payout event. The separate [armor regression run](../art/evidence/online/recovered-armor.json) restored step 3,663 after observing 3,653 and settled 50 events. These are simulated fault tests, outside the 20 scheduled matches.

## Unity online client

[209 server tests](../art/evidence/online/menu/server-tests.txt) and [84 Unity Edit Mode tests](../art/evidence/online/menu/edit-tests.jsonl) passed. [The repeat run](../art/evidence/online/menu/transport-tests.jsonl) passed 96 tests with the added origin checks. The [Menu run](../art/evidence/online/unity-network.txt) exercised [online mode](../art/evidence/online/menu/Modes.jpg), [per-slot stake](../art/evidence/online/menu/Loadout.jpg), [draft](../art/evidence/online/menu/Draft.jpg), [payment](../art/evidence/online/menu/Payment.jpg), [movement](../art/evidence/online/menu/Playing.jpg), reconnect, [result](../art/evidence/online/menu/Results.jpg) and [settlement](../art/evidence/online/menu/Settlement.jpg). A disposable server advanced the test clock. The player moved 2.15 m over WebSocket, the server paid 5.80 simulated test USDC once, and all 16 accounts closed at zero. No operator chose the finish.

The [wallet tests](../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/OnlineWalletTests.cs) use an expired synthetic deposit to exercise the SDK serializer, reject altered message fields, check both signature formats and restrict receipt URLs. [Browser sign-in](#phantom-browser-sign-in) later passed. No funded ticket was submitted.

## Remote player checks

The WebGL and Apple Silicon players were built from matching inputs. Compare [Web imports and binary](../art/evidence/online/web/check.json) with the [Mac report](../art/evidence/online/mac/check.json). The [Web](../art/evidence/online/web/scan.txt) and [Mac](../art/evidence/online/mac/scan.txt) scans found no plaintext key candidates in 11 and 248 files respectively. These checks include decompressed Web assets. The build warnings and unavailable Unity Cloud token remain in the reports.

Chrome for Testing with an isolated profile loaded the [title](../art/evidence/online/web/Title.jpg), the [server address](../art/evidence/online/web/Server.jpg), [connected](../art/evidence/online/web/Connected.jpg) to the local player gateway and showed the [simulated queue](../art/evidence/online/web/Modes.jpg). Simulated authentication opened [profile setup](../art/evidence/online/web/Profile.jpg) and [mandatory training](../art/evidence/online/web/Training.jpg). The player completed the [map exercise](../art/evidence/online/web/lesson-7.jpg), [altar lesson](../art/evidence/online/web/lesson-22.jpg) and [all 37 steps](../art/evidence/online/web/TrainingDone.jpg), then reached [Home](../art/evidence/online/web/Home.jpg). The [simulated faucet](../art/evidence/online/web/Faucet.jpg) still worked after the server restarted. The injected Phantom provider was detected. [Six browser adapter tests](../art/evidence/online/web/browser-signatures.txt) used synthetic data and the locked serializer. This first pass stopped before extension approval. The later [sign-in check](#phantom-browser-sign-in) covers the challenge.

[Policy tests](../art/evidence/online/web/relay-rules.txt) and a [46-event simulated match](../art/evidence/online/web/relay-match.json) passed through the loopback relay. A temporary Cloudflare connector returned HTTPS 200 for the player and its simulated configuration, 404 for operator logs and lab controls. WSS returned `UNAUTHORIZED` to an invalid Resume. The [cross-transport check](../server/tools/online/edge-check.mjs) used two network clients on one host. [Match m1](../art/evidence/online/web/https-wss.json) ran in real time with two bots. After a 4.3-second interruption, the remote client resumed and received all 54 events. All 15 accounts closed at zero. This is an extra local-ledger rehearsal outside the physical cross-play matrix.

## WebGL and native rehearsal

A Unity 6000.7.0f1 WebGL player and a native macOS player joined the same online simulated room through the regular queue on one Mac. Two normal bots filled the remaining seats. The [WebGL player](../art/evidence/online/crossplay/WebDraft.jpg) completed the tutorial in the UI. The [macOS test fixture](../client/Tools/OnlinePeer.cs) marked a disposable profile trained, chose the assigned champion and sent scripted inputs. [Its installer](../client/Tools/build_peer.py) only targets a separate project copy. Neither test hook is present under Unity Assets.

| Client | Entry and combat | Result and settlement |
| --- | --- | --- |
| WebGL · Inti | [Ticket](../art/evidence/online/crossplay/WebPayment.jpg) · [Movement](../art/evidence/online/crossplay/WebHighGround.jpg) · [Altar contract](../art/evidence/online/crossplay/WebAltarAccepted.jpg) · [First tick](../art/evidence/online/crossplay/WebFirstTick.jpg) · [Fourth tick](../art/evidence/online/crossplay/WebFourthTick.jpg) | [Elimination](../art/evidence/online/crossplay/WebElimination.jpg) · [Watching the Mac player](../art/evidence/online/crossplay/WebSpectator.jpg) · [Third](../art/evidence/online/crossplay/WebResult.jpg) · [910,000 simulated units](../art/evidence/online/crossplay/WebSettlement.jpg) |
| macOS · Amaterasu | [Stake](../art/evidence/online/crossplay/NativeStake.jpg) · [Draft](../art/evidence/online/crossplay/NativeDraft.jpg) · [Combat view](../art/evidence/online/crossplay/NativeMatch.jpg) · [Timing and movement](../art/evidence/online/crossplay/peer.txt) | [Second](../art/evidence/online/crossplay/NativeResult.jpg) · [1,203,266 simulated units](../art/evidence/online/crossplay/NativeSettlement.jpg) |

The 553-second room `m2` used four 2,000,000-unit tickets and no stake. [Independent replay](../server/tools/online/check_local.py) verified all 55 event digests, four collections, one settlement and one payout per recipient. The [audit](../art/evidence/online/crossplay/audit.json) shows 6,849,997 paid and 1,150,003 reserved, including broken armor shares. Each of 15 ledger accounts closed at zero. Both clients showed **not anchored**. No token transfer, device acceptance or additional slot in the 20-match suite is claimed.

## Physical Android preparation

The Huawei MNA-LX9 initially exposed media transfer and mass storage. USB debugging became available on December 18 at 00:02 UTC. The device reports API 31 and ARM64. Both inspected game APKs use the same signing certificate. The installer timed out in the shell during the [original install](../art/evidence/online/baseline/android.txt). The Huawei confirmation remained available. The installed bytes matched the original SHA-256 after confirmation.

The phone had Phantom 26.48.0 installed and previously launched. The signing certificate matched [Phantom’s official domain](https://phantom.com/.well-known/assetlinks.json). A check restricted to setup controls found Testnet and search controls instead of a fresh installation. Wallet work stopped before import, interaction with any account or signing. Keep the existing installation untouched. A separate fresh mobile wallet is required for the funded scenarios.

## Physical Android rehearsal

A Huawei MNA-LX9 ran both [the original APK](../art/evidence/online/phone/before/index.json) and [the first release upgrade](../art/evidence/online/phone/after/index.json) at 1,890 × 854 in landscape. Each index records the device-reported APK digest and the capture time and source and published checksums for every reviewed still. The signing certificate matched across builds. Android retained the original mock profile, simulated balance and [cancelled room](../art/evidence/online/phone/after/Upgrade.jpg) during the upgrade. A separate development identity used **Play online** through USB for the release rehearsal.

| Physical check | Original | Updated |
| --- | --- | --- |
| Realm map | [Step 6](../art/evidence/online/phone/before/Map.jpg) | [Step 6](../art/evidence/online/phone/after/Map.jpg) shows arena trails, rivers and markers |
| Northern realm | [Step 7](../art/evidence/online/phone/before/MapPrompt.jpg) | [Step 7](../art/evidence/online/phone/after/MapPrompt.jpg) places Olympus at the top |
| Arms and hands | [Ra](../art/evidence/online/phone/before/Ra.jpg) · [Amaterasu](../art/evidence/online/phone/before/Amaterasu.jpg) | [Ra](../art/evidence/online/phone/after/Ra.jpg) · [Amaterasu](../art/evidence/online/phone/after/Amaterasu.jpg) · [Running](../art/evidence/online/phone/after/ShrinesRun.jpg) |
| Training altar | [First credit](../art/evidence/online/phone/before/Altar.jpg) · [Second credit](../art/evidence/online/phone/before/Credits.jpg) | [No immediate credit](../art/evidence/online/phone/after/Altar.jpg) · [First](../art/evidence/online/phone/after/FirstCredit.jpg) · [Both](../art/evidence/online/phone/after/Credits.jpg) |

The [intro replay](../art/evidence/online/phone/intro.mp4) lasts 83.47 seconds. The video is a silent, scaled copy of the phone recording with in-game subtitles. See the [contact sheet](../art/evidence/online/phone/intro.jpg) and the [Mobile preset](../art/evidence/online/phone/after/Mobile.jpg). Independent SurfaceFlinger samples measured [59.48 presented FPS over 64.523 observed seconds](../art/evidence/online/phone/after/intro.json). The 19 gaps exclude time outside the sampled windows. The [baseline](../art/evidence/online/phone/before/intro.json) covered 26.365 seconds. Different windows and recording overhead prevent a direct performance comparison.

Training used the touch controls for [the cache](../art/evidence/online/phone/after/Cache.jpg), [attacks](../art/evidence/online/phone/after/Ultimate.jpg) and [the 1 HP floor](../art/evidence/online/phone/after/Floor.jpg). The updated altar first showed zero with 13.8 seconds left. After 16.453 seconds it showed one 0.05 credit with 12.4 seconds left. The two-entry log appeared in a sample 31.911 seconds after the first frame. [Carrying 0.10](../art/evidence/online/phone/after/Carrying.jpg) showed the amount at risk. [Reaching the sanctuary](../art/evidence/online/phone/after/Sanctuary.jpg) raised the training total to 0.20. No wallet payment occurred.

The [timestamped lesson index](../art/evidence/online/phone/after/lessons.json) matches every header against the [course order](../client/Divine%20Eclipse/Assets/Scripts/Experience/Training/TrainingCourse.cs). The first and last exercise samples were 403.568 seconds apart. [Lessons 1–12](../art/evidence/online/phone/after/course-1.jpg), [13–24](../art/evidence/online/phone/after/course-2.jpg) and [25–37](../art/evidence/online/phone/after/course-3.jpg) led to [completion](../art/evidence/online/phone/after/Finished.jpg). [Home](../art/evidence/online/phone/after/Home.jpg) opened with zero simulated balance.

To capture the loading states on a fast loopback connection, the [USB relay](../client/Tools/android_relay.py) delayed one response each for [checking the account](../art/evidence/online/phone/after/WalletWait.jpg) and [requesting test funds](../art/evidence/online/phone/after/FundsWait.jpg). The [wallet](../art/evidence/online/phone/after/Faucet.jpg) credited 20.00 simulated test USDC once. See the [earlier loader](../art/evidence/online/phone/before/SignIn.jpg), [original selection](../art/evidence/online/phone/before/Draft.jpg) and [updated selection](../art/evidence/online/phone/after/Draft.jpg). The updated draft shows all 16 portraits, a larger preview, descriptions and the Back button in the scene. [13 diagnostic tests](../art/evidence/online/phone/after/guard-tests.txt) ran without ADB.

## Physical four-seat recovery

The Huawei [entered m4](../art/evidence/online/phone/m4/Confirmed.jpg) with Zeus and three normal bots through USB on December 18 at 00:36 UTC. Entry used a 2.00 simulated ticket and no stake. The [original frame checksums](../art/evidence/online/phone/m4/index.json) identify this upgrade build. The [52-event replay](../art/evidence/online/phone/m4/audit.json) verified the event IDs and all 52 digests. It found one settlement, no duplicate payments, all 15 accounts at zero and no on-chain transfers. This exercise does not count toward D01–D06.

- The [recovery trace](../art/evidence/online/phone/m4/reconnect.json) separates the initial preparation join from the [combat interruption](../art/evidence/online/phone/m4/Interrupted.jpg). During an 8.983 s game-only USB outage the server continued simulating. The grace period started at 60 seconds, reached 50 and cleared [on reconnect](../art/evidence/online/phone/m4/Reconnected.jpg). The phone sent 243 movement inputs, two attacks, three ability requests and a contract acceptance after recovery. No abandonment occurred. Airplane mode stayed off.
- The player [accepted Altar of Faith](../art/evidence/online/phone/m4/AltarContract.jpg). Global ticks 2, 5 and 8 paid Zeus at 00:40:21, 00:40:36 and 00:40:51 UTC. The [first](../art/evidence/online/phone/m4/First.jpg), [second](../art/evidence/online/phone/m4/Second.jpg) and [third](../art/evidence/online/phone/m4/Third.jpg) credits agree with [the activity filter](../art/evidence/online/phone/m4/Rewards.jpg).
- [Elimination](../art/evidence/online/phone/m4/Eliminated.jpg) preserved 0.15. [Third place](../art/evidence/online/phone/m4/Summary.jpg) paid 0.34. Unclaimed contracts and loot returned another 0.05 and 0.025. [Settlement](../art/evidence/online/phone/m4/Paid.jpg) returned 0.565 to the simulated balance, leaving [18.565](../art/evidence/online/phone/m4/Balance.jpg). [History](../art/evidence/online/phone/m4/History.jpg) shows the recorded end time of 00:42:34 UTC. Four payouts totaled 6,699,999 base units and the final reserve received 1,300,001, accounting for all 8,000,000.
- [SurfaceFlinger and device telemetry](../art/evidence/online/phone/m4/capture.json) sampled 20,868 intervals over 351.002 seconds with 16 disjoint windows. Mean presentation was 59.45 FPS. The 95th percentile was 16.70 ms. Peak PSS was 864,254 KiB and battery temperature was 29 °C across 64 readings. Sampling spanned payment through the result screen. These measurements cover one device and one rehearsal.

These screenshots use [the first upgrade](../art/evidence/online/phone/after/build.json) from [the earlier inputs](../art/evidence/online/phone/after/inputs.json). Two UI findings follow from this run. The [Forge warning](../art/evidence/online/phone/m4/PriorHint.jpg) directed the player to the faucet even though only match earnings can buy plates. The [altar card](../art/evidence/online/phone/m4/AllTicks.jpg) needed a clearer distinction between the total distributed to all participants and the player's own earnings.

### Mobile earnings check

The [earnings APK](../art/evidence/online/phone/updated/index.json) restored the test profile, then joined the simulated queue from the Huawei on [Mobile at 30 FPS](../art/evidence/online/phone/updated/Mobile30.jpg). At zero provisional earnings the [Forge](../art/evidence/online/phone/updated/Insufficient.jpg) tells the player to earn more during the match.

| Observation in room m5 | Huawei · Amaterasu | WebGL · Ra |
| --- | --- | --- |
| Seven ticks for the contract | [0.35 across all players](../art/evidence/online/phone/updated/Shared.jpg) | [0.35 across all players](../art/evidence/online/phone/updated/Split-Web.jpg) |
| Completed contract | [0.40 total](../art/evidence/online/phone/updated/ContractTotal.jpg) | [0.40 total](../art/evidence/online/phone/updated/Full-Web.jpg) |
| Individual provisional earnings | [0.30 from six ticks](../art/evidence/online/phone/updated/Personal.jpg) | [0.10 from two ticks](../art/evidence/online/phone/updated/Personal-Web.jpg) |

At the Japanese sanctuary, the [light plate](../art/evidence/online/phone/updated/BeforePurchase.jpg) was affordable. A [single purchase](../art/evidence/online/phone/updated/PlatePurchased.jpg) moved 250,000 base units from earnings into armor. The balance fell to 0.05 and equipped armor rose from 0.50 to 0.75. All amounts in this rehearsal are simulated test USDC.

### Physical three-client rehearsal

The [Huawei](../art/evidence/online/phone/m5/index.json), [WebGL player](../art/evidence/online/phone/updated/web/build.json) and [native Mac QA player](../art/evidence/online/phone/m5/native-check.json) shared room m5 with one normal bot for 558 seconds. Android used USB reverse. The web and native players ran on the same Mac. The [Mac fixture](../art/evidence/online/phone/m5/fixture.json) marked its disposable profile trained and drove inputs in a separate build. The [peer trace](../art/evidence/online/phone/m5/peer.txt) records that shortcut. The three clients sent movement, attack and ability inputs to server revision `1d5651fa`.

| Seat | Combat | Results | Simulated payout in base units |
| --- | --- | --- | ---: |
| Pachamama · bot | Server | [First](../art/evidence/online/phone/m5/Results.jpg) | 3,774,999 |
| Zeus · Mac | [Fight](../art/evidence/online/phone/m5/NativeMatch.jpg) | [Second](../art/evidence/online/phone/m5/NativeResult.jpg) | 1,531,186 |
| Amaterasu · Huawei | [Fight](../art/evidence/online/phone/m5/Melee.jpg) | [Third](../art/evidence/online/phone/m5/Settled.jpg) | 774,999 |
| Ra · WebGL | [Fight](../art/evidence/online/phone/m5/Melee-Web.jpg) | [Fourth](../art/evidence/online/phone/m5/Settled-Web.jpg) | 943,814 |

The [independent replay](../art/evidence/online/phone/m5/audit.json) verified all 45 event digests. Payouts of 7,024,998 plus the closing reserve of 975,002 accounted for all 8,000,000 units. All 15 accounts closed at zero. This used the local ledger and made no token transfers. The archived D03 scenario required a MagicBlock receipt.

[Huawei telemetry](../art/evidence/online/phone/m5/metrics.json) covered 16,534 presentation intervals over 554.325 seconds with seven disjoint windows. The Mobile preset at 30 FPS averaged 29.83 FPS with a 50.11 ms 95th percentile frame interval. Peak PSS was 836,661 KiB and the battery ranged from 28 to 29 °C over 101 readings. The [60 FPS setting](../art/evidence/online/phone/m5/Restore60.jpg) was restored.

### Physical voluntary exit

On the [Huawei](../art/evidence/online/phone/m6/index.json), Ra entered m6 with [1.00 in torso armor](../art/evidence/online/phone/m6/Stake.jpg) and a 2.00 simulated ticket. A [paid tick](../art/evidence/online/phone/m6/Credited.jpg) added 0.05. The [warning](../art/evidence/online/phone/m6/Risk.jpg) showed that leaving would forfeit 0.55 including 0.50 of free armor. One exit returned 1.00 to the protected account. The three remaining seats received 183,334, 183,333 and 183,333 units in roster order.

The [local audit](../art/evidence/online/phone/m6/audit.json) verified 34 event digests and 17 accounts at zero. Payouts of 8,049,997 and reserve of 950,003 closed a 9,000,000 pot. Ra's balance went from [17.339999](../art/evidence/online/phone/m6/OpenOnline.jpg) to [14.339999](../art/evidence/online/phone/m6/Pending.jpg) to [15.339999](../art/evidence/online/phone/m6/CheckAfterExit.jpg). [History](../art/evidence/online/phone/m6/History.jpg) listed an abandonment, [details](../art/evidence/online/phone/m6/Detail.jpg) listed only three places and [settlement](../art/evidence/online/phone/m6/Receipt.jpg) confirmed the return. No tokens moved. The archived D05 scenario required a MagicBlock receipt.

The original [Resume button](../art/evidence/online/phone/m6/HomeAfterSettlement.jpg) could only reopen the exit notice or refresh the balance. The [verifier fix](decisions/2026-12-17-online-abandoned-seats.md) checks all four payments separately from the three standings. The [offline tests](../server/tools/chain/audit-run.test.mjs) reused this journal with synthetic chain evidence, rejecting seven altered reports and twelve corrupted database projections.

[Phone telemetry](../art/evidence/online/phone/m6/capture.json) included the post-exit screen. It covered 14,972 frame intervals over 252.012 seconds with three disjoint windows. Mean presentation was 59.41 FPS, the 95th percentile was 16.70 ms, peak PSS was 846,569 KiB and battery temperature was 28 °C across 45 samples. Gameplay ended for Ra before the 225-second match finished.

### Exit after a cold start

The [next physical build](../art/evidence/online/phone/exit/index.json) changed the stake to a [1.00 test USDC helmet](../art/evidence/online/phone/exit/ExitStake.jpg). Room m7 exposed a second timing issue. The [warning](../art/evidence/online/phone/exit/Warning.jpg) was accurate when opened. While it remained open, a rival broke all three pieces and Ra earned a tick. The [exit response](../art/evidence/online/phone/exit/ExitAction.jpg) reflected the actual loss of 0.05 with no armor left to return. The estimate on this build needed to follow changes while the dialog remained open.

[Home](../art/evidence/online/phone/exit/ExitBanner.jpg) offered **Check settlement**. After a [verified process stop](../art/evidence/online/phone/exit/relaunch.json), the game showed [connection loss](../art/evidence/online/phone/exit/ExitRestored.jpg) during a build on the Mac. USB forwarding was missing. Restoring it through the single controller brought back the [server connection](../art/evidence/online/phone/exit/AfterRestore.jpg). Signing in again recovered [the pending state](../art/evidence/online/phone/exit/RestoredAgain.jpg) and [the exact previous loss](../art/evidence/online/phone/exit/ReturnCheck.jpg). This is a local rehearsal. It cannot prove an intact armor return or a radio disconnect.

[Presentation measurements](../art/evidence/online/phone/exit/capture.json) cover entry through the first exit, with 8,504 intervals across 143.417 seconds, two disjoint windows, 59.30 FPS on average, 16.70 ms at the 95th percentile, 824,964 KiB peak PSS and a battery reading of 28 °C over 27 samples.

The [m7 ledger](../art/evidence/online/phone/m7/audit.json) reconciled 66 events in 470 seconds. Three breaks paid 116,667, 116,666 and 816,667 base units to the attacker. The 50,000-unit forfeit split into 16,667, 16,667 and 16,666. The [results](../art/evidence/online/phone/m7/Results.jpg) showed three places. The [exit receipt](../art/evidence/online/phone/m7/Settlement.jpg) returned zero. Payouts of 9,075,000 and the reserve of 1,925,000 accounted for all 11,000,000 units. All 16 accounts closed at zero. The [acceptance regression](../server/tools/chain/audit-run.test.mjs) rejects this run for D05 because no paid armor remained.

### Live exit estimate

The [previous prompt](../art/evidence/online/phone/warning/warn-before.png) still quoted 0.50 test USDC after a simulated break and tick. The [comparison](../art/evidence/online/phone/warning/dialogReview.png) shows three layouts at opening, after the break and after a new change at confirmation. The last change requires another tap. No leave request was sent with an unseen estimate. [Play Mode results and frame index](../art/evidence/online/phone/warning/play-mode.json) separate this UI test from the physical matches.

### Server restart on the Huawei

Room m8 paired [Ra](../art/evidence/online/phone/m8/Pick.jpg) with three easy bots on the local server. The phone paid a [2.00 ticket and 1.00 stake](../art/evidence/online/phone/m8/Review.jpg) in simulated units. A [0.50 estimate](../art/evidence/online/phone/m8/BeforeTick.jpg) became [0.55](../art/evidence/online/phone/m8/Updated.jpg) without reopening the dialog. The protected 1.00 stayed the same. Cancel returned to the [arena](../art/evidence/online/phone/m8/Playing.jpg).

[Phone video · 54.9 seconds](../art/evidence/online/phone/m8/restart.mp4) · [27 reviewed frames](../art/evidence/online/phone/m8/index.json) · [read-only probe](../server/tools/online/restart_probe.py). The silent video uses selected intervals from a continuous 149.8-second recording. It omits waiting and potential phone overlays. Use the saved times for duration.

| Check | Measured result |
| --- | --- |
| [SIGKILL](../art/evidence/online/phone/m8/stopped.json) | Combat at 124 seconds, step 3,729. Four checkpoints and 18 events were durable. |
| [Phone countdown](../art/evidence/online/phone/m8/BeyondMinute.jpg) | The local estimate reached zero during downtime. It cannot authorize a forfeit. |
| [Restored SQLite file](../art/evidence/online/phone/m8/restored.json) | The new process resumed at the same step and elapsed time after 74 seconds offline. The ordered event hash and all checkpoint counts matched. The connected seat got a fresh 60 seconds. |
| [Reconnected](../art/evidence/online/phone/m8/BackOnline.jpg) | The next [altar credit](../art/evidence/online/phone/m8/PlayingAgain.jpg) raised Ra’s provisional balance to 0.15. After the restart the server accepted 144 movement inputs, seven attacks, six abilities and one contract acceptance. |
| [Divine Alliance](../art/evidence/online/phone/m8/AllianceSplit.jpg) | Raijin and Inti locked equal shares. Event 36 paid each 400,000 units. Ra was outside the agreement. |
| [Final journal](../art/evidence/online/phone/m8/audit.json) | 401 seconds of play, 47 verified events, four collections, one distribution, one payout event, zero forfeits. Payouts of 7,749,998 and reserve of 1,250,002 sum to 9,000,000 units. All 15 accounts closed at zero. |
| [Second place](../art/evidence/online/phone/m8/Results.jpg) | [Settlement](../art/evidence/online/phone/m8/Settlement.jpg) credited 909,999 once. [Home](../art/evidence/online/phone/m8/Home.jpg) showed 10.249998 after starting at 12.339999 and paying 3.00. |

The host recorder rotated just as capture stopped. The empty follow-up segment closed the controller and dropped USB forwarding. The same game [rejoined again](../art/evidence/online/phone/m8/Resumed.jpg). The [final probe](../art/evidence/online/phone/m8/finished.json) checked the original 18 events again. The [recording change](decisions/2026-12-17-android-recording.md) removes this rotation and separates file failures from the connection. [22 controller tests](../client/Tools/test_android_video.py) passed across the Android test suite.

The [first sample](../art/evidence/online/phone/m8/initial-capture.json) covered 219.524 seconds at 59.35 presented FPS. The [second](../art/evidence/online/phone/m8/capture.json) covered 250.048 seconds at 59.41. Both had 16.70 ms p95 frame time and 28 °C battery readings. Peak PSS was 836,152 KiB. These windows include a reconnect screen and gaps. This simulated run earns no D06 credit.

### Remote Android settlement

The Huawei used the same signed player as m8. A new isolated simulated API on loopback 5299 served this run through the filtered Cloudflare player gateway. Its m1 belongs to a separate database. The controller checked for **no USB port mapping**. [Connection and server actions](../art/evidence/online/phone/gateway/route.json) show two logins, the payment path and a single exit. The fight recorded 60 input commands, one basic attack and one ability. The connector and temporary API closed after settlement. The phone returned to the [local address](../art/evidence/online/phone/gateway/RestoreField.jpg). No radio changes, Phantom, tokens or MagicBlock were involved. D04 still requires its own anchored match and an actual network interruption.

[Selected phone video](../art/evidence/online/phone/gateway/gateway.mp4) · [38 reviewed frames](../art/evidence/online/phone/gateway/index.json) · [device sample](../art/evidence/online/phone/gateway/capture.json) · [independent audit](../art/evidence/online/phone/gateway/audit.json)

- [Tutorial](../art/evidence/online/phone/gateway/Begin.jpg), [faucet](../art/evidence/online/phone/gateway/SimulatedCredit.jpg), [draft](../art/evidence/online/phone/gateway/Draft.jpg) and [entry](../art/evidence/online/phone/gateway/Join.jpg) ran against the fresh profile. The controller recorded one continuous segment of 4,970 frames without a rotation failure. The silent 75.63 s excerpt omits waiting and potential phone overlays. The 165.29 s sample includes menus and two gaps. It averaged 59.56 presented FPS with 16.70 ms p95, 795,280 KiB peak PSS and 30 °C battery readings.
- The [exit prompt](../art/evidence/online/phone/gateway/Before.jpg) rose from 0.50 to [0.55](../art/evidence/online/phone/gateway/Changed.jpg). In the [last frames](../art/evidence/online/phone/gateway/exit-frames.jpg) another tick raised it to 0.60 before dismissal. The [receipt](../art/evidence/online/phone/gateway/Exit.jpg) matched. Each other seat received 200,000 base units. The timing exposed a risk if confirmation arrives after another credit.
- Ra [signed in again](../art/evidence/online/phone/gateway/Reauthenticated.jpg) after a full app restart. The [pending receipt](../art/evidence/online/phone/gateway/PendingCredit.jpg) kept the intact stake. [Results](../art/evidence/online/phone/gateway/Results.jpg) led to [one settlement](../art/evidence/online/phone/gateway/Settlement.jpg) and [18.00 remaining](../art/evidence/online/phone/gateway/Home.jpg) from 20.00 less the 3.00 entry plus 1.00 returned. After 375 seconds, 62 unique event digests matched. Payouts of 7,649,998 and the reserve of 1,350,002 closed all 17 accounts at zero.

### Reviewed exit on Android

The Huawei ran the [exit review build](../art/evidence/online/phone/review/build.json) with three easy bots. Room m9 used the local bank. [Before entry](../art/evidence/online/phone/m9/Previous.jpg) Ra had 10.249998 simulated test USDC. Ra and Raijin each staked 1.00 in addition to four 2.00 tickets. The [stake log and HTTP outcomes](../art/evidence/online/phone/m9/review.json) agree with the [73-event replay](../art/evidence/online/phone/m9/audit.json).

| Review | What happened |
| --- | --- |
| [0.60](../art/evidence/online/phone/m9/Before.jpg) | A one-use [USB delay](decisions/2026-12-17-online-exit-review.md) held the submitted exit for 8,005 ms. An altar tick landed during the wait. The server rejected the outdated amount with HTTP 409. |
| [0.65](../art/evidence/online/phone/m9/Fresh.jpg) | The next confirmation crossed a fourth tick and returned a second 409. Neither rejection produced a departure. |
| [0.70](../art/evidence/online/phone/m9/Exit.jpg) | One HTTP 200, one departure and [one forfeit](../art/evidence/online/phone/m9/Confirmed.jpg). Four ticks contributed 200,000 units and excess armor contributed 500,000. The other players received 233,334, 233,333 and 233,333 units. |
| [Settlement](../art/evidence/online/phone/m9/Settlement.jpg) | The [activity log](../art/evidence/online/phone/m9/Activity.jpg) shows one 1.00 return. The balance rose from [7.249998 pending](../art/evidence/online/phone/m9/Pending.jpg) to [8.249998](../art/evidence/online/phone/m9/Home.jpg). The ticket stayed spent. |

The room ended after 553 s. The four payouts totaled 8,199,998 units. The closing reserve of 1,800,002 accounted for the rest of the 10,000,000 pot. All 17 accounts closed at zero. The [46.97 s silent phone recording](../art/evidence/online/phone/m9/review.mp4) covers the exit. The [21 stills](../art/evidence/online/phone/m9/index.json) also include entry and settlement. [Device sampling](../art/evidence/online/phone/m9/capture.json) covered 165.738 s through exit with two gaps. Mean presentation was 59.29 FPS with 16.70 ms p95, 835,679 KiB peak PSS and 29 °C battery readings. The receipt correctly said **Not anchored**. This rehearsal does not count toward D05.

## Android virtual rehearsal

The [virtual device](../art/evidence/online/android-emulator/capture.json) ran the same signed ARM64 APK recorded in the [rehearsal manifest](../art/evidence/online/trio/builds.json). The isolated AOSP API 36 image ran on the Mac. ADB identified the image as an emulator. The Huawei exposed USB interfaces 255/255/0 and 8/6/80, with no debugging interface at 23:43 UTC. No phone account was opened. No Android wallet, phone performance or physical acceptance slot is claimed.

The first connection timed out. The cause is unknown. A later attempt reached [online sign-in](../art/evidence/online/android-emulator/Account.jpg). The emulator showed the [intro](../art/evidence/online/android-emulator/Intro.jpg), [map lesson](../art/evidence/online/android-emulator/Lesson-06.jpg), [river question](../art/evidence/online/android-emulator/Lesson-07.jpg), [altar statement](../art/evidence/online/android-emulator/Receipt.jpg), [lesson 37](../art/evidence/online/android-emulator/TrainingDone.jpg) and [Home](../art/evidence/online/android-emulator/Home.jpg). During a subsequent Mac export Unity shut down the ADB server. The [wallet went offline](../art/evidence/online/android-emulator/Wallet.jpg), the reverse table was empty and the guest reported connection refused. Restoring just the game mapping returned HTTP 200 and [restored the session](../art/evidence/online/trio/Funded-Android.jpg).

| Virtual sample | Presentation intervals | Mean FPS | P95 frame time | Peak PSS |
| --- | ---: | ---: | ---: | ---: |
| [Tutorial](../art/evidence/online/android-emulator/altar-telemetry.json) | 514 | 60.00 | 17.44 ms | 572,408 KiB |
| [Preparation](../art/evidence/online/trio/PreparationMetrics.json) | 519 | 59.88 | 20.57 ms | 525,980 KiB |
| [Combat](../art/evidence/online/trio/CombatMetrics.json) | 510 | 59.77 | 19.36 ms | 527,131 KiB |

The [sampler](../client/Tools/android_metrics.py) merges overlapping SurfaceFlinger windows and excludes missing fences. Each sample covers about 8.5 seconds. The 25 °C battery reading is synthetic. A separate [capture check](../art/evidence/online/android-emulator/controller-sample.jpg) returned a 22-second H.264 recording after settlement. It exercised the relay for four seconds without an active match. See the [guard tests](../art/evidence/online/android-emulator/guard-tests.txt) and [device protocol](decisions/2026-12-17-online-device-qa.md).

## Three Unity clients in one room

Room `m3` ran for 400 seconds on the normal server clock. Three clients on one Mac joined the simulated queue within 95 ms. Each moved, used abilities and attacked. The [Mac fixture](../client/Tools/stage_peer.py) supplies test inputs in a [disposable project](../art/evidence/online/trio/fixture.json). The fourth seat was a normal Athena bot. No operator picked the result.

| Seat | Draft and play | Payout in simulated base units |
| --- | --- | ---: |
| Android emulator · Inti | [Draft](../art/evidence/online/trio/Draft-Android.jpg) · [Combat](../art/evidence/online/trio/Combat-Android.jpg) · [Elimination](../art/evidence/online/trio/Held-Android.jpg) · [Watching Amaterasu](../art/evidence/online/trio/Spectator-Android.jpg) | [550,000](../art/evidence/online/trio/Cleared-Android.jpg) |
| WebGL · Amaterasu | [Draft](../art/evidence/online/trio/Draft-Web.jpg) · [Combat](../art/evidence/online/trio/Combat-Web.jpg) · [Armor break](../art/evidence/online/trio/Duel-Web.jpg) | [1,209,999](../art/evidence/online/trio/Cleared-Web.jpg) |
| macOS · Ra | [Draft](../art/evidence/online/trio/NativeDraft.jpg) · [Match](../art/evidence/online/trio/NativeMatch.jpg) · [Sequence 40](../art/evidence/online/trio/peer.txt) | [830,000](../art/evidence/online/trio/NativeSettlement.jpg) |
| Bot · Athena | [Proposed equal shares](../art/evidence/online/trio/AllianceTerms-Web.jpg) · [Agreement](../art/evidence/online/trio/Agreed-Web.jpg) · [Inca altar](../art/evidence/online/trio/CrossRoad-Web.jpg) | [4,409,997](../art/evidence/online/trio/audit.json) |

Inti kept seven ticks after elimination. Amaterasu earned one tick and half of Divine Alliance. Sequence 35 paid 400,000 to each partner. [Android](../art/evidence/online/trio/Paid-Android.jpg) and [WebGL](../art/evidence/online/trio/Paid-Web.jpg) returned to balances of 18.55 and 18.119999. [Every receipt](../art/evidence/online/trio/audit.json) matched the server. The first audit counted only earnings, omitting 1,500,000 in intact armor purchased by Athena. The [corrected audit](../server/tools/online/check_local.py) checks earnings, unbroken armor and protected returns. The server already included all three. The `m2` report remained byte-identical.

One settlement paid 6,999,996 and reserved 1,000,004 from an 8,000,000 pot. All 40 IDs were unique, all 40 digests matched and all 15 accounts closed at zero. All three screens said **not anchored**. The [WebGL history](../art/evidence/online/trio/HistoryThree-Web.jpg) lacked times and the older champion on reload. These are diagnostics from a simulated rehearsal outside the 20 acceptance slots.

## History and receipt recovery

The [history regression](decisions/2026-12-17-online-history.md) failed in the first four focused tests. After the fix, [235 .NET tests](../art/evidence/online/history/server.txt) and [101 Unity tests](../art/evidence/online/history/edit-mode.jsonl) passed. [Migration tests](../server/tests/Divine.Tests/HistoryClockTests.cs) check duplicate handling, re-opening and digest stability. The [socket test](../server/tests/Divine.Tests/Api/ApiRealtimeTests.cs) compares the timestamp with the HTTP ledger. A cancelled room has zero placement after recovery.

The local API applied migration 6 to a backed-up schema 5 database. The [comparison](../art/evidence/online/history/migration.json) matched all original columns in 149 event rows, 149 witnesses, 45 balances, 12 seats, 24 custody operations, three snapshots and three results. Both prior replay reports remained identical. The migration keeps old transaction times unknown. These checks cover server persistence and Unity data handling. The release APK matched the on-device SHA-256 after an in-place upgrade. The Huawei retained its original mock profile, balance and cancelled entry. Online replay is a separate check.

### Cancellation after a provisional result

Four signed clients exercised the [Release API](../server/tools/chain/review-lab.mjs) against two isolated VMs and a manual clock. The [record](../art/evidence/online/maintenance/operator-review.json) contains two holds for the same mismatched checkpoint at event 9. An operator release forced verification again. No settlement was sent during either hold. Once the checkpoint could be verified, the operator requested a cancellation.

| Four-seat result | First player | Each other player |
| --- | ---: | ---: |
| Provisional payout in test USDC | 2.80 | 1.80 |
| Full ticket and stake refund in test USDC | 3.00 | 2.00 |

The worker reconciled 27 events, 31 checkpoints and one settlement despite a lost response. The four histories and transfer IDs matched the queue. All 9,000,000 base units were returned. Reserve, residual balance, placements, career earnings, profile wins and pantheon wins were zero. This exercise used temporary local signing authority. It provides no Devnet transaction or acceptance credit.

[Four initial Unity checks](../art/evidence/online/phone/refund/before.json) failed on the former receipt logic. [A fifth](../art/evidence/online/phone/refund/career-before.json) reproduced provisional earnings in the profile. All [13 focused cases](../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/SettlementRefreshTests.cs) passed in the full Editor run. The tests exercise receipt handling independently of the server rehearsal. A funded phone run still depends on a fresh Phantom installation and Devnet funding.

## Program verification

[Seven host tests and LiteSVM](../art/evidence/online/ledger-program.txt) passed against the [Anchor program](../programs/README.md). The in-memory test executes the SBF binary and SPL token transfers. A negative regression reproduced a one-unit seat swap in a cancellation. The fixed program refunds unequal seats exactly, rejects a retained reserve and leaves the unpaid seat untouched. Duplicate payment and settlement attempts fail. A wrong fourth destination rolls back the other transfers. Simulated attestation leaves all test token balances unchanged. Rust and JavaScript agree on both mode-specific journal hashes. The test supplies signer flags, a stand-in for the Magic executable check and a returned-journal fixture. It does not execute a real MagicBlock commit.

At finalized Devnet slot 534294553 on December 18 at 04:05 UTC the treasury held 20 test USDC and zero lamports. The first 408,056-byte SBF build needed over 1.05 Devnet SOL for program data alone. The fee-reclaim change brought the binary to 410,576 bytes. The next rent query returned 1,057,678,675 lamports for 410,621 bytes of program data with no extra allocation. The prior exact-refund build was 410,880 bytes. Devnet reported 1,058,461,475 lamports for a 410,925-byte program data account and 2,116,477,475 for twice the code capacity. The [current target](decisions/2026-12-17-online-sbpf-v3.md) is the 386,336-byte SBPFv3 build. Its program data requires 995,260,675 lamports at the observed quote. Recalculate before deployment. No deployment, funded seats or live ER receipts yet.

### Recorded ledgers in LiteSVM

The [SBF regression](../server/tools/chain/journals.test.mjs) replays A01–A08, phone rooms m6, m7 and m9, and the remote phone room. Each mode processed 619 events in 161 batches. [Per-case results](../art/evidence/online/maintenance/journals.json) record transaction sizes, compute units and each player’s transfers. The largest transaction measured 671 bytes and the most expensive settlement used 48,762 compute units. Compared with the prior build, all 24 runs retained the same roots, event counts, transaction sizes and wallet amounts.

Simulated rooms moved no tokens. In the synthetic funded cases, m6 and m9 returned 1,000,000 units each to the departing player and m7 returned zero. Every pot closed. The program rejected 48 duplicate payments, 322 repeated event batches, 24 incorrect roots and 48 premature or repeated settlements with the expected Anchor errors. This test disables signature checks, uses synthetic accounts and supplies the delegation and return flags. It exercises the ledger binary and SPL transfers locally. It provides no proof of network execution or additional acceptance matches.

### Delegation replay

The [public delegation program](../art/evidence/online/maintenance/delegation-program.json) matched byte-for-byte at finalized slots 534279871 and 534282883. The [local replay](../server/tools/chain/delegation-replay.mjs) runs that code and the release binary in LiteSVM. A separate VM receives the signed journal's CPI request and checks its schedule type, fee vault, account order, sequence, root, index and seal. It uses a [test receiver](../programs/fixtures/checkpoint-probe/src/lib.rs) in place of MagicBlock's native scheduler. The validator role and wallets are fixtures. Transactions have signature checks disabled.

The [Huawei m9 log](../art/evidence/online/phone/m9/checkpoints.json) supplied 73 events, 18 intervals of 30 seconds and one terminal return. [Both modes](../art/evidence/online/maintenance/delegation.json) exercised 17 combined commits and two separate prepare and finalize pairs. The public delegation program returned the sealed state through the game's callback. The simulated attestation moved zero tokens. The synthetic funded run reconciled 10,000,000 units with zero residual. Each run rejected a bad delegation record, a second delegation, a skipped checkpoint, the wrong vault and two invalid settlement attempts. The failed delegation also rolled back its fee transfer.

A new regression exposed a short full-state instruction accepted when the SDK supplied a signature. The [receipt reader](../server/tools/chain/commit-proof.mjs) now checks the encoded layout even on that path. [All 22 JavaScript checks and two funding checks](../art/evidence/online/maintenance/sbf-tests.txt) passed. These offline results do not establish live fees, scheduling or any of the required anchored matches.

The same [replay report](../art/evidence/online/maintenance/delegation.json) includes a separate stress case. Stretching the last prefix to 32 intervals and one terminal return models the 16-minute upper bound. Using [the published live fee](https://docs.magicblock.gg/pages/ephemeral-rollups-ers/introduction/fees-and-commit-economics) of 1,000,000 lamports per commit from number 26, the fixture deducted 8,000,000 from the 12,000,000-lamport allowance. Both modes returned the remaining 4,000,000 above rent at closure. Their payout vectors were unchanged. This is a fee model. Actual validator charges remain unmeasured.

## Verified worker

The [simulated receipt guard](decisions/2026-12-17-online-attestation.md) caught a changed deposit, an unexpected token payout, a reserve, an incomplete seat vector and a reserve before closure. None received a confirmed ledger link until the original proof was restored and reviewed. All [279 server tests](../art/evidence/online/maintenance/attest.txt) passed using test adapters. The private server restarted with the same schema, four-seat rules, 15 s ticks and 120 s preparation. All nine local rooms had settled. Every ledger account was zero and no custody operation repeated.

The [schema 5 checks](../art/evidence/online/settlement-tests.txt) passed on the release branch. The [worker tests](../server/tests/Divine.Tests/Chain/ProofTests.cs) exercise short outage recovery, holding at exactly 900 seconds, release with fresh verification, event corruption, a lost response after settlement, simulation isolation, operator cancellation and recovery of a late ticket. [Wire tests](../server/tests/Divine.Tests/Chain/WireTests.cs) check the SBF vectors and bind the player's signature to one quote. The [server test double](../server/tests/Divine.Tests/Chain/MemoryRollup.cs) cannot transfer tokens. The live adapter's read-only preflight returned `PROGRAM_UNAVAILABLE`, as expected before deployment.

The server offers simulated matches with `Ledger=local` by default. A judge deployment uses `Ledger=magicblock` for both modes. `Wallet=solana` adds the funded queue and refuses the local-only setting. Review [the account model](../programs/README.md), [operator holds](10-reconnection-and-failures.md#settlement-delays) and [versioned schema](20-database.md#versioned-migrations-and-recovery) before enabling it.

### Receipt conflicts

Two [worker cases](../server/tests/Divine.Tests/Chain/ReceiptConflictTests.cs) reproduced a signature already recorded against another job. The database preserved the original receipt, but the worker scheduled a retry. The [fix](decisions/2026-12-17-online-worker-conflicts.md) holds the room immediately and alerts the operator. Both tests checked zero sends before release and one settlement after successful verification. A third test shows that an unresolved payment mismatch stops the room again on operator review. The [Debug and Release checks](../art/evidence/online/maintenance/worker-conflicts.txt) each passed all 282 tests.

### Validator availability

An HTTP 429 returned `WRONG_VALIDATOR` in the original bridge. The [offline test](../server/tools/chain/validator-gate.test.mjs) now distinguishes eight unavailable replies, two retry instructions and four contradictory identity responses. It also checks rejection of an unexpected validator after the cache expires. An [identity-only call](../art/evidence/online/maintenance/validator.json) matched the pinned Devnet genesis and MagicBlock validator at 04:12 UTC. It submitted no transaction. Program installation, real delegation and payouts remain unverified.

### Missing transaction status

[Reconciliation checks](../art/evidence/online/receipt-checks.txt) cover all 230 server tests and the JavaScript byte fixtures. Before the fix, 20 of 21 new [failure tests](../server/tests/Divine.Tests/Chain/ReconciliationTests.cs) failed. The worker now checks each stored operation against verified snapshots and independent attempt data. Changed checkpoints, seats or payment instructions trigger a hold. A stalled signature reaches the same 15-minute escalation limit, even after restart. Release starts a new verification window.

The [program identity check](../server/tools/chain/program-identity.mjs) compares the loader, authority and reviewed compiled bytes. The [receipt reader](../server/tools/chain/evidence.mjs) checks canonical signed instructions and SPL amounts per account. The [commit reader](../server/tools/chain/commit-proof.mjs) verifies base state, index and the validator transaction. Recovery without ER history requires an exact full-state receipt. Opaque commits still need the SDK signature. An unavailable receipt delays payment. An inconsistent one holds the room. These are offline validation results, with live rehearsal pending.

The isolated billing harness and the [read-only phone audit](../server/tools/chain/audit-phone.mjs) share [one verifier](decisions/2026-12-17-online-evidence.md). It checks the four actual ticket amounts including stakes, replays event digests, validates each checkpoint and payout, and requires zero token movement on a simulated attestation. The [offline results](../art/evidence/online/receipt-audit.txt) cover eight captured local ledgers, 88 altered ledgers, 49 invalid proof variants and 18 inconsistent database projections. All three unanchored rehearsal rooms were rejected as proof. No Devnet verification is implied by these fixtures.

## Admission and test wallets

[Confirmation retry checks](decisions/2026-12-17-online-payment-retries.md) reproduced three false positives. A malformed pending confirmation returned 202, another seat's transaction returned 200 after collection, and the decoder accepted contradictory signatures. These were response errors. The original job stayed intact. [274 Release tests](../art/evidence/online/maintenance/payment-retries.txt) now pass, including checks after signed bytes are discarded.

The [signed HTTP tests](../server/tests/Divine.Tests/Api/SignedSeatTests.cs) used four disposable Ed25519 identities. Each signed a login challenge. The API rejected signatures from the wrong seat and accepted retries of both supported confirmation formats. The tests covered one completed room and one funding timeout with two paid seats. After a lost settlement response the SQLite queue showed one payment per recipient. Receipts came from a [test adapter](../server/tests/Divine.Tests/Chain/MemoryRollup.cs) with no RPC. These results do not count as Devnet matches.

A 1.00 stake without explicit slot prices initially joined the queue and then failed at payment. Both modes now [validate the split before seating](decisions/2026-12-17-online-queue-pricing.md). The [273 server tests](../art/evidence/online/maintenance/signed-http.txt) passed and the API and MatchLab compiled without warnings.

[232 server tests](../art/evidence/online/reserve-tests.txt) passed after the [reserve check](decisions/2026-12-17-online-reserve.md). The [tests](../server/tests/Divine.Tests/Chain/TreasuryTests.cs) cover four human identities, insufficient SOL or test USDC, a held deposit, subsequent rooms, stale observations and a failed refresh. The prior check ran only during bot selection.

The test-only browser profile completed Phantom onboarding after explicit acceptance of its terms on December 17. The [network control](../art/evidence/online/web/Devnet.png) shows Solana Devnet selected. External traffic was blocked during setup. The only imported identity was the project test address `12gbygii2vGBZwMccJSA7mQaj1YL4keGNHNMqB4FtY3H`. The user’s browser profile was never opened. No wallet signature, payment or payout was requested during setup.

At 04:50 UTC on December 18, finalized Devnet slot 534305956 had a treasury balance of 20,000,000 test USDC units, zero lamports and no deployed program. The only receipt was the Circle funding below.

## Phone wallet protocol

The [SDK comparison](../art/evidence/online/iphone/callback-before.json) showed that `onPhantomConnected` did not reach the original `onconnected` handler. The app and callback also had different origins. The [revised iPhone flow](decisions/2026-12-17-online-ios-returns.md) keeps both on the registered game scheme and uses the SDK's encrypted v1 messages.

[Seven iPhone return tests](../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/PhantomReturnTests.cs) exercised the connection, an encrypted message, the signed test deposit, stale callbacks, logout, rejection and corrupted data. The [Android wrapper test](../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/WalletSerializationTests.cs) passed the same 457 bytes through both SDK signing layers and verified the preserved treasury signature. Both used an expired fixture and an intercepted local call. [Unity results](../art/evidence/online/phone/refund/edit-mode.json) cover these tests. No installed wallet app, approval prompt, network request or payment was involved.

## Phantom browser sign-in

On December 17, 2026 at 22:59 UTC, a separate localhost instance served the unmodified WebGL player. The private API exposed both modes. Its sender path was disabled. The browser allowed read-only Devnet RPC queries and the local sign-in flow. The test checked the [notice](../art/evidence/online/web/PhantomNotice.jpg), the [connection screen](../art/evidence/online/web/PhantomConnecting.jpg), the Devnet genesis hash and [extension selection](../art/evidence/online/web/Devnet.png).

| Approval | Scope | Evidence |
| --- | --- | --- |
| `web-auth-001/connect` | Connect the dedicated test identity to the player at `http://127.0.0.1:8175`. View account information. | The provider returned the [expected public key](../art/evidence/online/web/web-auth-001.json). Connection has no transaction signature. |
| `web-auth-001/message` | Sign the exact unexpired Divine Eclipse challenge marked Solana Devnet only. The wallet's simulation service was offline. The request contained only the authentication message. | [Verification report](../art/evidence/online/web/web-auth-001.json) includes the SHA-256 of the encoded signature. Message signing has no transaction signature or explorer entry. |

The API consumed the challenge and returned HTTP 200 for verification and `/me`. Unity reached [profile setup](../art/evidence/online/web/PhantomProfile.jpg). The private database contained one matching Solana session, no open challenge and zero rooms, payment records, jobs or transfers. A nickname hint on the [earlier sign-in view](../art/evidence/online/web/PhantomLogin.jpg) prompted a text correction. The two temporary gateways, tunnel and isolated sign-in API were closed. Mobile prompts, funded tickets, ER commitments and payouts remain unverified.

## Deployment checks

[The December 20 installation](devnet-evidence.md#deployment) is complete. The following preflight and loader notes predate funding. Do not redeploy the program to repeat the local demo.

The [read-only readiness check](../art/evidence/online/maintenance/readiness.json) queried Devnet rent for the reviewed SBF file. The preflight budget was 1,179,822,975 lamports including a 180,000,000-lamport reserve and an upper fee bound. The observed balance was zero. The [local loader run](../art/evidence/online/maintenance/loader.txt) completed 410 payload writes and two setup and installation transactions. It used synthetic balances and skipped signature verification in LiteSVM. The largest transaction was 1,164 bytes. No operation was sent to Devnet.

The reviewed SBPFv3 candidate has ID `deploy-98c91ad549b0f334`. The preflight issued no installation plan or signature. From `server/tools/chain/` run `python3 -B ops.py deployment check` for a read-only quote. The [deployment decision](decisions/2026-12-17-online-deployment.md) describes the installation steps. Keep `server/secrets/` private. The [exclusive maintenance lease](../server/tools/chain/ops.py) and server worker contend for the same file on this host. [Both directions](../art/evidence/online/maintenance/lease.txt) were tested. Only the approved deployment and fixed test cohorts have a sender. Never run the API sender and maintenance sender together.

A `plan` writes the operation IDs and purposes. Before `run`, review the plan and record it here. A `verify` reads prior evidence without submitting. The [sender tests](../art/evidence/online/maintenance/recovery.txt) cover lost replies, late signatures, expiry, changed responses and the wrong network. Preserve the entire private journal through any interruption. Check the chain and account state before recovering a signed operation. A stale or ambiguous operation needs investigation.

The [supply plan](../server/tools/chain/supply-plan.mjs) funds four server bots first. After a settled room it can move unused test USDC from the previous server-controlled cohort to fund the next. A09–A12 use four network identities. A13–A15 use four server bots. Only D01, D02 and D06 use Devnet phone tickets. D02 also includes the isolated browser wallet. Their top-ups pass through the first funded bot. Phantom wallets are never sources for rebalancing. D02 includes one test USDC of armor. The simulator never requests top-ups. [Budget tests](../art/evidence/online/maintenance/supply.txt) and [database guards](../art/evidence/online/maintenance/custody.txt) cover the reserve and unpaid rooms.

Use only private lab databases below `server/secrets/` and keep the initial API defaults empty. The guard also checks both default `divine.db` paths. It cannot see databases that were moved, deleted or hosted elsewhere. Reconcile those separately before allowing any new funding. Twenty test USDC can fund sequential groups if enough returns to the server. Stop if the next four tickets or fees would no longer be covered. Never assume the pending faucet request succeeded.

## Devnet operations

### December 20 release

The [test SOL transfer and deployment](devnet-evidence.md#deployment) supersede the earlier balance checks. The first buffer intent expired before any allocation. After receipt review the second intent succeeded. All 410 writes and the installation finalized. [The isolated browser](../art/evidence/online/blitz/phantom-devnet.png) used the approved identity on Devnet, with no auto-confirm. See [the two funded rooms](devnet-evidence.md#match-receipts) for the 55 events and both final transactions.

### Earlier operations

Check chain state before each retry. Only a confirmed signature proves transfer. No wallet seeds, login challenges or passwords belong here.

| Expected ID | Purpose | Status |
| --- | --- | --- |
| `fund-treasury-sol-001` | Request 2 Devnet SOL from the official Solana faucet for treasury fees. Address `C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9`. | CLI returned no signature. Rechecked at zero lamports. |
| `fund-treasury-usdc-001` | Request 20 test USDC from Circle for the same treasury after checking existing funds. | [Finalized in slot 534183695](https://explorer.solana.com/tx/2skx12hEvyT1waNr3HWYHHfqni4vCdSSwEdtUpgqqTZMM7mR2HAJfcCYgX3tmvH8xFdyP51HnDzzNKVSeqjNYnkK?cluster=devnet). Verified 20,000,000 units. |
| `fund-treasury-sol-002` | One smaller official CLI request for 1 test SOL after verifying zero balance and only the Circle receipt. | CLI failed without a signature. Chain still reports zero lamports. The release check below used the same payer. |
| `fund-treasury-sol-003` | Request 2 test SOL through the [Foundation faucet](https://faucet.solana.com/) for the same treasury. | Manual funding required at release close. The [public Devnet RPC](https://solana.com/developers/docs/references/clusters) has closed CLI airdrops. The faucet directs AI agents away from its form. The final release check is recorded below. |
| `fund-treasury-usdc-002` | Top up the same treasury from the [Circle test faucet](https://faucet.circle.com/) after the two-hour limit. Four bot and four client tickets, two Phantom tickets, one 1.00 stake and a four-seat reserve need 29.00 test USDC in total. | One request timed out at 23:06 UTC. Finalized history at 23:11 UTC still showed only the first receipt. No retry. |
| `fund-treasury-sol-004` | Release check for 2 Devnet SOL. The treasury is the deployment payer and authority. | No signature returned. Slot 534303499 showed zero lamports before the request. |
| `fund-treasury-sol-005` | Release check for 1 Devnet SOL. The treasury is the deployment payer and authority. | No signature returned. The retry followed a second balance and receipt check at slot 534303589. Solana documents [closed CLI airdrops](https://solana.com/developers/docs/references/clusters). |
