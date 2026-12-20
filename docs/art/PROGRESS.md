# Art production log

## Online multiplayer · 2026-12-17

Local branch `release/online-multiplayer` from `42474a78`. Baseline → visual pass → simulated server → Devnet Android → web, desktop and iPhone → verification. Keep all personal wallets and browser profiles out of scope. Use one transaction sender and one device controller. Never push or merge into main.

- Confirmed latest main, branch and clean tracked baseline. Ignore existing Finder files. Existing .NET SDK 10.0.405 in the ignored journey cache. 168 baseline tests passed with NU1903 warnings. Unity macOS build succeeded. Evidence pending collation in `art/evidence/online/`.
- External operations for diagnosis include Git fetch, local SDK and CLI checks, USB inventory, Unity player and Editor builds, isolated localhost runs and the Unity 6000.7.0f1 Android and iOS modules. Android SDK license approval received. USB lists Huawei MNA-LX9. No iPhone listed. ADB pending.
- Planned external tools include pinned official SDK and package downloads, verified Devnet RPC reads, private signing setup, Android and isolated browser control and a temporary HTTPS/WSS play tunnel. Check each transaction plan and prior receipts before any send. Keep credential files untracked.
- Original Menu loopback passed with operator finish and 25 events. Two WebSocket clients moved, but a 62 s absence was accepted and a killed server lost the match. Baseline evidence in art/evidence/online/baseline/. Installed iOS and Android support. ADB pending authorization. Unity scan found no candidate keys in inspected text or Mac player. Dedicated server keys created only after checking the ignore rule. No transfers yet.
- Devnet funding plan fund-treasury-sol-001 and fund-treasury-usdc-001 in docs/22-diagnosis.md. Use the official endpoints and verify balances before signing or repeating anything.
- Recorded approved rules, mode separation, outage holds and restoration in docs/decisions/2026-12-17-online-*.md. See docs/references/sdk-versions.md and docs/22-diagnosis.md. Circle treasury funding finalized. No SOL received, no signing or bot transfers. ADB still lists no device.
- Testing revised integer settlement for tied placements, simultaneous eliminations and the last abandonment. Baseline reproducible from acaad0a2. New regression cases in server/tests/Divine.Tests/.
- Updating tutorial control timing and four spoken lessons. Reuse the cached offline narrator and verify normalized takes in art/evidence/ui/voice-training.json.
- Four revised clips regenerated, 37 speech takes verified from −18.5 to −17.86 LUFS in art/evidence/ui/voice-training.json. Reviewed c96913da’s atlas generation, positioning and Editor capture in art/evidence/online/visuals/map/.
- Plan fund-treasury-sol-002. Check genesis, balance and all recent treasury receipts, then request 1 test SOL using the official CLI only if the first request never landed. Record result in docs/22-diagnosis.md.
- Second CLI request fund-treasury-sol-002 returned no signature. Only one Circle receipt, zero SOL. No more funding attempts while blocked. Added rule tests for 450-step altar timing, alliance, Lost Relic and ties.
- 173 server tests passed, including world control and standings. Baseline ARM64 APK built. Scan uncompressed APK entries for recognizable private keys in art/evidence/online/baseline/android.txt. Verify the current USB connection before device testing.
- Added room-local time, per-seat connection leases, IGameEngine and transactional schema versions. Recovery integration and real process termination tests pending in server/tests/Divine.Tests/.
- Integrated SQLite room snapshots and normalized action replay, virtual timestamps and WebSocket lease cleanup. Verify server/src/Divine.Api/Recovery/ with a fresh database, process restarts and corruption tests.
- Replay-guard integration passed 173 tests. Launch two loopback clients and terminate only their disposable server, with one client disconnected before the crash. Evidence target art/evidence/online/process-restart.json.
- A real SIGKILL in preparation with one player already offline restored two WebSocket clients and six identical ledger events in art/evidence/online/process-restart.json. Start the real-time combat variant, with a private database and no remote services.
- Four focused expiry and recovery tests passed, including a disconnected player across a 600-second outage and cancellation at 601 seconds. Unity recompile e25b093243b44388bf7a07e7d777b35a passed with zero errors. docs/20-database.md records versions 1 and 2.
- 177 tests passed. Preparation and combat SIGKILL probes restored both test clients with one initially offline. See art/evidence/online/{process-restart,combat-restart}.json. Start an isolated simulated API at 127.0.0.1:5199 with random untracked operator credentials and schema v2.
- Reviewed and integrated Humanoid calibration and hand fixes. All 2,944 palm samples across 32 clips passed in Unity. Measurements in art/evidence/online/visuals/hands/after/measured.csv. Android remains unverified. Local simulated host 5199 has an intact schema v2 and matching ticket and class timings.
- Integrated both regenerated films. See docs/art/online-visuals.md, 37 lessons completed, 53 matched captions and 2,944 hand measurements. Android captures still pending.
- Separated signed Devnet identities from simulated aliases, rooms and collection. Bot stakes now respect the final human cap and a reserve check. Schema 3 and API regression under test.
- 177 pre-existing tests passed with mode separation. Added interleaved-room and signed challenge checks plus tests of bot stake probabilities and reserves. Restart now also clears stale movement input.
- 180 tests passed, Unity recompile 80475d7ea0d542668ba6fa9d36107139 passed, API running on schema 3 with integrity ok. See art/evidence/online/modes.txt. Device still missing.
- Found the server uses an empty square. Export walkability, elevation and sight blockers from Arena_MVP for server navigation in server/data/navigation.bin.gz. Do not save changes to the scene.
- First surface export stopped at compilation on the ambiguous CompressionLevel name. Explicitly use the .NET compression type and rerun the unsaved scene read.
- The layout guard caught a stale server export. 141 sites and 152 roads versus 143 sites and 153 roads in the scene, including a displaced Inca altar. Refresh only server layout and preserve approved match timings.
- Arena_MVP export succeeded. The 641 × 641 grid has 355,573 walkable cells, 85,460 elevated cells and two temporary closures. Run every primary spawn through the real server routes with both states of the passes.
- Collision checks passed but some smoothed paths clipped corners. Replace sampled route lines with traversal of every crossed cell, then check the same sweeps again.
- Route and collision tests passed for 4 spawns × 48 objectives × 2 closure states. Added server-side visibility filtering, six-tick aim history and a 10-second attribution boundary test. Check snapshots, client mirroring and the signed-in regression suite.
- 187 tests passed, including the exact 300- and 301-frame attribution boundary. Corrected socket casing so combat events match Unity DTOs. Verify Editor compile and protocol tests before committing.
- 187 regression tests and Unity compilation passed. Navigation, visibility and recovery evidence in art/evidence/online/navigation.txt. Refresh the local API and recheck USB.
- Bots now plan around visible threats and public objectives, use normal movement and ability orders and log decisions in migration 4. Run isolated, accelerated matches for all four roles at each difficulty. These fixtures do not count as Devnet matches.
- Three isolated all-bot fixtures completed with zero pot residue, real shop, altar and delivery events. Added missing §4 contract and secured-loot XP and a per-frame relic interruption test, then recheck all difficulties.
- 191 tests passed. All four roles fought in three complete simulated calibration matches, closing at exactly zero. Build a local telemetry replay in art/evidence/online/bots/ and review it using a separate temporary browser profile. Rechecked treasury at 20 test USDC and 0 SOL.
- Reviewed the three recordings through an isolated browser. All three show each class tactic and retreats. See art/evidence/online/bots/preview.png, runs.js and index.html. Start the service on migration 4.
- Preparing a loopback-only match harness outside the API build. It reuses HTTP, WebSocket, SQLite, objective rules and all 30 steps per match second. Start with an isolated network pilot before the acceptance suite.
- Loopback-only MatchLab compiled without warnings. Start the two-network-client pilot with two server bots, a disconnect, rejoin and automated settlement checks. Scope is isolated and simulated only.
- Verify pinned MagicBlock, Anchor and SPL package artifacts with official registries and inspect Devnet validator versions before coding the chain adapter. Reads only, no signatures.
- Pilot 1 settled all 52 entries with zero residue but clients tried accepting offers after elimination. Gate contract inputs on the current player view, then assert no rejections on a second two-client pilot in server/tools/online/. Android SDK tools installed, ADB 37.0.1 still sees no authorized device.
- Pin the Devnet program and bridge under programs/ and server/tools/chain/. Verify account layouts, PDA authorization, event sequence and terminal payout in host and SBF tests before attempting deployment. No on-chain writes during compilation.
- Pilot 2 passed with two clients and two bots. See art/evidence/online/two-client-pilot.json for the reconnect, account totals and 61 unique events. The acceptance harness now waits for the final WebSocket sequence on every seat.
- Added Devnet-only Anchor receipt, mode-bound journal, checkpoint and atomic payout source in programs/divine-ledger. Pin the US validator by identity. Native compilation and SBF verification pending, no deployment.
- Rust tests 6/6 and SBF compilation passed. Offline VM confirms atomic rollback on the last invalid destination and unchanged balances for simulated mode. Add independent digest comparison. RPC showed 1,051,189,675 lamports of minimum program-data rent and zero treasury SOL, 20 test USDC. Still no ADB peer.
- Local SBF validation passed with the 410,576-byte build. SHA-256, six host tests, both rolling roots and simulated-mode balance invariance are in art/evidence/online/ledger-program.txt. Live network deployment pending SOL.
- Wire the private Devnet-only sender. Exercise canonical instruction sizes, receipt ordering, signer and cluster guards and a read-only predeployment refusal under server/tools/chain/. No signing or sending during this check.
- Schema 5 adds immutable match keys, event witnesses, attempted signatures and proof holds. Verify exact binding of the player signature to the signed quote and one transfer ID per seat in server/tests/Divine.Tests/.
- Connect payout worker to verified per-room jobs. Abort an unsafe mode at startup. Add operator hold/release and verified refund controls. Keep all RPC work outside the combat lock, with one private Node sender. Verify under fakes before a live deployment.
- Add isolated payment recovery fixtures for the server’s verified job path. Three earlier auth tests selected incompatible mode settings. Run those against the in-memory rollup port. The production ledger guard stays enabled.
- All 200 tests passed through operator release and late receipt settlement. Add checksummed restart copies, independent paid-entry manifests and one-time witness migration for pre-release ledgers. Verify both corrupted-copy cases and Rust/JS/.NET digest vectors.
- 206 tests passed, including corrupted-copy recovery and matching hashes across three languages. Run the full combat process crash with two players, one already disconnected. Finish through settlement without operator control. Evidence target art/evidence/online/complete-restart.json.
- 206 tests passed, ledger schema version 5 integrity OK, Unity generation 6 clean. See art/evidence/online/settlement-tests.txt. The isolated crash-through-settlement run is in progress. No Devnet deployment or device connection yet.
- Start acceptance slots A01–A08 on the isolated local-ledger host at 10× logical speed, with one to four WebSocket players plus bots. Verify every final sequence, balance, payout, player history and ID before counting the runs. Keep receipts separate from Devnet and phone slots.
- All 8 local matches closed at zero but a separate forced restart stopped at step 3653. Both bot cache rewards overwrote entry slot arrays, producing BAD_LOADOUT. Preserve the independent entry manifest, isolate armor arrays, verify original deposits and repeat after repair.
- 207 tests passed. Reopen the failed database copy, then run a fresh two-client SIGKILL test on the repaired service. Re-run the local matrix with checks for preserved entry values after armor purchases, loot caches and breaks.
- 207 server tests and Unity generation 7 passed. Recovered the failed copy with both players and the original paid values. A01–A08 completed across three difficulties. All accounts closed at zero. See art/evidence/online/automated/ and docs/22-diagnosis.md. Two real-time settlement probes still running.
- Add a separate test executable for A09–A14. Exercise only the offline guards, captured ledger hashes and invalid launch paths while treasury SOL is unavailable. The API build must not expose the four-bot test mode.
- Lab compiled cleanly. Altered event values, duplicate IDs and unsafe invocations rejected. Checks in art/evidence/online/lab.md. A09–A14 remain unrun. ADB still shows no authorized phone. Integrate explicit queue mode and the program ticket in Unity next.
- Verified SDK serialization with an unsigned synthetic 457-byte deposit and the two adapter de-duplication passes. Replace the direct transfer in Chain/TicketPayment.cs with one signature for a pinned Devnet deposit. Verify the seat, match PDA, token accounts, amount, expiry and both signatures.
- Unity generation 8 compiled with the wallet boundary. A queue accepting only total stake could discard selected armor tiers. Preserve the three chosen prices through matchmaking, expose reconnect outcome and announce bot fill delay in config. Validate in OnlineLobbyTests.
- 209 server tests passed including exact queued prices and local proof metadata. Restarting the idle simulated API at 127.0.0.1:5199 with the tested binary. See server/tests/Divine.Tests/Api/OnlineLobbyTests.cs.
- Repaired database settled 50 events. Fresh two-client combat kill settled with 56 unique events, one payout and 15 zero accounts. See art/evidence/online/{recovered-armor,complete-restart}.json. Add live queue, tier selection, proofs, wallet stages and reconnect UI.
- Unity generation 9 compiled. Static localization audit passed. Update the earlier manual-finish Menu probe to use the player-facing online selector and automatic server completion. Run it in Play Mode against a disposable local database. Evidence target art/evidence/online/unity-network.txt.
- Menu → release API → automatic settlement passed. Reviewed eight game captures including the 16-character draft, armor tiers, HUD and unanchored result. Clarify that training always simulates a wallet. Regenerate the affected English cue with the cached local model, then refresh the tutorial capture.
- New training wallet take measured −18.06 LUFS. Check synthetic two-signature ticket, public link restrictions, MWA and detached sign-in formats and held payouts in Unity Edit Mode. The fixture uses disposable offline public data with a zero blockhash and 1970 expiry.
- All three new payment tests passed. One earlier training test allowed 900 frames for walking and completing two 450-frame altar intervals. Allow approach time and assert no credit at 449 frames, one at 450 and two at 900, with the partial interval preserved while off site.
- All 84 Unity menu tests passed, including ticket mutation, hold and altar boundaries. Saved screenshots and JSONL under art/evidence/online/menu/. Re-record the affected training session and captions from Menu with the offline actor and verify the final media.
- Refreshed training capture passed with 9,594 frames, 399.750 s and 37 lessons. Release client evidence in art/evidence/online/menu/ and art/evidence/online/unity-network.txt. ADB still sees no device. Schema 5 passed SQLite integrity and the simulated API advertises 120 s preparation and 15 s altar intervals. Prepare restricted loopback Android networking and a fresh release APK.
- Restrict HTTP/WS to loopback in the player and the Android manifest. Route MWA to app.phantom, add the iOS callback and detect silent WebSocket loss. Validate in Edit Mode, then build an isolated copy. Source in Assets/Editor/Journey/{AndroidNetwork,JourneyBuild}.cs and Assets/Scripts/Net/.
- All 96 Unity Edit Mode tests passed including 12 server origin checks. Building ARM64 Android from a byte-compared copy, then inspect the packaged network policy, permissions and key scan. See art/evidence/online/menu/transport-tests.jsonl.
- Unity CLI waited in macOS credential access before launching an Editor for the APK. No build log or player was created. Stop only that stalled invocation. Use the installed, licensed Editor in batch mode for the same build method and recheck the copy.
- Both build inputs matched across 4,213 files. Android batch build active from the isolated copy. Verify reconnect over the revised native transport with a disposable simulated host. Solana now documents the public RPC airdrop as closed, so no CLI retries. The approved web faucet requires a person. Await fund-treasury-sol-003 for two test SOL. Still zero lamports, one Circle receipt and no executable on chain.
- Post-transport Menu run passed, 2.25 m of authoritative movement and one 5.80 simulated credit. Android IL2CPP compilation in progress. No device on ADB or iPhone on USB. Record SDK sources and the closed public CLI airdrop in docs/22-diagnosis.md. Prepare the browser-only adapter in isolation while device verification is blocked.
- Android ARM64 IL2CPP APK passed build, manifest, policy, v2 signature and plaintext checks. Evidence in art/evidence/online/android/. Unity reported eight warnings and no build errors. No phone installation or account interaction yet.
- Staged browser support for the official injected Phantom provider. Verify the pinned browser serializer with an expired synthetic deposit, rejection, duplicate prompts, account changes and detached challenge callbacks. This is independent of extension approval or funding.
- The Android advertises mass-storage and vendor USB interfaces only. Six browser adapter checks passed using web3.js 1.99.0, covering cancellation, account changes and exact two-signature serialization. Evidence in art/evidence/online/web/browser-signatures.txt. The Web player uses its own HTTPS origin or loopback for the gateway. Build it in a separate copy.
- Added the player HTTP and WebSocket gateway with a strict route list. Run its private policy checks and one clock-accelerated simulated network regression through the relay before exposing anything. Evidence target art/evidence/online/web/. No external endpoint is active.
- Prepare a clean, isolated persistent browser profile for this release. Request the official Phantom Chrome Web Store package via Google's update service. Verify its CRX3 publisher and hash before loading it. No normal profile, cookies, pre-existing extension or wallet will be opened. No test wallet signatures authorized until Devnet is checked.
- Verified Chrome Web Store CRX3 signatures for Phantom 26.48.0. The new isolated Chrome for Testing profile shows only onboarding and the Solana import form. Prepare one dedicated browser test key and generated password under ignored server/secrets with 0600 permissions. No sign-in or token transaction.
- Gateway match completed with 46 unique ledger entries and zero residue. WebGL release at Brotli compression. Fresh browser Phantom onboarding reached the explicit terms checkbox. No acceptance, sign-in, transaction or existing wallet access. Await the user's decision. Build desktop simulated play next from a separate copy.
- WebGL compiled with zero errors. Check the signed extension package separately from the browser bridge. Audit decompressed Brotli output, verify the build report against wasm, and allow only the required Unity services configuration under StreamingAssets. Build evidence target art/evidence/online/web/.
- Web build succeeded with 44 warnings. All 105 imported project assets matched the import log and the wasm digest matches. The first scan counted only uncompressed files despite checking all streams. Correct the counter and compare it to the 11 packaged files.
- All 11 Web build files passed plaintext inspection after decompression. Launch only the restricted player gateway at 127.0.0.1:8174 for local checks. A public hostname can be enabled only after a specific temporary Cloudflare host is supplied. The backing service remains simulated at schema 5.
- Local API and all 11 Web files verified. Authorize a temporary Cloudflare Quick Tunnel only to the gateway on 127.0.0.1:8174. It denies public traffic until the explicit hostname is bound. Keep operator, storage, test controls and all wallet keys private. Roll back by ending this connector and clearing its hostname.
- macOS native build passed with four warnings, matching all 4,219 Web input digests. No key candidates in 248 app files or the 11 decompressed Web files. Temporary connector registered. Activate only the assigned host, check remote policy and verify the player HTTPS endpoint before the WebSocket smoke test.
- Cloudflare HTTPS player and config returned 200, operator and lab routes 404. WSS rejected an invalid Resume. Run one extra simulated match over HTTPS/WSS against a loopback peer, disconnect, resume and reconcile. See server/tools/online/edge-check.mjs.
- Verified WebGL release intro, title, server selection and simulated queue in a clean Chrome for Testing profile with the injected provider detected. See art/evidence/online/web/. The extension remains at onboarding. No approvals. The hosted rehearsal completed a WSS rejoin. Check receipt consistency on finish.
- Ten browser and gateway checks passed. Online simulated sign-in opened Profile and Training in the WebGL release. Server schema 5 remains unchanged. ADB has no authorized devices. Next harden proof recovery and atomic refunds before any Devnet deployment.
- Audit found a balanced but misdirected cancellation could pass the program. Add a regression with uneven stakes, two paying seats exchanging one base unit and a one-unit reserve before hardening the program. See docs/decisions/2026-12-17-online-reconciliation.md.
- The new Rust test failed on the one-unit seat swap. Require exact per-seat refunds with no reserve. Rebuild the pinned program and replay with synthetic SPL accounts, including a missing seat and duplicate refund.
- Seven Rust tests and both LiteSVM modes passed. A partially funded room returned each deposit exactly once. The 410,880-byte binary needs 1,058,461,475 lamports for program data at exact size. Treasury has zero lamports and 20 test USDC. No new transaction. Evidence in art/evidence/online/ledger-program.txt.
- Browser cleared the region quiz and first attacks. Add focused server regressions for checkpoint omissions, lost confirmation status, invalid returned indices, stale or changed payment jobs and mismatched transfer rows. No chain broadcasts.
- Public WSS resumed and settled with 5,907 snapshots, 54 unique events and zero residue, art/evidence/online/web/https-wss.json. Of 21 new adverse cases, 20 initially failed. Compare attempts and ordered journal evidence with immutable snapshot metadata before touching the queue, then run the focused tests.
- All 41 focused .NET tests passed after the server guard changes. Validate the actual JavaScript loader identity, journal receipts and wallet deltas with byte fixtures against the exact rebuilt binary. No network submission.
- An artificial wallet used random hash bytes, which are not always valid SPL owners. Generate deterministic in-memory public keys for that test. Leave token owner checks intact and repeat all bridge assertions.
- All 230 server tests and four Node receipt tests passed. The packaged WebGL player finished all 37 lessons. Check for open rooms before restarting our simulated-only listener on 5199 and verifying the same profile. No tokens or signed requests in this run.
- WebGL 37/37 training exit and profile survived the server restart. Current service and gateway report a 2,000,000 ticket, 120 s preparation, 15 s altar and simulated mode. SQLite v5 quick_check ok. 230 server tests, four JavaScript checks, wire checks and eight captured journals passed. See art/evidence/online/receipt-checks.txt and art/evidence/online/web/.
- Stage a separate QA-only macOS player in a disposable peer-copy, using its own product ID and development profile. Script normal online joins with a zero-stake simulated seat only. The instrumented peer acknowledges training at the gate. The WebGL player performed all 37 steps. No distribution player or camera control is changed.
- Standalone peer build 8469f4b5 succeeded with zero errors. Launch the isolated macOS QA player for a simulated-only four-seat rehearsal alongside the WebGL player. The Mac fixture marks training completed through the test profile. The web player completed the tutorial through the UI. Evidence target `art/evidence/online/crossplay/`.
- m2 joined from the WebGL UI (Inti) and standalone Mac peer (Amaterasu) with two simulated bots. Each client paid 2,000,000 simulated units and moved. First-pass guard under test for four human seats, held custody, expired reads and the next-match reserve. See `server/tests/Divine.Tests/Chain/TreasuryTests.cs`.
- All 232 server tests passed in the reserve batch. MatchLab built without warnings. m2 first browser altar credit observed at ledger sequence 13. The user approved Phantom terms for dedicated installations. Resume the isolated profile's fresh import of the project test key with external traffic blocked, then check Testnet Mode. No transaction is authorized by onboarding. See `docs/22-diagnosis.md`.
- Fresh Phantom test profile is in Solana Devnet mode. See `art/evidence/online/web/Devnet.png`. No approvals or transfers. USB still lacks an ADB interface. Read-only slot 534215847 confirms 0 SOL and 20 test USDC. Updated docs/18 and fixed its illustrative payouts to total 7,200,000 units before reserve. The 232 server checks are in `art/evidence/online/reserve-tests.txt`.
- Phantom setup complete. Local loader rehearsal validated 438 simulated operations, including 436 writes, exact code and reclaimed buffer. See `server/tools/chain/loader.test.mjs`. Check the read-only match audit against the earlier control match before checking the Mac and WebGL result.
- m2 completed with 55 unique event digests, 15 empty accounts, no duplicate payments. Browser and Mac settlement screens match. See `art/evidence/online/crossplay/`. Restart only the idle simulated API on the tested reserve build. Check schema and /config before the next run.
- Archived 26 WebGL and native screens, the peer log and independent audit in `art/evidence/online/crossplay/`. Native client and browser settled in m2. Rechecked schema 5, integrity and the 120-second preparation and 15-second altar values after restart. This extra room is excluded from A01–A14 and the phone slots.
- Plan `web-auth-001`. Run a separate localhost-only UI and API with MagicBlock submission physically disabled, no queue or ticket. Verify the public Devnet config and Phantom account before a Divine Eclipse sign-in challenge. Keep challenge and signature out of logs. Record confirmations in `docs/22-diagnosis.md`.
- Web-auth-001 completed. The isolated extension's Testnet Mode persisted after restart. Account and challenge matched, Ed25519 verify and /me returned 200. No token transaction. See `art/evidence/online/web/web-auth-001.json`. Close temporary public access and both idle web gateways, retaining the current simulated API. Correct the nickname hint seen on Phantom sign-in before rebuilding.
- Unity recompile succeeded, 96/96 Edit Mode checks passed after the Devnet sign-in hint fix. Test results in `art/evidence/online/web/wallet-edit.jsonl`. Clear only the two automatic Editor additions, then refresh Android, WebGL and macOS copies from the same sources. Save the iOS export for last. No APK installation until ADB authorization is visible.
- Updated APK 18d2ce7f built from 4,219 input files, 1,369 package entries scanned without plaintext key matches. Verify the WebGL build against the same SHA-256 inputs. Deployment check at 23:03 UTC read 0 SOL, required 1,243,283,775 lamports with reserve. No broadcast.
- Testing exclusive sender behavior between .NET FileShare.None and the maintenance lock using a temporary empty file. Deployment code is scoped to the reviewed binary. Five isolated recovery tests passed. No live request beyond public read-only checks.
- Plan `fund-treasury-usdc-002`. Recheck the previous receipt and two-hour limit before one official Circle faucet request for 20 test USDC to the server treasury. Four bot seats, four distinct network clients, two Phantom seats including one armor trial and a separate next-match reserve require at least 29 test USDC, above the verified 20. Never retry on an ambiguous response. No other funder or sender is running.
- WebGL export 8862ad60 matched all Android inputs. Rebuild and scan the macOS player, then export iOS. Circle request 002 timed out. Finalized history at 23:06 UTC showed only the original 20 test USDC. Do not retry. Use sequential funding groups to protect an 8 test USDC reserve.
- Mac player 72df7dcb exported cleanly. 248 package entries scanned. iOS is last. Export the same Unity inputs to a temporary Xcode project for an unsigned device build. Do not use signing credentials or install on a phone until a test device is authorized.
- Sender and test funding checks passed. Ten tests cover delayed receipts, stale signatures, incomplete custody and short reserves. The reviewed program installed in an isolated VM. The Android USB interface and Devnet SOL remain unavailable. See `art/evidence/online/maintenance/` and `docs/22-diagnosis.md#deployment-checks`.
- No debugging interface was present at 23:11 UTC. Check whether this Mac can run a temporary isolated Android emulator as supplemental UI and transport QA. No emulator result can fill a phone slot. Keep the test system separate from the installed SDK, real device and browser profile.
- The Mac reports Hypervisor support. Install the Google ARM64 API 36 AOSP test image and emulator in the temporary lab under the previously accepted Android SDK license. Use no Play account or wallet in the emulator. Keep ADB sessions exclusive and explicitly target the test serial.
- Unity exported the iOS Xcode project 50fc3938. The callback scheme is divineeclipse, bundle ID com.divineeclipse.game. Build for generic iOS ARM64 with all signing disabled and inspect the compiled app. Keep any provisioning separate.
- Google Android Emulator 37.3.10 and API 36 revision 2 ARM64 installed in the temporary lab. Hypervisor.framework available. Prepare a fresh 1950 × 900 test device with cameras and microphone disabled for a release APK launch. No account or Phantom setup on this additional device.
- The Unity SDK's avdmanager resolved images relative to the installed tool path and returned no candidates. The temporary ARM64 image is present. Use local copies of the same platform and command-line tools beside the image. Leave Unity's SDK unchanged.
- The Android QA device definition now loads. Server /config reports 2,000,000 units, a 120-second preparation phase and 15-second ticks. Schema 5 passes integrity. Boot Divine_QA without snapshots, metrics or external DNS. Reserve emulator-5566 for this run.
- Divine_QA booted API 36 ARM64 with an empty app slot. Install the verified APK on this virtual device, compare its SHA-256 on Android and reverse 5199 to the simulated API. Keep test captures free of personal data.
- The Xcode 27.3 generic iPhone Release build succeeded without signing. Check the product and compiled framework architecture, transport limits, player scenes, callback and plaintext keys. Android emulator install SHA matches 18d2ce7f, with 5199 reversed, the intro and online settings visible.
- Failed UI boot over ADB reverse. Direct guest and host requests both returned HTTP 200 from /config. Isolate the Android Unity transport with a loopback-only proxy for /config and timestamps. No request or response bodies or credential values are logged.
- All four release targets match ac5f8823. No recognizable plaintext keys in 1,675 inspected entries. The iPhone Release product is unsigned. See `docs/22-diagnosis.md#player-builds`. Android first boot timed out. After checking /config through a temporary probe and restoring the direct reverse, retry reached Play on this server. Continue repeated authentication and network checks.
- Android virtual training completed all four map questions and the touch movement exercise. Build one serial-scoped QA controller for APK verification, charging, screenshots, GameActivity presentation timestamps, PSS, temperature, split recordings and a USB outage that disconnects active sockets. Run offline checks before trying it on the emulator.
- Android emulator touch training reached the ledger lesson and showed two separate 50,000-unit altar credits. Prepare a supplemental simulated room with WebGL, Android virtual and native Unity on the same local server. Refresh only the disposable macOS peer with the nickname fix and client/Tools/OnlinePeer.cs. No phone suite slot, no wallet and no rollup claims.
- Launch a private player gateway on 127.0.0.1:8174 only for the three-client rehearsal. Use the same isolated Devnet test browser storage with extensions disabled and simulated identities only. Keep all browser and ADB operations serialized.
- Refreshing the isolated peer removed its editor-only BeforeBoot hook and correctly failed the fixture compile. Restore only the two QA guards in a checked private copy via client/Tools/stage_peer.py and record the two hashes. The signed APK, WebGL, release Mac and iPhone sources stay unchanged.
- The failed test build left a Unity lock marker in the disposable project. Confirm no holder, archive the temporary project cache and retry the isolated build once. Keep the released native player untouched.
- Mac test peer dd003f07 compiled with no errors, scanned 248 entries and shares the release input manifest. Start it in a separate path as a simulated player. Wait for a synchronized queue start with the Android test image and WebGL.
- The standalone input fixture cannot take a screen capture in batch mode. It quit before joining the queue. Keep that diagnostic path and restart the compiled fixture in windowed Metal mode for rendering. No transaction or confirmed room was created.
- Emulator reached lesson 37 and Home. Wallet then showed offline. ADB was 132 s old, reverse --list was empty and Android /config returned connection refused. Re-establish only the missing QA loopback listener after the last Unity build, verify HTTP and retain the same in-game session.
- Unity's Mac export log contains “Killing ADB server” at shutdown. Reverse restored and Android /config now returns 200. Run one serialized QA controller over the verified emulator and the isolated, extension-disabled browser. Keep normal profiles closed and test accounts unconnected.
- Simulated m3 accepted the three-client queue in 95 ms. Android Inti, WebGL Amaterasu and Mac test Ra each sent movement, basic and ability inputs. One normal Athena bot filled the fourth seat. Android credited three distinct 50,000-unit altar ticks during the transition to combat. Compare all three receipts and final balances after the game ends.
- m3 showed the Android spectator the same Japanese and Inca positions as the active WebGL player. Athena proposed a 50/50 split, Amaterasu agreed, and meeting on the Inca altar completed Divine Alliance automatically. SQLite sequence 35 paid two 400,000-unit simulated credits. See `art/evidence/online/trio/Agreed-Web.jpg` and `CrossRoad-Web.jpg`.
- m3 settled with 40 distinct events and 15 closed accounts. The audit missed intact shop armor. Updated check_local.py to reconcile all three per-seat accounts, then checked the unchanged m2 report and recomputed m3. Evidence in art/evidence/online/trio/audit.json. History list times and WebGL mode guidance need correction. Huawei USB still has no debugging interface. Test capture and the relay on the dedicated virtual device, with no airplane mode or Phantom.
- Verified scoped Android control on the isolated ARM64 emulator. APK matched 18d2ce7f, recorded and checked a 22.06-second H.264 segment, 1,412 presentation intervals and five memory and temperature samples. The relay toggled for four seconds after settlement. No reconnect claim. See art/evidence/online/android-emulator/ and art/evidence/online/trio/.
- After m3, fix missing historical champion, pantheon and finish time, store actual UTC seconds for new ledger entries, and honor tied placement rows. Keep v5 events with unknown times explicit. Separate browser, phone and desktop wallet guidance. Migration and replay tests first, then Unity edit mode, all platform builds and a reconnect rehearsal.
- All four new API and migration checks now pass, including the v5-to-v6 upgrade and stable HTTP/socket times. Test that cancellation gives no placement and reloading cannot move its timestamp. Then rebuild and reconnect the release clients.
- 235 .NET tests passed. With m1–m3 settled, verified a private SQLite backup and scheduled the local API restart to migrate schema 5 to 6. Check old event IDs, outcome amounts, witness bytes, server config and integrity after restart.
- Private backup verified and migration 6 applied on the local service. All 149 old ledger rows, 149 witnesses, 45 balances, 12 seats, 24 custody operations, three snapshots and three outcomes were byte-equivalent. Receipt reports m2/m3 remain identical. Evidence in art/evidence/online/history/migration.json.
- Extended /me with abandonment and champion metadata. All 235 server tests and the English scan passed. Reload the tested local binary before live-client validation. No changes to fee rules or ledger digests.
- Unity generation 16 compiled without errors and passed 101 Edit Mode tests. History and refund UI changes require rebuilding the Android APK, WebGL, macOS and iOS release players in isolated copies, then refreshing only the dedicated emulator and replaying the cross-version history. See art/evidence/online/history/.
- Verified signed ARM64 APK 6268d741, 1,369 entries with zero plaintext key candidates. Source inputs 29e36969. Rebuild WebGL from the same inputs. See art/evidence/online/android/.
- Extend the one-controller relay to capture a game-only frame during disconnection. Only the isolated virtual device can insert its fixed simulated name, androidridge. Preserve the physical-device gates. See client/Tools/android_run.py.
- Extend `server/tools/online/check_local.py` for a single virtual client and three bots. Rechecked m2 and m3 with byte-identical evidence. Require positive UTC event times on new rooms, preserve the unknown times on legacy events.
- While the Unity builds run, independently replay local ledgers and test tampering for a read-only anchored-match verifier. This is separate from live Devnet acceptance. No connection, signature or submission in these checks.
- The first offline verifier passed all eight saved ledgers, including A05 with 4,000,000 units of stake, and rejected 88 altered reports. The idle ARM64 virtual device ended with exit 137 while building WebGL. No session or room was active. Check device state after all builds and cold boot the same AVD without wiping it if necessary.
- User reports USB debugging enabled on the physical handset. Check the USB transport, authorization and model only while builds finish. No other device controller or emulator is running. Verify existing installations before opening the game or Phantom.
- WebGL 47d22ce0 built with zero errors, seven warnings. Checked all 11 artifacts from the same 4,219 inputs. See art/evidence/online/web/check.json. Rebuild the native macOS player from these inputs.
- Replayed two offline proof fixtures and rejected 49 invalid variants. Next check independent SQLite export and lab observations against actual schema 6, including stake amounts and transfer IDs. No funded operation planned.
- Native macOS 1dd0286f passed, zero build errors, four warnings and 248 scanned entries. At 00:02 UTC December 18 the USB MNA-LX9 authorized ADB. Android API 31, ARM64. No game installed. Phantom 26.48.0 present, verification needed before any credential. Rebuild iOS from matching inputs with signing disabled before installing the current Android APK and setting up the reverse link.
- The Huawei reports AC power while connected via USB at 100%. Its Phantom certificate matches phantom.com/.well-known/assetlinks.json, but Android reports it has been launched. Inspect only for first-run controls. Stop the wallet step on any account or lock. Verified both scanned APKs are ARM64, com.divineeclipse.game and signed with the same certificate. Compare 22536873 before upgrading to 6268d741. Physical rehearsal is outside D01–D06. Devnet treasury still has 20 test USDC and 0 lamports at slot 534233953.
- Updated all four release builds and checked 1,675 packed entries. At 00:06 UTC the official Phantom app showed Testnet search controls, so the phone wallet step stopped under the existing-account rule. No import, tap, account lookup, transaction or signature. Keep Phantom untouched. Open only the scanned baseline in offline mock mode on the Huawei for before captures, then update in place.
- The initial ADB command timed out after 180 seconds. The Huawei installer kept the original request in AppGallery. Completed that exact install and verified SHA-256 22536873b52521c1cee0f893c730ff496fa62b9a91957769be85b699aef064f8. Launch offline mock for original screenshots on the physical phone. No new transfer.
- Captured the baseline intro on the Huawei at 1890 × 854. The stock screenrecord exited immediately. Inspect its supported sizes and record a short isolated segment before retry. No game restart needed.
- Physical baseline intro sampled 1,570 presentation intervals at 59.55 FPS over 26.365 s. The phone has no /system/bin/screenrecord. Use installed scrcpy 5.0.1 video-only with control, power-on, clipboard, audio and playback disabled under the same session. Add a training-only helper checking the foreground, geometry, observed lesson number and visible highlighted control. Recheck both guards before the first recording.
- All four updated release input manifests matched. APK 6268d741, WebGL 47d22ce0, Mac 1dd0286f and iOS export 50fc3938. Original physical intro, local sign-in loader and three training prompts captured. The training helper stopped safely when narration had not advanced to step four. Check the next visible lesson before input.
- The one-controller video-only rehearsal produced H.264, 1890 × 854, 142 frames in 4.84 s. Discard the trial clip and adjacent frame with an OS overlay, plus temporary contact sheet and keyboard sample. Preserve only reviewed game frames. No notification settings changed.
- Matched step 6 and step 7 on the original Huawei build. Physical movement collected the starting cache and advanced to combat training. Add a phone tag to the independent local replay and keep it outside the six anchored slots.
- The original Huawei tutorial reproduced instant first altar credit and a 0.10 total six seconds later. Completed the training camp, loot carry and sanctuary delivery. Comparing against the new 15-second hold on the same hardware remains pending. Reviewed frame set will go under art/evidence/online/phone/.
- Completed all 37 original lessons, opened the 16-portrait mock draft and cancelled before payment, confirmed zero charge. Upgrade the original Huawei APK in place to verified 6268d741. Keep test data. Verify installed bytes before launch and recheck installation state before any retry.
- Upgrade succeeded and Android independently reported installed SHA-256 6268d741eb120569e846450e560173cabe4a1fe1cd13a0cdbddde266570d288f. Original build evidence in art/evidence/online/phone/before/. Start the release rehearsal using the one-controller game relay. No change to device-wide privileges or external accounts.
- The Huawei release resumed the saved mock profile, 20 simulated units and cancelled room after the in-place upgrade. Replay the updated intro on Mobile at 60 FPS with captions. See the verified builds and schema 6 results in docs/22-diagnosis.md.
- MatchLab rebuilt without warnings. The independent evidence checker rejected 18 inconsistent database projections, 49 invalid proof variants, 88 changed local ledgers and all three unanchored room IDs. See art/evidence/online/receipt-audit.txt. No transaction attempt or anchored slot credited.
- The new Huawei introduction recorded 2,497 frames over 83.476 s with subtitles enabled. Review the clip and link it from art/evidence/online/phone/. Connected the game through USB loopback to the simulated-only server with a dedicated test identity for a second 37-step training run. No funds or signatures involved.
- The real simulated sign-in returned before a frame could be captured. The handset rehearsal can now slow one pre-queue response and sample telemetry during pauses. Keep this disabled for all six slots. Validate with the local Android guard suite, then check the wallet on the upgraded game.
- The updated Huawei lesson had 0 of 2 credits and 13.8 s left on arrival. It showed 0.05 and 12.4 s on the next interval, then two 0.05 entries, 31.911 s after the initial frame. The sanctuary advanced the provisional test balance from 0.10 to 0.20. See art/evidence/online/phone/after/. The 13 tooling tests passed. Recheck Devnet treasury by read-only RPC before scheduling any funded work.
- At 00:33 UTC Devnet slot 534241389 still showed only the first Circle credit, zero lamports and no installed program. The phone returned safely inside the training boundary. Record the rest of the lesson sequence and use the updated one-controller relay for the simulated wallet and an uncounted physical match. No airplane mode, device account changes or token operations.
- All 37 numbered frames match the fresh Huawei course, from welcome to finish over 403.568 seconds. See art/evidence/online/phone/after/lessons.json, three course sheets, and WalletWait, FundsWait and Draft. m4 joined the simulated queue with three bots. Observe the ledger and interrupt only the loopback relay during combat to rehearse recovery.
- Validated both capture indexes, 37 lesson timestamps and the physical intro. The private rehearsal map, lobby and wallet comparisons are in docs/22-diagnosis.md. All 6,831 local documentation links passed. Continue observing m4 through settlement and keep phone evidence separate from D01–D06.
- m4 ended in third place. The handset saw three 50,000-unit credits at 15 s spacing and a final 565,000 payout marked not anchored. The verifier closed its DB before checking recorded_at. Hold the read-only snapshot through the final assertion, then recheck m2 to m4 without running a new match.
- The independent audit now separates normal initial admission and deliberate recovery. m4 has 52 verified digests, 15 zero accounts and 18.565 in the simulated wallet, with unchanged m2 and m3 reports. See art/evidence/online/phone/m4/. Exclude and discard the two unreleased Path and AtAltar captures flagged for review. The handset controller exited and restored its temporary mapping and display settings.
- Restore point 63782802. Fix the two issues from the physical match in UI Toolkit and the English table. Verify the new balance messages and the original entry errors in Unity, then refresh all four builds using the existing isolated project copies. Recheck the mobile build with USB and run a 30 FPS rehearsal. See docs/decisions/2026-12-17-mobile-earnings.md.
- Generation 17 compiled with zero errors. All 102 Edit Mode cases passed. The first counter included two progress lines. The results extractor now verifies unique test names and separates CLI progress. The UI audit checks 560 keys and 53 voice recordings. Rebuild all four isolated players. Preserve the prior handset build manifest for m4. No controller runs during the builds.
- The Android build produced a signed artifact. Check its signature with Unity's bundled OpenJDK after the system Java lookup failed, then scan the package and refresh WebGL, native Mac, the separate test player and unsigned iOS in sequence.
- Verified the revised APK signature and checked 1,369 entries with zero plaintext key candidates. Reconcile the test allocation before any funding. A08 stays extra, A13–A15 require all three difficulties, and D04 needs a real network path. See docs/decisions/2026-12-17-online-acceptance.md.
- The approved allocation and safety checks passed offline. Seven slots count, A08 stays supplemental. See art/evidence/online/maintenance/{acceptance,phone-guard}.txt and docs/22-diagnosis.md. The simulated-only API reports two-minute preparation, 15-second ticks and schema 6 with integrity ok.
- Prepare a private, single-controller rehearsal under /private/tmp for Huawei, WebGL with extensions disabled in the dedicated profile and the native QA peer. Use simulated balances on 127.0.0.1 only. No wallet actions or external connections. Target the updated Forge and contract labels at 30 FPS.
- USB debugging remains authorized. The game is in the foreground on the wired Huawei and its installed APK matches 6268d741eb12. Unity finished all exports. Install the new signed APK 6f836395f40e in place without resetting data. Recheck its hash before gameplay and enable 30 FPS through the normal settings screen. Xcode is compiling a generic unsigned target.
- Android, WebGL, Mac and unsigned Xcode Release passed on 4,219 identical project inputs. The new APK 6f836395f40e is installed and running on MNA-LX9 with the previous offline profile preserved. Mobile 30 FPS selected. See art/evidence/online/{android,web,mac,iphone}/ and phone/updated/edit-mode.jsonl. Rehearsal verification rejects single-device rooms as cross-play.
- The mobile guard stopped capture when focus changed during simulated alias entry, before joining any room. No non-game frame saved. Reopen only the verified Divine Eclipse activity, then check focus before continuing.
- The native player, WebGL and the Huawei are in m5 on local simulation with one normal bot. All three sent movement, attacks and abilities. The new phone Forge warning is visible, the shared altar total is labeled and personal rewards have reached 0.20. At 01:06:23 UTC public Devnet slot 534249747 still showed zero lamports, one USDC funding receipt and no deployment.
- Verified the new Forge and shared contract labels on MNA-LX9. Amaterasu earned six 50,000-unit ticks, Ra earned two. Both clients showed 400,000 total. m5 ledger event 21 moved 250,000 from Amaterasu’s earnings to armor once. See art/evidence/online/phone/updated/index.json.
- m5 exposed a support bot alternating between Inca minor camps. Reproduce the loop in a separate Release-mode in-memory fixture before changing tactics. Leave online.db and the active Debug host on the original simulation until settlement.
- Before the fix, three of four Pachamama starts failed with 17 resets in 75 seconds and no clears. Test a camp-relative attack position using visible information. Add Divine.Combat to the solution to keep Debug and Release configurations aligned. See docs/decisions/2026-12-17-online-camp-tactics.md.
- Room m5 closed with 45 verified events and 15 zero accounts. Mobile averaged 29.83 FPS over 554.325 s. Closed the isolated browser, Mac peer and local WebGL gateway, restored 60 FPS and removed rehearsal reverse. First four camp checks passed. Test support and mage at 24 starts before rotating the local host.
- Published [physical cross-play evidence](../22-diagnosis.md#physical-three-client-rehearsal) for m5. Replays of m2, m3 and m4 still match. The audit rejects m4 as cross-play. All 31 bot checks passed, including 24 camp starts. Next run the full suite and compare recordings before replacing the local server.
- All 259 Debug tests passed. The new recordings are identical to Release for the three match fixtures. Strengthen the leash regression to require zero health resets and at least two clears, run both builds again and compare the 27 recordings byte for byte.
- 259 tests passed in Debug and Release. MatchLab rebuilt without warnings. Publish the revised recordings and inspect all three difficulty controls in the isolated test browser with extensions disabled. The Unity rules mirror still matches 11bff680387bd570.
- All local rooms settled. Preserve a private SQLite backup (pre-camp-v6), then refresh only our simulated loopback host. Recheck schema, config, integrity and the previous ledgers before resuming.
- Refreshed the simulated server and verified schema 6, four preserved rooms and the Unity mirror. [The 24 camp starts](../../art/evidence/online/bots/camp-recovery.json) recorded zero leash resets. The [replays](../../art/evidence/online/bots/index.html) show all roles, deliveries and retreats. The new policy changes match outcomes, so refresh only A01–A07 on a disposable ledger.
- Next check voluntary exit on the upgraded phone after a paid altar tick with intact stake. Use USB reverse and simulated units only. Record presentation intervals, memory, battery temperature and receipt replay. No wallet or wireless controls. Keep this outside the 20 acceptance slots.
- A01–A07 ran at b5ae7ff8. [345 event digests and 60,000,000 simulated base units](../../art/evidence/online/automated/local-proof.json) reconciled with zero residue. Slot and tamper tests passed. No new acceptance slots. The Huawei m6 exit showed 0.55 at risk, a protected 1.00 and an ambiguous Resume action after leaving. Check the final receipt before correcting the Home label.
- m6 settled at 01:26:19 UTC. The Huawei confirmed the 1,000,000 return and three ranked rivals. Reproduce a false rejection by the four-place validator on this authentic exit, then separately validate positions, participation and payouts.
- The phone [exit audit](../22-diagnosis.md#physical-voluntary-exit) now passes, including a SQLite projection of m6 and rejection of seven altered receipts and 12 corrupted database variants. USB reverse was removed. Fix the stale Home action and protected-armor reconstruction. Restore point 4ee03716 for Unity.
- Before client changes Unity reports zero errors. Add a failing profile test for restart-safe seat status, then verify the API field before refreshing the player builds. Preserve API authentication and the existing queue lock.
- The new GET /me field was absent before the change. The new API test and 259 prior tests now pass. Refresh Home after an exit, show protected armor separately from paid returns, and load the missing ledger on re-entry. Add three Edit Mode regressions.
- All local rooms settled. Preserve a private SQLite backup (pre-exit-v6), then refresh only our simulated loopback host. Recheck schema, config, integrity and the previous ledgers before resuming.
- 105 Edit Mode tests passed, 0 errors. Refreshed API, schema 6 and m2–m6 evidence match. Build signed Android, WebGL, macOS and unsigned iOS in isolated copies from the same inputs. Verify package signing, scenes and key scans before the next USB install.
- Wrote the [profile and results contract](../15-api-guide-for-unity.md#6-results) and preserved the preceding player build hashes with the exit fixture. All 1,394 English keys scanned. No missing keys, hardcoded player copy or Spanish UI hits.
- At 01:35:07 UTC the Devnet treasury still held 0 lamports and 20 test USDC at finalized slot 534256951. Android 6c3ca2e2fa4e passed signature validation and a 1,369-entry plaintext scan. Update only com.divineeclipse.game with -r and rehearse the changed exit flow on the Huawei. Continue keeping all test wallets untouched.
- After a simulated departure in m7, check a full cold start with the protected return still pending. Stop only com.divineeclipse.game while it is in the foreground, keep all app data and restart it through the same single game-only USB controller.
- m7 recorded all three armor breaks during the confirmation, followed by a 50,000-unit tick and one forfeit. After a game process restart, USB forwarding was missing during the separate player builds. Restore through the one controller. The Huawei reopened its pending return and 0.05 loss. Audit this separately from the D05 intact-armor case, then fix the changing exit estimate.
- All four player builds share 4,219 inputs, SHA-256 45102a6bffd5. Unity and unsigned Xcode Release succeeded. See [build checks](../22-diagnosis.md#player-builds). Retain these hashes with the cold-start evidence because the warning needs live refresh. Do not rebuild during the next connected match.
- The [cold relaunch](../22-diagnosis.md#exit-after-a-cold-start) brought back Check settlement and the correct forfeit despite a missing USB mapping. 17 physical frames verified. Wait for the room to finish before reporting the final reconciliation. Use this source revision for the next dialog regression.
- m7 finished after 470 seconds with one exit and 66 events. Check settlement opened results after a cold restart. All three plates were gone and the wallet received zero. The Huawei then displayed the Play button again. Save the replay, and use 4b95c06d as the restore point for a live estimate regression.
- The cold-start earnings proof cross-checks four seats and three ranked places after an exit. Reproduce the stale warning with an open confirmation and a changing balance in the real UI Toolkit Play Mode fixture. No active USB, player or wallet controller during Editor testing.
- The first JourneyHudStates.Phone regression reproduced the original 0.50 loss after a break and a new 0.05 credit. Refresh the live estimate through the modal's existing UI Toolkit tick. Retest all aspect ratios, check the revalidation tap and keep the server receipt authoritative.
- The changed exit dialog affects a confirmation with a financial consequence in every build. Regenerate all four players from the tested warning revision, inspect the artifacts and recheck USB after the final build, before running a live physical server restart.
- The [dialog regression](../../art/evidence/online/phone/warning/play-mode.json) passed 3/3 Play Mode layouts and 106/106 Edit Mode tests. [m7](../../art/evidence/online/phone/m7/audit.json) closed at zero. The D05 guard rejects an exit after all armor broke.
- The new [checkpoint probe](../../server/tools/online/restart_probe.py) is read-only. Compare the stopped step, authoritative clock, ordered events and phone input after a local restart. The replacement Android package passed its signature check and scan. Finish all builds before attaching USB.
- Replay every economic event from A01–A08, m6 and m7 against the reviewed ledger program in LiteSVM. Exercise the real instruction builder and settlement checks with synthetic accounts only. No calls to the network, wallet prompts or verification credit for Devnet or MagicBlock.
- The [SBF replay](../../art/evidence/online/maintenance/journals.json) passed for 484 events and 126 write batches per mode. All 352 expected rejections matched the Anchor reason. Each simulated room moved zero tokens. All execution was offline.
- Prepare a [remote handset route](../decisions/2026-12-17-online-remote-rehearsal.md) for a separate simulated HTTPS and WSS check through a temporary player gateway after the local restart rehearsal. Keep USB forwarding off and prohibit radio changes for this route.
- All four Unity exports completed with 0 errors on 4,219 identical inputs. Reinstall the signed Android game in place on the authorized Huawei, preserving its data. Log m8 using the game-only controller, check USB forwarding, record game visuals around a controlled combat restart and restore device settings at the end. No wallet access.
- All four player inspections passed on input hash db7429cb3c08. Android, WebGL, macOS and unsigned iPhone completed with 0 errors and 8/7/4/8 Unity warnings. Each package scan reported zero recognized plaintext key candidates. The native iPhone product still needs signing and a device.
- Finalized Devnet slot 534263327 at 02:00 UTC on December 18 still showed 20,000,000 test USDC units, zero lamports, one prior Circle credit and no program. No broadcast or new faucet request.
- The Huawei installed package 87ed4e9d95c3 in place and reopened the test profile. USB forwarding is verified after all builds. [Exit comparison](../../art/evidence/online/phone/warning/play-mode.json), [m7](../../art/evidence/online/phone/m7/audit.json), 18 Android harness tests and two private restart-probe tests passed. Start a supplemental local m8 with 1.00 simulated torso armor, three easy bots and forced server downtime over 60 seconds.
- Rehearse a single SIGKILL of our isolated simulated-only API in combat. Capture m8 immediately after process exit, then restore the same SQLite file. Verify the frozen timeline and exact journal prefix before recording a new payout.
- Room m8 on the updated Huawei showed 0.50 at opening and 0.55 after one tick in the same prompt. Protected stake stayed at 1.00. Cancel returned to play. SIGKILL stopped the isolated API at event 18 and combat step 3,729. The private service/m8-stopped.json records the exact committed event prefix for the [probe](../../server/tools/online/restart_probe.py). Verify a return after more than 60 s of downtime.
- Restart the same simulated-only server against its original private database. Inspect restored state before and after the first phone input and again after settlement.
- The replay resumed at step 3,729 with all 18 events intact and 60 seconds of grace after 74 seconds offline. The host recorder reported a shutdown error and released the USB route. Reopen only the controller and keep the existing phone process playing. Check the recording privately before use.
- Remove automatic rotation from the host-only recorder. Isolate file failures from the relay, preserve the focus check, test with synthetic child processes and then use the updated controller in another physical rehearsal. The active m8 resumed normally after the extra USB interruption.
- The [m8 restart](../22-diagnosis.md#server-restart-on-the-huawei) survived a 74 s SIGKILL outage plus a separate USB interruption. Four collections, 47 verified events, 15 zero balances, no abandonment. 27 reviewed frames and a 54.9 s selected video are in [m8](../../art/evidence/online/phone/m8). The revised host recorder passed 22 Android QA tests. Local test only.
- Start a temporary simulation-only API with a new private schema-6 database on loopback 5299. Expose only its filtered player HTTP and WebSocket routes with a short-lived Cloudflare tunnel. No prior server accounts, real funds or wallet access. Use the existing signed Huawei build without USB mapping. Close the temporary hostname, stop its separate host and restore the phone connection settings after verification.
- The temporary gateway field matched its 62-character HTTPS origin. The remote test profile completed lesson 37, returned with zero wallet balance and received one 20.00 simulated faucet credit. Rehearse a WSS room with a 1.00 stake and check a voluntary exit with intact armor. Capture game-only evidence and verify the connector, socket route and SQL record. No token movement.
- After a simulated departure in m1, check a full cold start with the protected return still pending. Stop only com.divineeclipse.game while it is in the foreground, keep all app data and restart it through the same remote gateway with USB forwarding disabled.
- The remote room accepted one attack and one ability over WSS. An altar tick changed the forfeit after the reviewed frame. Verify the receipt and add a server-side comparison before accepting a voluntary exit. Prepare a fixed loopback-only command to restore Settings on a checked handset relay.
- The temporary m1 settled with 1.00 test USDC returned, leaving 18.00 on the simulated wallet. No USB forwarding, no device radio changes. The connector and the test host on 5299 closed. Restore the private 5199 API in game Settings through a checked USB mapping. The Android harness passed 24 checks.
- The [HTTPS and WSS rehearsal](../22-diagnosis.md#remote-android-settlement) verified a 375 s simulated match, 62 event digests, 17 empty accounts and cold recovery to 18.00 test USDC. The recording shows 0.60 just before dismissal, matching the receipt. The API still needs to check requests delayed in transit. Restored local Settings and closed the handset controller.
- Plan [reviewed exits](../decisions/2026-12-17-online-exit-review.md). Add an authenticated server comparison, tests for a tick in transit, cancellation, duplicates and missing fields, then wire both Unity backends and retest the handset. Unity console had zero errors before edits.
- 266 .NET and four gateway tests passed. Six departure cases exercise a late tick, another seat, a carried pickup, a combat death, an unpaid cancellation and a payment during cancellation. Use a typed snapshot on Unity, keep the WebSocket alive on conflict and require a fresh choice. Devnet slot 534271864 still showed zero lamports and 20,000,000 test units.
- Unity 109/109 Edit Mode and 3/3 Play Mode layouts passed. Check the three conflict dialogs and combine the signed Android, WebGL, macOS and unsigned iOS builds after the exit change. The service DB remains schema 6.
- Regenerate Android, WebGL, macOS and unsigned iOS from one set of source digests after the server review change. Check the APK and USB mapping after all players finish, then test one stale and one accepted handset exit.
- Add a one-shot eight-second delay on the USB rehearsal relay for POST leave-reviewed only. Require a simulated-only local config. Keep the authoritative clock, movement stream, ledger, and request bytes unchanged. Check that an intervening event leads to 409 and a fresh choice on the Huawei.
- The final UI review passed 109 Edit Mode tests and all three Play Mode widths, including zero, one and two pickups. [Evidence](../../art/evidence/online/phone/review/play-mode.json). The Android harness passed 25 tests. Gateway tests and the saved receipts for m2–m8 and the temporary secure m1 still match. The private server runs the new guard.
- Verify short and 15-minute simulated-mode outages from player HTTP through SQLite, proof and operator endpoints. Use only the isolated in-memory rollup fixture without its network worker. Check that the credit and history never double when proof catches up.
- Both new HTTP outage cases reproduced CHECKPOINT_CHANGED_1. One operator call advanced 120 s and sampled once. Preserve the 30, 60, 90 and 120 s snapshots by visiting logical seconds under the room lock, after downtime exclusion. Leave every proof check in place.
- Both outage tests now reach verified recovery, and 121 single-second steps match a 121-second jump including a 60-second abandonment. A separate assertion found 18,480,000 units shown as pending on an already credited simulated account. Keep delayed funded amounts exact and set simulated pending token units to zero.
- 269 Release server tests passed after the clock and simulated pending amount fixes. API and MatchLab built with zero warnings or errors. Switch the idle 5199 test service to the checked revision and repeat schema, config and receipt comparisons.
- The idle server restarted with schema 6, integrity OK and the intended prices and timings. The byte comparison matched m2–m8, remote m1 and all seven counted local rooms. [Timing regressions](../../art/evidence/online/maintenance/clock-tests.txt). Next test the ticket and payout endpoints with throwaway, in-memory Ed25519 players and a disconnected receipt adapter. No real wire or RPC.
- All four targets built from the same checked inputs. Install signed APK b1c2e75b2aca with data retained. Restore USB and check the location of the original game process before using the updated player. Confirm the private server still serves only simulated matches.
- Both signed API fixtures passed with explicit slot prices. An ambiguous stake-only 1.00 total instead failed at payment. Reproduce both modes and reject unsupported splits at queue entry before a roster is occupied. No change to tier prices.
- 273 server tests passed, including four signed test identities, a two-seat refund and both queue rejection cases. Input digest f84692bb9dd4 on all four targets. Checked the installed Huawei APK b1c2e75b2aca with USB mapping active. Load the idle private server with queue pricing before the handset review.
- The updated private API and signed phone player joined m9 in simulated mode. Two changed exit quotes returned HTTP 409, then one confirmed leave recorded 700,000 forfeited and 1,000,000 protected units. Check the final credit and capture timestamps once the room closes. [Signed HTTP and queue checks](../../art/evidence/online/maintenance/signed-http.txt) used a test adapter only.
- Audit ambiguous payment retries through signed-seat API tests. Repeat a valid signature and full envelope before and after collection, then check empty, changed and cross-seat requests. In-memory fixtures only. Preserve original signatures and keep the single worker as the only sender.
- Three isolated regressions reproduced a misleading success for a malformed pending retry, an envelope from a different already-paid seat and conflicting signature fields. No second payment occurred. Bind both input formats to the original player signature, including after signed bytes are discarded.
- All seven focused retry tests and 274 Release tests passed. API and MatchLab compiled cleanly. [Payment checks](../../art/evidence/online/maintenance/payment-retries.txt) cover signed bytes and detached signatures with the sender offline. Reload the private service only after m9 finishes. No player input changed.
- Compare the settlement worker with the actual Anchor attest_simulation response, which has four zero amounts and zero token reserve. Exercise a changed deposit, payout, reserve and missing seat independently, then release against corrected proof. Treasury still at zero lamports and 20 test USDC at finalized slot 534278467.
- m9 settled with 73 checked events. Raijin also staked 1.00, so four entries total 10,000,000 units, including two stakes. Validate by summing every seat before comparing credits and the reserve. Restart only the idle 5199 service on the latest Release build. Cross-check all nine settled rooms before resuming device verification.
- Extend offline SBF replay to the secured gateway match and m9. Check both ledger modes with the same binary, simulate no-token attestations, and compare the first 20 cases against the previous output. This cannot fill Devnet slots.
- Five altered simulated receipts held until release against corrected evidence. 279/279 Release tests passed, both executables built cleanly. The restarted loopback server matches schema 6 and the approved config. Nine saved rooms closed at zero. Rechecked the recorded remote journal and A01–A07. [Receipt checks](../../art/evidence/online/maintenance/attest.txt).
- m9 verified against 21 phone stills, the continuous exit recording, timestamps and HTTP responses. 409, 409, 200 produced one leave. 700,000 units split 233,334 / 233,333 / 233,333 and 1,000,000 returned. [Evidence](../22-diagnosis.md#reviewed-exit-on-android). All 17 accounts closed at zero. The [local SBF replay](../../art/evidence/online/maintenance/journals.json) passed 12 journals in each mode, with no Devnet credit.
- Check the existing Anchor delegate_room call against the official MagicBlock delegation program. Read only its public loader pointer and ProgramData at a finalized Devnet slot. Use the verified executable inside LiteSVM with synthetic accounts and signature checks off, outside Git. No wallet, network submission or acceptance credit.
- The Devnet RPC reported Agave 4.5.0 with SIMD-0500 active since slot 528768000. Our previous v0 binary would fail installation. LiteSVM 0.8.0 also rejected the native v3 MagicBlock release at slot 534279871. Stage an offline --arch v3 build under ignored server/secrets, preserving the original public program ID and old binary. Check the latest official local VM for v3 support before replacing any pins.
- The host rustc rejected sbpfv3 before compiling. The cached Agave platform tools list sbpfv3-solana-solana. Use the pinned Solana compiler explicitly. Test LiteSVM 1.6.4 in a private scratch folder without package lifecycle scripts, keeping the web3.js production adapter unchanged.
- The same program ID compiled offline with --arch v3 and a 386,336-byte ELF. The real DLP accepted the journal in an isolated VM, 56,631 compute units. Pin only the VM test dependencies, compare all production package integrity hashes, and exercise both modes before switching the local binary.
- The v3 loader accepted 410 writes and two setup and deployment instructions locally. Production dependency versions and integrity remained identical. Read public Devnet vault types to exercise the MagicBlock 3.1.0 commit-finalize and return paths in LiteSVM. No validator signing or outbound payloads.
- The actual DLP completed two local commit-finalize operations, then returned a sealed journal. A zero-row non-cancellation was correctly refused. Check a non-empty m9 ledger with a test-only CPI receiver in LiteSVM. It observes the SDK bundle, signer, context, vault, event sequence, digest and seal bit. Do not deploy it. Keep its build in a separate ignored directory.
- The locked SBPFv3 rebuild and seven host tests passed. Replayed both validator paths on the local m9 fixture. Both closed at zero. A malformed DLP header passed the SDK fallback in a new negative test. Require the pinned DLP wire shapes, then recheck both modes. Evidence in server/tools/chain/reconciliation.test.mjs and validator-fixture.mjs.
- Compared every non-compute field for 24 replays. All roots, wire sizes, zero residuals and wallet amounts were unchanged. Two m9 replays exercised 19 checkpoints each including the terminal return. Two split writes per mode, six rejected paths per mode, no validator or transfers on Devnet. See art/evidence/online/maintenance/delegation.json, journals.json and sbf-tests.txt.
- The complete documented Node command passed 25/25 and the seven host tests passed. Private API schema 6, nine settled rooms, zero non-zero accounts, 25 phone and four gateway checks passed. Reviewed 7,162 documentation links. The active release remains local only. See docs/decisions/2026-12-17-online-sbpf-v3.md. Next exercise a live process losing its simulated-mode rollup without a sender.
- Exercise the actual Release HTTP, WebSocket and 200 ms proof worker with four guest accounts in a disposable local database. The isolated bridge fixture has synthetic labels and local VMs only. Hold the RPC down through play, restore after local settlement and drop one terminal reply. Compare all four balances and checkpoint roots before crediting evidence. See server/tools/chain/outage-lab.mjs.
- Release outage probe passed with 22 events, seven event writes, four scheduled checkpoints and one return. Each account closed at zero, including after the lost terminal reply. See server/tools/chain/outage-report.mjs. Now start one real-clock fixture with normal client inputs, a disconnect, automatic catch-up mid-match and a lost final response. No acceptance credit.
- The real-time fixture recovered its first two checkpoints with server retries while players stayed active. Check 32 intervals plus a terminal return locally with the documented live fee starting at commit 26. Only the VM fixture can model that fee. Confirm the exact same m9 settlement with no gameplay or token changes.
- Add a non-broadcastable ticket rehearsal using four throwaway in-memory signers, one disposable second signer and a local VM. Verify all four test offers are rejected by the production wire verifier. Include the 1.00 stake, two confirmation formats, wrong-key rejection, a lost settlement response, signed reconnect and recovery. Never load the project key, sign Devnet requests or submit the fixture.
- Normal-speed loopback probe completed 41 events and 14 checkpoints, with 20 event writes, automatic recovery in preparation, a reconnect and one terminal receipt after a deliberately lost response. Verify the four disposable ticket pairs next. All VM evidence stays outside the acceptance suite.
- First cold-start rehearsal stopped before signing with HTTP 409 TREASURY_RESERVE. No quote, job, transfer or event was created. Apply a bounded backoff only to the initial headless request after successful preflight. Fail closed on a continuing shortfall, other errors or any failure once the offer exists. Add tests in server/tools/chain/lab.test.mjs.
- The bounded backoff passed its focused tests and reached the first offer. The fixture changed its signer after serializing the web3.js instruction and failed before a deposit. Create an independent unsigned transaction and a new metadata object for the disposable signer. The release address and binary stay pinned.
- The disposable offer now signs, but its local variable was scoped to preparation and unavailable during validation. The fixture held the trial before collection. Retain the same in-memory transaction for checking the reply. Start a fresh disposable room.
- The four disposable ticket pairs matched through the Kestrel API, both signature formats, eight request retries and one reconnect. All 27 events and 31 timed checkpoints recovered. One VM settlement distributed 8,200,000 units and retained 800,000, leaving zero. Validate the shared harness again with the short simulated case and verify every stored receipt.
- All four temporary databases passed integrity and receipt checks, including the short rerun after sharing the fixture. No repeated custody entries, no retained job wires, zero residuals. All 25 JavaScript checks passed. Evidence in art/evidence/online/maintenance/outage-{manual,natural,tickets}.json. Finalized Devnet slot 534287041 still showed only the Circle grant, 20 test USDC, 0 SOL and no executable. No operation sent.
- Phone acceptance preflight implemented in client/Tools/android_preflight.py and server/tools/chain/phone-policy.mjs. Recheck the route before a D04 interruption and keep the isolated-wallet check on the server. Verify with offline cases and the running local API before any device run.
- Android preflight checks passed. All five USB acceptance routes rejected local accounting before device access. D04 detects a switch to local accounting through the mock HTTPS gateway. 32 Android tests, 27 Node tests, matching rules, English UI audit and no Unity console errors. See art/evidence/online/maintenance/phone-preflight.json and docs/22-diagnosis.md#phone-admission. No phone slot counted.
- Plan a four-bot offline dress rehearsal in server/tools/MatchLab. Rebuild its stale Debug output against the current API. Copy only the compiled runtime into an isolated temporary directory and use a disposable worker with local VMs. No RPC, treasury file, phone or network credit. Verify actual seat selection, broadcast retries in the VM, process isolation and SQLite receipts.
- Current MatchLab Debug build passed with 0 warnings or errors. Added server/tools/chain/bot-rehearsal.mjs and an isolated four-bot worker fixture. Run one normal room without a network or sender and compare the receipt with the independent ledger replay.
- The isolated normal bot run reached combat. The first five chain_jobs checkpoints finished at +0, +15, +31, +45 and +60 wall seconds, a twofold acceleration specific to MatchLab. Keep this run as a baseline only. Changed the funded harness to use the API system clock, tick service and combat loop. Record SHA-256 for the exact lab DLLs. Verify again with fresh isolated instances after the baseline finishes.
- MatchLab system clock rebuild succeeded without warnings. Extended the temporary bot-only runner into server/tools/chain/lab-rehearsal.mjs for both client and bot cohorts. The player process uses in-memory identities and tests both unsigned and signed fixture checks against the production rejection path. Verify actual results separately.
- The baseline normal lab finished with four bot deposits, 543 decisions, 56 events and one settlement despite a lost reply. Ten checkpoints ran too quickly. See art/evidence/online/maintenance/lab-before.json. No active copy remains. Test the independent network players in the rebuilt offline lab with the system clock.
- The corrected lab collected four disposable network tickets. First three checkpoint completion offsets were 0, 30 and 61 seconds. While it runs, validate the 20-slot evidence index in server/tools/chain/acceptance-report.mjs. Rehearsals, plans and unaudited remote receipts receive no credit.
- Independent ledger index at art/evidence/online/acceptance.json reconciled A01–A07 with their source journals. 345 events, 60,000,000 simulated units paid in and no residual. No network proof exists for A09–A15 or D01–D06. Slot checks reject reused signatures and room identities. Added docs/decisions/2026-12-17-online-lab-clock.md and updated the README.
- The real-time client lab has four receipts in its disposable database and ten logical checkpoints. Add independent ticket, settlement, ledger URL, transfer ID and per-player payout checks via server/tools/chain/seat-receipts.mjs. Test the stronger assertions separately after this process finishes. No acceptance credit.
- Thirty-two offline Node tests, two Python funding-gate tests and 7,202 documentation link checks passed. Recheck the installed game hash through one read-only ADB session and count attached iPhones and valid Apple development signing identities. No game launch, network setting changes or wallet access.
- Read-only hardware check confirmed Huawei SHA-256 b1c2e75b2aca4b219cc94e0263d2430b7b58b63a9b7fa392d62e268946009fe9, on power, no game reverse mapping. No attached physical iPhone or Apple development signing identity detected. Added test-only IPC for the restart case in server/tools/chain/persistent-vm.mjs. After the four-client clock run exits, test two SIGKILL boundaries on a separate child only. See docs/decisions/2026-12-17-online-vm-restart.md.
- Reproduced long runs of stop and fixed movement commands in the first standalone four-client VM test. Added offline input analysis in `server/tools/online/action-analysis.mjs`. The network clients receive no replay data.
- The first normal-clock player run contained uninterrupted stop inputs for 144.73 s and a fixed bearing for 141.37 s. The next test will use the baked public layout, visible targets and motion feedback only. Production game and bot behavior are unchanged.
- The first system-clock standalone rehearsal finished with 50 events, 26 checkpoints spanning 750 s, four deposits and zero remaining. Evidence in `art/evidence/online/maintenance/lab-players-before-route.json`. Next, stop only the private disposable API child at combat and after VM settlement, with a disabled network and no real funds.
- Verified two process crashes with four disposable ticket signers. Frozen 58 s and three new 60 s windows survived, all 27 events reconciled and all four receipts agreed after losing the only settlement reply. See `art/evidence/online/maintenance/restart-vm.json`. Six headless navigation tests passed. Next run checks the clock in the private bot-only host with offline VMs.
- Indexed the process recovery evidence and documented the rehearsal clocks, shared public routing grid and remaining phone work in docs/11, 15, 22 and README. The independent slot audit now includes base checkpoint signatures in its reuse check.
- The 32 bridge checks and two funding tests passed. Independent replay still counts only A01–A07 with 345 events and zero residue. Offline action intervals and the first system-clock result are indexed under `docs/22-diagnosis.md#standalone-match-clock`.
- System-clock and receipt batch verified against schema 6 and the running local API. Ten online tooling tests, 32 Android checks and the saved custody audit passed. All nine local rooms remain closed. The standalone bot rehearsal runs on separate scratch storage.
- Read-only Devnet check at finalized slot 534294553 saw 20 test USDC and zero lamports. No submission. Prepared an isolated partial-funding exercise in `server/tools/chain/refund-lab.mjs` for after the bot-only rehearsal. The two test processes must stay separate.
- Added six attempts to falsify a cancelled-room receipt, including a credit to an unpaid seat and a repeated settlement. Updated the diagnosis with the 04:05 UTC balance and separated phone movement evidence from the desktop path sweep.
- Bot-only clock verification passed. Four bots made 520 decisions, recorded 51 events, completed 11 checkpoints across 300 s and settled once with all 15 accounts at zero. Evidence in `art/evidence/online/maintenance/lab-bots.json`. Started the isolated two-payment cancellation test next.
- Added a focused signature reuse regression for one signature already assigned to a different job or room. Run against the unmodified worker first. See `server/tests/Divine.Tests/Chain/ReceiptConflictTests.cs`.
- The two-payment test refunded 3,000,000 and 2,000,000 units once with no reserve. All four views matched and six altered records failed. See `art/evidence/online/maintenance/refund-vm.json`. Two reuse tests reproduced delayed instead of held on the unmodified worker. Recorded the worker-conflicts decision before correcting it.
- Both worker signature cases now hold immediately, emit one alert and send nothing until an operator releases them. Added a third regression requiring a persistent mismatch to hold again on review. Run the full Debug and Release suites before switching the private API.
- All 282 Debug tests passed, including the persistent conflict on release. MatchLab Debug rebuilt cleanly. Check that every room is closed, then restart only this branch’s local API with a freshly tested Release build. Leave the SQLite database and Android build in place.
- All 282 tests passed in Debug and Release, and both MatchLab builds succeeded with zero warnings or errors. The replacement Release API listens only on loopback. Next use the updated player tools against a disposable normal-speed four-seat match. Keep all acceptance records unchanged.
- All nine rooms stayed settled after the API restart, with zero balances on schema 6. A USB digest check matched the installed Huawei build. No physical iPhone or valid Apple development signing identity was present. See `art/evidence/online/maintenance/worker-conflicts.txt` and `docs/22-diagnosis.md#receipt-conflicts`.
- The pinned Devnet genesis and the MagicBlock validator matched at 04:11 UTC. Added a network-free check for missing, malformed, inconsistent and conflicting identity responses before changing the bridge. See `server/tools/chain/validator-gate.test.mjs`.
- A synthetic HTTP 429 reproduced WRONG_VALIDATOR for an unavailable identity. Classify missing proof as retryable while refusing all disputed responses and respecting Retry-After. Recorded `docs/decisions/2026-12-17-online-validator-outage.md`.
- The offline validator checks passed after accounting for the advancing test clock. A read-only check matched the configured validator and Devnet genesis through the revised guard at 04:12 UTC. See `art/evidence/online/maintenance/validator.json` and the SDK references. No signing or submission.
- All 33 offline JavaScript bridge checks and two Python funding-guard tests passed. The documentation scan checked 7,260 relative references without missing files or anchors. The release service remains in simulated local mode.
- The same four champions finished the revised network test. All clients saw all 39 events and verified one settlement after a lost reply. Travel stalls lasted at most 2.6 s. All 15 accounts closed. See `art/evidence/online/maintenance/lab-players.json`. This is an offline test with zero acceptance credit.
- The Unity console reported zero errors or warnings before edits. Added focused checks for a late cancellation on Results or Settlement, an outstanding amount on a confirmed receipt and an individual transfer for zero payout. See `Assets/Scripts/Experience/Tests/SettlementRefreshTests.cs`.
- All four new Unity tests reproduced issues on the original client. Started an offline worker check with two deliberate incorrect checkpoint replies, an operator review and a cancellation after provisional settlement, using only the private disposable API. See `server/tools/chain/review-lab.mjs`.
- The private API re-held an unresolved checkpoint mismatch after operator release. Correcting the response and cancelling changed the four provisional amounts from 2.80 / 1.80 / 1.80 / 1.80 to refunds of 3 / 2 / 2 / 2. Four histories matched the one settlement. Evidence in `art/evidence/online/maintenance/operator-review.json`. Recorded the receipt-refresh decision before editing the client.
- Unity now rereads outcomes when proofs change and distinguishes voided credits from actual transfers in wallet and activity. The [settlement regression cases](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/SettlementRefreshTests.cs) include the four-player rehearsal amounts. Editor execution pending.
- Unity compiled with no errors. All 11 [receipt tests](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/SettlementRefreshTests.cs) passed, including exact corrected amounts, duplicate handling and invalid signatures. Full client regression pending.
- All [120 Editor](../../art/evidence/online/phone/refund/edit-mode.json) and [four Play Mode cases](../../art/evidence/online/phone/refund/play-mode.json) passed. The final console was clean. The snapshot and six Web wallet tests passed. Corrected the audit working directory and checked all [1,401 strings](../../art/evidence/online/phone/refund/strings.json). Start fresh Android, WebGL, macOS and unsigned iOS builds for this runtime change, then recheck the phone.
- The Android CLI invocation stopped before packaging because its graphics device was disabled. The last APK is unchanged. Use the installed Editor directly in batch mode so the URP depth-of-field shader is preserved. All 4,221 input hashes matched.
- Rechecked the private cancellation database. Four seats had 9,000,000 total refunds, zero placements and no wins or player totals. Found the client profile summing provisional results and added a test before changing the career calculation.
- The original career calculation counted a held result as one completed match instead of zero. The simulated control passed. Updated profile, history and pending amounts in [§17](../17-client-states-and-screens.md). The pending Android build predates this change and will stay private.
- The [operator review](../../art/evidence/online/maintenance/operator-review.json) now includes player statistics, wins and pantheon results from the original test database. The stored root matched the recorded result. All five totals were zero.
- The held-receipt test now passes. [122 Editor cases](../../art/evidence/online/phone/refund/edit-mode.json), [four Play Mode tests](../../art/evidence/online/phone/refund/play-mode.json), six browser bridge checks and the [1,403-entry string audit](../../art/evidence/online/phone/refund/strings.json) passed. The graphics-enabled build succeeded. Rebuild the release APK with the profile fix before installing, then compile WebGL, Mac and iOS from the same input set.
- Updated the [receipt diagnosis](../22-diagnosis.md#cancellation-after-a-provisional-result), §10, §15, both §17 guides, the documentation index and README. Retained the [original m9 build record](../../art/evidence/online/phone/review/build.json) with the matching phone capture.
- Android reached Gradle with input digest 0e80ca35f0c2. Start the WebGL build using the pinned wallet bridge, verify all scene imports and scan the packed files.
- The Android profile build passed signature verification with zero errors. It is private until final platform builds. Confirmed a separate iOS callback name and origin mismatch in the [SDK inspection](../../art/evidence/online/iphone/callback-before.json). Read current Phantom redirect, encryption, message, transaction and session guidance. [Decision](../decisions/2026-12-17-online-ios-returns.md). No installed wallet was opened.
- Added a request-specific [iPhone callback handler](../../client/Divine%20Eclipse/Assets/Scripts/Chain/PhantomSession.cs) using the SDK builders. Added offline return fixtures for an encrypted ticket, challenge, refusal, changed ciphertext, stale request and logout. No phone connection or signature requested.
- All seven encrypted [Phantom return cases](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/PhantomReturnTests.cs) passed in the Editor, including stale and modified returns. Check the two Android SDK serialization wrappers offline with an expired test deposit before rebuilding.
- The first mobile wrapper fixture picked up the game's Account type. Named the Solana SDK type explicitly in the Editor-only test. No runtime behavior changed.
- The Android SDK [wrapper test](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/WalletSerializationTests.cs) passed with identical 457-byte input at both boundaries. The first WebGL build verified 12 imports and 11 packed files. The shared wallet entry and test assembly changed for iOS callbacks. Run all tests together, then synchronize the same source inputs across all four release players.
- The [130 Edit Mode tests](../../art/evidence/online/phone/refund/edit-mode.json) and [four Play Mode tests](../../art/evidence/online/phone/refund/play-mode.json) passed together. The console is clear. Rechecked user-facing strings once the temporary Play Mode scene had closed. Verify the iOS methods and packed metadata during the native build. Starting the final ARM64 Android build.
- The [native product check](../../client/Tools/inspect_iphone.py) correctly rejected the earlier iOS binary for missing the new return handler. Android inputs now contain 4,227 files, hash f408db6f57f4. Check that WebGL uses exactly the same inputs.
- Android and WebGL both started from input SHA-256 f408db6f57f463f572155843e4af0037e6f1bb72a90b953d348b8ab890026568. Added the [phone protocol results](../22-diagnosis.md#phone-wallet-protocol) and remaining device checks to the guide, open items and project status.
- Compared link case with the Git index for GitHub and Linux. Corrected the lowercase `client/tools/` path to the SDK installer in [the reference table](../references/sdk-versions.md).
- Android emitted its Unity report. Start the macOS release from the same verified sources, then check codesign, the player executable and imported scenes. WebGL compression continues on its separate copy.
- The [final Android build](../../art/evidence/online/android/build.json) passed with zero errors, seven warnings and zero key matches in 1,369 files. Its digest starts with 354da2f5b6e7. A read-only treasury check at finalized slot 534302465 returned 20,000,000 test USDC units and zero SOL. The program is absent. No submission.
- The macOS Editor exited successfully. Start an unsigned generic ARM64 iOS build to verify the player, callback scheme, compiled Phantom methods and Xcode packaging. No device install or Apple account action.
- Verified the release Editor is on an unmodified Menu scene outside Play Mode. Run the combined [client test](../../client/Tools/verify_live.py) in that Editor with the Release API on a separate local port, local ledger, offline authorization and a temporary database. Preserve the earlier report and captures for comparison.
- The [macOS app](../../art/evidence/online/mac/check.json) passed strict deep signing verification with zero Unity errors and five build warnings. All 248 entries passed the plaintext key scan. iOS export contains the five PhantomSession methods. Xcode validation is pending.
- Release funding check fund-treasury-sol-004 for 2 Devnet SOL to the shared treasury and deployment payer. See docs/22-diagnosis.md. No further phone work.
- Release funding check fund-treasury-sol-005 for 1 Devnet SOL to the shared treasury and deployment payer. See docs/22-diagnosis.md. No further phone work.
- Release cutoff set for 07:40 UTC on December 18. Two funded WebGL matches from macOS now replace the 20-room target. Phone work ended. The Menu run passed through simulated settlement in art/evidence/online/unity-network.txt. Release files are in client/Divine Eclipse/Build/OnlineRelease/.
- The previous funding tool only included Phantom desktop together with a phone. W01 and W02 now select the existing browser identity with three server bots, no phone key and no armor. The funding check is offline. No deployment or ticket was sent.
- The current branch passed 282 .NET tests per configuration, 130 Unity Edit Mode and four Play Mode tests, 34 Node bridge tests and two Python funding guards. The gateway served the new WebGL files and simulated /config. See art/evidence/online/release-checks.txt, README.md and docs/devnet-evidence.md. Wallet fixes are in 9e315359.
- The ten-minute funding window ended with zero SOL at finalized Devnet slot 534305956. No deployment or paid matches were possible. See docs/devnet-evidence.md for the confirmed 20 test USDC, Phantom sign-in and shared payer. Release checks are in art/evidence/online/release-checks.txt. Local main merge only. No push.
- December 18 documentation review. Compare the release tests and Devnet receipts with the MVP checklist and player guides. Publish a single status for W01 and W02, keeping earlier rehearsals as historical evidence.
- December 18 release documentation. The status table, acceptance checklist, open items, player guides and diagnosis now separate local passes from W01 and W02. Checked 7,432 internal links and recalculated seven simulated pots from art/evidence/online/automated/local-proof.json. The read-only check at Devnet slot 534325005 found 20.00 test USDC, 0 SOL and no executable. See docs/devnet-evidence.md.

## Unity player journey · 2026-12-16

[Decision](../decisions/2026-12-16-unity-player-journey.md) · `client/game-experience` from `55005ee9`. Preserve the other checkout, server, landing page and game parameters.

Plan: build and test the mock and live boundary, then onboarding through Home, interactive training, queue and loading, match and recovery, records and guide, Timeline intro, and verification. Capture evidence under `art/evidence/ui/` and `art/renders/cinematic/`. Mark measured results separately from targets.

External operations for this pass include Git ref checks and local commits, Unity CLI, Editor and local player tests, official documentation checks, an isolated offline speech environment with model and voice dependencies, optional OFL font sources and Timeline package resolution, audio normalization and local video encoding. Keep caches and builds untracked. No push, merge, uploads or real funds.

- Read project guidance and current rules. Baseline includes shared MapPalette and the disconnect card from main. The main checkout has no tracked edits. Keep Finder files untracked.
- Shared rules: synced the server’s pure match, armor, bot and objective code without changing server files. Source check passed for simulation 179206d2c795b7e5. Unity CLI 1.3.0 baseline has 0 errors, 17 warnings, cursor 17. See client/Tools/sync_prototype.py.
- Backend model and recovery journal added. MatchRun replays player input against a fresh test bank and ledger, then invokes the server finish routine. Timeline 6.7.0 is installed. Reopened Unity in a persistent foreground process after the first detached CLI session exited. Verification pending.
- Implemented the mock wallet, queue, payment deadlines, draft, world projection, event de-duplication, simulated operator and match receipts in Assets/Scripts/Experience/Backend. Verifying against deterministic runs next.
- Four Unity Edit Mode cases passed for restart equivalence, interrupted funding, refund and abandonment. See art/evidence/ui/recovery.jsonl. Bot wins are excluded from mock pantheon rankings, following MatchDirector.
- Preparing an isolated Apple Silicon Python environment under art/.scratch/journey/voice for the local Kokoro narrator. Only synthesis dependencies and approved weights enter this cache.
- Wrapped the HTTP and WebSocket clients in LiveBackend. Added guarded adapter replacement, sequenced resumption and browser socket transport. Live profile preferences fall back to local device storage for fields the server lacks.
- Added the app page graph and guarded coordinator. Local Kokoro 0.9.4 synthesized a 4.15 s English test with the approved af_heart voice from f3ff3571 and no speech service.
- Reviewed the Unity 6000.7 runtime panel and USS property documentation. Fetching only the unmodified Cinzel and Lato fonts and their SIL OFL notices for the client.
- Seven Edit Mode tests pass, including both adapters' contract, every directed page pair and every match phase pair. See art/evidence/ui/flow.jsonl.
- Generating original key art with Blender from the four existing champion rigs and a layered procedural sky. See art/blender/scripts/journey_art.py.
- Four transparent Cycles renders and sky layers generated in Assets/Journey/Graphics. Added the English table, catalog generator, UI shell and exact six-decimal test USDC display.
- Built the launch, notice, development identity, 16-portrait profile, Home, settings and credits screens using UI Toolkit. Testing the interactive route in Play Mode next.
- License sources and project notices are in docs/art/licenses.md and the Unity catalog. Corrected two Color32 UI style conversions. The first UI test invocation reported the previous compilation failure, so checking the current console and worker status before retrying.
- The Create UI test helper opened a Save As dialog for the dedicated editor's untitled scene. Main-thread sample at Temp/EditorMain.txt. Stop only the test process for this worktree and reopen with Menu loaded. The separate Arena_MVP editor belongs to the user.
- Reopened the isolated Unity editor with a clean Assets/Scenes/Menu.unity and rebuilt Journey/Art. The temporary editor sample was cleared on launch, the dialog diagnosis is recorded above.
- Play Mode launch and simulated clicks passed once. All six ScreenCapture buffers were uniformly cyan on Metal, so those images are rejected. Testing a dedicated UI Toolkit render target with pixel inspection.
- Simulated pointer journey from Title through Home passed with six visible 1280 × 720 render-target captures. Increased title contrast, refined the eclipse artwork, tightened the tablet portrait grid and disabled optional cloud startup for offline sessions.
- Home now resolves the player's chosen champion. Rendering the 12 remaining transparent figures from existing rigs for on-demand loading, without duplicating any character models.
- Replaced the superseded Spanish menu screens with the English journey on MenuController. Kept its scene GUID, Net clients and MatchHandoff. All 16 original models now have high-resolution key art.
- The second title check found a narrow uncovered strip below the gradient. Corrected the lower edge and expanded the test fixture to actual 960, 1280 and 1560 × 720 targets with a uniform-image check.
- Play Mode passed at 960 × 720, 1280 × 720 and 1560 × 720 after the title correction. Eighteen usable captures in art/evidence/ui/{tablet,desktop,phone}. Sign-in and portrait selection use simulated input. The fixture sets completion to inspect Home separately from training.
- Added 37 interactive steps to Resources/Journey/English.txt, covering rewards, financial risk, map navigation, preparation, combat and settlement. Running offline speech and two-pass normalization through client/Tools/narrate.py.
- Offline synthesis passed. The 37 subtitle keys map to 356.6 seconds of audio at −18.50 to −17.86 LUFS. See art/evidence/ui/voice-training.json. Added the TrainingCourse actions and checkpoint restart tests.
- Ten Edit Mode tests pass including all 37 tutorial checkpoints and a caption/audio pair per line. Connecting the exercises to the arena view with held-input cancellation and controller support.
- Built the tutorial page with a live compass, target marker, action feedback, ticket and stake breakdowns, altar event IDs and a net wallet calculation. See Experience/UI/TrainingScreen.cs.
- Connected the additive Arena_MVP lifecycle and tutorial narrator to Menu. Training uses real movement, damage, XP and ability releases with isolated exercises. Checking the scene in Play Mode next.
- The dedicated editor captured the proof panel over the actual arena. The first automated pass mixed wall time and capture time and timed out at the first prompt. Aligning the recorder with Unity's fixed capture interval.
- First training pass reached Home through 37 actions on the real arena. Review found the prompt over the health panel. Split captions from the objective, made the compass interactive and moved delivery to Greek.Sanctuary.shrine.
- Re-tested the route in 4:3 through all 37 lessons. Added the original 80 s score and five synthesized cues with separate gains for music, SFX and voice. See client/Tools/journey_score.py.
- Tutorial verification passed at 960 × 720, 1280 × 720 and 1560 × 720. Recorded 8,972 frames in 373.83 s with 37 cues and matching audio and video durations. See art/evidence/ui/tutorial.mp4, tutorial-actions.txt, tutorial-capture.json and training.jsonl. Inputs are scripted, sound is mixed at recorded frames.
- Implemented wallet, armor preview, queue, champion pick, rechecked payment and reconnect-to-room navigation. Get a fresh match state before every submit, retry or leave. See Experience/Flow/Entry.cs.
- Added the wallet, activity preview, faucet and stake screen with exact test USDC input, a durability graph and three piece values. See Experience/UI/WalletAndStake.cs.
- Added matchmaking, instant bot fill, room locks and the shared funding countdown. Payment uses an explicit test wallet confirmation. See Experience/UI/RoomScreens.cs.
- 15 Edit Mode tests passed. Verified exact quotes including one micro-unit, waiting-room restart, shared deadline, declined and expired payments, locked picks, cancel and retry with a single debit. See art/evidence/ui/entry.jsonl.
- All three pre-match click paths reached a paid room. Tablet review found a control below its card and an invisible wallet activity action. Constraining the scroll regions and checking all primary buttons against the viewport.
- The second 4:3, 16:9 and 19.5:9 click pass reached confirmed payment with the controls visible. See art/evidence/ui/payment-controls.txt and */Stake-ready.jpg.
- Staged the arena gallery with the existing game prefabs and terrain. The first pass exposed an obstructed guardian and buff camp. Reframing and adding live loot and relic markers. See Assets/Editor/Journey/GuideArt.cs.
- Catalog rebuilt with 25 arena views. Loading now waits on actual Unity asset progress and mock simulation or live snapshot readiness. Starting the first Mobile-preset loading measurement in the editor.
- Standalone Play Mode stripped the Mobile and Web quality names. The first benchmark stopped without results. Settings now include explicit references to all three project render assets, following FrameReview. The benchmark checks the applied pipeline by name.
- Cold Mobile_RPAsset on M5 Pro recorded 13 frames with a 1,239.82 ms scene load spike and 494.28 ms at handoff. Baseline in art/evidence/ui/performance/baseline.csv. Preloading during stake selection and spreading actor construction across frames. Recording both intervals.
- First staged handoff took 236.0 ms for 20 actors. Found a destroyed camera reference on Editor shutdown. Guarded teardown and disabled world rendering behind the opaque loading art.
- The 4:3 loading capture now shows the real assembly counter beside the sigils and Zeus. Repeating the Mobile-preset benchmark after suppressing the hidden camera and retaining the three width captures.
- 2026-12-17 · Paid-room handoff passes at all three widths. On Mobile_RPAsset in the M5 Pro editor, warm handoff averaged 5.19 ms per frame, p95 29.79 ms, max 37.22 ms over 21 uncapped frames. Preload max 100.70 ms. Cold and warm runs are distinct. No physical-device FPS measured. See art/evidence/ui/performance/.
- Match work in progress. Added phase, minimap, provisional ledger, durability and capture views in `Experience/UI/FieldPage.cs`, with command validation in `Flow/Battle.cs`. Snapshot XP now uses the server total.
- Play Mode exercised steering, four input-blocking overlays and the preparation-to-combat transition. Tablet review found the armor row covering the location tag and credit toasts hiding the clock. Tightened the plate labels, repositioned the toast, coalesced damage audio and added a real contract acceptance check in `BattleProof.cs`.
- Tablet, desktop and phone all passed field movement, background clock and split input checks. Verified the Altar of Faith offer at combat and submitted acceptance through the UI. Final layout pass follows panel resize for the location tag.
- Match HUD passed with all three widths in Unity. The test steered Zeus 4.96 m, let four overlays block input without stopping time, reached combat and accepted an issued contract. See `art/evidence/ui/proof/battle-desktop.txt` and the three sets of `Match-*.jpg`. Guided edge cases and endings follow.
- End-state routing now separates reconnect attempts, a disconnected spectator, explicit abandonment, confirmed results and settlement status. Only a guided scenario can turn a resume timeout into automatic abandonment. See `Experience/Flow/Recovery.cs`.
- Added dedicated reconnect, spectator, sudden-death, abandonment, victory, defeat, result, cancellation and settlement views in `Experience/UI/EndScreens.cs`. Receipts preserve the original lineup. UI and restart tests follow.
- 19 of 20 Edit Mode checks passed. An idle champion reached the final defeat before the spectator check. Preserved that result case and added an early fight at the Olympus boss so separate tests cover both routes. No gameplay changes.
- 21 Edit Mode tests passed, including the Olympus encounter, final defeat, delayed and failed receipt reads, and spectator departure. The Play Mode recorder declined to start because the active scene was no longer Menu. Verify editor state before starting the ending captures.
- Ending tests passed on desktop, phone and tablet in Unity. The real mock session recovered a disconnect, switched camera after elimination, and completed one settlement after delayed and failed reads. Two more matches covered verified cancellation, voluntary departure and the Home banner. See `art/evidence/ui/proof/ending-tablet.txt` and `art/evidence/ui/recovery.jsonl`.
- History, individual results, activity, profile and rankings now use the common service boundary in `Experience/Flow/Records.cs`. The profile separates prize and reward income from returned armor, and excludes cancellations from match counts.
- The illustrated codex in `Experience/UI/Codex.cs` uses eight chapters, a shared tip catalog and the server simulation's encounter and climate data. Wallet exposure, contracts, four regional bosses, settlements and planned variants each have a labeled entry.
- Tablet Play Mode confirmed 41 illustrated codex pages, record navigation and filters, and the profile earnings calculation. Fit uncropped images between realm symbols and clarified the mainnet risk example. Rechecking all sizes in `RecordProof.cs`.
- After reframing, the record test inspected the surrounding element. Pointed it at the actual image and required the displayed illustration to be at least 160 logical pixels tall.
- Record checks passed at 960×720, 1280×720 and 1560×720. Each pass opened 41 illustrated entries, empty records, post-match receipt, all four transaction filters, profile and identity edit. Evidence in `art/evidence/ui/proof/record-desktop.txt` and the three image folders.
- Added a memory-only stage for guided chapters. The stage explicitly places participants and previews future objectives while sharing the mock combat, ticket, armor, ledger and payout routines. Isolated in `Experience/Guidance/` with no journal path.
- Added the autoplay and manual-control path for 20 guided chapters. The conductor prepares only volatile accounts, uses the regular movement and attack commands, and preserves the running match during handover. Scenario and chapter tests next.
- 59 of 62 initial guided checks passed. Corrected the Guardian target's starting health and removed entry armor from the damage interruption demonstration. The hunt credited 0.50 for its contract and 2.10 for the rival's armor. Assert the two sources separately. Autoplay also walks back after handover on a completed tick.
- All 62 Edit Mode cases passed in art/evidence/ui/chapters.jsonl. The 20 chapter runs include returning to an altar after manual movement, one copy of the earned tick and a fresh account on jump. Added menu hooks for presenter control.
- Wired the separate preview wallet, chapter picker and autoplay handover in Scripts/Menu/DemoMenu.cs and Experience/UI/Presenter.cs. Added the ticket and carried count to the exit prompt. Checking Unity controls and layout.
- Tablet pilot passed. Play Mode recorded a 6.05 m detour, return to the same spot with one credit, a timed-out proposal and the 0.48 test USDC share. See Editor/Journey/DemoProof.cs. Added disconnect boundary checks and resolved combat deaths before an expiry can claim a forfeit.
- All 70 Edit Mode checks passed. See art/evidence/ui/chapters.jsonl for the 59, 60, 61 and 65 second boundaries and elimination before expiry. Recording every chapter through the presenter with no chosen outcomes.
- First full tablet playback finished in 4,418 capture steps. Review found a hidden practice forecast and phase timing after guided chapter skips. Moved player alerts into the visible stack, synchronized the preview clock and routed autoplay through the arena NavMesh. Added rendered HUD assertions and a forced-case tour in Editor/Journey/.
- The revised 70/70 edit checks passed. Unity was still restoring its test scene when the first forced-case capture launched. Wait for the restoration to finish between Edit Mode and Play Mode and verify Menu is open.
- All 19 forced scenarios and 20 guided chapters passed on tablet. The HUD showed Lightning in 4s at 86.1 s and Outside the Eclipse at 660.5 s, with 34 and 240 s left in their phases respectively. See Editor/Journey/DemoProof.cs. Recording phone and desktop.
- All three developer-menu runs passed. See art/evidence/ui/proof/force-*.txt. Prepared the prologue script from docs/02 and original art for Olympus, Egypt, Japan and the Andes. Stage local speech takes in art/.scratch/journey/prologue for pronunciation and timing checks before import.
- Presenter tour passed on all three layouts, including automatic progression through 20 chapters, manual movement and a new 60/40 proposal after timeout. See art/evidence/ui/proof/demo-*.txt, force-*.txt and chapters.jsonl. Final NavMesh return stopped within 0.58 m of the starting point after a 6.05 m detour and preserved 50,000 base units. 72 tour and 20 developer captures per layout.
- Recorded 16 original English lines for an 80 s Timeline. Inspected pronunciation of Zeus, Ra, Amaterasu and Inti. Local Kokoro at 0.965 produced 53.18 s of narration from Resources/Journey/English.txt. Per-line loudness, model revision and digests are in art/evidence/ui/voice-intro.json. Added captions and a three-second skip guard.
- Measured playable floor height and occupancy in a temporary additive load of Arena_MVP. Added the camera, roster performances, original animated sky and firelight, and the three-track Timeline assembler for the prologue in Scripts/Menu/Prologue and Editor/Journey/PrologueCut.cs. Starting the in-engine camera review.
- Unity compiled the first cut without errors and generated TheFirstEclipse.playable with 26 shots and 16 lines at 24 fps. Added its review and skip/replay capture paths to Editor/Journey/FilmProof.cs.
- First 10 fps review reached Title at frame 800 with all 26 shots and all 16 captions. Egypt, Japan and the Andes had foreground obstructions. Adjusted mobile-safe exposure, desktop depth of field, the listener handoff and travel framing. Test alternate staging with Editor/Journey/LocationProof.cs.
- Compared 48 assemblies across 144 editor rehearsal frames. Selected an open view of the pyramid, a village square and terraced plaza. Changed the power montage to Ultimate clips and moved the audio handoff to sceneLoaded. Fail captures on a missing or duplicate listener.
- Second cut and tablet skip/replay checks passed, including the new audio guard. Inspected the location sources under art/blender/scripts and DE_*_Scenery.json for the Andean stone steps, Egyptian ford and paired torii. Revised the travel shots and retimed the matching speech.
- Third cut review confirmed clear stairs and a route beneath both torii. Shifted the Egyptian angle away from the papyrus and added footfall rings in the ford. Rechecking the controls and recording all three layouts.
- Fourth cut clears the reeds. All 26 shots and 16 cues passed, including the skip lock and Settings replay at all three widths. Recording the 1080p Timeline playback.
- Reviewing a contact sheet sampled at all 26 shots caught a torii beam entering the moving council camera. Tightened that dolly before re-export. The audio and frame lengths matched at 80.00 s.
- Six checkpoints now keep all four champions unobstructed through the shrine council. Regenerating the 1080p output from cut05.
- Timeline complete. Full decode and shot review passed for art/renders/cinematic/intro.mp4 (1,920 frames at 24 fps, 1920 × 1080, stereo AAC, 80.00 s). See contact-sheet.jpg, shot-index.json, intro.vtt and art/evidence/ui/proof/cinema-*.txt. Proceed to the English and recovery audits.
- Moved the editor smoke bridge and Sun Trial text to Resources/Journey/English.txt, including the leftover currency caption. Kept existing scene and smoke entry points intact.
- Pulled practice labels, statuses, map colors, 64 ability labels and nine creature names into the English table. Aligned the editor smoke tip with the gold square used for caches in Compass.
- ArenaHudStates passed pointer, drag, selection, movement, combat, defeat and retry. Review exposed an off-screen map caption. Wrapped the color key, added D-pad practice input and fixed Cancel while a menu button has focus. Retesting.
- Static scan matched every ability to champion and slot, and every WAV to its subtitle. Added controller-cancel, 16-portrait traversal and safe-width assertions to the Play Mode checks.
- All four Play Mode UI checks passed. The color key now fits the practice panel, with balanced lines. See art/evidence/ui/arena-controls.txt, journey-controls.txt and strings.json. Next verify full relaunch, replay equivalence and live routing.
- Added 15 disk checkpoints for a fresh-process test. An uninterrupted reference run covers tutorial progress, bot fill, intent and timeout, paid movement, missing commands, combat, settlement, retries, refund, queue reuse and voluntary exit. Running the same-process rehearsal first.
- All 15 disk snapshots matched in-process. Longest reconstruction was 809 ms. Added a real-time replay budget, preserved placement at combat death, and read protected armor from the ledger when resuming an abandonment. Verifying against the original snapshots.
- The original 15 snapshots still match after the replay change, including exactly 3,000,000 armor units preserved and 500,000 forfeited on exit. Added interrupted-save tests and a retriable failure route which preserves onboarding and active entry state.
- All 75 Edit Mode tests passed, including crashes immediately before and after an atomic payout, damaged journal fallback and retry after failed version checks. See art/evidence/ui/restarts.jsonl. Measuring frame pacing on actual Play Mode restores.
- Live regression needs a local .NET 10 SDK. Download the official Apple Silicon SDK to the ignored art/.scratch/journey/live directory, verify its SHA-512 against Microsoft release metadata, restore packages there and run an isolated checkout of the current API with a temporary SQLite database bound only to localhost. No app, server or developer profile installation.
- Microsoft .NET SDK 10.0.405 verified and unpacked only in the ignored scratch path. Building a git archive of 55005ee9's API and engine-free arena sources for a loopback integration check.
- Restoring paid combat, completed settlement and forfeit passed at three widths. The desktop rehearse had p95 below 8 ms and the separate phone and tablet layouts on this Mac reached 39.45 ms p95. See performance/restart-*.csv. Cross-process proof will follow in batch mode. The unchanged API mirror built with zero errors and two pre-existing nullable warnings.
- Added a loopback-only Menu integration harness. It creates a fresh test player and SQLite file, chooses Live in the real debug panel, plays over a socket, reconnects and waits for the host. Only the separate test harness can advance the clock and finish its temporary room.
- The API accepted login, profile, faucet, queue, cancellation, draft and charge. The socket then reconnected repeatedly. ServerFeed preserves nested From, To and Amount in WebSocket JSON while HTTP camel-cases them. Added a shared strict integer parser for both and retrying the disposable test.
- Live loopback reached settlement with one ticket and one receipt. Fixed the live reader for nested PascalCase transfer fields in WebSocket events. Server logs showed that the client aborted sockets during teardown. Send a close frame and fail verification on any remaining realtime failure.
- Live Play Mode proof passed against the unmodified 55005ee9 API in a temporary SQLite database. Confirmed player movement, stream recovery, manual server finish, one settlement, 25 events and zero across 16 accounts. No server log failures. See `art/evidence/ui/live-api.txt` and `client/Tools/verify_live.py`.
- Added per-screen missing-content actions, guarded retries and shared busy input locks. Packaged content failures and network states can now be tested separately. Running Edit Mode regression before the screenshot matrix.
- 75 Edit Mode cases passed after the status changes. The new isolated panel pass holds each screen in loading, empty and error states with a real disposable mock account. Captures and layout diagnostics start on the narrow tablet layout.
- The tablet layout passed all 111 non-ready panel states with no measured text overflow. Added an interactive pass through consent, profile correction, settings, free practice, wallet and funding with virtual keyboard and controller events. See `Assets/Editor/Journey/ControlProof.cs`.
- Control test passed on tablet. Visual review found that the practice exit overlapped the thumbstick edge, the Connect wallet notice covered the page heading and two scrolling license headings shrank. Moved practice exit into selection and pause, pinned the modal heading and gave the future wallet explanation its own dialog. Rechecking at all three sizes.
- Matrix and controls passed at 1560 × 720, 960 × 720 and 1280 × 720 with zero Menu text metric flags. See `art/evidence/ui/proof/{matrix,control}-*.txt`. The 483 stills include 333 held status states, 15 successful retries, three Credits pages and 132 interactive captures. The controller selected Tsukuyomi and keyboard movement covered 6.05 m on tablet. Next verify Sun Trial with local-only account settings and restore the personal best.
- Prepared an additive SunTrial regression with a copied panel, scripted UI presses, real movement, delivery, timeout and a check that the original personal record remains unchanged. No scene edits.
- Sun Trial passed on all three layouts in Play Mode. Movement, pause, pickup, delivery, restart, timeout and retry preserved the original personal record. See `art/evidence/ui/proof/trial-*.txt` and `SunTrial-*.jpg`. Unity includes both MacStandaloneSupport and WebGLSupport. Plan a WebGL compilation and local browser smoke check in addition to the required macOS build.
- Started an unbroken Play Mode proof in `Editor/Journey/PlayerProof.cs`. Uses one isolated journal, authenticates through the screen, solves all lessons, queues without a fixture completion and advances the test clock to see the receipt and reopen the account.
- One account completed first launch and all 37 lessons without skipping. The same player reached the arena and received a single third-place settlement with 9 unique events. Verified the account can queue again after restart. The activity heading had less vertical space than its text metrics requested, so reserve that row and review the other interactive states.
- The guided ending flag was a label for unavailable arena data after combat. Show the real phase and keep inactive battle actions disabled. Testing two ordinary mock input paths for a first-place receipt and a time-limit finish without changing game rules.
- Tablet ordinary play passed end to end. At 960 s two champions survived, the simulation reported 900 s of arena time and the mock settled exactly once. A separate victory updated the rankings. One continuous new account completed all lessons, finished third and reopened with matching balance and the ability to queue again. See Assets/Editor/Journey/{Player,Fight}Proof.cs. Expanded layout pass running.
- The comparison gallery passed a first decode of 1,230 screenshots. Chromium on loopback found all 41 codex pages and searched for altar across training and demo views. Arrow navigation and the three-width comparison dialog also worked at 390 × 844. The former tablet ending overflow is gone. Preparing cutout and live pending-result tests next.
- Ordinary full runs, all narrative and commerce checkpoints, and the 20-chapter walkthrough passed at all three sizes. Each proof in art/evidence/ui/proof/{player,fight,tie,record,battle,ending,force,cinema,training,demo}-*.txt reports the actual actions and Menu layout diagnostics. art/evidence/ui/index.html and gallery.json index 424 views, 1,272 decoded screenshots.
- Found a Live resume path that could wait for snapshots after host play ended. Added post-combat polling during resume, an API check that goes Home and reopens the result, cutout-safe dialogs and notification placement, and a batch player build method. See Assets/Editor/Journey/{LiveProof,InsetsProof,JourneyBuild}.cs. Checking first on simulated landscape screens.
- All 33 sampled controls per layout were inside the simulated safe bounds and passed hit testing, including the stick, four actions, contracts, forge and leave confirmation. Reviewed the phone HUD and tablet atlas. See art/evidence/ui/proof/insets-*.txt and the gallery’s Safe areas collection. Next test uses the disposable loopback API to verify post-combat resume.
- The Live Menu test rejoined combat, reopened the same Ending room from Home without a gameplay snapshot, waited for the external operator and reconciled one settlement. See art/evidence/ui/live-api.txt. All 16 server ledger balances closed at zero. Running regression tests against the updated UI Toolkit hierarchy.
- 75/75 Edit Mode tests and four UI Play Mode checks passed. The UI audit covered 1,245 English entries, all 64 abilities and 53 spoken lines with no Spanish hits or missing literal keys. Prototype 179206d2c795b7e5 matched source. The gallery decoded 439 triples (1,317 images). In Chromium, all four state filters each returned 37 pages. See art/evidence/ui/{strings.json,journey.jsonl,gallery.json,arena-controls.txt,journey-controls.txt}.
- Current Mobile preset handoff in Play Mode took 95.86 ms across 21 frames with p95 16.65 ms, max 38.96 ms. The earlier stake preload had a separate 846.37 ms Editor spike, including 843.64 ms of scene deserialization. Retained both sampled runs under art/evidence/ui/performance/. Checking a clean WebGL build of the committed project in art/.scratch/journey/web. This uses the installed module and leaves the development Editor on macOS.
- Documented the adapter, state diagram, player actions, current server differences, recovery, controls and reproduction steps in docs/17-client-states-and-screens.md. Updated the gameplay script, coverage notes and index. Gameplay numbers, economy rules and service sources are unchanged. Browser verification will serve only the built Unity player on loopback.
- About to close only the dedicated clean Menu test Editor for this worktree. A fresh batch Editor will compare the 15 mock account checkpoints created earlier against continuous play before building the three-scene macOS player in the ignored Build directory.
- Unity CLI confirmed the dedicated QA Editor closed gracefully with zero unsaved scenes. The editor log ended with a package-manager EPIPE during teardown. Will check import and player build independently in a fresh process. The other open project is untouched.
- The 15 cross-process mock checkpoints all passed in Unity PID 47862, including pre/post settlement, receipt acknowledgement, requeue and missed-time recovery. See art/evidence/ui/relaunch.txt. Offline Mermaid parsing and the first local documentation link pass completed without errors. Reviewing README links with the new status next.
- macOS arm64 and WebGL builds both succeeded. See art/evidence/ui/{mac,web}-build.json. Isolated Web player check uses local Chromium, a disposable profile and the static loopback server.
- Verified the application and WebAssembly checksums and the fresh Web import. All 1,577 distinct project import requests have matching results. Build logs noted missing cloud credentials and skipped native symbol upload. See client/Tools/inspect_build.py, art/evidence/ui/{mac-check,clean-import}.json. Moved the identical, generated Unity server selection defaults to the ignored build scratch directory.
- Chromium opened the film, title, test-funds warning, new profile and tutorial. Reload returned to lesson 3. A Web Audio probe saw the correct 8.975-second line. The default page stayed at 960 × 600 on desktop and the log reported early metadata reads. Adjust only the Web player, retest the same flow and measure all three browser layouts.
- The Unity Web player template in Assets/WebGLTemplates/Eclipse now sizes the game inside the safe window from 4:3 through 19.5:9, uses the same English table and licensed font, and opts in to automatic local persistence. A Play gesture protects the first voice line in browsers that block autoplay. Web build checks pending. No landing-page changes.
- Added Web-only audio preloading of short cues, Timeline narration and the next lesson, with a generation check to discard stale decodes after a page change. Rebuild in the existing Web project to check the new input gate, audio and text. Keep both reports for comparison with the first import.
- The Web player compiler found a return statement inside the browser audio coroutine. Corrected the failure branch to yield break and retained the template's imported Unity metadata. Verifying the target again in the existing library.
- The failed Unity process exited but left a zero-byte lock marker. No Editor owns it. Verify open file handles instead of testing for the marker alone. The second compile had not started.
- Follow-up audit found a presentation issue when a player with earnings abandoned. The wallet was correct but a receipt could display the deduction twice. The statement now reconstructs the pre-forfeit subtotal from existing transfers. Added regression cases with and without an earlier share. Reopening only this branch’s QA Editor for the changed runtime and tests.
- 77/77 Edit Mode tests and 4/4 Play Mode UI tests passed. Extending RecoveryProof.cs to open the saved abandoned room’s itemized receipt in the real History UI, then checking all three sizes. Chromium confirmed the Web intro, all 16 playback starts and the three canvas dimensions.
- Restored an abandoned match at each size and opened its settled statement from History. In test USDC, 0.50 credited and forfeited, 3.00 returned, 5.00 paid and a wallet change of −2.00. No layout flags in the three captures. See art/evidence/ui/*/Detail-forfeited.jpg and proof/relaunch-*.txt. Gallery now has 440 views per size.
- The three responsive Web layouts and the compact 844 × 390 notice passed visual review. Checking the final players with the revised itemized receipt and test checkpoints. Close only the clean dedicated QA Editor. Use cached builds and keep the earlier products separate.
- Responsive Web player and browser audio checks passed. See Assets/WebGLTemplates/Eclipse, Scripts/Menu/WebAudio.cs and client/Tools/preview_web.py. Final rebuild includes the revised receipt and expanded audit.
- Apple Silicon rebuild passed with zero errors, three warnings, all scenes opened, mock as default and 15 successful cross-process checks including the updated abandoned receipt. See art/evidence/ui/mac-build.json, mac-check.json and relaunch.txt. A byte-identical auto-created package setting was moved into the ignored build cache. Checking the final Web player in a disposable local Chromium session.
- Web rebuild passed with zero errors, two warnings and the expected WASM digest. See art/evidence/ui/web-check.json. Measuring the cold additive scene load, match handoff and first 300 playable frames in isolated Mac test players using client/Tools/probe_player.py. Temporary product has a different identifier, three fresh processes and no player account or preference writes.
- Chromium at 1560 × 720, 960 × 720 and 1280 × 720 rendered the matching canvases. Inspected an 844 × 390 consent screen. All 16 intro voice lengths matched the audio manifest and the relative cue times were within 14 ms. Playback observation measured scheduled buffers, not physical speaker output. Verified normal Web sign-in, portrait selection and course entry with a disposable profile.
- The probe compiled successfully. The runner expected the ordinary product name instead of the probe name. Verified the new binary and probe source hashes before reusing that build. Browser reload restored lesson 3 and its narration. A fast correction in lesson 2 briefly kept the previous hint on lesson 3. Adding a regression test.
- Guided altar, manual movement and autoplay preserved the 0.05 test USDC tick in Chromium. The native probe initialized Metal in batch mode but Unity had no screen texture to read. Exclude that attempt. Use the same compiled probe in a temporary 1280 × 720 game window and read only its Unity render buffer.
- Reopening the Menu test Editor for a focused Play Mode regression that corrects a wrong test-funds answer before the hint expires. The three isolated native trials reached the field and saved 300 rendered frames of timings each. Inspecting Metal warnings and the captured screens.
- Play Mode reproduced the stale hint in all three layouts before the fix. Clear the tutorial hint on success. Native captures revealed a shader variant issue on Metal. The menu let people choose quality levels excluded by the build target. Keep the selectable levels at build time, preserve the platform defaults, and check the saved map before each player build.
- Post-fix test suite passed 77/77 Edit Mode and 4/4 Play Mode tests. JourneyHudStates exercises an immediate correction and checks that neither the success state nor the next question shows the old hint. See art/evidence/ui/play-tests.json. The build guard identified the previously excluded Mobile preset and passed after the change, with all platform defaults unchanged.
- The corrected release source is 89d63132. Running a separate instrumented client on this revision. Reuse the previous probe’s isolated import cache via copy on write. Save the Mobile, Web, Desktop and return-to-Mobile frames and reject Metal skipped draw calls, exceptions and shader errors. Use the isolated Web cache for the updated WebGL build.
- The first instrumented build of 89d63132 passed the renderer guard, then the test stopped at the stage wait limit. Add elapsed-time and failure diagnostics before repeating. Rebuilding the uninstrumented Mac player with the corrected Settings, retaining the previous app separately.
- The native build refreshed generated URP prefilter fields. The isolated probe uses only the recorded Git revision, independent of those generated changes. Use the exact archived project for the timed diagnostic.
- Three instrumented runs with all four preset transitions passed without skipped draws in 89d63132. Native uncapped frame 21 cost 56–210 ms. Adding temporary, timed markers to the ignored copy to separate model creation, HUD and first-camera costs. Preserve the normal client and the results of the three initial captures.
- The isolated timing trace placed the camera, first visible poses and HUD on the same frame. Testing actor placement per frame, one camera pass under the existing opaque loading screen and separate pose and UI work. Compare fresh player processes before applying a change.
- The revised Mac and Web builds both passed with their expected digest. Three matching copies of Mobile_RPAsset and Web_RPAsset have the same new shader prefilter fields. Rechecking Web activation, quality settings, audio and correcting an answer using a local, temporary Chromium profile.
- Two paired traces per variant measured 52.2–52.3 ms peak originally, 23.3–23.4 ms with camera warmup and 18.1–18.8 ms with both UI frames separated. Apply the third layout and verify the committed build. The browser played all 16 cues. Replaying the intro with the Desktop preset exposed a stripped Gaussian depth-of-field shader. Retain that effect via a serialized prologue volume and check the shader compiler report.
- Confirmed zero Gaussian shader programs on both previous builds. Assembled the four-component lens asset through Unity, validated it on Metal and added a build-log regression check. Rebuild the Mac probe, the Web player with graphics enabled, and Mac distribution app in the test checkout.
- 77 Edit Mode and 4 Play Mode tests passed after staging. The compiler retained seven Web Gaussian programs. Replaying the affected camera, mock, combat and demo paths. Preserve the original Metal failure, baseline and six controlled traces in art/evidence/ui/performance. Rerun the isolated local API against the new attachment sequence after the mock replay.
- WebStage compiled with zero errors. Check the distributed files against their build digests. Exercise first launch, responsive settings, Desktop replay, tutorial recovery, Web Audio, manual takeover and emulated touch on the new local Web build.
- Updated live loopback passed. The champion moved 2.12 m, resumed from sequence 7, and received one settlement. After 25 ledger events all 16 remaining pots and player balances in the match were zero. See art/evidence/ui/live-api.txt. Recheck actor load progress and the transition at three widths.
- Replayed all 20 chapters and the manual control handoff. Cinematic controls and the 5,280-frame player journey passed again. Each layout passed from the first actor through the arena. Run the uncapped Editor sample separately from image capture.
- Mobile Editor handoff passed in 24 frames with 16.09 ms p95 and 30.08 ms maximum. Report the preceding scene preload separately. The 16 Web Audio cues completed within 26 ms of relative film timing. Desktop replay showed zero browser warnings. Closed the saved Menu test Editor and started a verified Mac build with 15 checkpoints.
- Mac and Web distribution checks passed. The Mac build retained 12 Gaussian shader programs. Preserved the 15 fresh restart results, 24-frame loading progress at each layout and the rerun scenario logs. The generated dedicated-server editor settings matched the initial generated copy, so they remain outside the tracked project.
- A touch-capable Chromium context (844 × 390, 2× pixel ratio) reached sign-in and accepted text. Each Unity canvas touch edge raised SuspendError, matching Unity issue 28227. Test a Web-only promise-aware touch call with the bundled Emscripten compiler in the ignored cache, then repeat touch and mouse checks without editing the SDK.
- The isolated asynchronous touch probe received two starts, ten moves and two ends with no page errors. The compiler hook binds one promise-aware handler per touch registration. Build only the affected Web player and test its rendering and gestures. The final separate Metal probe passed all 12 quality captures. The three handoff maxima were 18.106, 17.359 and 17.270 ms.
- Reviewed all 12 final native captures and verified their source and probe hash. The complete transition report, trace comparison, per-frame logs and preset images are in art/evidence/ui/performance. Of 72 sampled handoff frames, five exceeded a 60 Hz interval and none exceeded a 30 Hz interval.
- Web-only callback fix passed the compiler. Confirming the resulting Web build and starting the localhost browser test with a clean profile.
- Unity Web touch regression passed on Chromium with JSPI enabled. At 844 × 390 CSS pixels and 2× pixel ratio the canvas received 15 starts, 12 moves, 15 ends and no cancels. The user-activation button, name entry, demo switch, drag away from the altar and return to autoplay were visible. No console warnings or page errors. Recorded in art/evidence/ui/browser. Recheck the mouse and keyboard path on the same build.
- The 1,320 captures and both entire movie and audio streams decoded. English audit passed 1,246 entries, 64 abilities and 53 narration hashes. Removed indentation on two empty C# lines including one from generated code. Snapshot 179206d2c795b7e5 verified. The Unity source matches the built version ignoring whitespace.
- The touch-enabled build passed a second mouse and keyboard run, including the 16 timed intro cues, Desktop replay, all widths, onboarding correction, IndexedDB restoration, and the guided 0.05 test USDC tick and manual handoff. Preserved 45 browser captures and cue timings in art/evidence/ui/browser. Stopping the isolated browser and preview after reviewing the final captures.
- Browser and editor QA sessions closed cleanly. Linked the Mac and Web build receipts, controls, recovery, shader test, physical-device limits and timing evidence from §17 and the README. Audit local links, repository scope and the final evidence before committing.
- The final independent audit passed 77 Edit Mode tests, 4 Play Mode tests, 45 scenario reports, 15 cross-process cases, both player hashes and 6,405 local links. Checked the identities of the three temporary native probe archives and their closed test projects. Clear only those duplicate archives and generated Library caches. Preserve test receipts and the normal Unity project and builds.
- Final review · 2026-12-17. Committed native and browser results in b2185fe3 and cleared the three temporary test project caches. Normal client code has no changes since the tested Web build beyond empty line indentation. All player paths, QA evidence and controls are linked in [§17](../17-client-states-and-screens.md#verification-results). The physical-device and live service limits are listed there. Local branch only.

## Presentation polish · 2026-12-16

[Approved brief](https://chatgpt.com/space/page_e993cd6605488191b1ff6da093141163) · Local branch `art/presentation-polish` from `origin/main` at `e3036ee2`. The two pre-existing user settings stay outside all commits.

**Current results** · [Checklist and limits](qa-report.md#presentation-checklist) · [Terraces](qa-report.md#andean-ridge) · [Roster](qa-report.md#champion-identities) · [Rig contacts](qa-report.md#contacts-and-shadows) · [Camera comparisons](qa-report.md#editor-rendering) · [Builds](qa-report.md#import-and-regression)

The [manifest](asset-manifest.md) and [checklist](#checklist) track the current assets. The chronological log below includes earlier failures and measurements taken before the fixes.

The plan was to record references and the 160 m baseline, rebuild the south, calibrate Horus and Raijin, update the roster, verify contact and collisions, add motion and weather, polish ambient life, profile three presets, then verify import and Mac play.

External operations for this pass include consulting public sources, checking the CLI, communicating with the project Editor, running Blender with graphics access, Unity imports, rendering, light and navigation bakes, Play Mode, isolated batch Editors and local Mac builds. These may write normal application caches, preferences and logs. Keep builds and raw logs in ignored storage. No uploads, asset downloads, push or merge.

- Verified the branch base and prior [practice evidence](qa-report.md#local-practice). User settings hashes begin `ef1b27b1` and `6e3b3ed3`.
- Recorded the [decision](../decisions/2026-12-16-presentation-polish.md), [sources](references.md) and [style rules](style-guide.md). Saved the [prior Inca views and roster](../../art/renders/Presentation/Before/) and [Mobile baseline](../../art/evidence/Presentation/Before/Mobile.json). CLI 1.3.0, Unity 6000.7.0f1 in Edit Mode, console cursor 158, no current errors.
- The isolated baseline completed 11 views per renderer and 600 populated frames each. [Desktop](../../art/evidence/Presentation/Before/PCCrowd.csv) reached 472 draws, [Mobile and previous Web](../../art/evidence/Presentation/Before/MobileCrowd.csv) reached 276. Updated [catalog parsing](../../art/blender/scripts/catalog.py) to tolerate non-ability glossary tables. The [road graph](../../art/blender/scripts/routes.py) passes its connectivity and level platform checks.
- Exported the 7.2 m ridge terrain and original road mask. The first gate export stopped in the textile generator before writing any Inca modules. Renamed a local coordinate that shadowed the atlas array. [Generator](../../art/blender/scripts/form.py).
- The second textile export passed. Replaced the stepped [sanctuary](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Sanctuary.fbx), gate, wall and altar. [Shared masonry](../../art/blender/scripts/andes.py) uses irregular polygon boundaries and beveled joints. Added selective module import.
- The old scatter pass found only one safe building site. The revised [ridge](../../art/blender/scripts/routes.py) continues toward the mountains and frees space for the settlement while preserving both alternate routes. Recheck after assembly.
- Moving the approach alone still left only one house. Calculated explicit plots along the village road and checked them against road, objective and neighbour clearances. The southern wall now follows the ridge. [Scenery](../../art/blender/scripts/scenery.py).
- The foundation check rejected two plots next to the village center and the upper camp. Shifted both 0.25–0.28 m outward, keeping the safety margins unchanged. [Plot check](../../art/blender/scripts/scenery.py).
- The second check flagged the gap to the large hall. Moved the upper house north of the camp in local coordinates and rechecked the full footprint. [Inca placement data](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Inca_Scenery.json).
- All six homes passed the foundation check. Blender exported the [countryside](../../art/blender/source/DE_Inca_Countryside.blend) with 147 placements and 114 blocking pieces. Regenerate the terrain and run the navigation checks against this revision.
- The [terrain](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Eclipse_Layout.json) exported 153 roads and 143 sites. [Amaru](../../art/evidence/Practice/Guardians/Amaru.json) exported with 12,680 triangles, one 1024 atlas, one material, feline head and stone and gold scales. Unity reported a clean scene and no compilation errors before import.
- Unity played all [49 creature clips](../../art/evidence/Practice/Guardians.csv). [Ridge01](../../art/evidence/Practice/Ridge01.txt) had 1,704 complete paths but four direct capsule traversals failed on the steep forest and ford shoulders. Eased local relief, preserving the ridge and all six stairs. Rebake required.
- [Ridge02](../../art/evidence/Practice/Ridge02.txt) cleared 152 trails. At (−42.24, −41.42) a clear 0.16 m step sampled behind the actor across the Egyptian seam. Added a shared level approach before the slope on both diagonals.
- [Ridge03](../../art/evidence/Practice/Ridge03.txt) passed 1,704 routes and all 153 direct traversals, 160 × 160 m. Reviewed five working views. Improve the pale stair edges, rectangular road joints, dark lintels, visor-like cornice and isolated forest crowns. Preserve tested corridors.
- Reviewed the [revised views](../../art/renders/Presentation/Ridge/) and [Amaru](../../art/renders/Practice/Guardians/Amaru_Idle.png). [Ridge04](../../art/evidence/Practice/Ridge04.txt) again passed every path and direct trail. [Terrain and encounter probes](../../art/evidence/Practice/Rules.txt) passed 45 cases. Save the final playable scene, shared materials, NavMesh and lightmaps together after the lighting and display passes.
- Horus and Raijin calibration started. The original [faces](../../art/renders/Presentation/Before/Portraits.png) share eye and jaw shapes. Keep 22 Humanoid mappings and add helper sockets for bilateral grips and secondary motion. Original Raijin had 14,946 triangles.
- The first calibration found bracer and pommel intersections in the run and drum contact exceeding the playing surface. Widened arm clearance, corrected the tip target and expanded the [intersection audit](../../art/blender/scripts/audit.py) to include each palm and both sockets. Retest before export.
- Second calibration removed Horus’s bracer hits. The expanded check caught a small finger chord inside both handles and Raijin’s rear swing touched the two lowest drums. Adjusted the finger curl and swept the lower rack backward. [Fittings](../../art/blender/scripts/fittings.py).
- Calibration three had zero flagged body or prop pairs across the Blender frame samples. Horus measured 12,332 triangles and Raijin 14,860. [Importer](../../client/Divine%20Eclipse/Assets/Editor/Art/ArtPipeline.cs) now retains helper curves and tests keyframe reduction against Humanoid contact.
- Both playing heads met on all four programmed beats, with zero separation at release before retargeting. Smoothing the measured 93° victory wrist change and the 47° Horus transition. [Socket metrics](../../art/blender/scripts/motion.py).
- Raijin’s victory peak fell to 10.8° per frame. Horus’s basic peak dropped to 36.97° during the strike. Both checks again cleared all sampled intersections. Export the revised calibration pair and compare the skinned Unity samples.
- Unity validated [Horus](../../art/evidence/Horus-Unity.json) and [Raijin](../../art/evidence/Raijin-Unity.json) with 22 mappings, 10 states each and 0.01 mm measured stance drift. The skinned sample audit found zero tested intersections. Rendering the full animation sheets.
- Inspected both runs and basic actions in sequence. The drum ring narrowed too much at the isometric strike. Adjusted Raijin’s chest to drive a short bow through both beats. Retest the four strikes and regenerate those frame sets only.
- Both contacts now read from the three-quarter camera. Regenerated [Raijin’s basic](../../art/renders/Raijin/Motion/BasicAttack.png), H1, H2 and Ultimate and retested Unity. Both calibration sets pass the [Horus](../../art/evidence/Horus-skin.json) and [Raijin](../../art/evidence/Raijin-skin.json) skinned checks. Runtime effects and shadow evidence follow the roster.
- First roster inspection measured 9,386–14,926 triangles on 13 additional models. Correcting shoulder and bracer contacts during windup and falls, the left bracer orientation on the shield bash and staff clearance in the raised poses. [Gestures](../../art/blender/scripts/gestures.py).
- Second inspection cleared Athena, Poseidon, Anubis, Ra, Amaterasu, Inti, Viracocha, Pachamama and Tsukuyomi in Blender. Neith’s first always-visible string crossed her bracer. Reoriented the bow at rest, separated nocking from the draw and added checks for each contact. [Bow](../../art/blender/scripts/roster.py).
- Corrected the nock key to start from the neutral mesh so the held arrow and draw do not double the string displacement. Adjusted the carrying angle, draw-side elbow and two remaining wrist clearances. [Calibration source](../../art/blender/scripts/gestures.py).
- Zeus and Ares now clear the skin checks. Neith’s string stays present and no longer crosses her head. Switched the draw and recovery to continuous two-arm targets outside the torso. [IK and timing](../../art/blender/scripts/gestures.py).
- A frame sweep of Neith’s carrying pose found a continuous clear wrist path from the resting bow to the draw on the opposite side of the bracer. Retest the full mesh against these angles. [Bow motion](../../art/blender/scripts/gestures.py).
- Neith’s revised bow clears all ten Blender checks. Exported the other 13 champions for the [portrait comparison](../../art/renders/Roster/Portraits.png) and Unity skin checks.
- Unity imported 16 valid Humanoids and sampled 160 states, with 0.01–0.06 mm of stance drift. [Monochrome portraits](../../art/renders/Presentation/Profiles.png) show separate profiles. A [retargeted bash](../../art/evidence/Athena-skin.json) clipped Athena’s helm. Refit that guard, smooth two fast wrist turns and ease the Assassin’s late stride.
- Retargeted [Athena](../../art/evidence/Athena-skin.json) now clears her shield through the bash. The revised Assassin stride has zero solver overflow. Supay, Ares and Neith finished importing after their first samples, so only those three need the skin check repeated alongside the six portrait refinements.
- All 16 imported skins cleared the monitored contact pairs across all ten states. Inspected [Susanoo’s cut](../../art/renders/Susanoo/Motion/BasicAttack.png) through the fastest part of the arc. Rendering each authored frame from the final source rigs while measuring creature contact.
- Measured the prior [nine idle meshes](../../art/evidence/Presentation/Before/Rest.csv) at alternate 30 Hz frames. Both birds hovered 246–440 mm at rest and Amaru sank 15.98 mm. Correct bind positions and lock idle supports in the source before testing the terrain.
- Regenerated nine grounded creature rigs. All 49 clips now stay within 0.001 mm of the authored support height in Blender, including the deliberate lift on boss specials. [Per-creature reports](../../art/evidence/Practice/Guardians). Checking imported motion against the visible surfaces.
- Unity played [all 49 imported creature states](../../art/evidence/Practice/Guardians.csv) including four specials. Editor captures are in [Guardians](../../art/renders/Practice/Guardians). The next check measures actual skinned vertices against the arena.
- Unity rotated Athena’s bracer normal downward at impact even though the bash cleared the helmet. Measured (−0.25, −0.97, 0.00) on the forearm and (−0.19, 0.00, 0.98) at the existing left socket. Transfer the shield to the socket, then recheck attack frames. [Shield source](../../art/blender/scripts/roster.py).
- Testing the shield separately exposed contact between its old posts and the forearm. Change the mounting to a vertical handgrip in the left socket so it has a stable orientation through the cut. [Hand poses](../../art/blender/scripts/fittings.py).
- The [Unity shield bash](../../art/renders/Athena/Unity/BasicAttack.png) now faces the target. All ten states cleared the hand and shield contact checks at 12,814 triangles. Confirmed [Neith at full draw](../../art/renders/Neith/Unity/BasicAttackDraw.png) and [on release](../../art/renders/Neith/Unity/BasicAttackReleased.png). Refreshing the affected frame sheets and group captures.
- Inspected four [pantheon sheets](../../art/renders/Presentation/GreekMotion.png), common-scale [lineup](../../art/renders/Roster/ByPantheon.png) and [16 portraits](../../art/renders/Roster/Portraits.png). [7,192 frames](../../art/evidence/SequenceReview.json) match all 160 clip sheets with at least 10 px margin and identical rendered loop endpoints. Imported loop joint errors stay below 0.003 mm.
- Created [25 import-time profiles](../../art/evidence/Presentation/Supports.csv) from the rendered soles, poles, talons and coil. Sampling the original terrain plus ten visible overlays for contact while the NavMesh retains the continuous grades.
- Reassembly kept [1,704 complete paths](../../art/evidence/Practice/Contact.txt). The first independent vertex sweep found 40 creature support flags at step edges, eight toe clips during Assassin strides, and two staff tips with up to 3 mm error. Expand sole samples and fit the animal stance to the slope.
- All [744 resting probes](../../art/evidence/Presentation/Rest.csv) now pass at 0.05 mm tolerance. All [1,184 ascending poses](../../art/evidence/Presentation/Stairs.csv) pass at 0.5 mm. Test a one-byte terrain lookup per square metre to avoid repeated rays on level ground, preserving mesh queries at every elevation change.
- Indexed 11,354 flat cells out of 25,600. Repeated the complete contact and navigation sweep after optimization. The largest absolute gap was 0.0052 mm at rest, 0.0074 mm on a planted stride and 0.0038 mm at a moving staff tip. The [arena assembly](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) is ready for the lighting pass.
- The [23,954-point shell check](../../art/evidence/Presentation/Before/SunStoneAlignment.csv) found one exposed 25.81 cm box corner on the new sun stone at (8.810, −72.964). Fit its carved shape and round the trunk contacts. Preserve the other placements. The [relief meshes](../../art/evidence/Practice/MeshBakes.csv) now also have cooked collisions.
- Round trunks exposed four capsule-wide openings whose endpoints were off the coarse navigation surface. A trail at (41.76, −45.98) also stopped without a nearby solid. [Positions](../../art/evidence/Presentation/Before/Footpaths.txt). Compare finer navigation bakes, check both highland standards and keep neighboring layouts fixed.
- The 4 cm trial cleared all 1,006 open passages. Found two real narrow pairs at (13.27, −72.23) and (16.82, −35.75), both next to standards. Move only those standards with their cloth and test whether [continuous ramparts](../../client/Divine%20Eclipse/ArenaTools/Passages.cs) account for the other samples.
- Only the intended four transforms changed. Re-export [three meshes](../../art/blender/scripts/scenery.py) where grass, crops or field stones respected the adjusted pole clearances. Check the nav cell choices again on this final collision geometry.
- Compared [six navigation resolutions](../../art/evidence/Presentation/Navigation.txt) with unchanged physical geometry. Select 8 cm at 7,994 triangles. All 1,008 openings, 153 direct trails and 1,704 routes passed. The 76 gaps within the rampart were filled by their adjacent blocks.
- Saved the revised [NavMesh](../../art/evidence/Practice/Solids.txt). The saved surface passed [798 solid and 1,008 gap probes](../../art/evidence/Practice/LandingProbe.txt). [23,898 contact comparisons](../../art/evidence/Practice/SolidAlignment.csv) show no exposed collider overhang over 20 cm. All 312 [two-way seam tests](../../art/evidence/Practice/Seams.csv) passed. The scene now has 242 static receivers and 1,300 probe positions. Bake once dressing and moving cloth are final.
- The [Mobile peak shadow test](../../art/renders/Presentation/Shadows/Raijin.png) measured 29,111 changed pixels from idle to Raijin’s strike. All 16 champion renders completed. The first creature lookup used a state name instead of the imported clip name. Correct the observer and include all nine creatures.
- All 25 skinned meshes darkened the ground and changed the outline between poses. The initial fixed crop clips part of the Sphinx wing and the extended trident. Fit the review camera to projected vertices for both poses. Keep the isometric pitch, range and actual arena floor.
- The final crop follows each skinned mesh and its projected outline. All 25 [Mobile casting comparisons](../../art/evidence/Presentation/Shadows.csv) pass before the bake. [Peak attacks](../../art/renders/Presentation/Shadows/) now include the extended wing and trident. Next measure accessory motion after retargeting.
- The first spring build compiles with lifecycle warnings about the quality cache. Clear it at the Play boundary. Skin [regional textiles](../../art/blender/scripts/scenery.py) to three articulated sections with fixed suspension loops. Keep both pole and fabric transforms intact.
- The imported [three-link cloth and accessory solver](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PennantWind.cs) compile without errors or warnings. Check the twelve banner placements on the assembled arena and run the lower and higher frequency spring sweeps.
- The static scenery importer kept the three transforms but stripped skinning from the first [pennant](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Pennant.fbx). Assembly stopped before saving. Give only this cloth the Generic rig setting and verify it before reassembling.
- Both profiles passed all [64 motion sweeps](../../art/evidence/Presentation/Springs.csv) with zero hand or foot drift. Foreground roofs obscure two close views. Move the inspection lens closer, keeping its angle. Track one indexed hem vertex throughout each sample to avoid swapping cloth corners.
- Recaptured [accessory sequences](../../art/renders/Presentation/Springs/) with clear sightlines. All 12 [pole attachments](../../art/evidence/Presentation/Pennants.csv) stayed in contact. Every indexed hem moved at least 348 mm. [Solver measurements](../../art/evidence/Presentation/Springs.csv) show 24 or 60 steps per second, four or eight simulated cloth joints and one extra for Neith. The hands and feet were unchanged.
- Derived [attribute sockets](../../client/Divine%20Eclipse/Assets/Editor/Art/SupportImport.cs) on all 16 skins. A first disposable probe did not enable animation off screen and read Raijin’s idle transform instead of a strike. Enforcing AlwaysAnimate and checking the state put all eight tips within 0.3 mm of their intended points. Preserve the actual pose and make the check repeatable.
- The effects and [shared contour mesh](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/ArenaStrokes.cs) compile cleanly. Correct the camera argument to the new motion check. Use the real release values and shot speed from the saved practice configuration.
- The first [128 release samples](../../art/evidence/Presentation/Releases.csv) passed both tiers. Peak Raijin error 0.2384 mm. The south arch intruded in the preview of two descending strikes. Use an open west court for the capture, and check that a cancelled or hidden cast cannot produce a projectile.
- The west-court [release views](../../art/renders/Presentation/Releases/) now show both sky impacts. Repeated [128 checks](../../art/evidence/Presentation/Releases.csv) with cancellation and state clearing. None produced an early or retained shot. [Anubis’s full stride](../../art/renders/Presentation/Supports/) keeps the staff on the surface. No effect adds particle emitters.
- Replaced three sources of the old Olympus floor treatment. Generate [overhead thunderheads](../../art/blender/scripts/arena.py), embedded windward stones and an unmarked terrain texture. Keep the four existing 4.15 m zones and all navigation contacts.
- The first Olympus [cloud test](../../art/evidence/Practice/StormShelf.txt) retains all routes. The banks looked disconnected in the unbaked isometric view. Increase the overlapping billows and contrast, vary gust height and taper the wind strands before shooting the strike.
- Unity reimported the [cloud mesh](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Lightning.fbx) and compiled the storm observer cleanly. Check off-road samples, shelter, 1 HP protection, the separate scheduled strike and generated audio. Use clock snapshots and the saved practice settings.
- The [practice simulation](../../art/evidence/Presentation/Storm.txt) measured 1.9999% in one second, clear shelter on an actual charged trail, 1 HP during preparation and 8% at 90 s. Checked [bolt placement](../../art/renders/Presentation/Storm/Strike.png) and generated PCM. The existing arena camera had no AudioListener. Add exactly one and include it in the runtime check.
- One [arena camera listener](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaAssembly.cs) is saved. The clean compilation includes a scene validation for it. Keep [thunder PCM](../../art/evidence/Presentation/Thunder.wav) local to practice. Next verify moving shadows, vegetation, water and life in the other regions without altering their placements.
- Checked the saved [ambient inventory](../../art/evidence/Practice/Ambient.csv) before enhancing it. The old grass shader displaced roots and tips equally. Add a per-vertex flexibility channel, moving wing and petal groups, and preserve all original regional transforms and collider records.
- The placement comparison caught a reused variable in the bank generator that would have omitted three fords. Keep the original river start, mark only rock vertices and regenerate before letting Unity assemble the scene.
- The [layout comparison](../../art/evidence/Presentation/AmbientLayout.csv) now matches all 707 prior transforms and every collision definition. Added five nonblocking flight groups. Give the neutral orreries their own ring animation without moving the bases.
- The 30-group [animation check](../../client/Divine%20Eclipse/ArenaTools/AmbientReview.cs) found no visible ember pulse and reloaded wing bounds only 0.8 m wide for a 4.44 m flight arc. Mask the atlas inlay directly and reapply [shader travel bounds](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/SceneryBounds.cs) on load. Rebuild the affected prefabs and test the saved geometry.
- The ember shot, new shadows and bounds now pass. The first anchor test expected reeds and short sedge to have identical tip travel, even though [sedge](../../art/blender/scripts/villages.py) grows to 0.63 m and full flex starts at 0.809 m. Check for pinned roots and moving tips on every mesh and retain the recorded peak.
- All [30 material groups](../../art/evidence/Practice/Ambient.csv) passed paired frames, displacement bounds, root and caster checks. [Life02](../../art/evidence/Practice/Life02.txt) still reaches 1,704 routes and 153 direct trails. All 798 solids, 1,008 openings and 45 rules passed. The saved scene is staged for the shadowmask bake and display binding.
- Checked the project's two URP assets and quality map. Standalone uses PC, WebGL shares Mobile. Apply the three approved project-wide profiles through the Editor. Preserve the PC GUID for dependent scenes and renderer data. Other platform defaults and the pre-existing project and dedicated-server changes stay untouched.
- Verified the [three tiers](../../art/evidence/Presentation/Presets.csv) in memory and on disk. Unity needed a full settings save to persist the WebGL default. Both existing local files retain their original hashes. Use the saved [Progressive GPU settings](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaLighting.cs) for the mixed bake, then check receivers, the sun mask and the loaded probes before captures.
- The first mixed bake wrote three sun masks and 1,300 probes in 14.78 s. [Sightline testing](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaSightlines.cs) found 12.94% visible at the pickup (−41, 3.57, −66). The uphill tree at (−33.34, 5.91, −73.98) projected 40 triangles across it. Fit a shorter ridge tree, preserve the pickup and resample the affected navigation and light.
- The new Inca placement export changes only the overgrown tree’s scale from 1.2427 to 0.81. Regenerate the NavMesh and bake for this adjustment. The motion budget now follows the applied pipeline when Standalone Play Mode filters platform names.
- After the adjustment, [19 silhouettes](../../art/evidence/Practice/Sightlines.json) are fully visible and the [five dials](../../art/evidence/Practice/CaptureSightlines.json) retain at least 98.06%. [Navigation](../../art/evidence/Practice/Canopy.txt) remains complete. Saved [three atlases and sun masks](../../art/evidence/Practice/Lighting.json) for 242 surfaces in 16.89 s, 1,300 probes, restored all practice displays and captured [28 views](../../art/renders/Practice/Map/). Next sample the Metal renderer using a disposable checkout, local Unity caches and normal licensing.
- All [47 preview frames](../../art/evidence/Practice/EventPreviews.json) pass after the lighting and weather change. Profile pass P01 on 3df86c94 lowered fight draws in both measured tiers. Mobile exceeded budget by three draws at the Japanese altar and one to three SRP batches in several views. Trace individual Frame Debugger breaks in the existing disposable Editor before adjusting renderers. Track the old batch Editor's UPM shutdown EPIPE separately from import errors.
- P01 showed SRPBatch totals, but the initial trace had no individual draw metadata. Collect each local event after selecting its Frame Debugger limit in the scratch project. Do this after the 16 measured frames and leave the production sampler unchanged.
- P02 in the scratch project eliminated static batch overages by using identical ground finish keywords and one baked queue. The populated trace initially requested event data too early. Allow another Editor tick to retrieve the prior captured frame. Investigate the overly broad regional bounds visible from Japan.
- The separate populated trace held the simulation past its sample window while waiting for GPU data. Bound the diagnostic to five Editor ticks with practice paused. Preserve the original untimed counter windows and compare the actual camera views.
- P04 uses the [4 px matte finish](../../art/blender/scripts/arena.py), retaining zero metal and each ground material’s smoothness. In the scratch Editor, all SRP batch counts meet the previous budget. Three excess draws remain at the Japanese altar, where meshes from all five regions pass the ordinary rectangular bounds test. Add conservative view bounds and compare timed and untimed images.
- FitScenery stopped before saving. The Editor had one in-memory visibility component and zero LOD groups. Unity’s missing-component proxy passed a C# null-coalescing check. Use TryGetComponent to handle both missing and previously created groups before retrying.
- The five overview LOD groups and [62 conservative mesh bounds](../../client/Divine%20Eclipse/Assets/Editor/Art/SceneryBudget.cs) reduced the Japanese altar from 175 to 164 draws, below its prior 172. Eight paired images differed in 1–10 pixels out of 451,584. Isolate the shadow pass, repeated renders and reduced detail before accepting them.
- P05 now passes the Editor draw and batch limits in both measured tiers. All eight small image deltas disappeared with the caster set held constant. Restrict the optimization to surfaces that cannot cast in real time and verify that all views still meet the budget. The full-board overview intentionally omits only the smallest wings and petals.
- With native caster culling restored, P06 passed all Mobile views and populated fights. Keep only 37 non-casting surfaces in the custom check. Attach the fit to display installation, recheck the 30 camera pairs and verify all three profiles after a clean import.
- Final [paired visibility check](../../art/evidence/Presentation/ViewBounds.csv) passed 30 gameplay shots at 896 × 504, 37 meshes and 434 spans. The 84 m overview reduces airborne detail on 74 pixels. In the [full camera comparison](../../art/renders/Practice/Map/LandmarkComparison.png), broad green triangles on the far side of the ridge still compete with the settlement. Refine this non-traversable rock edge before the final region captures.
- The first cliff render confirmed the rough ledges read from gameplay, but green seams and slab-like wall tops remained conspicuous. Extend fitted joints over parapets and lintels, add woven accents and match the Inca court surface to the 169 mm deck. Only southern meshes change. Verify the saved collider and placement definitions before rebaking.
- Compared all 74 modules plus the southern countryside [JSON](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Inca_Scenery.json) against the last commit. Only six triangle values changed. The short plaza wall also needs a cap. Regenerate its FBX, then bake the revised stonework and inspect the resulting masks and sightlines.
- Final ridge bake completed in 12.93 s. The [arena](../../art/renders/Presentation/After/IncaIsometric.png) retains its 160 m extent, 7,994 navigation triangles and [all open routes](../../art/evidence/Practice/RidgeFinal.txt). New [inventory](../../art/evidence/Practice/Placements.json) counts 582,418 active scene triangles before culling. Recapture moving shadows, ground contact and all event previews against this bake.
- Post-bake checks passed for [25 posed shadows](../../art/evidence/Presentation/Shadows.csv), 744 resting contacts, 1,184 stair samples, 128 release trials, 64 spring sequences and all previews. Validate [12a408d3](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) in a fresh Library under ignored art/.scratch/PresentationRelease. Run local graphics batch, licensing and package cache, then separate Training and Arena macOS compilations and renderer comparisons. Use ordinary Play Mode in the existing Editor for QA, with temporary tick control. Keep both user settings out of the snapshot.
- Clean batch [import](../../art/evidence/Practice/CleanImport.json) passed on 12a408d3. [Practice](../../art/evidence/Practice/Session.txt) passed 43 checks, [field](../../art/evidence/Practice/Field.txt) passed four boss encounters and [storm playback](../../art/evidence/Presentation/StormPlayback.txt) passed 9 checks in ordinary Play Mode, including [lightning in the HUD](../../art/renders/Presentation/Storm/PlayHUD.png), actual AudioSource playback, pause, exit and restart. Recheck sweeps, seams, exits and each path with the final scene.
- Final Play Mode [open](../../art/evidence/Practice/WalkOpen.csv), [closed](../../art/evidence/Practice/WalkClosed.csv) and [restored](../../art/evidence/Practice/WalkRestored.csv) traversals passed 5,088 walks and 30 corner tests. All 128 ability casts, 798 solids, 1,008 openings, 312 crossings and 153 trail checks passed. [Raijin](../../art/renders/Presentation/After/Practice.png) showed the high ground indicator on the ridge stairs. Recheck the saved scene HUD while the isolated Mac arena player compiles.
- The [HUD play test](../../art/evidence/Practice/UIStates.json) passed. Inspected all twelve light and dark views and saved [selection](../../art/renders/Presentation/After/Select.png), [ridge](../../art/renders/Presentation/After/Practice.png) and [late Eclipse](../../art/renders/Presentation/After/Eclipse.png) Game views, the last two with staged position or clock. Restored the original tick setting, verified the saved Arena_MVP in Edit Mode and zero current console errors and warnings. The [gameplay audit](../../art/evidence/Practice/Gameplay.json) passed. The training build succeeded, pending verification alongside the arena build.
- Added a [Git layout and scope audit](../../art/evidence/Presentation/Scope.json) against e3036ee. All 116 sites, 108 road spans and 560 prior scenery positions outside the south match by coordinates, including the center. Verified 1,498 unique Unity asset GUIDs. The [contact rollup](../../art/evidence/Presentation/Contacts.json) counts four idle poses per support and staff tip at each of three sites. Verified all 25 rigs, motion and effect samples.
- Both [arena](../../art/evidence/Practice/ArenaBuild.json) and [training](../../art/evidence/Practice/TrainingBuild.json) arm64 players compiled from 12a408d3 with zero errors and two Services warnings each. Checked packed scenes and SHA-256 values. The arena contains all 137 displayed and three collider-only meshes. Profile all three pipelines in the clean copy, first 11 fixed views then 600 populated frames each. Check signatures locally, leave player builds ignored.
- Both local bundles passed macOS deep strict signature verification using the normal system signing service. The sandbox alone also rejected the old unmodified build. No re-signing or credentials used. All [33 fixed profile views](../../art/evidence/Presentation/After/) fit the corresponding draw and SRP batch ceilings. Only after those runs, copy the populated profiling fixture into the isolated Editor copy and save each tier's independent counters and samples.
- The [comparison](../../art/evidence/Presentation/Performance.csv) passed 48/48 matched views for mean and peak draws and batches. Each of the 12 [boss fights](../../art/renders/Presentation/Populated/) recorded 33 starts and 23 damage events. All six isolated profiling Editors saved complete results and returned 0. Their package helper logged a broken pipe during teardown. Verify the Mac arena in a separate ignored Build/PresentationPolish folder without replacing the earlier build. Windowed run uses the project's existing startup, which can sign in anonymously. Keep the player log private.
- Verified the [windowed arena](../../art/evidence/Practice/MacPlayer.json) from 12a408d3. The copied local bundle passed a byte check on 217 files and exited 0. Raijin reached both Shrines and Andes by keyboard, gained high ground and kept 80 XP at skip. Athena restarted with 1,050 HP and zero XP. Fix the remaining hammer emblem and nameplate crop, check the remaining Inca UI and effects against the palette, then check cast visibility with the normal practice camera. Keep the first player and its evidence separate from the next build.
- The card crop was caused by fitting a 140 px image behind an 84 px opening. Adjusting eye height in [the stylesheet](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Practice.uss) only. The [64 px grid](../../art/renders/UI/Readability64.png) also revealed pre-polish violet accents and a stepped platform under Inti’s flame. Regenerate four Andean icon sets and their effect colors, Viracocha’s fitted stone wall, Inti’s carved gnomon and Raijin’s crossed sticks. Keep all attack shapes, timing, emitters and stats.
- Regenerated [icons](../../art/renders/UI/Readability64.png), 3 seals and 16 Andean effect tints. [Unity previews](../../art/evidence/VFX/) passed 20/20 with peaks of 19–20 live particles and 8–10 overlapping layers. Check the roster with the updated styles and sample shadows in the ordinary running scene. Rebuild the affected QA sheets.
- All 48 standalone animation events on the 12 extension controllers fired at the authored keys. The Desktop [running-camera probe](../../client/Divine%20Eclipse/ArenaTools/PracticeShadows.cs) found 559–3,009 darkened pixels per pose on the court, stairs and approach with 0.73 shadow strength. The stair contrast is weak. Compare one temporary Play Mode light adjustment against the saved settings with the same framing, then restore or persist only the measured choice.
- At 0.95 sun strength with a tighter soft kernel, stair contrast increased from 559 to 919 pixels on Athena and 829 to 1,351 on Raijin. Every restored image matched the initial render. Compare the medium filter with the same power and retain the best compromise at normal distance.
- The medium kernel produced lower stair contrast than the narrow filter at the same strength. Keep the narrow soft filter on the mixed sun. While the 48 standalone preview emitters fired, Unity also reported 48 callbacks to a second Release method on DivineMotion. The practice simulation suppresses preview events. Rename its visual hook, detect errors in the standalone probe, then rerun both paths in ordinary Play Mode.
- Recompiled the release hook with zero errors. Unity saved exactly the shadow strength and soft filter fields, then its deferred Undo entry marked the scene dirty. The lighting guard correctly stopped before any probe ran. Flush the named undo record, confirm a two-field diff, and repeat the lighting and render checks.
- All 48 preview keys passed with zero captured callback errors and all 128 simulation casts passed. The [final contrast run](../../art/evidence/Presentation/GameplayShadows.csv) restored exactly, including 932/1,363 pixels on the stairs. Running the input fixture after several staged actors failed its fresh-selection precondition and eight synthetic keyboard checks. Restart Play Mode for a clean input session and check real movement again.
- The fresh input session passed all [43 keyboard and state checks](../../art/evidence/Practice/Session.txt), then [18 field checks](../../art/evidence/Practice/Field.txt) passed. The test now requires the fresh default selection before replacing evidence. Verified [128 casts](../../art/evidence/Practice/PlayCasts.csv), six live shadow comparisons, zero current errors or warnings, 47 event frames, 20 revised effect previews, 30 visibility pairs and 25 [attack shadows](../../art/evidence/Presentation/Shadows.csv). Recheck the corrected build from a new Library at art/.scratch/PresentationFinal. The gameplay script hook and actor-independent effect assets changed since 12a408d3. Reconfirm graphics counters against the recorded baseline.
- On the final controller and HUD, [ArenaHudStates](../../art/evidence/Practice/UIStates.json) passed. Reviewed [six states in light and dark](../../art/renders/Practice/HUD) including the portrait crops and Raijin’s drum mark. The offline verifier also passed all 414 field, session, rule, combat and encounter checks and both sets of 128 action cases.
- The empty-Library [batch import](../../art/evidence/Practice/CleanImport.json) of `cde116b0` exited 0 after a 206.491 s initial refresh. [Both scenes](../../art/evidence/Practice/ImportReview.json) opened with zero import errors or art warnings. Inspected [all 16 instances](../../art/renders/Practice/InArena). The two authentication warnings remain outside this pass. Refreshed the [manifest](asset-manifest.md) from 861 scene renderers and 143 site records.
- Training compilation exited 0. While the Arena build compiles, add a read-only Editor check outside Assets for vision at each landing, player and AI reach, and the actual imported animation keys. Run it against Arena_MVP in Edit Mode. The build inputs stay unchanged.
- The [read-only ridge probe](../../client/Divine%20Eclipse/ArenaTools/RidgeReview.cs) passed [192 observations](../../art/evidence/Presentation/HighGround.csv) on the saved surface. All 16 champions in both roles retain their speed and four ranges. [160 native clips](../../art/evidence/Presentation/AnimationKeys.csv) use 472,539 keys against 1,870,812 samples for dense 30 Hz float curves. This is a key count, independent of file compression or runtime memory.
- Add an optional, separate Frame Debugger pass to [PopulationReview](../../client/Divine%20Eclipse/ArenaTools/PopulationReview.cs). The generic Editor batch counter reported zero. Validate SRP flushes and dynamic batches in the populated scenes as well as the 11 fixed views. Use the disposable baseline and final snapshots only, without modifying the running project, and retain separate evidence.
- The first optional replay in PresentationBase ended on an empty event list at the spawn. No file was written. Pause the isolated Editor on the target frame and take the camera sample after the pause has settled. Keep the main profiles uninterrupted.
- Pausing before the capture succeeded on all five previous Mobile views. Frame Debugger SRP counts equaled profiler flushes. The debugger separately reports DynamicGeometry and InstancedMesh events in fights, distinct from Unity’s profiler batch categories. Check the second release window and record both kinds of observations.
- Validated [ten previous Mobile/Web](../../art/evidence/Presentation/Before/MobileEvents.csv) and [ten previous PC](../../art/evidence/Presentation/Before/PCEvents.csv) camera captures. All 20 SRP event counts match their uninterrupted samples. Nineteen dynamic batch readings repeat exactly. Use uninterrupted data for the paired performance test and keep event types separate.
- Updated the [style guide](style-guide.md), [art instructions](../../art/AGENTS.md), [open items](../11-open-items.md) and [project status](../../README.md#project-status). The generator now includes sampled contact precision, collision limits, profile comparisons, the revised [asset inventory](asset-manifest.md) and unchanged approved visual-marker wording. Hold final publication until the new builds and frame measurements finish.
- The 17.42 cm maximum in the perimeter audit belongs to a convex outcrop on a slope at (−11.529, 75.544). Test reachable approaches with the existing ArenaFooting sweep in Edit Mode and compare each physical contact against the rendered footprint in the character's standing band. Preserve the original comparison.
- Both `cde116b0` arm64 players compiled with zero errors. The [grounded contact baseline](../../art/evidence/Presentation/Before/GroundedSweeps.csv) found 0.01 mm at the original outcrop, but a 23.17 cm box corner at (16.837, 48.344) on a Greek shaft, 11 cm exposed foundation shortfall at the peristyle and 11.76 cm on central posts. Revise only collision shapes, preserve transforms and the light bake, rebake the NavMesh and re-run affected tests and the release from the corrected scene.
- The first revised shape pass reduced the Greek column contact gap to 2.24 cm, with [all 1,704 routes](../../art/evidence/Practice/Rounded01.txt). Two diagonal sweeps still diverged by 21 cm near the square plinths at (−5.57, 67.87) and (3.57, 67.87). Compare navigation resolutions on the same collision geometry before changing any bake setting.
- One of [nine bake resolutions](../../art/evidence/Presentation/RoundedVoxels.txt), 0.0625 m, passed 1,084 bidirectional openings, 1,704 NavMesh routes and 153 direct trails. Keep the documented 0.46 m physics capsule and unchanged 0.5 m navigation agent. Use the finer grid in both the incremental and clean assembly paths.
- The saved bake passed 45 terrain, 169 combat and 139 encounter checks, 192 elevation observations, eight complete AI sessions and 256 retreats. All 861 renderer entries match pre-refit data except 15 collider counts. All largest remaining tree deviations point toward the same local edge. Check the measured centerline of the two bent tree species in memory before accepting the current 8.25 cm worst case.
- All [five fitted centerlines](../../art/evidence/Presentation/TreeTrials.txt) preserve the complete graph. A 64 mm local correction gave the smallest worst case on the 122 curved trunks. The maximum over all accessible solids became 4.322 cm at a beveled Kallanka corner. Apply the same transform in assembly and prefab updates.
- Final column and tree refit preserved all 861 renderers and their lightmaps. [Contact measurements](../../art/evidence/Presentation/SurfaceFit.json) put the maximum gap at 4.322 cm over 16,940 grounded hits. [Play checks](../../art/evidence/Practice/Gameplay.json) passed 3,296 solid sweeps, 1,090 openings, 5,088 walks across three path states, 414 checks and both sets of 128 casts. Unity is back in Edit Mode, clean, with auto tick off. New physics and navigation assets require an isolated import, both Mac builds, signing verification, profiler and Frame Debugger captures and a local player check. Keep the previous generated Mac build in scratch during the replacement.
- The [clean import](../../art/evidence/Practice/CleanImport.json) at e56bde59 refreshed 1,425 distinct paths from a new Library, with zero import errors or art warnings. All 16 avatars, 160 clips, 48 preview callbacks, 64 effects, 64 icons, 74 shared modules and both scenes passed. Inspected [the 16 imported models](../../art/renders/Practice/InArena/).
- Both Mac arm64 builds passed with no errors. [Arena](../../art/evidence/Practice/ArenaBuild.json) and [training](../../art/evidence/Practice/TrainingBuild.json) each reported two isolated-build warnings. The new [pipeline instructions](pipeline.md#renderer-comparison) cover all three profiles, matched fights and independent Frame Debugger replays.
- Verified both builds and the local copy with [macOS codesign](../../art/evidence/Presentation/Signatures.json). All 217 files match. The 33 fixed views recorded 16 frames each after warmup. Added the populated test to the disposable snapshot only after import and builds finished.
- The [48 measured comparisons](../../art/evidence/Presentation/Performance.csv) passed means and peaks for draws and measured batches. In the Inca Mobile fight, draws fell from 276 to 220 at peak, while triangles rose from 415,545 to 460,002. The isolated Package Manager logged a pipe failure after the profiling counters were saved. The recorder processes returned zero.
- The [independent Frame Debugger checks](../../art/evidence/Presentation/CameraEvents.csv) matched all 50 live SRP samples at frame 30 or 78. Compared the revised boss views and the normal entrance. Running the verified local arm64 arena in a 1,280 × 720 window for both roster sizes. Keep player IDs and the Unity log out of Git.
- An earlier player was already open at the local review path. Left its result screen untouched. Close only the new QA process started from this shell and launch the identical signed snapshot at its separate path to disambiguate the windows. Keep the first launch log in ignored storage.
- The [windowed player](../../art/evidence/Practice/MacPlayer.json) at e56bde59 passed both roster sizes. Raijin reached the terraces with 11 rivals. With three rivals, Athena saw a bolt, returned to safe trail, re-entered the storm and held at 1 HP before the combat transition. Restart restored full health. Normal exit 0, no logged errors. Rechecked all 217 local bundle entries.
- Additional motion review. The resting checks cover every creature, but the moving stair captures cover champions. Use the saved arena and disposable prefab instances in Edit Mode to measure support while each of the nine creature rigs runs on the court, stairs and slope. Compare both directions to reveal downhill errors.
- The [initial travel sweep](../../art/evidence/Presentation/Before/Travel.csv) measured 398 unsupported frames of 3,354. Peaks reached 75.512 mm in tilted talons. Root rotation was counted as part of the step lift. Separate the clip’s vertical motion from the slope, then repeat the travel, attack, landing and import checks.
- Separating pose lift and slope removed all moving gaps. The [first correction](../../art/evidence/Presentation/Before/TiltCorrection.csv) also revealed a scarab shell touching the descending stair by up to 9.643 mm in three poses. Test the height of the six-legged shell against its uphill supports. All 744 rest and 1,184 moving champion readings still passed.
- The highest leg approximation left two 7.43 mm contacts and one 1.17 mm contact in the half-frame pass. Remove that exception. Raise the underside of the scarab’s low shell in the [generator](../../art/blender/scripts/creatures.py) while keeping its top, joints, texture and extent in plan. Regenerate only the scarab with Blender and reimport it with its retained bindings.
- The final [run](../../art/evidence/Presentation/Travel.csv) and [half-frame](../../art/evidence/Presentation/HalfSteps.csv) passes recorded 6,630 poses from 13 role and rig pairs with every support within 0.008 mm. All 49 creature clips, 25 peak shadows, 744 rest measurements and 1,184 moving champion poses passed again. The runtime support and regenerated scarab change the assembled player. Recheck the final production commit with a new isolated import, both players, camera comparisons, signatures and a windowed test from its own path.
- The [role summary](../../art/evidence/Presentation/CreatureTravel.json) cross-checks configured speeds and sample positions for every creature and both travel directions. Refresh the current Play Mode input and field checks after the motion correction, then return the saved arena to Edit Mode.
- The [clean import](../../art/evidence/Practice/CleanImport.json) of `4a7f9495` checked 1,425 paths with no import errors or art warnings. [Play Mode](../../art/evidence/Practice/Session.txt) passed all 43 checks and [field review](../../art/evidence/Practice/Field.txt) all 18. The editor is back in Edit Mode. After both builds exit, measure the same 11 fixed cameras, five populated routes and Frame Debugger samples for each preset on this revision.
- Added independent checks for all [67 storm samples](../../art/evidence/Presentation/Storm.csv). They confirm four frozen observations, one audio cue, one second of shelter, continuous 2% exposure and the separate 8% hit at 90 s. The windowed test will use a new ignored `Build/PresentationGrounded` path to leave the earlier local player undisturbed.
- Regenerated the [asset manifest](asset-manifest.md) after adding TravelReview. The inventory check now finds all 1,244 tracked assets and review scripts. All internal links and anchors pass across 68 Markdown files. Regenerate the report and rerun coverage against the final build evidence.
- Both `4a7f9495` [arena](../../art/evidence/Practice/ArenaBuild.json) and [training](../../art/evidence/Practice/TrainingBuild.json) players built for arm64 with zero errors. Each had two isolated Services and symbol notices. Confirm bundle identity and local signatures with macOS. Keep the new local build separate from the running player.
- Local [signatures](../../art/evidence/Presentation/Signatures.json) passed on both builds and the 217-file local copy. All three 11-camera runs exited 0. The isolated profiler’s Package Manager again reported EPIPE after writing the measurements. Run the populated camera tests in the same snapshot with the separate measurement script.
- The three fixed passes sampled 528 frames. The five populated scenarios produced 1,800 frames. Average and peak draw calls and batch counts pass all [48 comparisons](../../art/evidence/Presentation/Performance.csv). Replay samples 30 and 78 with Unity’s Frame Debugger for an independent batch comparison before starting the windowed player.
- All [50 Frame Debugger replays](../../art/evidence/Presentation/CameraEvents.csv) matched the continuous SRP counts. The primary batch counter is unavailable, so the battle comparison uses per-frame SRP flushes plus dynamic batches. Geometry cost rose in 15 views. Run the new arm64 player at 1,280 × 720 in a separate window for input, terrain and restart checks, then quit only that test session.
- In the 1,280 × 720 player, Raijin with 11 AI crossed into the Andes and reached high ground with 80 XP. Combat skip and pause showed 05:00. With three AI, Athena used Aegis Shield, left the trail and took storm damage, returned to the trail, then drew a visible bolt on re-entry. Check the health floor, defeat and restart before quitting.
- The [standalone test](../../art/evidence/Practice/MacPlayer.json) confirmed a bolt at 1 HP during preparation, defeat at 05:00 after the skip, and a fresh 1,050 HP at 00:00 on restart. The test player exited 0 with no logged exceptions or errors and 15 Unity thread finalization notices. All 217 local entries match the build. The app is in the ignored `client/Divine Eclipse/Build/PresentationGrounded/Divine Eclipse.app` directory.
- Regenerated the [QA report](qa-report.md) and [manifest](asset-manifest.md) from the final measurements. The documentation audit found 1,244 inventory items, 1,885 checklist entries and no missing local paths. The six temporary Unity projects created by this pass have no Editor locks. Release only their ignored Library caches. Keep all measurements, source, build products, logs and the working Editor’s Library.
- Finished the local pass. The final runtime revision is `4a7f9495`. Later commits cover validation, measurements and documentation. All six snapshot caches were released and the working Editor’s Library remains intact. Both pre-existing settings match the original hashes. The [scope audit](../../art/evidence/Presentation/Scope.json) and [QA checklist](qa-report.md#presentation-checklist) record the protected files and limits. Device and browser frame rates remain unmeasured. No push or merge.

## Arena practice · 2026-12-16

The [USDC design](../07-economy.md) assigns 0.10 USDC per planned loot pickup. Existing asset identifiers below remain unchanged. Practice does not pay USDC.

[Approved plan](https://chatgpt.com/space/page_90f1239e762c819190dc8c51570b0ec3) · `gameplay/arena-polish` from `5dd0f6c`. Preserve the existing preloaded asset and dedicated-server settings changes. Keep both out of commits.

[Controls](../06-match-flow.md#playing-in-unity) · [Manifest](asset-manifest.md) · [Local tests](qa-report.md#local-practice) · [Rendering](qa-report.md#editor-rendering) · [Build evidence](qa-report.md#import-and-regression) · [Remaining balance and device checks](../11-open-items.md)

Work order began with the decisions and positional audit, followed by movement, network and NavMesh, the Inca calibration, other regions and center, terrain, combat and AI, regression and evidence.

External operations planned for this pass include reading Unity documentation and architectural references, Unity CLI control of the active project, Play Mode, Editor imports, bakes, Blender factory sessions, local caches and logs, and Mac builds under ignored build storage. Use a clean ignored snapshot for batch import if the working Editor is open. No new services or art downloads. The existing SunTrial regression may use its configured Unity services. Do not push or merge.

- Checked the previous art evidence and working tree. Restore point `5dd0f6c` matches the local `origin/main` reference. See [previous QA](qa-report.md).
- Recorded [four decisions](../README.md#decision-records). Unity 6000.7.0f1 opened the saved arena with 2,257 navigation triangles, zero saved agents and zero errors. The 16 temporary preview agents left with Play Mode. CLI console cursor 1.
- Audited the original geometry and all road endpoints before fixes. [Findings and locations](movement-audit.md) · [solids](../../art/evidence/Practice/LegacySolids.csv) · [routes](../../art/evidence/Practice/LegacyRoutes.csv).
- Compiled [movement](../../client/Divine%20Eclipse/Assets/Scripts/Arena/ArenaFooting.cs) and [trail queries](../../client/Divine%20Eclipse/Assets/Scripts/Arena/ArenaMap.cs) with zero errors. Unity CLI references used here include integration-advanced.md, scripts.md, runtime.md and build-and-compilation.md, plus the installed navigation package’s NavMeshSurface.md, NavMeshAgent.md, NavMeshObstacle.md, NavInnerWorkings.md and MixingComponents.md. Play Mode sweeps follow the new bake.
- Blender initially stopped at Metal device detection in the sandbox. Confirmed no files existed, then ran with graphics access. Exported [five surfaces](../../art/blender/source/DE_Eclipse_Landscape.blend), 51,200 triangles, and a [connected graph](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Eclipse_Layout.json) with 152 segments, 141 sites and 12 start points.
- First 160 m bake reached all 1,680 pairs. Two Greek rays struck tile corners 5.25 and 6.61 m from the nearest actual edge. The Inca approach ran against a column at (4.10, −64). [First route check](../../art/evidence/Practice/FirstBake.txt).
- Moved the Inca approach and tightened voxel spacing to 0.095 m on 256-voxel tiles. The [second bake](../../art/evidence/Practice/Blockout.txt) measures 160 × 160 m. All [1,680 origin and destination pairs](../../art/evidence/Practice/Blockout.csv) and 152 centerlines passed with the movement capsule. Inspected overhead and close Inca views before dressing. Rebuilt Blender sources from parameters after a linked-library save conflict.
- The [first Inca pass](../../art/evidence/Practice/IncaCalibration.txt) reached every site but the town trail struck a wall at (13.01, −63.34). The first settlement sampler had only two homes, so the search now varies building size and extends to 18.8 m. Reviewed the stairs, village and river at player scale.
- Inca calibration complete. Moved the fitted walls clear of both trails, gave the river a visible ford and checked sunlight, stairs and crossings with [three camera views](../../art/renders/Practice/Calibration/). [Open](../../art/evidence/Practice/Inca.txt) 1,680 paths, [closed](../../art/evidence/Practice/IncaDetour.txt) 1,656, [restored](../../art/evidence/Practice/IncaRestored.txt) 1,680. The latter two checks used Play Mode with both obstacles. Console had zero errors.
- Olympus placed and checked. Widened the temple portico to clear the whole road and kept the marble roof separate for sightlines. [183 placements](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Greek_Scenery.json), [1,680 paths and 152 direct routes](../../art/evidence/Practice/Olympus.txt) passed. Inspected the whitewashed settlement and charge markings from the isometric camera.
- Japanese region assembled with the tiered keep, two torii, pine and cherry trees, pond, villages and six cover footprints. Restored the legacy Bamboo mesh byte for byte after detecting a name collision. Generator now checks legacy IDs. [Placements and named shortcut](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Japanese_Scenery.json) · [route checks](../../art/evidence/Practice/Shrines.txt).
- Built the western pylon court, obelisks, river, reed beds, palm settlement and central armillaries. Inspected both regions. All [1,680 paths and 152 direct trails](../../art/evidence/Practice/Dressed.txt) pass after dressing. Checking individual solid footprints and visible gaps next.
- Play Mode [solid sweeps](../../art/evidence/Practice/DressingAuditSolids.csv) blocked all 762 colliders. Three [gaps](../../art/evidence/Practice/DressingAuditGaps.csv) failed and three other [narrow pairs](../../art/evidence/Practice/DressingAuditNarrow.csv) measured 1.20–1.46 m. Isolate platform floors from the roof geometry before the next bake.
- Moved the three Inca buildings and gave the Japanese lanterns more clearance. New separate deck meshes keep ground rays off lintels and roofs. The second pass found one blocked approach between two Japanese cherry trees at (56.79, −52.27). Adjusting the pine beside the approach.
- The [complete repeat](../../art/evidence/Practice/Traversal.txt) passed 3,048 cardinal approaches to 762 solids and 1,066 two-way passages, including the southern Japanese gap (4.337 m). [Exits](../../art/evidence/Practice/Exits.csv) confirmed all 152 trails, nine decks and six two-way stairs. [Lighting](../../art/evidence/Practice/Lighting.json) baked three lightmaps, 257 receivers and 1,298 probes. The four event visuals, five dials and Eclipse ring are connected.
- Implemented the [plain terrain, XP and clock rules](../../client/Divine%20Eclipse/Assets/Scripts/Arena/PracticeRules.cs) and tuning container. [45 cases](../../art/evidence/Practice/Rules.txt) passed in Unity against the actual map. Combat integration and event rendering checks follow.
- Nine original [creatures](../../art/blender/scripts/creatures.py) and [49 Unity playback checks](../../art/evidence/Practice/Guardians.csv) completed. Revised the cyclops after [comparison renders](../../art/renders/Practice/Guardians/) to separate its shape from the oni. Final range 1,558–2,024 triangles for minor creatures and 8,264–10,040 for bosses.
- Unity generated the [practice defaults](../../art/evidence/Practice/Tuning.json) with all 64 names cross-checked against the glossary. Added the [36 provisional local specials](../04-pantheons-and-champions.md#provisional-abilities-for-local-practice).
- Ran [128 casts](../../art/evidence/Practice/Combat.csv) and [167 roster, damage and encounter checks](../../art/evidence/Practice/Combat.txt). All passed in isolated states. [11 rivals](../../art/evidence/Practice/Roam11.csv) and [three rivals](../../art/evidence/Practice/Roam3.csv) explored and contested bosses on the scene NavMesh. Several entered late preparation at 1 HP. Keep the approved floor and flag for playtesting.
- Before UI work, saved the scene, Editor scripts and package manifests in ignored Temp/restore/arena-practice. Unity CLI reported a stopped Editor, clean scene and cursor 10. Use Unity’s bundled UI Test Framework and existing panel theme. Planned checks use Unity 6.7 manual pages, ignored Temp/UIStates and Temp/UIReview captures, Play Mode auto tick and restoration of Editor settings.
- Compiled the practice assembly and generated the [runtime catalog](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_PracticeCatalog.asset) with 16 champions, 64 action pairs and nine creatures. The aim shader is supported. Enabled Unity’s bundled `com.unity.ui.test-framework` 6.7.0. Read Unity 6000.7 Panel Renderer, Panel Settings, Theme Style Sheet, USS properties, variables, selectors, transitions, backgrounds, elements, text, events, manipulators, 2D drawing, radial progress, Painter2D and FillGradient references.
- First HUD selection click did not change 11 to three. Added independent hit tests on the actual button bounds and an initial screen capture before retrying.
- Corrected the root size. [HUD fixture](../../client/Divine%20Eclipse/Assets/Scripts/Arena/Tests/ArenaHudStates.cs) passed all selection, preparation, skip, pause, defeat and restart interactions. Inspected the initial 10 captures. The plain grid needs stronger type and region cues. Four compact scale literals raised USS warnings.
- First design review passed. Added [original sky and engraved sun](../../art/blender/scripts/chart.py), warmer selection states, pantheon accents and clearer key labels. No new USS warnings. Improve low-contrast cooldowns, movement direction and expanded map readability on the next pass.
- Second review passed pointer drag, attack hold and both map sizes. The expanded map exposed an inverted background color axis. Aligned north with decreasing screen Y and replaced the unsupported last-child selector with a class.
- Verified [pointer and selection tests](../../art/evidence/Practice/UIStates.json) and [12 mock captures](../../art/renders/Practice/HUD/). The expanded map now matches the isometric projection. Final UI compilation, Editor errors and warnings are clear. In-scene controls are next.
- Added [actor playback](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeActor.cs), targeting contours and the scene driver. Unity reported a Color32-to-StyleColor conversion on nameplates before the scene was bound. Fixed the conversion.
- HUD fixture passed again with actor labels. The first Editor bind left an empty practice root and no saved scene change. Verified its only component was Transform. Replaced null coalescing on Unity components with TryGetComponent before binding again.
- Saved and re-read the practice panel and UXML GUIDs, catalog, camera, dials, ring and all four weather bindings in [Arena_MVP](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity). The Game view is 870 × 414. Capture selection, preparation and combat and restore run-in-background to its original true value.
- In-scene CLI captures showed distorted text although the same [mock screens](../../art/renders/Practice/HUD/) passed. Isolate the renderer and capture path in a temporary Play Mode session before accepting the screens.
- Both ScreenCapture and the Editor target showed the error with scene draws and post-processing disabled. Switching just this panel’s text generator from Advanced to Standard fixed the text in place. No font or shared theme changes. Verified 28 participants and a switch to 300 s in Play Mode.
- Verified a fresh [selection](../../art/renders/Practice/HUD/roster.png), [preparation](../../art/renders/Practice/HUD/local.png) and [combat](../../art/renders/Practice/HUD/eclipse.png) Game view. Player health changed on a rival hit, the map stayed aligned, and Unity reported zero current errors and warnings. Status effects and a full roster cast audit follow.
- All [128 Play Mode casts](../../art/evidence/Practice/PlayCasts.csv) passed with real Humanoid states and particle systems in a disposable 450 XP fixture. [Open](../../art/evidence/Practice/PracticeOpen.txt) 1,680, [blocked](../../art/evidence/Practice/PracticeClosed.txt) 1,656 and [restored](../../art/evidence/Practice/PracticeRestored.txt) 1,680 paths passed. The two closed tiles are the only excluded destinations.
- First session fixture verified both populations but its first assertion correctly failed because the preceding cast sweep had changed the selection. Run it first next time. A separate occupancy probe found zero movement in eight headings at (9, 3, −45) after the landslide. Check both pass centers at (±9, 3, −45) when carving starts.
- Landslide occupancy now uses [the obstacle sizes](../../client/Divine%20Eclipse/Assets/Scripts/Arena/ClosingPass.cs) before carving. The fixture now places one champion inside each closure and checks unobstructed exits and a nonzero cooldown at phase skip.
- From fresh selection [43 session checks](../../art/evidence/Practice/Session.txt) passed, including keyboard movement, elevated aim with zero measured offset, live weather, an occupied collapse at both passes with five clear exit headings, skip, defeat, restart and the time limit. [Session captures](../../art/renders/Practice/Session/).
- Live locomotion sweeps passed again after integration. Encounter verification found that releasing the 17-tick Chain Lightning refreshed the reveal to 2.5667 s in all ten patches. Start the window once at attack initiation and calculate deadlines in tick space. Added a simultaneous two-area lethal hit fixture for both group sizes.
- An Editor hot reload reconstructed a zero-site cache even though the JSON still contained 141 sites. Excluded that transient [map field](../../client/Divine%20Eclipse/Assets/Scripts/Arena/ArenaWorld.cs) from serialization and invalidate it when the source changes. Recheck in the same Editor without reopening the scene.
- Domain reload preserved 141/141 sites. [139 encounter checks](../../art/evidence/Practice/Encounters.txt) passed, including all ten concealment patches, setup for a 2.0000 s reveal, untracked flying shots, a shared hit at tick 23, the pre-combat health floor and 48 dash barriers. The 45 terrain, 167 combat and 128 action checks still pass. All four bosses were contested in the new 11-AI run.
- Wide review found floating pyramids, repetitive crags and a checkerboard ford. Sampled every boundary vertex before editing. [28 Inca joins](../../art/evidence/Practice/SeamsBefore.csv) stand above the neighbouring surface by up to 0.78947 m at (±33, −33). Flatten these boundaries, blend the natural soils and check the baked joins.
- Blender exported the graded slopes and [five terrain surfaces](../../art/blender/source/DE_Eclipse_Landscape.blend), new [continuous skylines](../../art/blender/scripts/horizons.py), silhouettes of pine islands and crossings along the actual path lines. All solid X and Z positions were retained. Twelve Inca props now sit at the new floor height.
- First [revised bake](../../art/evidence/Practice/Horizon.txt) reached all destinations. The isometric inspection exposed the rear plinth of the Acropolis at (−1, 71.26) and the foundation of the Sun Stone at (8, −72) far above the downhill approach. Give both a level landing and close the open outer corners of the scenery.
- The landing bake passed [all routes](../../art/evidence/Practice/Plateaus.txt). New [border checks](../../art/evidence/Practice/SeamsPlateaus.csv) found one failed crossing at (−27, −27). The navigation clearance around the outcrop at (−25.509, −28.3611) cut off the last 14 cm of the crossing. Shift the rock toward the nearest terrace.
- All [392 ground joins](../../art/evidence/Practice/Seams.csv) and [1,680 paths](../../art/evidence/Practice/Frontiers.txt) passed. The full [capsule pass](../../art/evidence/Practice/LandingAudit.txt) found three new obstructions at the south sanctuary. The new grade began 4.1 m too soon and left the back of its flat deck 1.37 m above ground. Keep the complete disk level and add a test around every deck.
- Adjusted the grade beyond the full disk and now check 72 points per deck in the [terrain generator](../../art/blender/scripts/routes.py). Re-baked navigation, lighting and displays. Play Mode verified [1,068 two-way passages and 762 solids](../../art/evidence/Practice/Traversal.txt), [309 seam crossings](../../art/evidence/Practice/Seams.csv), [all stairs and exits](../../art/evidence/Practice/Exits.csv) and [1,680](../../art/evidence/Practice/PracticeOpen.txt) → [1,656](../../art/evidence/Practice/PracticeClosed.txt) → [1,680](../../art/evidence/Practice/PracticeRestored.txt) routes with zero flags.
- Added a [player-only silhouette pass](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/DE_Silhouette.shader) to keep the champion legible behind roofs and trees. Separate labels now stack when rivals meet. The Editor warned about two material names during catalog refresh. Match the source names to their saved filenames and verify the occlusion in Play Mode.
- Fresh Play Mode passed [43 session checks](../../art/evidence/Practice/Session.txt), [128 casts](../../art/evidence/Practice/PlayCasts.csv) and all four [boss warnings](../../art/evidence/Practice/Field.txt). The silhouette changed 1,718 covered pixels and zero in the open. The first [cluster view](../../art/renders/Practice/Field/Cluster.png) showed an XP notification overlapping a name even though the five nameplates did not overlap each other.
- The peristyle now opens when the player walks beneath its roof. No HUD collisions remained, but [the cluster check](../../client/Divine%20Eclipse/ArenaTools/FieldReview.cs) counted two distant champions while a nearby name was hidden. Require all three nearby names and use the nearest available edge of a label.
- Confirmed all three crowded labels, zero overlaps with other labels or the HUD, the [roof cutaway](../../art/renders/Practice/Field/Acropolis.png), [four telegraphs and four single impacts](../../art/evidence/Practice/Field.txt). Repeated the rules and rival tests against the final terrain. The [11-rival run](../../art/evidence/Practice/Roam11.csv) contested four bosses with 224 PvP hits, and the [three-rival run](../../art/evidence/Practice/Roam3.csv) contested one with 65 hits.
- The previous Editor report has draw calls, SRP flushes and batch categories but omits total batches. Run its saved scene from `5dd0f6c` in the ignored Before folder with the same [sampler](../../client/Divine%20Eclipse/Assets/Editor/Art/FrameReview.cs) and total batch counter as this pass. Both graphics-enabled batch Editors may use Unity licensing, package caches and logs. Keep builds isolated from project settings.
- ProfilerRecorder returned zero for a generic Batches Count while the archived center reproduced 191 draw calls, 187 SRP draws and six flushes. The Editor lists counters for static, dynamic and instanced batches separately. Capture SRPBatch event counts from the Unity Frame Debugger in the isolated Editor after each timing sample. Preserve the named profiler counters separately.
- Reloaded the [three saved lightmaps](../../art/evidence/Practice/Lighting.json) and measured distinct profile contributions. The old mesh inventory also encountered a screen-space PanelRenderer. Count FBX geometry separately from panel draws. Frame Debugger target 0 had no events, so use the local Profiler connection and trigger a diagnostic render.
- The first [pixel test](../../art/evidence/Practice/VisibilityAudit.json) found two heavily obstructed silhouettes at (−63, −35) and (26, 10) and three clipped by slopes at (−39, −65), (−25, 4), (−53, 23). Move the foreground palm at (−59.64, −38.48) and cherry tree at (31.42, 5.63) and level the pickup bases. [Weather reset](../../art/evidence/Practice/AmbientAudit.json) also differed by 0.48 RGB units because wind and flight continued. Hold scenery time fixed during comparisons.
- All 19 pickups and relics passed. [Japanese, Inca and Egyptian dials](../../art/evidence/Practice/ColumnAudit.json) at (30, −6), (0, −24) and (−32, −6) lost 9–28% behind their own columns. [Inca warning contrast](../../art/evidence/Practice/WarningAudit.json) measured 0.77 RGB units at the first pass. Test new column angles, increase warning contrast and retain the original acceptance thresholds.
- Measured the [candidate rotations](../../art/evidence/Practice/AltarAngles.csv) with temporary display meshes. The selected orientations leave at least 1.44 m from the road center to each post center. Increased the visible warning fill before rebaking. All gameplay footprints and timings remain unchanged.
- Final altar rotations and warning contrast passed [AltarPass.txt](../../art/evidence/Practice/AltarPass.txt), [capture visibility](../../art/evidence/Practice/CaptureSightlines.json) ≥98.06%, [19 silhouettes](../../art/evidence/Practice/Sightlines.json) fully visible, [47 preview states](../../art/evidence/Practice/EventPreviews.json) and [1,067 gap checks](../../art/evidence/Practice/LandingProbe.txt). Frame Debugger reported locallySupported=false in the isolated batch Editor. Checking the normal Editor before choosing batch counters.
- Final layout Play Mode rerun passed [43 session checks](../../art/evidence/Practice/Session.txt), [128 live casts](../../art/evidence/Practice/PlayCasts.csv), [18 field checks](../../art/evidence/Practice/Field.txt), [762 solids and 1,067 gaps](../../art/evidence/Practice/Traversal.txt), [exits](../../art/evidence/Practice/Exits.csv) and 1,680/1,656/1,680 routes. Verified a threaded graphics Editor exposes real SRPBatch events. Rechecking the baseline with the warmed pipeline flag and scene inventory.
- The [archived scene](../../art/evidence/Practice/BeforeFrames.json) loaded in a separate Editor with the same camera sampler and Metal multithreading. All 11 Frame Debugger SRP counts matched all 176 Profiler frames. Reproduced 324,802 active triangles, 143–192 game-camera draws and 590 for the whole board. The 3-rival replay visited bosses without defeating one in three minutes. Check both populations through combat.
- Started [longer AI runs](../../client/Divine%20Eclipse/ArenaTools/Journeys.cs) with one stationary player, four different role selections and both population sizes through defeat or minute 15. Flag any rival stationary without casts or roots for eight seconds. Mac regression builds will target distinct app folders in an ignored snapshot, preserving the user's installed Editor and default build scene.
- Measured [eight baseline runs](../../art/evidence/Practice/PatrolAudit.csv) with [56 AI participants](../../art/evidence/Practice/PatrolAuditActors.csv). All four areas reached by every AI and at most 1.27 s idle. Six to nine of the twelve reached the phase boundary at 1 HP. Compare injury-aware AI movement against these cases. Keep damage, healing, cooldowns, XP and the preparation floor fixed. Added an isolated [Mac build entry](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeRegression.cs) that checks packed scene and roster dependencies.
- First retreat probe reduced low-health counts but left [two long stalls](../../art/evidence/Practice/RetreatProbeActors.csv) near (0.87, −58.71) and (0.92, −0.78) and few boss clears. Limit withdrawal to threatening players and seek an available heal. Additional tests found assisted group healing selected an enemy six meters away. Test self, near-ally and area casts independently.
- The revised support logic passed [169 combat checks](../../art/evidence/Practice/Combat.txt) and restored four boss kills per full group. Found an actual [19.77 s pause](../../art/evidence/Practice/DetourAudit.csv) in Inti’s exploration. At (27.376, −45.136) the [Kallanka trace](../../art/evidence/Practice/KallankaBefore.csv) showed the sliding capsule tangent starting just on a NavMesh edge with no physical collider in its way. Exercise the capsule along complete routes as well as calculating paths.
- The first [1,680 capsule walks](../../art/evidence/Practice/WalkAudit.csv) stopped on eight perfectly axial routes at (±0.015, 0) or (0, ±0.015). The center vertex reported a zero normal despite the nearest real NavMesh edge 4.748 m away. Offset rays by 0.5 mm and the obstruction disappeared. Keep collision casts everywhere and guard seam crossings with the nearest edge distance.
- Retained the real capsule sweep, checked zero-normal hits against the nearest edge and left a slight margin on tangential slides. [1,680 simulated walks](../../art/evidence/Practice/WalkTangent.txt), [30 exact corner crossings at all three speeds](../../art/evidence/Practice/CornerWalks.csv) and [eight longer sessions](../../art/evidence/Practice/Journeys.csv) passed. Maximum stationary interval 1.53 s. The larger trials now had four to six champions at the preparation floor. Confirm the same movement under live carving.
- Open and restored paths passed, while the [closed-path sweep](../../art/evidence/Practice/WalkSlideAudit.csv) found eight turns on the two landslide corners at (±5.345, −43.515). Verify the actual carving extent and steering distance before accepting the alternate paths.
- The Inca bend has no oversized collider. The steering code discarded a turn at (5.340, −43.530) when the center was 5 mm inside its corner, then aimed down the carved edge. Test outward corner clearance derived from the existing capsule size. Open, land, restore and walk again without changing prop dimensions or rebaking a new layout.
- The motor and navigation checks now agree for all [1,680 open](../../art/evidence/Practice/WalkOpen.csv), [1,656 carved](../../art/evidence/Practice/WalkClosed.csv) and [1,680 restored](../../art/evidence/Practice/WalkRestored.csv) paths. [1,240,302 steps](../../art/evidence/Practice/Gameplay.json), no failed destinations. Shared the waypoint logic with the regression test. Final [eight journeys](../../art/evidence/Practice/Journeys.csv) saw all 56 rivals explore four regions, a longest idle interval of 3.97 s, and three to six champions on 1 HP in the larger groups. Recorded a training best of 4.461552 s before the separate SunTrial regression.
- SunTrial [11 Play Mode observations](../../art/evidence/Practice/TrainingRegression.json) passed, including pause held over 18 frames, pickup, delivery, timeout, and both reset paths. Best remained 4.461552 s. Unity started the isolated clean import of revision 678a919 without a Library folder. The [protected file audit](../../art/evidence/Practice/Scope.json) verified 1,455 GUIDs and no missing metadata.
- The [fresh Editor import](../../art/evidence/Practice/CleanImport.json) rebuilt 1,398 distinct asset paths in 68.384 s with zero import errors, zero art warnings and two existing authentication warnings. [16 valid avatars, 160 clips, 48 authored releases, 64 effects and 64 icons](../../art/evidence/Practice/ImportReview.json). Sites and open paths matched the working Editor byte for byte. Restored Arena_MVP in Edit Mode with auto tick off.
- The [matched profiles](../../art/evidence/Practice/Comparison.csv) compare 22 Edit Mode views, each with 16 samples and a Frame Debugger capture. Recorded [28 moving material groups](../../art/evidence/Practice/Ambient.csv). To measure a populated session separately, use a temporary Editor-only probe in the isolated project after both builds. It will enter and exit local practice, capture a fixed camera target and run Unity's render counters. No project build settings will change.
- The arena app compiled with all 16 champion and nine creature FBXs, 132 arena FBXs and 64 icons. The build identified [four missing pre-baked convex meshes](../../art/evidence/Practice/OutcropAudit.json). Set convex import flags for the Greek, Egyptian, Japanese and Inca outcrops, validate every placed mesh collider and rerun the affected import and arena build. The separate SunTrial-only build succeeded with no environment assets. Preserve it and the matched frame results.
- Unity imported explicit convex collision for all four outcrops, [12 unique collider meshes and 107 instances](../../art/evidence/Practice/MeshBakes.csv). The first populated measurement stopped because Play Mode restored its own graphics tier. Select Mobile again on entry and check the pipeline after warmup. A second isolated project will verify the new importer flags and the affected Mac player.
- The Standalone target defaults to PC_RPAsset on Play Mode transition. Wait for eight frames after entry, check the actual pipeline and retain only validated Mobile samples. The original Editor stayed at its configured tier.
- Standalone excludes the Mobile quality tier even after the session starts. In the disposable snapshot only, bind the project’s Mobile_RPAsset to the current Mac tier for the populated measurement and report both names. The subsequent original Play Mode run repeated all 5,016 walks, 128 casts and 43 control checks without a failure after pre-baking.
- The isolated [final import](../../art/evidence/Practice/CleanImport.json) of dc39500 refreshed 1,398 paths in 63.974 s. Zero import errors or art warnings. Collider flags, sites and navigation match the working Editor. The [populated capture](../../art/evidence/Practice/Populated.csv) used the Mobile pipeline on the Standalone PC tier. Verified 600 frames and [10 images](../../art/renders/Practice/Populated). The isolated Package Manager logged a shutdown pipe error after the samples were written. Keep this distinct from import and build diagnostics.
- Verified [Arena_MVP](../../art/evidence/Practice/ArenaBuild.json) and [Sun Trial](../../art/evidence/Practice/TrainingBuild.json) in separate arm64 builds. Each packed just its requested scene and had zero build errors. Both reported missing Unity Services project ID and Cloud symbol credentials in isolation. The arena packed all 16 champion, nine creature and 132 scenery meshes. The collision warning is gone. The [final evidence gate](../../art/blender/scripts/practice_verify.py) also checks trail connectivity, all spawn pairs, seams, exits, visibility, ambient motion, population size and protected paths.
- Documented [how to play](../06-match-flow.md#playing-in-unity), the [36 provisional specials](../04-pantheons-and-champions.md#provisional-abilities-for-local-practice), [terrain rules](../05-map-and-eclipse.md#terrain-and-trails), [measured repairs](movement-audit.md#checks-after-rebuilding) and [balance questions](../11-open-items.md). Updated the [project status](../../README.md#project-status) and [architectural references](style-guide.md#reading-the-landscape).
- Rebuilt the [asset manifest](asset-manifest.md) from the 160 m placement, site, collider and import records. Inventory includes 178 arena models, all 141 measured sites, nine creature rigs, 49 clips, 16 occupants, interface and runtime bindings. The generator rejected missing paths and compared imported creature budgets against Blender.
- Reconciled 490,985 active world triangles plus 10 in the five capture indicators with the [scene inventory](../../art/evidence/Practice/Placements.json). Regenerated the [QA report](qa-report.md) including measurements, individual shots, encounter and UI tests, matched profiles and import records. The first successful link pass checked 59 tracked Markdown files, 4,958 local links, 156 anchors and 1,700 checklist entries.
- Checked the [rebuild steps](pipeline.md#rebuild-the-arena) against the Editor methods and extended link validation to the practice scripts and CLI probes. Before closing the pass, compare the serialized tuning with the design, check final prop alignment against the imported meshes and launch the already compiled arena player for a windowed Mac smoke test. Player startup may write normal local preferences and logs. Leave training saves, project settings and the existing Editor session intact.
- Verified route graph invariants and reproduced the design, manifest and QA tables. The active saved arena's serialized settings match [Tuning.json](../../art/evidence/Practice/Tuning.json) exactly. The link check now covers [1,204 inventory entries](asset-manifest.md), including probe files and gameplay bindings. The project remains in Edit Mode with no unsaved scene edits.
- The first [solid alignment probe](../../client/Divine%20Eclipse/ArenaTools/SolidAlignment.cs) found a 0.2995 m surface difference at (59.575, 1.068), ground 1.428 m, on the upper Japanese castle box. The base is 8.02 × 6.94 m and the upper box 6.77 × 5.57 m. Check whether any sampled difference is reachable or inside the supporting base before considering a layout change.
- Verified [23,642 samples](../../art/evidence/Practice/SolidAlignment.csv). All 47 samples on the upper castle box were inside its solid base with no NavMesh within 0.46 m. No exposed sample exceeded 0.20 m. The Greek outcrop at (−11.529, 75.544) had the largest exposed distance, 0.1742 m. Proceed to the windowed Mac check of the existing arm64 arena app.
- The [windowed Mac player](../../art/evidence/Practice/MacPlayer.json) launched and exited normally. Exercised Zeus with eleven AI and Pachamama with three, movement, discovery, a cast, map expansion, skip to 5:00 with 40 XP, pause and restart. The existing project-wide Unity sign-in ran on startup. Excluded identifiers from the observation record. No changes to authentication or services.
- Extended [checks](../../art/blender/scripts/practice_verify.py) to compare four class stat columns, 64 glossary action names, 16 MVP effect and cooldown entries, XP thresholds, encounter parameters and six Eclipse milestones against the [saved tuning](../../art/evidence/Practice/Tuning.json). All passed. The [standalone observations](../../art/evidence/Practice/MacPlayer.json) match the executable and isolated log hashes. Added the final [collider analysis](movement-audit.md#visible-supports).
- Copied the [tested arena player](../../art/evidence/Practice/MacPlayer.json) into the Unity project’s ignored `Build/PracticeArena` folder. Verified the matching contents and local code signature. The saved arena is open in Edit Mode with no pending edits. The eight survival runs ended before minute six. Check late combat separately by placing AI outside the shrinking ring on the saved NavMesh.
- Passed [256 Eclipse retreats](../../art/evidence/Practice/RingRetreat.csv). One isolated rival at a time started at each region’s boss, village, altar and central spawn at 9:00, 11:00, 13:00 and 14:45. All took damage and reached safety within 5.433 s. In the final 64 approaches, every rival reached safety before hitting the stationary champion at the relic.
- Rechecked [gameplay](../../art/evidence/Practice/Gameplay.json), [scope](../../art/evidence/Practice/Scope.json), the stored batch logs, Mac app contents and both sets of camera samples. All passed. The three temporary Editors have exited. Their generated `Library` caches under `art/.scratch/Before`, `Regression` and `BakedPractice` can be discarded. Keep their logs, app bundles and all working project data.
- Removed the three disposable Unity `Library` caches after the batch Editors exited. The working Editor’s Library, the test snapshots and the app bundles remain in place. Extended the [rebuild instructions](pipeline.md#windowed-player) with local copy verification and the late combat test.
- Completed the last local review across 59 Markdown files, 5,030 local links, 167 anchors, 1,206 inventory items and 1,703 ledger entries. Source and documentation whitespace checks passed. Only the unrelated pre-existing Unity project settings remain outside the arena commits.

## Verification snapshot · December 16 · previous 120 m art pass

- **Roster** · [16 instances and 160 clips](../../art/evidence/ImportReview.json), [48 keyed releases](qa-report.md#extended-roster), [common-scale lineup](../../art/renders/Roster/All.png). The [four MVP sets](../../art/evidence/Scope.json) remain unchanged.
- **Arena** · [Positions](asset-manifest.md#map-checklist), [lighting](qa-report.md#lighting), [open, closed and restored navigation](qa-report.md#navigation-and-sightlines) and [47 preview frames](qa-report.md#event-previews) checked. The first arena-only build prompted [28 collision import fixes](../../art/evidence/CollisionReview.json). The repeat passed.
- **Regression** · [Clean import, SunTrial and both Mac builds](qa-report.md#import-and-regression) passed. See [open issues](qa-report.md#open-issues-and-limits) for services warnings, preview assumptions and deferred physical-device profiling. Nothing was pushed or merged.

## Original MVP plan

1. Record palettes, traditional attributes and silhouette rules before modeling. Set up reproducible Blender and Editor tools.
2. Verify Zeus, including all ten motions and all UI and effects, before extending the pipeline.
3. Complete Ra, Amaterasu and Inti. Inspect renders and verify imports for each.
4. Assemble the five-region kit in Arena_MVP. Test dimensions, routes, camera and champion placement.
5. Complete the remaining effects, then icons. Check every effect against the grid.
6. Batch-import, test the unchanged training scene and build for Mac. Link measured results and any gaps.

The baseline includes unrelated Unity preloaded asset changes and an untracked dedicated-server settings folder. Exclude both from commits. Keep SunTrial, build scenes and all gameplay unchanged.

## Full roster plan · December 16

Earlier art pass on `art/full-roster` from `art/mvp-assets` at `79eca18` · started 2026-12-16 · [approved brief](https://chatgpt.com/space/page_516aed26b2888191a51ed0875012ce6d)

1. Baseline review complete. No unresolved art defects in the measured baseline. Preserve all four originals byte for byte. Keep physical device tests deferred.
2. Calibrate Poseidon against Zeus. Prove 5 m/s foot contacts, Humanoid import, ten clips, four release events, effects, portrait and rendering before scaling to eleven more.
3. Complete remaining models in pantheon batches. Verify the lineup, scale, timings, cloth clearance and each release.
4. Bake and exercise the NavMesh before adding all objectives, set dressing, regional lighting, probes and sky. Retest blocked and open layouts.
5. Add externally driven display components, Editor preview controls and captures. Measure the Editor scene and run clean import, training regression, macOS build and documentation checks.

## Operations outside the checkout

- 2026-12-16 · Close the approved plan on its existing private Page and remove the planning prefix from the task title.
- 2026-12-16 · Headless Blender runs may write temporary files and shader caches. Use factory startup, leave preferences unchanged and keep sources, exports and QA inside the checkout.
- 2026-12-16 · Check Unity CLI status, then use the installed Editor for import, tests, renders and a local Mac build. Editor sessions may refresh local licensing, caches, logs and Hub history. The existing training scene can contact its configured Unity services during regression tests. Do not change service settings, install modules or publish.
- 2026-12-16 · If Unity has the project open, use an isolated project copy under ignored build storage for batch work to avoid closing anyone’s working scene.

- 2026-12-16 · Install the Unity AI Navigation code package in this project through Unity Package Manager. It may update the local package cache. Do not install samples or assets. Lighting and NavMesh bakes may update Unity’s local GI cache. Keep scene outputs in the project.

- 2026-12-16 · For the final regression, use the existing training controls in Play Mode. The prototype reads its player preferences, syncs the recorded best and may emit its usual training diagnostics. Finish deliberately behind the existing best and check that the recorded time remains unchanged. Use an ignored project snapshot for the clean batch import. Unity can refresh its license and package cache. Build into a separate ignored directory to preserve the existing app.

- 2026-12-16 · The default Mac build includes SunTrial only. Compile Arena_MVP with a temporary scene override in a second ignored folder to check its shaders, baked resources and visual scripts in a player. Keep the build list unchanged. After QA, close only the clean batch Editor started for this pass.

## Checklist

Each entry links to its artifact or validation evidence. For example, animation rows link to the review sheet and prefab rows link to their test results. See the [manifest](asset-manifest.md) for the exact asset paths. Recheck existing files before retrying a failed operation.

| Asset | Status | Evidence |
| --- | --- | --- |
| Zeus · Source | Saved | [Zeus.blend](../../art/blender/source/Zeus.blend) |
| Zeus · Model | Exported | [DE_Zeus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Models/DE_Zeus_Humanoid.fbx) |
| Zeus · Atlas | Generated | [DE_Zeus_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Textures/DE_Zeus_Atlas.png) |
| Zeus · Avatar | Valid Humanoid | [DE_Zeus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Models/DE_Zeus_Humanoid.fbx) |
| Zeus · Controller | Played 10 clips | [Zeus-Unity.json](../../art/evidence/Zeus-Unity.json) |
| Zeus · Prefab | Instantiated | [Zeus-Unity.json](../../art/evidence/Zeus-Unity.json) |
| Zeus · Idle | Rendered | [Idle.png](../../art/renders/Zeus/Motion/Idle.png) |
| Zeus · Run | Rendered | [Run.png](../../art/renders/Zeus/Motion/Run.png) |
| Zeus · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Zeus/Motion/BasicAttack.png) |
| Zeus · H1 | Rendered | [H1.png](../../art/renders/Zeus/Motion/H1.png) |
| Zeus · H2 | Rendered | [H2.png](../../art/renders/Zeus/Motion/H2.png) |
| Zeus · Ultimate | Rendered | [Ultimate.png](../../art/renders/Zeus/Motion/Ultimate.png) |
| Zeus · HitReact | Rendered | [HitReact.png](../../art/renders/Zeus/Motion/HitReact.png) |
| Zeus · Death | Rendered | [Death.png](../../art/renders/Zeus/Motion/Death.png) |
| Zeus · Victory | Rendered | [Victory.png](../../art/renders/Zeus/Motion/Victory.png) |
| Zeus · Channel | Rendered | [Channel.png](../../art/renders/Zeus/Motion/Channel.png) |
| Zeus · Portrait | Rendered | [DE_Zeus_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Zeus_Portrait.png) |
| Zeus · Turntable | Rendered | [Turntable.png](../../art/renders/Zeus/Turntable.png) |
| Ra · Source | Saved | [Ra.blend](../../art/blender/source/Ra.blend) |
| Ra · Model | Exported | [DE_Ra_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Models/DE_Ra_Humanoid.fbx) |
| Ra · Atlas | Generated | [DE_Ra_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Textures/DE_Ra_Atlas.png) |
| Ra · Avatar | Valid Humanoid | [DE_Ra_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Models/DE_Ra_Humanoid.fbx) |
| Ra · Controller | Played 10 clips | [Ra-Unity.json](../../art/evidence/Ra-Unity.json) |
| Ra · Prefab | Instantiated | [Ra-Unity.json](../../art/evidence/Ra-Unity.json) |
| Ra · Idle | Rendered | [Idle.png](../../art/renders/Ra/Motion/Idle.png) |
| Ra · Run | Rendered | [Run.png](../../art/renders/Ra/Motion/Run.png) |
| Ra · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Ra/Motion/BasicAttack.png) |
| Ra · H1 | Rendered | [H1.png](../../art/renders/Ra/Motion/H1.png) |
| Ra · H2 | Rendered | [H2.png](../../art/renders/Ra/Motion/H2.png) |
| Ra · Ultimate | Rendered | [Ultimate.png](../../art/renders/Ra/Motion/Ultimate.png) |
| Ra · HitReact | Rendered | [HitReact.png](../../art/renders/Ra/Motion/HitReact.png) |
| Ra · Death | Rendered | [Death.png](../../art/renders/Ra/Motion/Death.png) |
| Ra · Victory | Rendered | [Victory.png](../../art/renders/Ra/Motion/Victory.png) |
| Ra · Channel | Rendered | [Channel.png](../../art/renders/Ra/Motion/Channel.png) |
| Ra · Portrait | Rendered | [DE_Ra_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Ra_Portrait.png) |
| Ra · Turntable | Rendered | [Turntable.png](../../art/renders/Ra/Turntable.png) |
| Amaterasu · Source | Saved | [Amaterasu.blend](../../art/blender/source/Amaterasu.blend) |
| Amaterasu · Model | Exported | [DE_Amaterasu_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Models/DE_Amaterasu_Humanoid.fbx) |
| Amaterasu · Atlas | Generated | [DE_Amaterasu_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Textures/DE_Amaterasu_Atlas.png) |
| Amaterasu · Avatar | Valid Humanoid | [DE_Amaterasu_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Models/DE_Amaterasu_Humanoid.fbx) |
| Amaterasu · Controller | Played 10 clips | [Amaterasu-Unity.json](../../art/evidence/Amaterasu-Unity.json) |
| Amaterasu · Prefab | Instantiated | [Amaterasu-Unity.json](../../art/evidence/Amaterasu-Unity.json) |
| Amaterasu · Idle | Rendered | [Idle.png](../../art/renders/Amaterasu/Motion/Idle.png) |
| Amaterasu · Run | Rendered | [Run.png](../../art/renders/Amaterasu/Motion/Run.png) |
| Amaterasu · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Amaterasu/Motion/BasicAttack.png) |
| Amaterasu · H1 | Rendered | [H1.png](../../art/renders/Amaterasu/Motion/H1.png) |
| Amaterasu · H2 | Rendered | [H2.png](../../art/renders/Amaterasu/Motion/H2.png) |
| Amaterasu · Ultimate | Rendered | [Ultimate.png](../../art/renders/Amaterasu/Motion/Ultimate.png) |
| Amaterasu · HitReact | Rendered | [HitReact.png](../../art/renders/Amaterasu/Motion/HitReact.png) |
| Amaterasu · Death | Rendered | [Death.png](../../art/renders/Amaterasu/Motion/Death.png) |
| Amaterasu · Victory | Rendered | [Victory.png](../../art/renders/Amaterasu/Motion/Victory.png) |
| Amaterasu · Channel | Rendered | [Channel.png](../../art/renders/Amaterasu/Motion/Channel.png) |
| Amaterasu · Portrait | Rendered | [DE_Amaterasu_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Amaterasu_Portrait.png) |
| Amaterasu · Turntable | Rendered | [Turntable.png](../../art/renders/Amaterasu/Turntable.png) |
| Inti · Source | Saved | [Inti.blend](../../art/blender/source/Inti.blend) |
| Inti · Model | Exported | [DE_Inti_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Models/DE_Inti_Humanoid.fbx) |
| Inti · Atlas | Generated | [DE_Inti_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Textures/DE_Inti_Atlas.png) |
| Inti · Avatar | Valid Humanoid | [DE_Inti_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Models/DE_Inti_Humanoid.fbx) |
| Inti · Controller | Played 10 clips | [Inti-Unity.json](../../art/evidence/Inti-Unity.json) |
| Inti · Prefab | Instantiated | [Inti-Unity.json](../../art/evidence/Inti-Unity.json) |
| Inti · Idle | Rendered | [Idle.png](../../art/renders/Inti/Motion/Idle.png) |
| Inti · Run | Rendered | [Run.png](../../art/renders/Inti/Motion/Run.png) |
| Inti · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Inti/Motion/BasicAttack.png) |
| Inti · H1 | Rendered | [H1.png](../../art/renders/Inti/Motion/H1.png) |
| Inti · H2 | Rendered | [H2.png](../../art/renders/Inti/Motion/H2.png) |
| Inti · Ultimate | Rendered | [Ultimate.png](../../art/renders/Inti/Motion/Ultimate.png) |
| Inti · HitReact | Rendered | [HitReact.png](../../art/renders/Inti/Motion/HitReact.png) |
| Inti · Death | Rendered | [Death.png](../../art/renders/Inti/Motion/Death.png) |
| Inti · Victory | Rendered | [Victory.png](../../art/renders/Inti/Motion/Victory.png) |
| Inti · Channel | Rendered | [Channel.png](../../art/renders/Inti/Motion/Channel.png) |
| Inti · Portrait | Rendered | [DE_Inti_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Inti_Portrait.png) |
| Inti · Turntable | Rendered | [Turntable.png](../../art/renders/Inti/Turntable.png) |
| Arena · Scene | Verified the 160 m playable surface | [PracticeOpen.txt](../../art/evidence/Practice/PracticeOpen.txt) |
| Zeus · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Greek/Zeus/Basic_Warning.png) |
| Zeus · Basic · Icon | Sprite 256 px | [DE_Icon_Zeus_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_Basic.png) |
| Zeus · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Greek/Zeus/H1_Warning.png) |
| Zeus · H1 · Icon | Sprite 256 px | [DE_Icon_Zeus_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_H1.png) |
| Zeus · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Greek/Zeus/H2_Warning.png) |
| Zeus · H2 · Icon | Sprite 256 px | [DE_Icon_Zeus_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_H2.png) |
| Zeus · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Greek/Zeus/Ultimate_Warning.png) |
| Zeus · Ultimate · Icon | Sprite 256 px | [DE_Icon_Zeus_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Zeus_Ultimate.png) |
| Poseidon · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Greek/Poseidon/Basic_Warning.png) |
| Poseidon · Basic · Icon | Sprite 256 px | [DE_Icon_Poseidon_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_Basic.png) |
| Poseidon · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Greek/Poseidon/H1_Warning.png) |
| Poseidon · H1 · Icon | Sprite 256 px | [DE_Icon_Poseidon_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_H1.png) |
| Poseidon · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Greek/Poseidon/H2_Warning.png) |
| Poseidon · H2 · Icon | Sprite 256 px | [DE_Icon_Poseidon_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_H2.png) |
| Poseidon · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Greek/Poseidon/Ultimate_Warning.png) |
| Poseidon · Ultimate · Icon | Sprite 256 px | [DE_Icon_Poseidon_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Poseidon_Ultimate.png) |
| Ares · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Greek/Ares/Basic_Warning.png) |
| Ares · Basic · Icon | Sprite 256 px | [DE_Icon_Ares_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_Basic.png) |
| Ares · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Greek/Ares/H1_Warning.png) |
| Ares · H1 · Icon | Sprite 256 px | [DE_Icon_Ares_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_H1.png) |
| Ares · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Greek/Ares/H2_Warning.png) |
| Ares · H2 · Icon | Sprite 256 px | [DE_Icon_Ares_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_H2.png) |
| Ares · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Greek/Ares/Ultimate_Warning.png) |
| Ares · Ultimate · Icon | Sprite 256 px | [DE_Icon_Ares_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ares_Ultimate.png) |
| Athena · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Greek/Athena/Basic_Warning.png) |
| Athena · Basic · Icon | Sprite 256 px | [DE_Icon_Athena_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_Basic.png) |
| Athena · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Greek/Athena/H1_Warning.png) |
| Athena · H1 · Icon | Sprite 256 px | [DE_Icon_Athena_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_H1.png) |
| Athena · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Greek/Athena/H2_Warning.png) |
| Athena · H2 · Icon | Sprite 256 px | [DE_Icon_Athena_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_H2.png) |
| Athena · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Greek/Athena/Ultimate_Warning.png) |
| Athena · Ultimate · Icon | Sprite 256 px | [DE_Icon_Athena_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Athena_Ultimate.png) |
| Ra · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Egyptian/Ra/Basic_Warning.png) |
| Ra · Basic · Icon | Sprite 256 px | [DE_Icon_Ra_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_Basic.png) |
| Ra · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Egyptian/Ra/H1_Warning.png) |
| Ra · H1 · Icon | Sprite 256 px | [DE_Icon_Ra_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_H1.png) |
| Ra · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Egyptian/Ra/H2_Warning.png) |
| Ra · H2 · Icon | Sprite 256 px | [DE_Icon_Ra_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_H2.png) |
| Ra · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Egyptian/Ra/Ultimate_Warning.png) |
| Ra · Ultimate · Icon | Sprite 256 px | [DE_Icon_Ra_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Ra_Ultimate.png) |
| Horus · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Egyptian/Horus/Basic_Warning.png) |
| Horus · Basic · Icon | Sprite 256 px | [DE_Icon_Horus_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_Basic.png) |
| Horus · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Egyptian/Horus/H1_Warning.png) |
| Horus · H1 · Icon | Sprite 256 px | [DE_Icon_Horus_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_H1.png) |
| Horus · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Egyptian/Horus/H2_Warning.png) |
| Horus · H2 · Icon | Sprite 256 px | [DE_Icon_Horus_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_H2.png) |
| Horus · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Egyptian/Horus/Ultimate_Warning.png) |
| Horus · Ultimate · Icon | Sprite 256 px | [DE_Icon_Horus_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Horus_Ultimate.png) |
| Neith · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Egyptian/Neith/Basic_Warning.png) |
| Neith · Basic · Icon | Sprite 256 px | [DE_Icon_Neith_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_Basic.png) |
| Neith · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Egyptian/Neith/H1_Warning.png) |
| Neith · H1 · Icon | Sprite 256 px | [DE_Icon_Neith_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_H1.png) |
| Neith · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Egyptian/Neith/H2_Warning.png) |
| Neith · H2 · Icon | Sprite 256 px | [DE_Icon_Neith_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_H2.png) |
| Neith · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Egyptian/Neith/Ultimate_Warning.png) |
| Neith · Ultimate · Icon | Sprite 256 px | [DE_Icon_Neith_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Neith_Ultimate.png) |
| Anubis · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Egyptian/Anubis/Basic_Warning.png) |
| Anubis · Basic · Icon | Sprite 256 px | [DE_Icon_Anubis_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_Basic.png) |
| Anubis · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Egyptian/Anubis/H1_Warning.png) |
| Anubis · H1 · Icon | Sprite 256 px | [DE_Icon_Anubis_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_H1.png) |
| Anubis · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Egyptian/Anubis/H2_Warning.png) |
| Anubis · H2 · Icon | Sprite 256 px | [DE_Icon_Anubis_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_H2.png) |
| Anubis · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Egyptian/Anubis/Ultimate_Warning.png) |
| Anubis · Ultimate · Icon | Sprite 256 px | [DE_Icon_Anubis_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Anubis_Ultimate.png) |
| Tsukuyomi · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Japanese/Tsukuyomi/Basic_Warning.png) |
| Tsukuyomi · Basic · Icon | Sprite 256 px | [DE_Icon_Tsukuyomi_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_Basic.png) |
| Tsukuyomi · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Japanese/Tsukuyomi/H1_Warning.png) |
| Tsukuyomi · H1 · Icon | Sprite 256 px | [DE_Icon_Tsukuyomi_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_H1.png) |
| Tsukuyomi · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Japanese/Tsukuyomi/H2_Warning.png) |
| Tsukuyomi · H2 · Icon | Sprite 256 px | [DE_Icon_Tsukuyomi_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_H2.png) |
| Tsukuyomi · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Japanese/Tsukuyomi/Ultimate_Warning.png) |
| Tsukuyomi · Ultimate · Icon | Sprite 256 px | [DE_Icon_Tsukuyomi_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Tsukuyomi_Ultimate.png) |
| Raijin · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Japanese/Raijin/Basic_Warning.png) |
| Raijin · Basic · Icon | Sprite 256 px | [DE_Icon_Raijin_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_Basic.png) |
| Raijin · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Japanese/Raijin/H1_Warning.png) |
| Raijin · H1 · Icon | Sprite 256 px | [DE_Icon_Raijin_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_H1.png) |
| Raijin · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Japanese/Raijin/H2_Warning.png) |
| Raijin · H2 · Icon | Sprite 256 px | [DE_Icon_Raijin_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_H2.png) |
| Raijin · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Japanese/Raijin/Ultimate_Warning.png) |
| Raijin · Ultimate · Icon | Sprite 256 px | [DE_Icon_Raijin_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Raijin_Ultimate.png) |
| Susanoo · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Japanese/Susanoo/Basic_Warning.png) |
| Susanoo · Basic · Icon | Sprite 256 px | [DE_Icon_Susanoo_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_Basic.png) |
| Susanoo · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Japanese/Susanoo/H1_Warning.png) |
| Susanoo · H1 · Icon | Sprite 256 px | [DE_Icon_Susanoo_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_H1.png) |
| Susanoo · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Japanese/Susanoo/H2_Warning.png) |
| Susanoo · H2 · Icon | Sprite 256 px | [DE_Icon_Susanoo_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_H2.png) |
| Susanoo · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Japanese/Susanoo/Ultimate_Warning.png) |
| Susanoo · Ultimate · Icon | Sprite 256 px | [DE_Icon_Susanoo_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Susanoo_Ultimate.png) |
| Amaterasu · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/Basic_Warning.png) |
| Amaterasu · Basic · Icon | Sprite 256 px | [DE_Icon_Amaterasu_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_Basic.png) |
| Amaterasu · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/H1_Warning.png) |
| Amaterasu · H1 · Icon | Sprite 256 px | [DE_Icon_Amaterasu_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_H1.png) |
| Amaterasu · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/H2_Warning.png) |
| Amaterasu · H2 · Icon | Sprite 256 px | [DE_Icon_Amaterasu_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_H2.png) |
| Amaterasu · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Japanese/Amaterasu/Ultimate_Warning.png) |
| Amaterasu · Ultimate · Icon | Sprite 256 px | [DE_Icon_Amaterasu_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Amaterasu_Ultimate.png) |
| Inti · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Inca/Inti/Basic_Warning.png) |
| Inti · Basic · Icon | Sprite 256 px | [DE_Icon_Inti_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_Basic.png) |
| Inti · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Inca/Inti/H1_Warning.png) |
| Inti · H1 · Icon | Sprite 256 px | [DE_Icon_Inti_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_H1.png) |
| Inti · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Inca/Inti/H2_Warning.png) |
| Inti · H2 · Icon | Sprite 256 px | [DE_Icon_Inti_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_H2.png) |
| Inti · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Inca/Inti/Ultimate_Warning.png) |
| Inti · Ultimate · Icon | Sprite 256 px | [DE_Icon_Inti_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Inti_Ultimate.png) |
| Viracocha · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Inca/Viracocha/Basic_Warning.png) |
| Viracocha · Basic · Icon | Sprite 256 px | [DE_Icon_Viracocha_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_Basic.png) |
| Viracocha · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Inca/Viracocha/H1_Warning.png) |
| Viracocha · H1 · Icon | Sprite 256 px | [DE_Icon_Viracocha_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_H1.png) |
| Viracocha · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Inca/Viracocha/H2_Warning.png) |
| Viracocha · H2 · Icon | Sprite 256 px | [DE_Icon_Viracocha_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_H2.png) |
| Viracocha · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Inca/Viracocha/Ultimate_Warning.png) |
| Viracocha · Ultimate · Icon | Sprite 256 px | [DE_Icon_Viracocha_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Viracocha_Ultimate.png) |
| Supay · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Inca/Supay/Basic_Warning.png) |
| Supay · Basic · Icon | Sprite 256 px | [DE_Icon_Supay_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_Basic.png) |
| Supay · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Inca/Supay/H1_Warning.png) |
| Supay · H1 · Icon | Sprite 256 px | [DE_Icon_Supay_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_H1.png) |
| Supay · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Inca/Supay/H2_Warning.png) |
| Supay · H2 · Icon | Sprite 256 px | [DE_Icon_Supay_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_H2.png) |
| Supay · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Inca/Supay/Ultimate_Warning.png) |
| Supay · Ultimate · Icon | Sprite 256 px | [DE_Icon_Supay_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Supay_Ultimate.png) |
| Pachamama · Basic · VFX | Grid and layers checked | [Basic_Warning.png](../../art/renders/VFX/Inca/Pachamama/Basic_Warning.png) |
| Pachamama · Basic · Icon | Sprite 256 px | [DE_Icon_Pachamama_Basic.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_Basic.png) |
| Pachamama · H1 · VFX | Grid and layers checked | [H1_Warning.png](../../art/renders/VFX/Inca/Pachamama/H1_Warning.png) |
| Pachamama · H1 · Icon | Sprite 256 px | [DE_Icon_Pachamama_H1.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_H1.png) |
| Pachamama · H2 · VFX | Grid and layers checked | [H2_Warning.png](../../art/renders/VFX/Inca/Pachamama/H2_Warning.png) |
| Pachamama · H2 · Icon | Sprite 256 px | [DE_Icon_Pachamama_H2.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_H2.png) |
| Pachamama · Ultimate · VFX | Grid and layers checked | [Ultimate_Warning.png](../../art/renders/VFX/Inca/Pachamama/Ultimate_Warning.png) |
| Pachamama · Ultimate · Icon | Sprite 256 px | [DE_Icon_Pachamama_Ultimate.png](../../client/Divine%20Eclipse/Assets/Art/UI/AbilityIcons/DE_Icon_Pachamama_Ultimate.png) |
| DE_Zeus_Weave | Generated | [DE_Zeus_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Weave.mat) |
| DE_Zeus_Inlay | Generated | [DE_Zeus_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Inlay.mat) |
| DE_Greek_Ring | Generated | [DE_Greek_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Ring.png) |
| DE_Greek_Burst | Generated | [DE_Greek_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Burst.png) |
| DE_Greek_Spark | Generated | [DE_Greek_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Spark.png) |
| DE_Greek_Path | Generated | [DE_Greek_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Path.png) |
| DE_Greek_Halo | Generated | [DE_Greek_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Halo.png) |
| DE_Zeus_Basic_Seal | Generated | [DE_Zeus_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Basic_Seal.png) |
| DE_Zeus_H1_Seal | Generated | [DE_Zeus_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H1_Seal.png) |
| DE_Zeus_H2_Seal | Generated | [DE_Zeus_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H2_Seal.png) |
| DE_Zeus_Ultimate_Seal | Generated | [DE_Zeus_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Ultimate_Seal.png) |
| DE_Zeus_Basic_Seal · Material | Generated | [DE_Zeus_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Basic_Seal.mat) |
| DE_Greek_Ring · Material | Generated | [DE_Greek_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Ring.mat) |
| DE_Greek_Path · Material | Generated | [DE_Greek_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Path.mat) |
| DE_Greek_Spark · Material | Generated | [DE_Greek_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Spark.mat) |
| DE_Greek_Burst · Material | Generated | [DE_Greek_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Burst.mat) |
| DE_Greek_Halo · Material | Generated | [DE_Greek_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Halo.mat) |
| DE_Zeus_H1_Seal · Material | Generated | [DE_Zeus_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H1_Seal.mat) |
| DE_Zeus_H2_Seal · Material | Generated | [DE_Zeus_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_H2_Seal.mat) |
| DE_Zeus_Ultimate_Seal · Material | Generated | [DE_Zeus_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Zeus/DE_Zeus_Ultimate_Seal.mat) |
| DE_Egyptian_Ring | Generated | [DE_Egyptian_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Ring.png) |
| DE_Egyptian_Burst | Generated | [DE_Egyptian_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Burst.png) |
| DE_Egyptian_Spark | Generated | [DE_Egyptian_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Spark.png) |
| DE_Egyptian_Path | Generated | [DE_Egyptian_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Path.png) |
| DE_Egyptian_Halo | Generated | [DE_Egyptian_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Halo.png) |
| DE_Ra_Basic_Seal | Generated | [DE_Ra_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Basic_Seal.png) |
| DE_Ra_H1_Seal | Generated | [DE_Ra_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H1_Seal.png) |
| DE_Ra_H2_Seal | Generated | [DE_Ra_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H2_Seal.png) |
| DE_Ra_Ultimate_Seal | Generated | [DE_Ra_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Ultimate_Seal.png) |
| DE_Ra_Weave | Generated | [DE_Ra_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Weave.mat) |
| DE_Ra_Inlay | Generated | [DE_Ra_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Inlay.mat) |
| DE_Ra_Basic_Seal · Material | Generated | [DE_Ra_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Basic_Seal.mat) |
| DE_Egyptian_Ring · Material | Generated | [DE_Egyptian_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Ring.mat) |
| DE_Egyptian_Path · Material | Generated | [DE_Egyptian_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Path.mat) |
| DE_Egyptian_Spark · Material | Generated | [DE_Egyptian_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Spark.mat) |
| DE_Egyptian_Burst · Material | Generated | [DE_Egyptian_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Burst.mat) |
| DE_Egyptian_Halo · Material | Generated | [DE_Egyptian_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Halo.mat) |
| DE_Ra_H1_Seal · Material | Generated | [DE_Ra_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H1_Seal.mat) |
| DE_Ra_H2_Seal · Material | Generated | [DE_Ra_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_H2_Seal.mat) |
| DE_Ra_Ultimate_Seal · Material | Generated | [DE_Ra_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Ra/DE_Ra_Ultimate_Seal.mat) |
| DE_Japanese_Ring | Generated | [DE_Japanese_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Ring.png) |
| DE_Japanese_Burst | Generated | [DE_Japanese_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Burst.png) |
| DE_Japanese_Spark | Generated | [DE_Japanese_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Spark.png) |
| DE_Japanese_Path | Generated | [DE_Japanese_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Path.png) |
| DE_Japanese_Halo | Generated | [DE_Japanese_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Halo.png) |
| DE_Amaterasu_Basic_Seal | Generated | [DE_Amaterasu_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Basic_Seal.png) |
| DE_Amaterasu_H1_Seal | Generated | [DE_Amaterasu_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H1_Seal.png) |
| DE_Amaterasu_H2_Seal | Generated | [DE_Amaterasu_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H2_Seal.png) |
| DE_Amaterasu_Ultimate_Seal | Generated | [DE_Amaterasu_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Ultimate_Seal.png) |
| DE_Amaterasu_Basic_Seal · Material | Generated | [DE_Amaterasu_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Basic_Seal.mat) |
| DE_Japanese_Ring · Material | Generated | [DE_Japanese_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Ring.mat) |
| DE_Japanese_Path · Material | Generated | [DE_Japanese_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Path.mat) |
| DE_Japanese_Spark · Material | Generated | [DE_Japanese_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Spark.mat) |
| DE_Japanese_Burst · Material | Generated | [DE_Japanese_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Burst.mat) |
| DE_Japanese_Halo · Material | Generated | [DE_Japanese_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Halo.mat) |
| DE_Amaterasu_H1_Seal · Material | Generated | [DE_Amaterasu_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H1_Seal.mat) |
| DE_Amaterasu_H2_Seal · Material | Generated | [DE_Amaterasu_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_H2_Seal.mat) |
| DE_Amaterasu_Ultimate_Seal · Material | Generated | [DE_Amaterasu_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Amaterasu/DE_Amaterasu_Ultimate_Seal.mat) |
| DE_Amaterasu_Weave | Generated | [DE_Amaterasu_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Weave.mat) |
| DE_Amaterasu_Inlay | Generated | [DE_Amaterasu_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Inlay.mat) |
| DE_Inca_Ring | Generated | [DE_Inca_Ring.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Ring.png) |
| DE_Inca_Burst | Generated | [DE_Inca_Burst.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Burst.png) |
| DE_Inca_Spark | Generated | [DE_Inca_Spark.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Spark.png) |
| DE_Inca_Path | Generated | [DE_Inca_Path.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Path.png) |
| DE_Inca_Halo | Generated | [DE_Inca_Halo.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Halo.png) |
| DE_Inti_Basic_Seal | Generated | [DE_Inti_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Basic_Seal.png) |
| DE_Inti_H1_Seal | Generated | [DE_Inti_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H1_Seal.png) |
| DE_Inti_H2_Seal | Generated | [DE_Inti_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H2_Seal.png) |
| DE_Inti_Ultimate_Seal | Generated | [DE_Inti_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Ultimate_Seal.png) |
| DE_Inti_Basic_Seal · Material | Generated | [DE_Inti_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Basic_Seal.mat) |
| DE_Inca_Ring · Material | Generated | [DE_Inca_Ring.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Ring.mat) |
| DE_Inca_Path · Material | Generated | [DE_Inca_Path.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Path.mat) |
| DE_Inca_Spark · Material | Generated | [DE_Inca_Spark.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Spark.mat) |
| DE_Inca_Burst · Material | Generated | [DE_Inca_Burst.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Burst.mat) |
| DE_Inca_Halo · Material | Generated | [DE_Inca_Halo.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Halo.mat) |
| DE_Inti_H1_Seal · Material | Generated | [DE_Inti_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H1_Seal.mat) |
| DE_Inti_H2_Seal · Material | Generated | [DE_Inti_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_H2_Seal.mat) |
| DE_Inti_Ultimate_Seal · Material | Generated | [DE_Inti_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Inti/DE_Inti_Ultimate_Seal.mat) |
| DE_Inti_Weave | Generated | [DE_Inti_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Weave.mat) |
| DE_Inti_Inlay | Generated | [DE_Inti_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Inlay.mat) |
| DE_Eclipse_Atlas | Generated | [DE_Eclipse_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Atlas.png) |
| DE_Eclipse_Paving | Generated | [DE_Eclipse_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Paving.png) |
| DE_Eclipse_Ground · Model | Exported | [DE_Eclipse_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Ground.fbx) |
| DE_Eclipse_Way · Model | Exported | [DE_Eclipse_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Way.fbx) |
| DE_Eclipse_Sanctuary · Model | Exported | [DE_Eclipse_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Sanctuary.fbx) |
| DE_Eclipse_Relic · Model | Exported | [DE_Eclipse_Relic.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Relic.fbx) |
| DE_Eclipse_Seat · Model | Exported | [DE_Eclipse_Seat.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Seat.fbx) |
| DE_Eclipse_Spire · Model | Exported | [DE_Eclipse_Spire.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Spire.fbx) |
| DE_Greek_Atlas | Generated | [DE_Greek_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Atlas.png) |
| DE_Greek_Paving | Generated | [DE_Greek_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Paving.png) |
| DE_Greek_Ground · Model | Exported | [DE_Greek_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Ground.fbx) |
| DE_Greek_Way · Model | Exported | [DE_Greek_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Way.fbx) |
| DE_Greek_CornerR · Model | Exported | [DE_Greek_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_CornerR.fbx) |
| DE_Greek_CornerL · Model | Exported | [DE_Greek_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_CornerL.fbx) |
| DE_Greek_Wall · Model | Exported | [DE_Greek_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Wall.fbx) |
| DE_Greek_Gate · Model | Exported | [DE_Greek_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Gate.fbx) |
| DE_Greek_Altar · Model | Exported | [DE_Greek_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Altar.fbx) |
| DE_Greek_Sanctuary · Model | Exported | [DE_Greek_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Sanctuary.fbx) |
| DE_Greek_Grove · Model | Exported | [DE_Greek_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Grove.fbx) |
| DE_Greek_Terrain · Model | Exported | [DE_Greek_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Terrain.fbx) |
| DE_Greek_Lightning · Model | Exported | [DE_Greek_Lightning.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Lightning.fbx) |
| DE_Japanese_Atlas | Generated | [DE_Japanese_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Atlas.png) |
| DE_Japanese_Paving | Generated | [DE_Japanese_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Paving.png) |
| DE_Japanese_Ground · Model | Exported | [DE_Japanese_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Ground.fbx) |
| DE_Japanese_Way · Model | Exported | [DE_Japanese_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Way.fbx) |
| DE_Japanese_CornerR · Model | Exported | [DE_Japanese_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_CornerR.fbx) |
| DE_Japanese_CornerL · Model | Exported | [DE_Japanese_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_CornerL.fbx) |
| DE_Japanese_Wall · Model | Exported | [DE_Japanese_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Wall.fbx) |
| DE_Japanese_Gate · Model | Exported | [DE_Japanese_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Gate.fbx) |
| DE_Japanese_Altar · Model | Exported | [DE_Japanese_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Altar.fbx) |
| DE_Japanese_Sanctuary · Model | Exported | [DE_Japanese_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sanctuary.fbx) |
| DE_Japanese_Grove · Model | Exported | [DE_Japanese_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Grove.fbx) |
| DE_Japanese_Terrain · Model | Exported | [DE_Japanese_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Terrain.fbx) |
| DE_Japanese_Fog · Model | Exported | [DE_Japanese_Fog.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Fog.fbx) |
| DE_Egyptian_Atlas | Generated | [DE_Egyptian_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Atlas.png) |
| DE_Egyptian_Paving | Generated | [DE_Egyptian_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Paving.png) |
| DE_Egyptian_Ground · Model | Exported | [DE_Egyptian_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Ground.fbx) |
| DE_Egyptian_Way · Model | Exported | [DE_Egyptian_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Way.fbx) |
| DE_Egyptian_CornerR · Model | Exported | [DE_Egyptian_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_CornerR.fbx) |
| DE_Egyptian_CornerL · Model | Exported | [DE_Egyptian_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_CornerL.fbx) |
| DE_Egyptian_Wall · Model | Exported | [DE_Egyptian_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Wall.fbx) |
| DE_Egyptian_Gate · Model | Exported | [DE_Egyptian_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Gate.fbx) |
| DE_Egyptian_Altar · Model | Exported | [DE_Egyptian_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Altar.fbx) |
| DE_Egyptian_Sanctuary · Model | Exported | [DE_Egyptian_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Sanctuary.fbx) |
| DE_Egyptian_Grove · Model | Exported | [DE_Egyptian_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Grove.fbx) |
| DE_Egyptian_Terrain · Model | Exported | [DE_Egyptian_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Terrain.fbx) |
| DE_Egyptian_Sandstorm · Model | Exported | [DE_Egyptian_Sandstorm.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Sandstorm.fbx) |
| DE_Inca_Atlas | Generated | [DE_Inca_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Atlas.png) |
| DE_Inca_Paving | Generated | [DE_Inca_Paving.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Paving.png) |
| DE_Inca_Ground · Model | Exported | [DE_Inca_Ground.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ground.fbx) |
| DE_Inca_Way · Model | Exported | [DE_Inca_Way.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Way.fbx) |
| DE_Inca_CornerR · Model | Exported | [DE_Inca_CornerR.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_CornerR.fbx) |
| DE_Inca_CornerL · Model | Exported | [DE_Inca_CornerL.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_CornerL.fbx) |
| DE_Inca_Wall · Model | Exported | [DE_Inca_Wall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Wall.fbx) |
| DE_Inca_Gate · Model | Exported | [DE_Inca_Gate.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Gate.fbx) |
| DE_Inca_Altar · Model | Exported | [DE_Inca_Altar.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Altar.fbx) |
| DE_Inca_Sanctuary · Model | Exported | [DE_Inca_Sanctuary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Sanctuary.fbx) |
| DE_Inca_Grove · Model | Exported | [DE_Inca_Grove.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Grove.fbx) |
| DE_Inca_Terrain · Model | Exported | [DE_Inca_Terrain.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Terrain.fbx) |
| DE_Inca_Landslide · Model | Exported | [DE_Inca_Landslide.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Landslide.fbx) |
| DE_Inca_Terrace · Model | Exported | [DE_Inca_Terrace.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Terrace.fbx) |
| DE_Inca_Ramp · Model | Exported | [DE_Inca_Ramp.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ramp.fbx) |
| Arena · Source | Saved | [Arena.blend](../../art/blender/source/Arena.blend) |
| DE_Eclipse_Weave · Material | Generated | [DE_Eclipse_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Weave.mat) |
| DE_Eclipse_Inlay · Material | Generated | [DE_Eclipse_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Inlay.mat) |
| DE_Eclipse_Paving · Material | Generated | [DE_Eclipse_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Paving.mat) |
| DE_Eclipse_Ground · Prefab | Built | [DE_Eclipse_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Ground.prefab) |
| DE_Eclipse_Way · Prefab | Built | [DE_Eclipse_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Way.prefab) |
| DE_Eclipse_Sanctuary · Prefab | Built | [DE_Eclipse_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Sanctuary.prefab) |
| DE_Eclipse_Relic · Prefab | Built | [DE_Eclipse_Relic.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Relic.prefab) |
| DE_Eclipse_Seat · Prefab | Built | [DE_Eclipse_Seat.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Seat.prefab) |
| DE_Eclipse_Spire · Prefab | Built | [DE_Eclipse_Spire.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Spire.prefab) |
| DE_Greek_Weave · Material | Generated | [DE_Greek_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Weave.mat) |
| DE_Greek_Inlay · Material | Generated | [DE_Greek_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Inlay.mat) |
| DE_Greek_Paving · Material | Generated | [DE_Greek_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Paving.mat) |
| DE_Greek_Ground · Prefab | Built | [DE_Greek_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Ground.prefab) |
| DE_Greek_Way · Prefab | Built | [DE_Greek_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Way.prefab) |
| DE_Greek_CornerR · Prefab | Built | [DE_Greek_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_CornerR.prefab) |
| DE_Greek_CornerL · Prefab | Built | [DE_Greek_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_CornerL.prefab) |
| DE_Greek_Wall · Prefab | Built | [DE_Greek_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Wall.prefab) |
| DE_Greek_Gate · Prefab | Built | [DE_Greek_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Gate.prefab) |
| DE_Greek_Altar · Prefab | Built | [DE_Greek_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Altar.prefab) |
| DE_Greek_Sanctuary · Prefab | Built | [DE_Greek_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Sanctuary.prefab) |
| DE_Greek_Grove · Prefab | Built | [DE_Greek_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Grove.prefab) |
| DE_Greek_Terrain · Prefab | Built | [DE_Greek_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Terrain.prefab) |
| DE_Greek_Lightning · Prefab | Built | [DE_Greek_Lightning.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Lightning.prefab) |
| DE_Japanese_Weave · Material | Generated | [DE_Japanese_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Weave.mat) |
| DE_Japanese_Inlay · Material | Generated | [DE_Japanese_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Inlay.mat) |
| DE_Japanese_Paving · Material | Generated | [DE_Japanese_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Paving.mat) |
| DE_Japanese_Ground · Prefab | Built | [DE_Japanese_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Ground.prefab) |
| DE_Japanese_Way · Prefab | Built | [DE_Japanese_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Way.prefab) |
| DE_Japanese_CornerR · Prefab | Built | [DE_Japanese_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_CornerR.prefab) |
| DE_Japanese_CornerL · Prefab | Built | [DE_Japanese_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_CornerL.prefab) |
| DE_Japanese_Wall · Prefab | Built | [DE_Japanese_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Wall.prefab) |
| DE_Japanese_Gate · Prefab | Built | [DE_Japanese_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Gate.prefab) |
| DE_Japanese_Altar · Prefab | Built | [DE_Japanese_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Altar.prefab) |
| DE_Japanese_Sanctuary · Prefab | Built | [DE_Japanese_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Sanctuary.prefab) |
| DE_Japanese_Grove · Prefab | Built | [DE_Japanese_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Grove.prefab) |
| DE_Japanese_Terrain · Prefab | Built | [DE_Japanese_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Terrain.prefab) |
| DE_Japanese_Fog · Prefab | Built | [DE_Japanese_Fog.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Fog.prefab) |
| DE_Egyptian_Weave · Material | Generated | [DE_Egyptian_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Weave.mat) |
| DE_Egyptian_Inlay · Material | Generated | [DE_Egyptian_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Inlay.mat) |
| DE_Egyptian_Paving · Material | Generated | [DE_Egyptian_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Paving.mat) |
| DE_Egyptian_Ground · Prefab | Built | [DE_Egyptian_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Ground.prefab) |
| DE_Egyptian_Way · Prefab | Built | [DE_Egyptian_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Way.prefab) |
| DE_Egyptian_CornerR · Prefab | Built | [DE_Egyptian_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_CornerR.prefab) |
| DE_Egyptian_CornerL · Prefab | Built | [DE_Egyptian_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_CornerL.prefab) |
| DE_Egyptian_Wall · Prefab | Built | [DE_Egyptian_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Wall.prefab) |
| DE_Egyptian_Gate · Prefab | Built | [DE_Egyptian_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Gate.prefab) |
| DE_Egyptian_Altar · Prefab | Built | [DE_Egyptian_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Altar.prefab) |
| DE_Egyptian_Sanctuary · Prefab | Built | [DE_Egyptian_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Sanctuary.prefab) |
| DE_Egyptian_Grove · Prefab | Built | [DE_Egyptian_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Grove.prefab) |
| DE_Egyptian_Terrain · Prefab | Built | [DE_Egyptian_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Terrain.prefab) |
| DE_Egyptian_Sandstorm · Prefab | Built | [DE_Egyptian_Sandstorm.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Sandstorm.prefab) |
| DE_Inca_Weave · Material | Generated | [DE_Inca_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Weave.mat) |
| DE_Inca_Inlay · Material | Generated | [DE_Inca_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Inlay.mat) |
| DE_Inca_Paving · Material | Generated | [DE_Inca_Paving.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Paving.mat) |
| DE_Inca_Ground · Prefab | Built | [DE_Inca_Ground.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ground.prefab) |
| DE_Inca_Way · Prefab | Built | [DE_Inca_Way.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Way.prefab) |
| DE_Inca_CornerR · Prefab | Built | [DE_Inca_CornerR.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_CornerR.prefab) |
| DE_Inca_CornerL · Prefab | Built | [DE_Inca_CornerL.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_CornerL.prefab) |
| DE_Inca_Wall · Prefab | Built | [DE_Inca_Wall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Wall.prefab) |
| DE_Inca_Gate · Prefab | Built | [DE_Inca_Gate.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Gate.prefab) |
| DE_Inca_Altar · Prefab | Built | [DE_Inca_Altar.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Altar.prefab) |
| DE_Inca_Sanctuary · Prefab | Built | [DE_Inca_Sanctuary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Sanctuary.prefab) |
| DE_Inca_Grove · Prefab | Built | [DE_Inca_Grove.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Grove.prefab) |
| DE_Inca_Terrain · Prefab | Built | [DE_Inca_Terrain.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Terrain.prefab) |
| DE_Inca_Landslide · Prefab | Built | [DE_Inca_Landslide.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Landslide.prefab) |
| DE_Inca_Terrace · Prefab | Built | [DE_Inca_Terrace.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Terrace.prefab) |
| DE_Inca_Ramp · Prefab | Built | [DE_Inca_Ramp.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ramp.prefab) |
| DE_Greek_Sweep | Generated | [DE_Greek_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Sweep.png) |
| DE_Poseidon_Basic_Seal | Generated | [DE_Poseidon_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Basic_Seal.png) |
| DE_Poseidon_H1_Seal | Generated | [DE_Poseidon_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H1_Seal.png) |
| DE_Poseidon_H2_Seal | Generated | [DE_Poseidon_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H2_Seal.png) |
| DE_Poseidon_Ultimate_Seal | Generated | [DE_Poseidon_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Ultimate_Seal.png) |
| DE_Ares_Basic_Seal | Generated | [DE_Ares_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Basic_Seal.png) |
| DE_Ares_H1_Seal | Generated | [DE_Ares_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H1_Seal.png) |
| DE_Ares_H2_Seal | Generated | [DE_Ares_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H2_Seal.png) |
| DE_Ares_Ultimate_Seal | Generated | [DE_Ares_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Ultimate_Seal.png) |
| DE_Athena_Basic_Seal | Generated | [DE_Athena_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Basic_Seal.png) |
| DE_Athena_H1_Seal | Generated | [DE_Athena_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H1_Seal.png) |
| DE_Athena_H2_Seal | Generated | [DE_Athena_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H2_Seal.png) |
| DE_Athena_Ultimate_Seal | Generated | [DE_Athena_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Ultimate_Seal.png) |
| DE_Egyptian_Sweep | Generated | [DE_Egyptian_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Sweep.png) |
| DE_Horus_Basic_Seal | Generated | [DE_Horus_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Basic_Seal.png) |
| DE_Horus_H1_Seal | Generated | [DE_Horus_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H1_Seal.png) |
| DE_Horus_H2_Seal | Generated | [DE_Horus_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H2_Seal.png) |
| DE_Horus_Ultimate_Seal | Generated | [DE_Horus_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Ultimate_Seal.png) |
| DE_Neith_Basic_Seal | Generated | [DE_Neith_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Basic_Seal.png) |
| DE_Neith_H1_Seal | Generated | [DE_Neith_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H1_Seal.png) |
| DE_Neith_H2_Seal | Generated | [DE_Neith_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H2_Seal.png) |
| DE_Neith_Ultimate_Seal | Generated | [DE_Neith_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Ultimate_Seal.png) |
| DE_Anubis_Basic_Seal | Generated | [DE_Anubis_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Basic_Seal.png) |
| DE_Anubis_H1_Seal | Generated | [DE_Anubis_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H1_Seal.png) |
| DE_Anubis_H2_Seal | Generated | [DE_Anubis_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H2_Seal.png) |
| DE_Anubis_Ultimate_Seal | Generated | [DE_Anubis_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Ultimate_Seal.png) |
| DE_Tsukuyomi_Basic_Seal | Generated | [DE_Tsukuyomi_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Basic_Seal.png) |
| DE_Tsukuyomi_H1_Seal | Generated | [DE_Tsukuyomi_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H1_Seal.png) |
| DE_Tsukuyomi_H2_Seal | Generated | [DE_Tsukuyomi_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H2_Seal.png) |
| DE_Tsukuyomi_Ultimate_Seal | Generated | [DE_Tsukuyomi_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Ultimate_Seal.png) |
| DE_Japanese_Sweep | Generated | [DE_Japanese_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Sweep.png) |
| DE_Raijin_Basic_Seal | Generated | [DE_Raijin_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Basic_Seal.png) |
| DE_Raijin_H1_Seal | Generated | [DE_Raijin_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H1_Seal.png) |
| DE_Raijin_H2_Seal | Generated | [DE_Raijin_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H2_Seal.png) |
| DE_Raijin_Ultimate_Seal | Generated | [DE_Raijin_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Ultimate_Seal.png) |
| DE_Susanoo_Basic_Seal | Generated | [DE_Susanoo_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Basic_Seal.png) |
| DE_Susanoo_H1_Seal | Generated | [DE_Susanoo_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H1_Seal.png) |
| DE_Susanoo_H2_Seal | Generated | [DE_Susanoo_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H2_Seal.png) |
| DE_Susanoo_Ultimate_Seal | Generated | [DE_Susanoo_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Ultimate_Seal.png) |
| DE_Inca_Sweep | Generated | [DE_Inca_Sweep.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Sweep.png) |
| DE_Viracocha_Basic_Seal | Generated | [DE_Viracocha_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Basic_Seal.png) |
| DE_Viracocha_H1_Seal | Generated | [DE_Viracocha_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H1_Seal.png) |
| DE_Viracocha_H2_Seal | Generated | [DE_Viracocha_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H2_Seal.png) |
| DE_Viracocha_Ultimate_Seal | Generated | [DE_Viracocha_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Ultimate_Seal.png) |
| DE_Supay_Basic_Seal | Generated | [DE_Supay_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Basic_Seal.png) |
| DE_Supay_H1_Seal | Generated | [DE_Supay_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H1_Seal.png) |
| DE_Supay_H2_Seal | Generated | [DE_Supay_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H2_Seal.png) |
| DE_Supay_Ultimate_Seal | Generated | [DE_Supay_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Ultimate_Seal.png) |
| DE_Pachamama_Basic_Seal | Generated | [DE_Pachamama_Basic_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Basic_Seal.png) |
| DE_Pachamama_H1_Seal | Generated | [DE_Pachamama_H1_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H1_Seal.png) |
| DE_Pachamama_H2_Seal | Generated | [DE_Pachamama_H2_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H2_Seal.png) |
| DE_Pachamama_Ultimate_Seal | Generated | [DE_Pachamama_Ultimate_Seal.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Ultimate_Seal.png) |
| DE_Poseidon_Basic_Seal · Material | Generated | [DE_Poseidon_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Basic_Seal.mat) |
| DE_Greek_Sweep · Material | Generated | [DE_Greek_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Marks/DE_Greek_Sweep.mat) |
| DE_Poseidon_H1_Seal · Material | Generated | [DE_Poseidon_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H1_Seal.mat) |
| DE_Poseidon_H2_Seal · Material | Generated | [DE_Poseidon_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_H2_Seal.mat) |
| DE_Poseidon_Ultimate_Seal · Material | Generated | [DE_Poseidon_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Ultimate_Seal.mat) |
| DE_Ares_Basic_Seal · Material | Generated | [DE_Ares_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Basic_Seal.mat) |
| DE_Ares_H1_Seal · Material | Generated | [DE_Ares_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H1_Seal.mat) |
| DE_Ares_H2_Seal · Material | Generated | [DE_Ares_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_H2_Seal.mat) |
| DE_Ares_Ultimate_Seal · Material | Generated | [DE_Ares_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Ultimate_Seal.mat) |
| DE_Athena_Basic_Seal · Material | Generated | [DE_Athena_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Basic_Seal.mat) |
| DE_Athena_H1_Seal · Material | Generated | [DE_Athena_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H1_Seal.mat) |
| DE_Athena_H2_Seal · Material | Generated | [DE_Athena_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_H2_Seal.mat) |
| DE_Athena_Ultimate_Seal · Material | Generated | [DE_Athena_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Ultimate_Seal.mat) |
| DE_Horus_Basic_Seal · Material | Generated | [DE_Horus_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Basic_Seal.mat) |
| DE_Egyptian_Sweep · Material | Generated | [DE_Egyptian_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Marks/DE_Egyptian_Sweep.mat) |
| DE_Horus_H1_Seal · Material | Generated | [DE_Horus_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H1_Seal.mat) |
| DE_Horus_H2_Seal · Material | Generated | [DE_Horus_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_H2_Seal.mat) |
| DE_Horus_Ultimate_Seal · Material | Generated | [DE_Horus_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Ultimate_Seal.mat) |
| DE_Neith_Basic_Seal · Material | Generated | [DE_Neith_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Basic_Seal.mat) |
| DE_Neith_H1_Seal · Material | Generated | [DE_Neith_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H1_Seal.mat) |
| DE_Neith_H2_Seal · Material | Generated | [DE_Neith_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_H2_Seal.mat) |
| DE_Neith_Ultimate_Seal · Material | Generated | [DE_Neith_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Ultimate_Seal.mat) |
| DE_Anubis_Basic_Seal · Material | Generated | [DE_Anubis_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Basic_Seal.mat) |
| DE_Anubis_H1_Seal · Material | Generated | [DE_Anubis_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H1_Seal.mat) |
| DE_Anubis_H2_Seal · Material | Generated | [DE_Anubis_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_H2_Seal.mat) |
| DE_Anubis_Ultimate_Seal · Material | Generated | [DE_Anubis_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Ultimate_Seal.mat) |
| DE_Tsukuyomi_Basic_Seal · Material | Generated | [DE_Tsukuyomi_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Basic_Seal.mat) |
| DE_Tsukuyomi_H1_Seal · Material | Generated | [DE_Tsukuyomi_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H1_Seal.mat) |
| DE_Tsukuyomi_H2_Seal · Material | Generated | [DE_Tsukuyomi_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_H2_Seal.mat) |
| DE_Tsukuyomi_Ultimate_Seal · Material | Generated | [DE_Tsukuyomi_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Ultimate_Seal.mat) |
| DE_Raijin_Basic_Seal · Material | Generated | [DE_Raijin_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Basic_Seal.mat) |
| DE_Japanese_Sweep · Material | Generated | [DE_Japanese_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Marks/DE_Japanese_Sweep.mat) |
| DE_Raijin_H1_Seal · Material | Generated | [DE_Raijin_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H1_Seal.mat) |
| DE_Raijin_H2_Seal · Material | Generated | [DE_Raijin_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_H2_Seal.mat) |
| DE_Raijin_Ultimate_Seal · Material | Generated | [DE_Raijin_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Ultimate_Seal.mat) |
| DE_Susanoo_Basic_Seal · Material | Generated | [DE_Susanoo_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Basic_Seal.mat) |
| DE_Susanoo_H1_Seal · Material | Generated | [DE_Susanoo_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H1_Seal.mat) |
| DE_Susanoo_H2_Seal · Material | Generated | [DE_Susanoo_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_H2_Seal.mat) |
| DE_Susanoo_Ultimate_Seal · Material | Generated | [DE_Susanoo_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Ultimate_Seal.mat) |
| DE_Viracocha_Basic_Seal · Material | Generated | [DE_Viracocha_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Basic_Seal.mat) |
| DE_Inca_Sweep · Material | Generated | [DE_Inca_Sweep.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Marks/DE_Inca_Sweep.mat) |
| DE_Viracocha_H1_Seal · Material | Generated | [DE_Viracocha_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H1_Seal.mat) |
| DE_Viracocha_H2_Seal · Material | Generated | [DE_Viracocha_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_H2_Seal.mat) |
| DE_Viracocha_Ultimate_Seal · Material | Generated | [DE_Viracocha_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Ultimate_Seal.mat) |
| DE_Supay_Basic_Seal · Material | Generated | [DE_Supay_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Basic_Seal.mat) |
| DE_Supay_H1_Seal · Material | Generated | [DE_Supay_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H1_Seal.mat) |
| DE_Supay_H2_Seal · Material | Generated | [DE_Supay_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_H2_Seal.mat) |
| DE_Supay_Ultimate_Seal · Material | Generated | [DE_Supay_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Ultimate_Seal.mat) |
| DE_Pachamama_Basic_Seal · Material | Generated | [DE_Pachamama_Basic_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Basic_Seal.mat) |
| DE_Pachamama_H1_Seal · Material | Generated | [DE_Pachamama_H1_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H1_Seal.mat) |
| DE_Pachamama_H2_Seal · Material | Generated | [DE_Pachamama_H2_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_H2_Seal.mat) |
| DE_Pachamama_Ultimate_Seal · Material | Generated | [DE_Pachamama_Ultimate_Seal.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Ultimate_Seal.mat) |
| Greek · FX review | Captured | [Greek.png](../../art/renders/VFX/Greek.png) |
| Egyptian · FX review | Captured | [Egyptian.png](../../art/renders/VFX/Egyptian.png) |
| Japanese · FX review | Captured | [Japanese.png](../../art/renders/VFX/Japanese.png) |
| Inca · FX review | Captured | [Inca.png](../../art/renders/VFX/Inca.png) |
| DE_Poseidon_Field | Generated | [DE_Poseidon_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Field.png) |
| DE_Ares_Field | Generated | [DE_Ares_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Field.png) |
| DE_Athena_Field | Generated | [DE_Athena_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Field.png) |
| DE_Horus_Field | Generated | [DE_Horus_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Field.png) |
| DE_Neith_Field | Generated | [DE_Neith_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Field.png) |
| DE_Anubis_Field | Generated | [DE_Anubis_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Field.png) |
| DE_Tsukuyomi_Field | Generated | [DE_Tsukuyomi_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Field.png) |
| DE_Raijin_Field | Generated | [DE_Raijin_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Field.png) |
| DE_Susanoo_Field | Generated | [DE_Susanoo_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Field.png) |
| DE_Viracocha_Field | Generated | [DE_Viracocha_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Field.png) |
| DE_Supay_Field | Generated | [DE_Supay_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Field.png) |
| DE_Pachamama_Field | Generated | [DE_Pachamama_Field.png](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Field.png) |
| DE_Poseidon_Field · Material | Generated | [DE_Poseidon_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Poseidon/DE_Poseidon_Field.mat) |
| DE_Ares_Field · Material | Generated | [DE_Ares_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Ares/DE_Ares_Field.mat) |
| DE_Athena_Field · Material | Generated | [DE_Athena_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Greek/Athena/DE_Athena_Field.mat) |
| DE_Horus_Field · Material | Generated | [DE_Horus_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Horus/DE_Horus_Field.mat) |
| DE_Neith_Field · Material | Generated | [DE_Neith_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Neith/DE_Neith_Field.mat) |
| DE_Anubis_Field · Material | Generated | [DE_Anubis_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Egyptian/Anubis/DE_Anubis_Field.mat) |
| DE_Tsukuyomi_Field · Material | Generated | [DE_Tsukuyomi_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Tsukuyomi/DE_Tsukuyomi_Field.mat) |
| DE_Raijin_Field · Material | Generated | [DE_Raijin_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Raijin/DE_Raijin_Field.mat) |
| DE_Susanoo_Field · Material | Generated | [DE_Susanoo_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Japanese/Susanoo/DE_Susanoo_Field.mat) |
| DE_Viracocha_Field · Material | Generated | [DE_Viracocha_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Viracocha/DE_Viracocha_Field.mat) |
| DE_Supay_Field · Material | Generated | [DE_Supay_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Supay/DE_Supay_Field.mat) |
| DE_Pachamama_Field · Material | Generated | [DE_Pachamama_Field.mat](../../client/Divine%20Eclipse/Assets/Art/VFX/Inca/Pachamama/DE_Pachamama_Field.mat) |
| All · Icon review | Checked at 64 px | [Readability64.png](../../art/renders/UI/Readability64.png) |
| DE_Zeus_Weave · Material | Verified in Unity | [DE_Zeus_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Weave.mat) |
| DE_Zeus_Inlay · Material | Verified in Unity | [DE_Zeus_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Materials/DE_Zeus_Inlay.mat) |
| DE_Ra_Weave · Material | Verified in Unity | [DE_Ra_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Weave.mat) |
| DE_Ra_Inlay · Material | Verified in Unity | [DE_Ra_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Materials/DE_Ra_Inlay.mat) |
| DE_Amaterasu_Inlay · Material | Verified in Unity | [DE_Amaterasu_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Inlay.mat) |
| DE_Amaterasu_Weave · Material | Verified in Unity | [DE_Amaterasu_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Materials/DE_Amaterasu_Weave.mat) |
| DE_Inti_Inlay · Material | Verified in Unity | [DE_Inti_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Inlay.mat) |
| DE_Inti_Weave · Material | Verified in Unity | [DE_Inti_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Materials/DE_Inti_Weave.mat) |
| DE_Additive · Shader | Rendered | [DE_Additive.shader](../../client/Divine%20Eclipse/Assets/Art/VFX/DE_Additive.shader) |
| Ability previews | 64 glossary slots | [AbilityPreviews.json](../../client/Divine%20Eclipse/Assets/Editor/Art/AbilityPreviews.json) |
| asset-manifest | Updated | [asset-manifest.md](../../docs/art/asset-manifest.md) |
| qa-report | Updated | [qa-report.md](../../docs/art/qa-report.md) |
| Pipeline | Documented and exercised | [pipeline.md](../../docs/art/pipeline.md) |
| Style | Recorded | [style-guide.md](../../docs/art/style-guide.md) |
| Poseidon · Source | Saved | [Poseidon.blend](../../art/blender/source/Poseidon.blend) |
| Poseidon · Model | Exported | [DE_Poseidon_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Models/DE_Poseidon_Humanoid.fbx) |
| Poseidon · Atlas | Generated | [DE_Poseidon_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Textures/DE_Poseidon_Atlas.png) |
| Poseidon · Avatar | Valid Humanoid | [DE_Poseidon_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Models/DE_Poseidon_Humanoid.fbx) |
| Poseidon · Controller | Played 10 clips | [Poseidon-Unity.json](../../art/evidence/Poseidon-Unity.json) |
| Poseidon · Prefab | Instantiated | [Poseidon-Unity.json](../../art/evidence/Poseidon-Unity.json) |
| Poseidon · Idle | Rendered | [Idle.png](../../art/renders/Poseidon/Motion/Idle.png) |
| Poseidon · Run | Rendered | [Run.png](../../art/renders/Poseidon/Motion/Run.png) |
| Poseidon · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Poseidon/Motion/BasicAttack.png) |
| Poseidon · H1 | Rendered | [H1.png](../../art/renders/Poseidon/Motion/H1.png) |
| Poseidon · H2 | Rendered | [H2.png](../../art/renders/Poseidon/Motion/H2.png) |
| Poseidon · Ultimate | Rendered | [Ultimate.png](../../art/renders/Poseidon/Motion/Ultimate.png) |
| Poseidon · HitReact | Rendered | [HitReact.png](../../art/renders/Poseidon/Motion/HitReact.png) |
| Poseidon · Death | Rendered | [Death.png](../../art/renders/Poseidon/Motion/Death.png) |
| Poseidon · Victory | Rendered | [Victory.png](../../art/renders/Poseidon/Motion/Victory.png) |
| Poseidon · Channel | Rendered | [Channel.png](../../art/renders/Poseidon/Motion/Channel.png) |
| Poseidon · Portrait | Rendered | [DE_Poseidon_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Poseidon_Portrait.png) |
| Poseidon · Turntable | Rendered | [Turntable.png](../../art/renders/Poseidon/Turntable.png) |
| Ares · Source | Saved | [Ares.blend](../../art/blender/source/Ares.blend) |
| Ares · Model | Exported | [DE_Ares_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Models/DE_Ares_Humanoid.fbx) |
| Ares · Atlas | Generated | [DE_Ares_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Textures/DE_Ares_Atlas.png) |
| Ares · Avatar | Valid Humanoid | [DE_Ares_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Models/DE_Ares_Humanoid.fbx) |
| Ares · Controller | Played 10 clips | [Ares-Unity.json](../../art/evidence/Ares-Unity.json) |
| Ares · Prefab | Instantiated | [Ares-Unity.json](../../art/evidence/Ares-Unity.json) |
| Ares · Idle | Rendered | [Idle.png](../../art/renders/Ares/Motion/Idle.png) |
| Ares · Run | Rendered | [Run.png](../../art/renders/Ares/Motion/Run.png) |
| Ares · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Ares/Motion/BasicAttack.png) |
| Ares · H1 | Rendered | [H1.png](../../art/renders/Ares/Motion/H1.png) |
| Ares · H2 | Rendered | [H2.png](../../art/renders/Ares/Motion/H2.png) |
| Ares · Ultimate | Rendered | [Ultimate.png](../../art/renders/Ares/Motion/Ultimate.png) |
| Ares · HitReact | Rendered | [HitReact.png](../../art/renders/Ares/Motion/HitReact.png) |
| Ares · Death | Rendered | [Death.png](../../art/renders/Ares/Motion/Death.png) |
| Ares · Victory | Rendered | [Victory.png](../../art/renders/Ares/Motion/Victory.png) |
| Ares · Channel | Rendered | [Channel.png](../../art/renders/Ares/Motion/Channel.png) |
| Ares · Portrait | Rendered | [DE_Ares_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Ares_Portrait.png) |
| Ares · Turntable | Rendered | [Turntable.png](../../art/renders/Ares/Turntable.png) |
| Athena · Source | Saved | [Athena.blend](../../art/blender/source/Athena.blend) |
| Athena · Model | Exported | [DE_Athena_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Models/DE_Athena_Humanoid.fbx) |
| Athena · Atlas | Generated | [DE_Athena_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Textures/DE_Athena_Atlas.png) |
| Athena · Avatar | Valid Humanoid | [DE_Athena_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Models/DE_Athena_Humanoid.fbx) |
| Athena · Controller | Played 10 clips | [Athena-Unity.json](../../art/evidence/Athena-Unity.json) |
| Athena · Prefab | Instantiated | [Athena-Unity.json](../../art/evidence/Athena-Unity.json) |
| Athena · Idle | Rendered | [Idle.png](../../art/renders/Athena/Motion/Idle.png) |
| Athena · Run | Rendered | [Run.png](../../art/renders/Athena/Motion/Run.png) |
| Athena · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Athena/Motion/BasicAttack.png) |
| Athena · H1 | Rendered | [H1.png](../../art/renders/Athena/Motion/H1.png) |
| Athena · H2 | Rendered | [H2.png](../../art/renders/Athena/Motion/H2.png) |
| Athena · Ultimate | Rendered | [Ultimate.png](../../art/renders/Athena/Motion/Ultimate.png) |
| Athena · HitReact | Rendered | [HitReact.png](../../art/renders/Athena/Motion/HitReact.png) |
| Athena · Death | Rendered | [Death.png](../../art/renders/Athena/Motion/Death.png) |
| Athena · Victory | Rendered | [Victory.png](../../art/renders/Athena/Motion/Victory.png) |
| Athena · Channel | Rendered | [Channel.png](../../art/renders/Athena/Motion/Channel.png) |
| Athena · Portrait | Rendered | [DE_Athena_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Athena_Portrait.png) |
| Athena · Turntable | Rendered | [Turntable.png](../../art/renders/Athena/Turntable.png) |
| Horus · Source | Saved | [Horus.blend](../../art/blender/source/Horus.blend) |
| Horus · Model | Exported | [DE_Horus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Models/DE_Horus_Humanoid.fbx) |
| Horus · Atlas | Generated | [DE_Horus_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Textures/DE_Horus_Atlas.png) |
| Horus · Avatar | Valid Humanoid | [DE_Horus_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Models/DE_Horus_Humanoid.fbx) |
| Horus · Controller | Played 10 clips | [Horus-Unity.json](../../art/evidence/Horus-Unity.json) |
| Horus · Prefab | Instantiated | [Horus-Unity.json](../../art/evidence/Horus-Unity.json) |
| Horus · Idle | Rendered | [Idle.png](../../art/renders/Horus/Motion/Idle.png) |
| Horus · Run | Rendered | [Run.png](../../art/renders/Horus/Motion/Run.png) |
| Horus · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Horus/Motion/BasicAttack.png) |
| Horus · H1 | Rendered | [H1.png](../../art/renders/Horus/Motion/H1.png) |
| Horus · H2 | Rendered | [H2.png](../../art/renders/Horus/Motion/H2.png) |
| Horus · Ultimate | Rendered | [Ultimate.png](../../art/renders/Horus/Motion/Ultimate.png) |
| Horus · HitReact | Rendered | [HitReact.png](../../art/renders/Horus/Motion/HitReact.png) |
| Horus · Death | Rendered | [Death.png](../../art/renders/Horus/Motion/Death.png) |
| Horus · Victory | Rendered | [Victory.png](../../art/renders/Horus/Motion/Victory.png) |
| Horus · Channel | Rendered | [Channel.png](../../art/renders/Horus/Motion/Channel.png) |
| Horus · Portrait | Rendered | [DE_Horus_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Horus_Portrait.png) |
| Horus · Turntable | Rendered | [Turntable.png](../../art/renders/Horus/Turntable.png) |
| Neith · Source | Saved | [Neith.blend](../../art/blender/source/Neith.blend) |
| Neith · Model | Exported | [DE_Neith_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Models/DE_Neith_Humanoid.fbx) |
| Neith · Atlas | Generated | [DE_Neith_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Textures/DE_Neith_Atlas.png) |
| Neith · Avatar | Valid Humanoid | [DE_Neith_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Models/DE_Neith_Humanoid.fbx) |
| Neith · Controller | Played 10 clips | [Neith-Unity.json](../../art/evidence/Neith-Unity.json) |
| Neith · Prefab | Instantiated | [Neith-Unity.json](../../art/evidence/Neith-Unity.json) |
| Neith · Idle | Rendered | [Idle.png](../../art/renders/Neith/Motion/Idle.png) |
| Neith · Run | Rendered | [Run.png](../../art/renders/Neith/Motion/Run.png) |
| Neith · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Neith/Motion/BasicAttack.png) |
| Neith · H1 | Rendered | [H1.png](../../art/renders/Neith/Motion/H1.png) |
| Neith · H2 | Rendered | [H2.png](../../art/renders/Neith/Motion/H2.png) |
| Neith · Ultimate | Rendered | [Ultimate.png](../../art/renders/Neith/Motion/Ultimate.png) |
| Neith · HitReact | Rendered | [HitReact.png](../../art/renders/Neith/Motion/HitReact.png) |
| Neith · Death | Rendered | [Death.png](../../art/renders/Neith/Motion/Death.png) |
| Neith · Victory | Rendered | [Victory.png](../../art/renders/Neith/Motion/Victory.png) |
| Neith · Channel | Rendered | [Channel.png](../../art/renders/Neith/Motion/Channel.png) |
| Neith · Portrait | Rendered | [DE_Neith_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Neith_Portrait.png) |
| Neith · Turntable | Rendered | [Turntable.png](../../art/renders/Neith/Turntable.png) |
| Anubis · Source | Saved | [Anubis.blend](../../art/blender/source/Anubis.blend) |
| Anubis · Model | Exported | [DE_Anubis_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Models/DE_Anubis_Humanoid.fbx) |
| Anubis · Atlas | Generated | [DE_Anubis_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Textures/DE_Anubis_Atlas.png) |
| Anubis · Avatar | Valid Humanoid | [DE_Anubis_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Models/DE_Anubis_Humanoid.fbx) |
| Anubis · Controller | Played 10 clips | [Anubis-Unity.json](../../art/evidence/Anubis-Unity.json) |
| Anubis · Prefab | Instantiated | [Anubis-Unity.json](../../art/evidence/Anubis-Unity.json) |
| Anubis · Idle | Rendered | [Idle.png](../../art/renders/Anubis/Motion/Idle.png) |
| Anubis · Run | Rendered | [Run.png](../../art/renders/Anubis/Motion/Run.png) |
| Anubis · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Anubis/Motion/BasicAttack.png) |
| Anubis · H1 | Rendered | [H1.png](../../art/renders/Anubis/Motion/H1.png) |
| Anubis · H2 | Rendered | [H2.png](../../art/renders/Anubis/Motion/H2.png) |
| Anubis · Ultimate | Rendered | [Ultimate.png](../../art/renders/Anubis/Motion/Ultimate.png) |
| Anubis · HitReact | Rendered | [HitReact.png](../../art/renders/Anubis/Motion/HitReact.png) |
| Anubis · Death | Rendered | [Death.png](../../art/renders/Anubis/Motion/Death.png) |
| Anubis · Victory | Rendered | [Victory.png](../../art/renders/Anubis/Motion/Victory.png) |
| Anubis · Channel | Rendered | [Channel.png](../../art/renders/Anubis/Motion/Channel.png) |
| Anubis · Portrait | Rendered | [DE_Anubis_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Anubis_Portrait.png) |
| Anubis · Turntable | Rendered | [Turntable.png](../../art/renders/Anubis/Turntable.png) |
| Tsukuyomi · Source | Saved | [Tsukuyomi.blend](../../art/blender/source/Tsukuyomi.blend) |
| Tsukuyomi · Model | Exported | [DE_Tsukuyomi_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Models/DE_Tsukuyomi_Humanoid.fbx) |
| Tsukuyomi · Atlas | Generated | [DE_Tsukuyomi_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Textures/DE_Tsukuyomi_Atlas.png) |
| Tsukuyomi · Avatar | Valid Humanoid | [DE_Tsukuyomi_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Models/DE_Tsukuyomi_Humanoid.fbx) |
| Tsukuyomi · Controller | Played 10 clips | [Tsukuyomi-Unity.json](../../art/evidence/Tsukuyomi-Unity.json) |
| Tsukuyomi · Prefab | Instantiated | [Tsukuyomi-Unity.json](../../art/evidence/Tsukuyomi-Unity.json) |
| Tsukuyomi · Idle | Rendered | [Idle.png](../../art/renders/Tsukuyomi/Motion/Idle.png) |
| Tsukuyomi · Run | Rendered | [Run.png](../../art/renders/Tsukuyomi/Motion/Run.png) |
| Tsukuyomi · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Tsukuyomi/Motion/BasicAttack.png) |
| Tsukuyomi · H1 | Rendered | [H1.png](../../art/renders/Tsukuyomi/Motion/H1.png) |
| Tsukuyomi · H2 | Rendered | [H2.png](../../art/renders/Tsukuyomi/Motion/H2.png) |
| Tsukuyomi · Ultimate | Rendered | [Ultimate.png](../../art/renders/Tsukuyomi/Motion/Ultimate.png) |
| Tsukuyomi · HitReact | Rendered | [HitReact.png](../../art/renders/Tsukuyomi/Motion/HitReact.png) |
| Tsukuyomi · Death | Rendered | [Death.png](../../art/renders/Tsukuyomi/Motion/Death.png) |
| Tsukuyomi · Victory | Rendered | [Victory.png](../../art/renders/Tsukuyomi/Motion/Victory.png) |
| Tsukuyomi · Channel | Rendered | [Channel.png](../../art/renders/Tsukuyomi/Motion/Channel.png) |
| Tsukuyomi · Portrait | Rendered | [DE_Tsukuyomi_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Tsukuyomi_Portrait.png) |
| Tsukuyomi · Turntable | Rendered | [Turntable.png](../../art/renders/Tsukuyomi/Turntable.png) |
| Raijin · Source | Saved | [Raijin.blend](../../art/blender/source/Raijin.blend) |
| Raijin · Model | Exported | [DE_Raijin_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Models/DE_Raijin_Humanoid.fbx) |
| Raijin · Atlas | Generated | [DE_Raijin_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Textures/DE_Raijin_Atlas.png) |
| Raijin · Avatar | Valid Humanoid | [DE_Raijin_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Models/DE_Raijin_Humanoid.fbx) |
| Raijin · Controller | Played 10 clips | [Raijin-Unity.json](../../art/evidence/Raijin-Unity.json) |
| Raijin · Prefab | Instantiated | [Raijin-Unity.json](../../art/evidence/Raijin-Unity.json) |
| Raijin · Idle | Played in Unity | [Idle.png](../../art/renders/Raijin/Motion/Idle.png) |
| Raijin · Run | Played in Unity | [Run.png](../../art/renders/Raijin/Motion/Run.png) |
| Raijin · BasicAttack | Played in Unity | [BasicAttack.png](../../art/renders/Raijin/Motion/BasicAttack.png) |
| Raijin · H1 | Played in Unity | [H1.png](../../art/renders/Raijin/Motion/H1.png) |
| Raijin · H2 | Played in Unity | [H2.png](../../art/renders/Raijin/Motion/H2.png) |
| Raijin · Ultimate | Played in Unity | [Ultimate.png](../../art/renders/Raijin/Motion/Ultimate.png) |
| Raijin · HitReact | Played in Unity | [HitReact.png](../../art/renders/Raijin/Motion/HitReact.png) |
| Raijin · Death | Played in Unity | [Death.png](../../art/renders/Raijin/Motion/Death.png) |
| Raijin · Victory | Played in Unity | [Victory.png](../../art/renders/Raijin/Motion/Victory.png) |
| Raijin · Channel | Played in Unity | [Channel.png](../../art/renders/Raijin/Motion/Channel.png) |
| Raijin · Portrait | Rendered | [DE_Raijin_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Raijin_Portrait.png) |
| Raijin · Turntable | Rendered | [Turntable.png](../../art/renders/Raijin/Turntable.png) |
| Susanoo · Source | Saved | [Susanoo.blend](../../art/blender/source/Susanoo.blend) |
| Susanoo · Model | Exported | [DE_Susanoo_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Models/DE_Susanoo_Humanoid.fbx) |
| Susanoo · Atlas | Generated | [DE_Susanoo_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Textures/DE_Susanoo_Atlas.png) |
| Susanoo · Avatar | Valid Humanoid | [DE_Susanoo_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Models/DE_Susanoo_Humanoid.fbx) |
| Susanoo · Controller | Played 10 clips | [Susanoo-Unity.json](../../art/evidence/Susanoo-Unity.json) |
| Susanoo · Prefab | Instantiated | [Susanoo-Unity.json](../../art/evidence/Susanoo-Unity.json) |
| Susanoo · Idle | Rendered | [Idle.png](../../art/renders/Susanoo/Motion/Idle.png) |
| Susanoo · Run | Rendered | [Run.png](../../art/renders/Susanoo/Motion/Run.png) |
| Susanoo · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Susanoo/Motion/BasicAttack.png) |
| Susanoo · H1 | Rendered | [H1.png](../../art/renders/Susanoo/Motion/H1.png) |
| Susanoo · H2 | Rendered | [H2.png](../../art/renders/Susanoo/Motion/H2.png) |
| Susanoo · Ultimate | Rendered | [Ultimate.png](../../art/renders/Susanoo/Motion/Ultimate.png) |
| Susanoo · HitReact | Rendered | [HitReact.png](../../art/renders/Susanoo/Motion/HitReact.png) |
| Susanoo · Death | Rendered | [Death.png](../../art/renders/Susanoo/Motion/Death.png) |
| Susanoo · Victory | Rendered | [Victory.png](../../art/renders/Susanoo/Motion/Victory.png) |
| Susanoo · Channel | Rendered | [Channel.png](../../art/renders/Susanoo/Motion/Channel.png) |
| Susanoo · Portrait | Rendered | [DE_Susanoo_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Susanoo_Portrait.png) |
| Susanoo · Turntable | Rendered | [Turntable.png](../../art/renders/Susanoo/Turntable.png) |
| Viracocha · Source | Saved | [Viracocha.blend](../../art/blender/source/Viracocha.blend) |
| Viracocha · Model | Exported | [DE_Viracocha_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Models/DE_Viracocha_Humanoid.fbx) |
| Viracocha · Atlas | Generated | [DE_Viracocha_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Textures/DE_Viracocha_Atlas.png) |
| Viracocha · Avatar | Valid Humanoid | [DE_Viracocha_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Models/DE_Viracocha_Humanoid.fbx) |
| Viracocha · Controller | Played 10 clips | [Viracocha-Unity.json](../../art/evidence/Viracocha-Unity.json) |
| Viracocha · Prefab | Instantiated | [Viracocha-Unity.json](../../art/evidence/Viracocha-Unity.json) |
| Viracocha · Idle | Rendered | [Idle.png](../../art/renders/Viracocha/Motion/Idle.png) |
| Viracocha · Run | Rendered | [Run.png](../../art/renders/Viracocha/Motion/Run.png) |
| Viracocha · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Viracocha/Motion/BasicAttack.png) |
| Viracocha · H1 | Rendered | [H1.png](../../art/renders/Viracocha/Motion/H1.png) |
| Viracocha · H2 | Rendered | [H2.png](../../art/renders/Viracocha/Motion/H2.png) |
| Viracocha · Ultimate | Rendered | [Ultimate.png](../../art/renders/Viracocha/Motion/Ultimate.png) |
| Viracocha · HitReact | Rendered | [HitReact.png](../../art/renders/Viracocha/Motion/HitReact.png) |
| Viracocha · Death | Rendered | [Death.png](../../art/renders/Viracocha/Motion/Death.png) |
| Viracocha · Victory | Rendered | [Victory.png](../../art/renders/Viracocha/Motion/Victory.png) |
| Viracocha · Channel | Rendered | [Channel.png](../../art/renders/Viracocha/Motion/Channel.png) |
| Viracocha · Portrait | Rendered | [DE_Viracocha_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Viracocha_Portrait.png) |
| Viracocha · Turntable | Rendered | [Turntable.png](../../art/renders/Viracocha/Turntable.png) |
| Supay · Source | Saved | [Supay.blend](../../art/blender/source/Supay.blend) |
| Supay · Model | Exported | [DE_Supay_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Models/DE_Supay_Humanoid.fbx) |
| Supay · Atlas | Generated | [DE_Supay_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Textures/DE_Supay_Atlas.png) |
| Supay · Avatar | Valid Humanoid | [DE_Supay_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Models/DE_Supay_Humanoid.fbx) |
| Supay · Controller | Played 10 clips | [Supay-Unity.json](../../art/evidence/Supay-Unity.json) |
| Supay · Prefab | Instantiated | [Supay-Unity.json](../../art/evidence/Supay-Unity.json) |
| Supay · Idle | Rendered | [Idle.png](../../art/renders/Supay/Motion/Idle.png) |
| Supay · Run | Rendered | [Run.png](../../art/renders/Supay/Motion/Run.png) |
| Supay · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Supay/Motion/BasicAttack.png) |
| Supay · H1 | Rendered | [H1.png](../../art/renders/Supay/Motion/H1.png) |
| Supay · H2 | Rendered | [H2.png](../../art/renders/Supay/Motion/H2.png) |
| Supay · Ultimate | Rendered | [Ultimate.png](../../art/renders/Supay/Motion/Ultimate.png) |
| Supay · HitReact | Rendered | [HitReact.png](../../art/renders/Supay/Motion/HitReact.png) |
| Supay · Death | Rendered | [Death.png](../../art/renders/Supay/Motion/Death.png) |
| Supay · Victory | Rendered | [Victory.png](../../art/renders/Supay/Motion/Victory.png) |
| Supay · Channel | Rendered | [Channel.png](../../art/renders/Supay/Motion/Channel.png) |
| Supay · Portrait | Rendered | [DE_Supay_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Supay_Portrait.png) |
| Supay · Turntable | Rendered | [Turntable.png](../../art/renders/Supay/Turntable.png) |
| Pachamama · Source | Saved | [Pachamama.blend](../../art/blender/source/Pachamama.blend) |
| Pachamama · Model | Exported | [DE_Pachamama_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Models/DE_Pachamama_Humanoid.fbx) |
| Pachamama · Atlas | Generated | [DE_Pachamama_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Textures/DE_Pachamama_Atlas.png) |
| Pachamama · Avatar | Valid Humanoid | [DE_Pachamama_Humanoid.fbx](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Models/DE_Pachamama_Humanoid.fbx) |
| Pachamama · Controller | Played 10 clips | [Pachamama-Unity.json](../../art/evidence/Pachamama-Unity.json) |
| Pachamama · Prefab | Instantiated | [Pachamama-Unity.json](../../art/evidence/Pachamama-Unity.json) |
| Pachamama · Idle | Rendered | [Idle.png](../../art/renders/Pachamama/Motion/Idle.png) |
| Pachamama · Run | Rendered | [Run.png](../../art/renders/Pachamama/Motion/Run.png) |
| Pachamama · BasicAttack | Rendered | [BasicAttack.png](../../art/renders/Pachamama/Motion/BasicAttack.png) |
| Pachamama · H1 | Rendered | [H1.png](../../art/renders/Pachamama/Motion/H1.png) |
| Pachamama · H2 | Rendered | [H2.png](../../art/renders/Pachamama/Motion/H2.png) |
| Pachamama · Ultimate | Rendered | [Ultimate.png](../../art/renders/Pachamama/Motion/Ultimate.png) |
| Pachamama · HitReact | Rendered | [HitReact.png](../../art/renders/Pachamama/Motion/HitReact.png) |
| Pachamama · Death | Rendered | [Death.png](../../art/renders/Pachamama/Motion/Death.png) |
| Pachamama · Victory | Rendered | [Victory.png](../../art/renders/Pachamama/Motion/Victory.png) |
| Pachamama · Channel | Rendered | [Channel.png](../../art/renders/Pachamama/Motion/Channel.png) |
| Pachamama · Portrait | Rendered | [DE_Pachamama_Portrait.png](../../client/Divine%20Eclipse/Assets/Art/UI/Portraits/DE_Pachamama_Portrait.png) |
| Pachamama · Turntable | Rendered | [Turntable.png](../../art/renders/Pachamama/Turntable.png) |
| Roster configuration | Art timings | [Roster.json](../../client/Divine%20Eclipse/Assets/Editor/Art/Roster.json) |
| DE_Poseidon_Weave | Generated | [DE_Poseidon_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Materials/DE_Poseidon_Weave.mat) |
| DE_Poseidon_Inlay | Generated | [DE_Poseidon_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Materials/DE_Poseidon_Inlay.mat) |
| Poseidon · Release events | Fired all four | [Poseidon-releases.json](../../art/evidence/Poseidon-releases.json) |
| Poseidon · Unity skin | Sampled | [Poseidon-skin.json](../../art/evidence/Poseidon-skin.json) |
| Lineup · Calibration | Rendered | [Calibration.png](../../art/renders/Roster/Calibration.png) |
| Poseidon · Mesh audit | Clear at 30 Hz | [Poseidon-inspection.json](../../art/evidence/Poseidon-inspection.json) |
| Poseidon · Isometric | Inspected | [Isometric.png](../../art/renders/Poseidon/Isometric.png) |
| Poseidon · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Poseidon/Motion/BasicAttack.png) |
| DE_Ares_Weave | Generated | [DE_Ares_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Materials/DE_Ares_Weave.mat) |
| DE_Ares_Inlay | Generated | [DE_Ares_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Materials/DE_Ares_Inlay.mat) |
| Ares · Release events | Fired all four | [Ares-releases.json](../../art/evidence/Ares-releases.json) |
| Ares · Unity skin | Sampled | [Ares-skin.json](../../art/evidence/Ares-skin.json) |
| Ares · Mesh audit | Clear at 30 Hz | [Ares-inspection.json](../../art/evidence/Ares-inspection.json) |
| Ares · Isometric | Inspected | [Isometric.png](../../art/renders/Ares/Isometric.png) |
| Ares · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Ares/Motion/BasicAttack.png) |
| DE_Athena_Weave | Generated | [DE_Athena_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Materials/DE_Athena_Weave.mat) |
| DE_Athena_Inlay | Generated | [DE_Athena_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Materials/DE_Athena_Inlay.mat) |
| Athena · Unity skin | Sampled | [Athena-skin.json](../../art/evidence/Athena-skin.json) |
| Athena · Release events | Fired all four | [Athena-releases.json](../../art/evidence/Athena-releases.json) |
| Athena · Mesh audit | Clear at 30 Hz | [Athena-inspection.json](../../art/evidence/Athena-inspection.json) |
| Athena · Isometric | Inspected | [Isometric.png](../../art/renders/Athena/Isometric.png) |
| Athena · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Athena/Motion/BasicAttack.png) |
| DE_Horus_Weave | Generated | [DE_Horus_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Materials/DE_Horus_Weave.mat) |
| DE_Horus_Inlay | Generated | [DE_Horus_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Materials/DE_Horus_Inlay.mat) |
| Horus · Release events | Fired all four | [Horus-releases.json](../../art/evidence/Horus-releases.json) |
| Horus · Unity skin | Sampled | [Horus-skin.json](../../art/evidence/Horus-skin.json) |
| Horus · Mesh audit | Clear at 30 Hz | [Horus-inspection.json](../../art/evidence/Horus-inspection.json) |
| Horus · Isometric | Inspected | [Isometric.png](../../art/renders/Horus/Isometric.png) |
| Horus · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Horus/Motion/BasicAttack.png) |
| DE_Anubis_Weave | Generated | [DE_Anubis_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Materials/DE_Anubis_Weave.mat) |
| DE_Anubis_Inlay | Generated | [DE_Anubis_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Materials/DE_Anubis_Inlay.mat) |
| Anubis · Release events | Fired all four | [Anubis-releases.json](../../art/evidence/Anubis-releases.json) |
| Anubis · Unity skin | Sampled | [Anubis-skin.json](../../art/evidence/Anubis-skin.json) |
| Anubis · Mesh audit | Clear at 30 Hz | [Anubis-inspection.json](../../art/evidence/Anubis-inspection.json) |
| Anubis · Isometric | Inspected | [Isometric.png](../../art/renders/Anubis/Isometric.png) |
| Anubis · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Anubis/Motion/BasicAttack.png) |
| DE_Neith_Weave | Generated | [DE_Neith_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Materials/DE_Neith_Weave.mat) |
| DE_Neith_Inlay | Generated | [DE_Neith_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Materials/DE_Neith_Inlay.mat) |
| Neith · Release events | Fired all four | [Neith-releases.json](../../art/evidence/Neith-releases.json) |
| Neith · Unity skin | Sampled | [Neith-skin.json](../../art/evidence/Neith-skin.json) |
| Neith · Mesh audit | Clear at 30 Hz | [Neith-inspection.json](../../art/evidence/Neith-inspection.json) |
| Neith · Isometric | Inspected | [Isometric.png](../../art/renders/Neith/Isometric.png) |
| Neith · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Neith/Motion/BasicAttack.png) |
| Neith · BasicAttack · Draw | Verified | [BasicAttackDraw.png](../../art/renders/Neith/Unity/BasicAttackDraw.png) |
| Neith · BasicAttack · Released | Verified | [BasicAttackReleased.png](../../art/renders/Neith/Unity/BasicAttackReleased.png) |
| Neith · H2 · Draw | Verified | [H2Draw.png](../../art/renders/Neith/Unity/H2Draw.png) |
| Neith · H2 · Released | Verified | [H2Released.png](../../art/renders/Neith/Unity/H2Released.png) |
| DE_Raijin_Weave | Generated | [DE_Raijin_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Materials/DE_Raijin_Weave.mat) |
| DE_Raijin_Inlay | Generated | [DE_Raijin_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Materials/DE_Raijin_Inlay.mat) |
| Raijin · Release events | Fired all four | [Raijin-releases.json](../../art/evidence/Raijin-releases.json) |
| Raijin · Unity skin | Sampled | [Raijin-skin.json](../../art/evidence/Raijin-skin.json) |
| DE_Susanoo_Weave | Generated | [DE_Susanoo_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Materials/DE_Susanoo_Weave.mat) |
| DE_Susanoo_Inlay | Generated | [DE_Susanoo_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Materials/DE_Susanoo_Inlay.mat) |
| Susanoo · Release events | Fired all four | [Susanoo-releases.json](../../art/evidence/Susanoo-releases.json) |
| Susanoo · Unity skin | Sampled | [Susanoo-skin.json](../../art/evidence/Susanoo-skin.json) |
| DE_Tsukuyomi_Weave | Generated | [DE_Tsukuyomi_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Materials/DE_Tsukuyomi_Weave.mat) |
| DE_Tsukuyomi_Inlay | Generated | [DE_Tsukuyomi_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Materials/DE_Tsukuyomi_Inlay.mat) |
| Tsukuyomi · Release events | Fired all four | [Tsukuyomi-releases.json](../../art/evidence/Tsukuyomi-releases.json) |
| Tsukuyomi · Unity skin | Sampled | [Tsukuyomi-skin.json](../../art/evidence/Tsukuyomi-skin.json) |
| Susanoo · Mesh audit | Clear at 30 Hz | [Susanoo-inspection.json](../../art/evidence/Susanoo-inspection.json) |
| Susanoo · Isometric | Inspected | [Isometric.png](../../art/renders/Susanoo/Isometric.png) |
| Susanoo · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Susanoo/Motion/BasicAttack.png) |
| Tsukuyomi · Mesh audit | Clear at 30 Hz | [Tsukuyomi-inspection.json](../../art/evidence/Tsukuyomi-inspection.json) |
| Tsukuyomi · Isometric | Inspected | [Isometric.png](../../art/renders/Tsukuyomi/Isometric.png) |
| Tsukuyomi · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Tsukuyomi/Motion/BasicAttack.png) |
| Raijin · Mesh audit | Clear at 30 Hz | [Raijin-inspection.json](../../art/evidence/Raijin-inspection.json) |
| Raijin · Isometric | Inspected | [Isometric.png](../../art/renders/Raijin/Isometric.png) |
| Raijin · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Raijin/Motion/BasicAttack.png) |
| DE_Viracocha_Weave | Generated | [DE_Viracocha_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Materials/DE_Viracocha_Weave.mat) |
| DE_Viracocha_Inlay | Generated | [DE_Viracocha_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Materials/DE_Viracocha_Inlay.mat) |
| Viracocha · Release events | Fired all four | [Viracocha-releases.json](../../art/evidence/Viracocha-releases.json) |
| Viracocha · Unity skin | Sampled | [Viracocha-skin.json](../../art/evidence/Viracocha-skin.json) |
| DE_Supay_Weave | Generated | [DE_Supay_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Materials/DE_Supay_Weave.mat) |
| DE_Supay_Inlay | Generated | [DE_Supay_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Materials/DE_Supay_Inlay.mat) |
| Supay · Release events | Fired all four | [Supay-releases.json](../../art/evidence/Supay-releases.json) |
| Supay · Unity skin | Sampled | [Supay-skin.json](../../art/evidence/Supay-skin.json) |
| Viracocha · Mesh audit | Clear at 30 Hz | [Viracocha-inspection.json](../../art/evidence/Viracocha-inspection.json) |
| Viracocha · Isometric | Inspected | [Isometric.png](../../art/renders/Viracocha/Isometric.png) |
| Viracocha · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Viracocha/Motion/BasicAttack.png) |
| Supay · Mesh audit | Clear at 30 Hz | [Supay-inspection.json](../../art/evidence/Supay-inspection.json) |
| Supay · Isometric | Inspected | [Isometric.png](../../art/renders/Supay/Isometric.png) |
| Supay · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Supay/Motion/BasicAttack.png) |
| DE_Pachamama_Weave | Generated | [DE_Pachamama_Weave.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Materials/DE_Pachamama_Weave.mat) |
| DE_Pachamama_Inlay | Generated | [DE_Pachamama_Inlay.mat](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Materials/DE_Pachamama_Inlay.mat) |
| Pachamama · Release events | Fired all four | [Pachamama-releases.json](../../art/evidence/Pachamama-releases.json) |
| Pachamama · Unity skin | Sampled | [Pachamama-skin.json](../../art/evidence/Pachamama-skin.json) |
| Pachamama · Mesh audit | Clear at 30 Hz | [Pachamama-inspection.json](../../art/evidence/Pachamama-inspection.json) |
| Pachamama · Isometric | Inspected | [Isometric.png](../../art/renders/Pachamama/Isometric.png) |
| Pachamama · Motion sheets | Inspected | [BasicAttack.png](../../art/renders/Pachamama/Motion/BasicAttack.png) |
| Lineup · All | Rendered | [All.png](../../art/renders/Roster/All.png) |
| Lineup · By pantheon | Rendered | [ByPantheon.png](../../art/renders/Roster/ByPantheon.png) |
| Arena · Humanoid NavMesh | Baked | [DE_Eclipse_Walkable.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Navigation/DE_Eclipse_Walkable.asset) |
| Arena · NavMesh Open | 1,704 paths complete | [PracticeOpen.csv](../../art/evidence/Practice/PracticeOpen.csv) |
| Arena · NavMesh Closed | 1,680 paths complete | [PracticeClosed.csv](../../art/evidence/Practice/PracticeClosed.csv) |
| Arena · Four spawn points | Prior art pass, superseded by 12 practice starts | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Arena · Collapse obstacles | Checked both carvers and restored openings | [WalkClosed.csv](../../art/evidence/Practice/WalkClosed.csv) |
| Arena · AI Navigation 2.0.17 | Installed | [manifest.json](../../client/Divine%20Eclipse/Packages/manifest.json) |
| DE_Eclipse_Gold10G · Model | Exported | [DE_Eclipse_Gold10G.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Gold10G.fbx) |
| DE_Eclipse_DroppedGold · Model | Exported | [DE_Eclipse_DroppedGold.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_DroppedGold.fbx) |
| DE_Eclipse_LostRelic · Model | Exported | [DE_Eclipse_LostRelic.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_LostRelic.fbx) |
| DE_Eclipse_Guardian · Model | Exported | [DE_Eclipse_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Guardian.fbx) |
| DE_Eclipse_StartingCache · Model | Exported | [DE_Eclipse_StartingCache.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_StartingCache.fbx) |
| DE_Greek_Explorer · Model | Exported | [DE_Greek_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Explorer.fbx) |
| DE_Japanese_Explorer · Model | Exported | [DE_Japanese_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Explorer.fbx) |
| DE_Egyptian_Explorer · Model | Exported | [DE_Egyptian_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Explorer.fbx) |
| DE_Inca_Explorer · Model | Exported | [DE_Inca_Explorer.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Explorer.fbx) |
| DE_Eclipse_Gold10G · Prefab | Built | [DE_Eclipse_Gold10G.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Gold10G.prefab) |
| DE_Eclipse_DroppedGold · Prefab | Built | [DE_Eclipse_DroppedGold.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_DroppedGold.prefab) |
| DE_Eclipse_LostRelic · Prefab | Built | [DE_Eclipse_LostRelic.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_LostRelic.prefab) |
| DE_Eclipse_Guardian · Prefab | Built | [DE_Eclipse_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Guardian.prefab) |
| DE_Eclipse_StartingCache · Prefab | Built | [DE_Eclipse_StartingCache.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_StartingCache.prefab) |
| DE_Greek_Explorer · Prefab | Built | [DE_Greek_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Explorer.prefab) |
| DE_Japanese_Explorer · Prefab | Built | [DE_Japanese_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Explorer.prefab) |
| DE_Egyptian_Explorer · Prefab | Built | [DE_Egyptian_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Explorer.prefab) |
| DE_Inca_Explorer · Prefab | Built | [DE_Inca_Explorer.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Explorer.prefab) |
| DE_Greek_Explorer · Camera | Captured | [DE_Greek_Explorer.png](../../art/renders/Arena/Objects/DE_Greek_Explorer.png) |
| DE_Eclipse_Gold10G · Camera | Captured | [DE_Eclipse_Gold10G.png](../../art/renders/Arena/Objects/DE_Eclipse_Gold10G.png) |
| DE_Japanese_Explorer · Camera | Captured | [DE_Japanese_Explorer.png](../../art/renders/Arena/Objects/DE_Japanese_Explorer.png) |
| DE_Inca_Explorer · Camera | Captured | [DE_Inca_Explorer.png](../../art/renders/Arena/Objects/DE_Inca_Explorer.png) |
| DE_Egyptian_Explorer · Camera | Captured | [DE_Egyptian_Explorer.png](../../art/renders/Arena/Objects/DE_Egyptian_Explorer.png) |
| DE_Eclipse_Relic · Camera | Captured | [DE_Eclipse_Relic.png](../../art/renders/Arena/Objects/DE_Eclipse_Relic.png) |
| DE_Eclipse_Guardian · Camera | Captured | [DE_Eclipse_Guardian.png](../../art/renders/Arena/Objects/DE_Eclipse_Guardian.png) |
| DE_Eclipse_LostRelic · Camera | Captured | [DE_Eclipse_LostRelic.png](../../art/renders/Arena/Objects/DE_Eclipse_LostRelic.png) |
| DE_Eclipse_DroppedGold · Camera | Captured | [DE_Eclipse_DroppedGold.png](../../art/renders/Arena/Objects/DE_Eclipse_DroppedGold.png) |
| DE_Eclipse_StartingCache · Camera | Captured | [DE_Eclipse_StartingCache.png](../../art/renders/Arena/Objects/DE_Eclipse_StartingCache.png) |
| Map · Greek Gate | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Gate 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Altar | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Sanctuary | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Explorer | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Gold10G | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Gold10G 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Lightning | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Lightning 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Lightning 3 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Greek Lightning 4 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Gate | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Gate 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Altar | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Sanctuary | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Explorer | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Gold10G | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Gold10G 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Fog | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Fog 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Fog 3 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Japanese Fog 4 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Gate | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Gate 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Altar | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Sanctuary | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Explorer | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Gold10G | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Gold10G 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Terrace end | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Terrace end 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Terrace end 3 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Inca Terrace end 4 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Gate | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Gate 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Altar | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Sanctuary | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Explorer | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Gold10G | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Gold10G 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Sandstorm | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Sandstorm 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Sandstorm 3 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Egyptian Sandstorm 4 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse Sanctuary | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse Relic | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse Guardian | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse LostRelic | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse DroppedGold | Inactive variant | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse StartingCache | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse Spawn Greek | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse StartingCache 2 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse Spawn Japanese | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse StartingCache 3 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse Spawn Inca | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse StartingCache 4 | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Map · Eclipse Spawn Egyptian | Placed and reachable | [NavMeshOpen.json](../../art/evidence/NavMeshOpen.json) |
| Arena · Pickup visibility | Compared 19 silhouettes | [Sightlines.json](../../art/evidence/Practice/Sightlines.json) |
| DE_Greek_Laurel · Model | Exported | [DE_Greek_Laurel.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Laurel.fbx) |
| DE_Greek_Ruin · Model | Exported | [DE_Greek_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Ruin.fbx) |
| DE_Greek_Verge · Model | Exported | [DE_Greek_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Verge.fbx) |
| DE_Japanese_Pine · Model | Exported | [DE_Japanese_Pine.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Pine.fbx) |
| DE_Japanese_Bamboo · Model | Exported | [DE_Japanese_Bamboo.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Bamboo.fbx) |
| DE_Japanese_Ruin · Model | Exported | [DE_Japanese_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Ruin.fbx) |
| DE_Japanese_Verge · Model | Exported | [DE_Japanese_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Verge.fbx) |
| DE_Egyptian_Obelisk · Model | Exported | [DE_Egyptian_Obelisk.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Obelisk.fbx) |
| DE_Egyptian_Ruin · Model | Exported | [DE_Egyptian_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Ruin.fbx) |
| DE_Egyptian_Verge · Model | Exported | [DE_Egyptian_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Verge.fbx) |
| DE_Inca_StoneWall · Model | Exported | [DE_Inca_StoneWall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_StoneWall.fbx) |
| DE_Inca_Ruin · Model | Exported | [DE_Inca_Ruin.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ruin.fbx) |
| DE_Inca_Verge · Model | Exported | [DE_Inca_Verge.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Verge.fbx) |
| DE_Greek_Laurel · Prefab | Built | [DE_Greek_Laurel.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Laurel.prefab) |
| DE_Greek_Ruin · Prefab | Built | [DE_Greek_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Ruin.prefab) |
| DE_Greek_Verge · Prefab | Built | [DE_Greek_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Verge.prefab) |
| DE_Japanese_Pine · Prefab | Built | [DE_Japanese_Pine.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Pine.prefab) |
| DE_Japanese_Bamboo · Prefab | Built | [DE_Japanese_Bamboo.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Bamboo.prefab) |
| DE_Japanese_Ruin · Prefab | Built | [DE_Japanese_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Ruin.prefab) |
| DE_Japanese_Verge · Prefab | Built | [DE_Japanese_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Verge.prefab) |
| DE_Egyptian_Obelisk · Prefab | Built | [DE_Egyptian_Obelisk.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Obelisk.prefab) |
| DE_Egyptian_Ruin · Prefab | Built | [DE_Egyptian_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Ruin.prefab) |
| DE_Egyptian_Verge · Prefab | Built | [DE_Egyptian_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Verge.prefab) |
| DE_Inca_StoneWall · Prefab | Built | [DE_Inca_StoneWall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_StoneWall.prefab) |
| DE_Inca_Ruin · Prefab | Built | [DE_Inca_Ruin.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ruin.prefab) |
| DE_Inca_Verge · Prefab | Built | [DE_Inca_Verge.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Verge.prefab) |
| Arena · Greek TopDown | Captured | [GreekTopDown.png](../../art/renders/Arena/GreekTopDown.png) |
| Arena · Greek Isometric | Captured | [GreekIsometric.png](../../art/renders/Arena/GreekIsometric.png) |
| Arena · Greek Garden | Captured | [GreekGarden.png](../../art/renders/Arena/GreekGarden.png) |
| Arena · Greek Altar | Captured | [GreekAltar.png](../../art/renders/Arena/GreekAltar.png) |
| Arena · Greek Sanctuary | Captured | [GreekSanctuary.png](../../art/renders/Arena/GreekSanctuary.png) |
| Arena · Egyptian TopDown | Captured | [EgyptianTopDown.png](../../art/renders/Arena/EgyptianTopDown.png) |
| Arena · Egyptian Isometric | Captured | [EgyptianIsometric.png](../../art/renders/Arena/EgyptianIsometric.png) |
| Arena · Egyptian Garden | Captured | [EgyptianGarden.png](../../art/renders/Arena/EgyptianGarden.png) |
| Arena · Egyptian Altar | Captured | [EgyptianAltar.png](../../art/renders/Arena/EgyptianAltar.png) |
| Arena · Egyptian Sanctuary | Captured | [EgyptianSanctuary.png](../../art/renders/Arena/EgyptianSanctuary.png) |
| Arena · Japanese TopDown | Captured | [JapaneseTopDown.png](../../art/renders/Arena/JapaneseTopDown.png) |
| Arena · Japanese Isometric | Captured | [JapaneseIsometric.png](../../art/renders/Arena/JapaneseIsometric.png) |
| Arena · Japanese Garden | Captured | [JapaneseGarden.png](../../art/renders/Arena/JapaneseGarden.png) |
| Arena · Japanese Altar | Captured | [JapaneseAltar.png](../../art/renders/Arena/JapaneseAltar.png) |
| Arena · Japanese Sanctuary | Captured | [JapaneseSanctuary.png](../../art/renders/Arena/JapaneseSanctuary.png) |
| Arena · Inca TopDown | Captured | [IncaTopDown.png](../../art/renders/Arena/IncaTopDown.png) |
| Arena · Inca Isometric | Captured | [IncaIsometric.png](../../art/renders/Arena/IncaIsometric.png) |
| Arena · Inca Garden | Captured | [IncaGarden.png](../../art/renders/Arena/IncaGarden.png) |
| Arena · Inca Altar | Captured | [IncaAltar.png](../../art/renders/Arena/IncaAltar.png) |
| Arena · Inca Sanctuary | Captured | [IncaSanctuary.png](../../art/renders/Arena/IncaSanctuary.png) |
| Arena · Eclipse TopDown | Captured | [EclipseTopDown.png](../../art/renders/Arena/EclipseTopDown.png) |
| Arena · Eclipse Isometric | Captured | [EclipseIsometric.png](../../art/renders/Arena/EclipseIsometric.png) |
| Arena · Eclipse panorama | Generated | [DE_Eclipse_Corona.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Corona.png) |
| Arena · Corona skybox | Assigned | [DE_Eclipse_Corona.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Corona.mat) |
| Arena · Lightmap settings | Configured | [DE_Eclipse_Dawn.lighting](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Eclipse_Dawn.lighting) |
| Arena · DE_Eclipse_Dawn volume | Assigned | [DE_Eclipse_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Eclipse_Dawn.asset) |
| Arena · DE_Greek_Dawn volume | Assigned | [DE_Greek_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Greek_Dawn.asset) |
| Arena · DE_Japanese_Dawn volume | Assigned | [DE_Japanese_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Japanese_Dawn.asset) |
| Arena · DE_Inca_Dawn volume | Assigned | [DE_Inca_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Inca_Dawn.asset) |
| Arena · DE_Egyptian_Dawn volume | Assigned | [DE_Egyptian_Dawn.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Lighting/DE_Egyptian_Dawn.asset) |
| Arena · Lighting | Baked | [LightingData.asset](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/LightingData.asset) |
| Arena · Sky review | Rendered | [EclipseSky.png](../../art/renders/Practice/Map/EclipseSky.png) |
| Arena · Baked lighting and profiles | Reloaded and tested | [Lighting.json](../../art/evidence/Practice/Lighting.json) |
| Arena · Lightmap-0_comp_light | 173 receivers | [Lightmap-0_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-0_comp_light.exr) |
| Arena · Lightmap-1_comp_light | 53 receivers | [Lightmap-1_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-1_comp_light.exr) |
| Arena · Lightmap-2_comp_light | 16 receivers | [Lightmap-2_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-2_comp_light.exr) |
| Arena · Lightmap-3_comp_light | 37 receivers | [Lightmap-3_comp_light.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/Lightmap-3_comp_light.exr) |
| Arena · Baked reflection | Reloaded | [ReflectionProbe-0.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/ReflectionProbe-0.exr) |
| Arena · Baked environment | Saved by Unity | [ReflectionProbe-1.exr](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP/ReflectionProbe-1.exr) |
| DE_Eclipse_Wind | Generated | [DE_Eclipse_Wind.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Wind.png) |
| DE_Greek_Caution | Generated | [DE_Greek_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Caution.png) |
| DE_Japanese_Caution | Generated | [DE_Japanese_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Caution.png) |
| DE_Inca_Caution | Generated | [DE_Inca_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Caution.png) |
| DE_Egyptian_Caution | Generated | [DE_Egyptian_Caution.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Caution.png) |
| DE_Eclipse_Footprint · Model | Exported | [DE_Eclipse_Footprint.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Footprint.fbx) |
| DE_Eclipse_Veil · Model | Exported | [DE_Eclipse_Veil.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Veil.fbx) |
| DE_Eclipse_Fork · Model | Exported | [DE_Eclipse_Fork.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Fork.fbx) |
| Arena · Event sources | Saved | [Weather.blend](../../art/blender/source/Weather.blend) |
| Arena · DE_Greek_Caution | Created | [DE_Greek_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Caution.mat) |
| Arena · DE_Greek_Fork | Created | [DE_Greek_Fork.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Fork.mat) |
| Arena · DE_Greek_Discharge | Created | [DE_Greek_Discharge.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Discharge.mat) |
| Arena · DE_Japanese_Caution | Created | [DE_Japanese_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Caution.mat) |
| Arena · DE_Japanese_Mist | Created | [DE_Japanese_Mist.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Mist.mat) |
| Arena · DE_Japanese_Drift | Created | [DE_Japanese_Drift.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Drift.mat) |
| Arena · DE_Inca_Caution | Created | [DE_Inca_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Caution.mat) |
| Arena · DE_Inca_Debris | Created | [DE_Inca_Debris.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Debris.mat) |
| Arena · DE_Inca_Dust | Created | [DE_Inca_Dust.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Dust.mat) |
| Arena · DE_Egyptian_Caution | Created | [DE_Egyptian_Caution.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Caution.mat) |
| Arena · DE_Egyptian_Sirocco | Created | [DE_Egyptian_Sirocco.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Sirocco.mat) |
| Arena · DE_Egyptian_Drift | Created | [DE_Egyptian_Drift.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Drift.mat) |
| Arena · DE_Eclipse_Claim | Created | [DE_Eclipse_Claim.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Claim.mat) |
| Arena · DE_Eclipse_Boundary | Created | [DE_Eclipse_Boundary.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Boundary.mat) |
| Arena · DE_Greek_LightningVisual | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Japanese_FogVisual | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Inca_LandslideVisual | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Egyptian_SandstormVisual | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Greek_AltarCapture | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Japanese_AltarCapture | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Inca_AltarCapture | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Egyptian_AltarCapture | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Eclipse_RelicCapture | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Arena · DE_Eclipse_Ring | Preview tested | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Preview · Greek_Warning | Captured on Mobile | [Greek_Warning.png](../../art/renders/Practice/Events/Greek_Warning.png) |
| Preview · Greek_Play | Captured on Mobile | [Greek_Play.png](../../art/renders/Practice/Events/Greek_Play.png) |
| Preview · Greek_Motion | Captured on Mobile | [Greek_Motion.png](../../art/renders/Practice/Events/Greek_Motion.png) |
| Preview · Greek_Coverage | Captured on Mobile | [Greek_Coverage.png](../../art/renders/Practice/Events/Greek_Coverage.png) |
| Preview · Greek_Stop | Captured on Mobile | [Greek_Stop.png](../../art/renders/Practice/Events/Greek_Stop.png) |
| Preview · Japanese_Warning | Captured on Mobile | [Japanese_Warning.png](../../art/renders/Practice/Events/Japanese_Warning.png) |
| Preview · Japanese_Play | Captured on Mobile | [Japanese_Play.png](../../art/renders/Practice/Events/Japanese_Play.png) |
| Preview · Japanese_Motion | Captured on Mobile | [Japanese_Motion.png](../../art/renders/Practice/Events/Japanese_Motion.png) |
| Preview · Japanese_Coverage | Captured on Mobile | [Japanese_Coverage.png](../../art/renders/Practice/Events/Japanese_Coverage.png) |
| Preview · Japanese_Stop | Captured on Mobile | [Japanese_Stop.png](../../art/renders/Practice/Events/Japanese_Stop.png) |
| Preview · Inca_Warning | Captured on Mobile | [Inca_Warning.png](../../art/renders/Practice/Events/Inca_Warning.png) |
| Preview · Inca_Play | Captured on Mobile | [Inca_Play.png](../../art/renders/Practice/Events/Inca_Play.png) |
| Preview · Inca_Motion | Captured on Mobile | [Inca_Motion.png](../../art/renders/Practice/Events/Inca_Motion.png) |
| Preview · Inca_Coverage | Captured on Mobile | [Inca_Coverage.png](../../art/renders/Practice/Events/Inca_Coverage.png) |
| Preview · Inca_Stop | Captured on Mobile | [Inca_Stop.png](../../art/renders/Practice/Events/Inca_Stop.png) |
| Preview · Egyptian_Warning | Captured on Mobile | [Egyptian_Warning.png](../../art/renders/Practice/Events/Egyptian_Warning.png) |
| Preview · Egyptian_Play | Captured on Mobile | [Egyptian_Play.png](../../art/renders/Practice/Events/Egyptian_Play.png) |
| Preview · Egyptian_Motion | Captured on Mobile | [Egyptian_Motion.png](../../art/renders/Practice/Events/Egyptian_Motion.png) |
| Preview · Egyptian_Coverage | Captured on Mobile | [Egyptian_Coverage.png](../../art/renders/Practice/Events/Egyptian_Coverage.png) |
| Preview · Egyptian_Stop | Captured on Mobile | [Egyptian_Stop.png](../../art/renders/Practice/Events/Egyptian_Stop.png) |
| Preview · Radius_85m | Captured on Mobile | [Radius_85m.png](../../art/renders/Arena/Events/Radius_85m.png) |
| Preview · Edge_85m | Captured on Mobile | [Edge_85m.png](../../art/renders/Arena/Events/Edge_85m.png) |
| Preview · Radius_55m | Captured on Mobile | [Radius_55m.png](../../art/renders/Arena/Events/Radius_55m.png) |
| Preview · Edge_55m | Captured on Mobile | [Edge_55m.png](../../art/renders/Arena/Events/Edge_55m.png) |
| Preview · Radius_40m | Captured on Mobile | [Radius_40m.png](../../art/renders/Arena/Events/Radius_40m.png) |
| Preview · Edge_40m | Captured on Mobile | [Edge_40m.png](../../art/renders/Arena/Events/Edge_40m.png) |
| Preview · Radius_25m | Captured on Mobile | [Radius_25m.png](../../art/renders/Arena/Events/Radius_25m.png) |
| Preview · Edge_25m | Captured on Mobile | [Edge_25m.png](../../art/renders/Arena/Events/Edge_25m.png) |
| Preview · Radius_12m | Captured on Mobile | [Radius_12m.png](../../art/renders/Arena/Events/Radius_12m.png) |
| Preview · Edge_12m | Captured on Mobile | [Edge_12m.png](../../art/renders/Arena/Events/Edge_12m.png) |
| Preview · Radius_3m | Captured on Mobile | [Radius_3m.png](../../art/renders/Arena/Events/Radius_3m.png) |
| Preview · Edge_3m | Captured on Mobile | [Edge_3m.png](../../art/renders/Arena/Events/Edge_3m.png) |
| Preview · Greek_Claim_000 | Captured on Mobile | [Greek_Claim_000.png](../../art/renders/Practice/Events/Greek_Claim_000.png) |
| Preview · Greek_Claim_050 | Captured on Mobile | [Greek_Claim_050.png](../../art/renders/Practice/Events/Greek_Claim_050.png) |
| Preview · Greek_Claim_100 | Captured on Mobile | [Greek_Claim_100.png](../../art/renders/Practice/Events/Greek_Claim_100.png) |
| Preview · Japanese_Claim_000 | Captured on Mobile | [Japanese_Claim_000.png](../../art/renders/Practice/Events/Japanese_Claim_000.png) |
| Preview · Japanese_Claim_050 | Captured on Mobile | [Japanese_Claim_050.png](../../art/renders/Practice/Events/Japanese_Claim_050.png) |
| Preview · Japanese_Claim_100 | Captured on Mobile | [Japanese_Claim_100.png](../../art/renders/Practice/Events/Japanese_Claim_100.png) |
| Preview · Inca_Claim_000 | Captured on Mobile | [Inca_Claim_000.png](../../art/renders/Practice/Events/Inca_Claim_000.png) |
| Preview · Inca_Claim_050 | Captured on Mobile | [Inca_Claim_050.png](../../art/renders/Practice/Events/Inca_Claim_050.png) |
| Preview · Inca_Claim_100 | Captured on Mobile | [Inca_Claim_100.png](../../art/renders/Practice/Events/Inca_Claim_100.png) |
| Preview · Egyptian_Claim_000 | Captured on Mobile | [Egyptian_Claim_000.png](../../art/renders/Practice/Events/Egyptian_Claim_000.png) |
| Preview · Egyptian_Claim_050 | Captured on Mobile | [Egyptian_Claim_050.png](../../art/renders/Practice/Events/Egyptian_Claim_050.png) |
| Preview · Egyptian_Claim_100 | Captured on Mobile | [Egyptian_Claim_100.png](../../art/renders/Practice/Events/Egyptian_Claim_100.png) |
| Preview · Eclipse_Claim_000 | Captured on Mobile | [Eclipse_Claim_000.png](../../art/renders/Practice/Events/Eclipse_Claim_000.png) |
| Preview · Eclipse_Claim_050 | Captured on Mobile | [Eclipse_Claim_050.png](../../art/renders/Practice/Events/Eclipse_Claim_050.png) |
| Preview · Eclipse_Claim_100 | Captured on Mobile | [Eclipse_Claim_100.png](../../art/renders/Practice/Events/Eclipse_Claim_100.png) |
| Arena · Editor preview | Tested all states | [EventPreviews.json](../../art/evidence/Practice/EventPreviews.json) |
| Preview sheet · Weather | Generated | [Weather.png](../../art/renders/Arena/Events/Weather.png) |
| Preview sheet · Dials | Generated | [Dials.png](../../art/renders/Arena/Events/Dials.png) |
| Preview sheet · Radii | Generated | [Radii.png](../../art/renders/Arena/Events/Radii.png) |
| Preview sheet · Edge | Generated | [Edge.png](../../art/renders/Arena/Events/Edge.png) |
| Preview sheet · Landmarks | Generated | [Landmarks.png](../../art/renders/Arena/Events/Landmarks.png) |
| Arena · Capture visibility | Compared five capture indicators | [CaptureSightlines.json](../../art/evidence/Practice/CaptureSightlines.json) |
| Arena · Placement inventory | Measured | [Placements.json](../../art/evidence/Practice/Placements.json) |
| Arena · Editor rendering | 48 matching views compared for means and peaks | [Performance.csv](../../art/evidence/Presentation/Performance.csv) |
| Arena · Material baseline | 11 views and 176 frames | [BeforeAtlas.json](../../art/evidence/BeforeAtlas.json) |
| DE_Eclipse_Surface | Generated | [DE_Eclipse_Surface.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Surface.png) |
| DE_Eclipse_Patina · Material | Generated | [DE_Eclipse_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Patina.mat) |
| DE_Greek_Patina · Material | Generated | [DE_Greek_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_Patina.mat) |
| DE_Japanese_Patina · Material | Generated | [DE_Japanese_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Japanese_Patina.mat) |
| DE_Egyptian_Patina · Material | Generated | [DE_Egyptian_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Egyptian_Patina.mat) |
| DE_Inca_Patina · Material | Generated | [DE_Inca_Patina.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Inca_Patina.mat) |
| Arena · Material comparison | Measured | [MaterialComparison.json](../../art/evidence/MaterialComparison.json) |
| Arena · NavMesh reopened | 1,704 walks after reopening | [WalkRestored.csv](../../art/evidence/Practice/WalkRestored.csv) |
| Zeus · In arena | Instantiated | [Zeus.png](../../art/renders/Roster/InArena/Zeus.png) |
| Poseidon · In arena | Instantiated | [Poseidon.png](../../art/renders/Roster/InArena/Poseidon.png) |
| Ares · In arena | Instantiated | [Ares.png](../../art/renders/Roster/InArena/Ares.png) |
| Athena · In arena | Instantiated | [Athena.png](../../art/renders/Roster/InArena/Athena.png) |
| Ra · In arena | Instantiated | [Ra.png](../../art/renders/Roster/InArena/Ra.png) |
| Horus · In arena | Instantiated | [Horus.png](../../art/renders/Roster/InArena/Horus.png) |
| Neith · In arena | Instantiated | [Neith.png](../../art/renders/Roster/InArena/Neith.png) |
| Anubis · In arena | Instantiated | [Anubis.png](../../art/renders/Roster/InArena/Anubis.png) |
| Tsukuyomi · In arena | Instantiated | [Tsukuyomi.png](../../art/renders/Roster/InArena/Tsukuyomi.png) |
| Raijin · In arena | Instantiated | [Raijin.png](../../art/renders/Roster/InArena/Raijin.png) |
| Susanoo · In arena | Instantiated | [Susanoo.png](../../art/renders/Roster/InArena/Susanoo.png) |
| Amaterasu · In arena | Instantiated | [Amaterasu.png](../../art/renders/Roster/InArena/Amaterasu.png) |
| Inti · In arena | Instantiated | [Inti.png](../../art/renders/Roster/InArena/Inti.png) |
| Viracocha · In arena | Instantiated | [Viracocha.png](../../art/renders/Roster/InArena/Viracocha.png) |
| Supay · In arena | Instantiated | [Supay.png](../../art/renders/Roster/InArena/Supay.png) |
| Pachamama · In arena | Instantiated | [Pachamama.png](../../art/renders/Roster/InArena/Pachamama.png) |
| Integration · Arena and training | Both scenes loaded and 160 clips played | [ImportReview.json](../../art/evidence/Practice/ImportReview.json) |
| Arena · 16 champion comparison | Rendered | [UnityArena.png](../../art/renders/Roster/UnityArena.png) |
| Integration · SunTrial | Exercised in Play Mode | [TrainingRegression.json](../../art/evidence/Practice/TrainingRegression.json) |
| Integration · Clean batch import | 4a7f9495 · 0 import errors, 0 art warnings | [CleanImport.json](../../art/evidence/Practice/CleanImport.json) |
| DE_Eclipse_Ground · Triangle collision | Pre-baked | [DE_Eclipse_Ground.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Ground.fbx.meta) |
| DE_Eclipse_Way · Triangle collision | Pre-baked | [DE_Eclipse_Way.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Way.fbx.meta) |
| DE_Eclipse_Sanctuary · Triangle collision | Pre-baked | [DE_Eclipse_Sanctuary.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Sanctuary.fbx.meta) |
| DE_Eclipse_Seat · Triangle collision | Pre-baked | [DE_Eclipse_Seat.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Seat.fbx.meta) |
| DE_Greek_Ground · Triangle collision | Pre-baked | [DE_Greek_Ground.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Ground.fbx.meta) |
| DE_Greek_Way · Triangle collision | Pre-baked | [DE_Greek_Way.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Way.fbx.meta) |
| DE_Greek_CornerR · Triangle collision | Pre-baked | [DE_Greek_CornerR.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_CornerR.fbx.meta) |
| DE_Greek_CornerL · Triangle collision | Pre-baked | [DE_Greek_CornerL.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_CornerL.fbx.meta) |
| DE_Greek_Altar · Triangle collision | Pre-baked | [DE_Greek_Altar.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Altar.fbx.meta) |
| DE_Greek_Sanctuary · Triangle collision | Pre-baked | [DE_Greek_Sanctuary.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Sanctuary.fbx.meta) |
| DE_Japanese_Ground · Triangle collision | Pre-baked | [DE_Japanese_Ground.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Ground.fbx.meta) |
| DE_Japanese_Way · Triangle collision | Pre-baked | [DE_Japanese_Way.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Way.fbx.meta) |
| DE_Japanese_CornerR · Triangle collision | Pre-baked | [DE_Japanese_CornerR.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_CornerR.fbx.meta) |
| DE_Japanese_CornerL · Triangle collision | Pre-baked | [DE_Japanese_CornerL.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_CornerL.fbx.meta) |
| DE_Japanese_Altar · Triangle collision | Pre-baked | [DE_Japanese_Altar.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Altar.fbx.meta) |
| DE_Japanese_Sanctuary · Triangle collision | Pre-baked | [DE_Japanese_Sanctuary.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sanctuary.fbx.meta) |
| DE_Egyptian_Ground · Triangle collision | Pre-baked | [DE_Egyptian_Ground.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Ground.fbx.meta) |
| DE_Egyptian_Way · Triangle collision | Pre-baked | [DE_Egyptian_Way.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Way.fbx.meta) |
| DE_Egyptian_CornerR · Triangle collision | Pre-baked | [DE_Egyptian_CornerR.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_CornerR.fbx.meta) |
| DE_Egyptian_CornerL · Triangle collision | Pre-baked | [DE_Egyptian_CornerL.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_CornerL.fbx.meta) |
| DE_Egyptian_Altar · Triangle collision | Pre-baked | [DE_Egyptian_Altar.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Altar.fbx.meta) |
| DE_Egyptian_Sanctuary · Triangle collision | Pre-baked | [DE_Egyptian_Sanctuary.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Sanctuary.fbx.meta) |
| DE_Inca_Ground · Triangle collision | Pre-baked | [DE_Inca_Ground.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ground.fbx.meta) |
| DE_Inca_Way · Triangle collision | Pre-baked | [DE_Inca_Way.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Way.fbx.meta) |
| DE_Inca_CornerR · Triangle collision | Pre-baked | [DE_Inca_CornerR.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_CornerR.fbx.meta) |
| DE_Inca_CornerL · Triangle collision | Pre-baked | [DE_Inca_CornerL.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_CornerL.fbx.meta) |
| DE_Inca_Altar · Triangle collision | Pre-baked | [DE_Inca_Altar.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Altar.fbx.meta) |
| DE_Inca_Sanctuary · Triangle collision | Pre-baked | [DE_Inca_Sanctuary.fbx.meta](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Sanctuary.fbx.meta) |
| Arena · Player collision | 113 pre-baked mesh instances | [MeshBakes.csv](../../art/evidence/Practice/MeshBakes.csv) |
| Integration · MacBuild | 4a7f9495 · Sun Trial, 0 errors and 2 notices | [TrainingBuild.json](../../art/evidence/Practice/TrainingBuild.json) |
| Integration · ArenaBuild | 4a7f9495 · Arena_MVP, 0 errors and 2 notices | [ArenaBuild.json](../../art/evidence/Practice/ArenaBuild.json) |
| Integration · Scope and metadata | 1,498 distinct GUIDs, protected paths unchanged | [Scope.json](../../art/evidence/Presentation/Scope.json) |
| Integration · Baseline import | Passed before collision baking | [ImportBeforeCollision.json](../../art/evidence/ImportBeforeCollision.json) |
| Arena · NavMesh restored | 1,704 paths match the open state | [PracticeRestored.csv](../../art/evidence/Practice/PracticeRestored.csv) |
| Project status | Updated | [README.md](../../README.md) |
| Arena · Module bindings | Verified | [ArenaKit.json](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaKit.json) |
| DE_Eclipse_Capture · Shader | Compiled in arena build | [DE_Eclipse_Capture.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Capture.shader) |
| DE_Eclipse_Drift · Shader | Compiled in arena build | [DE_Eclipse_Drift.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Drift.shader) |
| DE_Eclipse_Ring · Shader | Compiled in arena build | [DE_Eclipse_Ring.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Ring.shader) |
| DE_Eclipse_Sky · Shader | Compiled in arena build | [DE_Eclipse_Sky.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Sky.shader) |
| DE_Eclipse_Weather · Shader | Compiled in arena build | [DE_Eclipse_Weather.shader](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Eclipse_Weather.shader) |
| CaptureAreaVisual · Visual | Verified in Editor | [CaptureAreaVisual.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/CaptureAreaVisual.cs) |
| ChampionReleaseVisual · Visual | Verified in Editor | [ChampionReleaseVisual.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/ChampionReleaseVisual.cs) |
| EclipseRingVisual · Visual | Verified in Editor | [EclipseRingVisual.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/EclipseRingVisual.cs) |
| EnvironmentalEventVisual · Visual | Verified in Editor | [EnvironmentalEventVisual.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/EnvironmentalEventVisual.cs) |
| ArenaAssembly · Editor | Compiled | [ArenaAssembly.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaAssembly.cs) |
| ArenaDisplays · Editor | Compiled | [ArenaDisplays.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaDisplays.cs) |
| ArenaLighting · Editor | Compiled | [ArenaLighting.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaLighting.cs) |
| ArenaNavigation · Editor | Compiled | [ArenaNavigation.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaNavigation.cs) |
| ArenaPreview · Editor | Compiled | [ArenaPreview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaPreview.cs) |
| ArenaReview · Editor | Compiled | [ArenaReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaReview.cs) |
| ArenaSightlines · Editor | Compiled | [ArenaSightlines.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArenaSightlines.cs) |
| ArtEffects · Editor | Compiled | [ArtEffects.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArtEffects.cs) |
| ArtPipeline · Editor | Compiled | [ArtPipeline.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArtPipeline.cs) |
| ArtReview · Editor | Compiled | [ArtReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ArtReview.cs) |
| EffectReview · Editor | Compiled | [EffectReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/EffectReview.cs) |
| FrameReview · Editor | Compiled | [FrameReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/FrameReview.cs) |
| ImportReview · Editor | Compiled | [ImportReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/ImportReview.cs) |
| LightingReview · Editor | Compiled | [LightingReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/LightingReview.cs) |
| PreviewReview · Editor | Compiled | [PreviewReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/PreviewReview.cs) |
| RosterReview · Editor | Compiled | [RosterReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/RosterReview.cs) |
| SceneInventory · Editor | Compiled | [SceneInventory.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/SceneInventory.cs) |
| SkinReview · Editor | Compiled | [SkinReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/SkinReview.cs) |
| TrialReview · Editor | Compiled | [TrialReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/TrialReview.cs) |
| Baked overdraw check · Shader | Verified in Editor | [DE_Layers.shader](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Layers.shader) |
| Art · Regression checks | Verified | [verify.py](../../art/blender/scripts/verify.py) |
| Art · Reports | Generated | [report.py](../../art/blender/scripts/report.py) |
| Greek · Frame pairs | Release contact sheet | [GreekReleases.png](../../art/renders/Roster/GreekReleases.png) |
| Egyptian · Frame pairs | Release contact sheet | [EgyptianReleases.png](../../art/renders/Roster/EgyptianReleases.png) |
| Japanese · Frame pairs | Release contact sheet | [JapaneseReleases.png](../../art/renders/Roster/JapaneseReleases.png) |
| Inca · Frame pairs | Release contact sheet | [IncaReleases.png](../../art/renders/Roster/IncaReleases.png) |
| Roster · Portraits | Common framing check | [Portraits.png](../../art/renders/Roster/Portraits.png) |
| Motion · Stored frame audit | Compared all source frames | [SequenceReview.json](../../art/evidence/SequenceReview.json) |
| DE_Greek_Landscape | Exported | [DE_Greek_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Landscape.fbx) |
| DE_Japanese_Landscape | Exported | [DE_Japanese_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Landscape.fbx) |
| DE_Inca_Landscape | Exported | [DE_Inca_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Landscape.fbx) |
| DE_Egyptian_Landscape | Exported | [DE_Egyptian_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Landscape.fbx) |
| DE_Eclipse_Landscape | Exported | [DE_Eclipse_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Landscape.fbx) |
| Practice · Trail network | Exported | [DE_Eclipse_Layout.json](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Eclipse_Layout.json) |
| DE_Eclipse_Landscape · Master | Generated | [DE_Eclipse_Landscape.blend](../../art/blender/source/DE_Eclipse_Landscape.blend) |
| DE_Egyptian_Landscape · Texture | Painted | [DE_Egyptian_Landscape.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Landscape.png) |
| DE_Inca_Landscape · Texture | Painted | [DE_Inca_Landscape.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Landscape.png) |
| DE_Greek_Landscape · Texture | Painted | [DE_Greek_Landscape.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Landscape.png) |
| DE_Japanese_Landscape · Texture | Painted | [DE_Japanese_Landscape.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Landscape.png) |
| DE_Eclipse_Landscape · Texture | Painted | [DE_Eclipse_Landscape.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Landscape.png) |
| DE_Greek_Landscape · Ground | 2048 px, baked collision | [DE_Greek_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Landscape.fbx) |
| DE_Japanese_Landscape · Ground | 2048 px, baked collision | [DE_Japanese_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Landscape.fbx) |
| DE_Inca_Landscape · Ground | 2048 px, baked collision | [DE_Inca_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Landscape.fbx) |
| DE_Egyptian_Landscape · Ground | 2048 px, baked collision | [DE_Egyptian_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Landscape.fbx) |
| DE_Eclipse_Landscape · Ground | 1024 px, baked collision | [DE_Eclipse_Landscape.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Landscape.fbx) |
| Practice · Arena | Reassembled and baked | [Arena_MVP.unity](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) |
| Practice · Blockout | (160.00, 4.66, 160.00) / 711 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Blockout.txt](../../art/evidence/Practice/Blockout.txt) |
| DE_Inca_Countryside · Texture | 1024 px | [DE_Inca_Countryside.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Inca_Countryside.png) |
| DE_Inca_Outcrop · Model | 60 triangles | [DE_Inca_Outcrop.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Outcrop.fbx) |
| DE_Inca_Hearth · Model | 144 triangles | [DE_Inca_Hearth.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Hearth.fbx) |
| DE_Inca_Swallow · Model | 48 triangles | [DE_Inca_Swallow.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Swallow.fbx) |
| DE_Inca_Pennant · Model | 100 triangles | [DE_Inca_Pennant.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Pennant.fbx) |
| DE_Inca_Standard · Model | 108 triangles | [DE_Inca_Standard.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Standard.fbx) |
| DE_Inca_AylluHouse · Model | 5076 triangles | [DE_Inca_AylluHouse.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_AylluHouse.fbx) |
| DE_Inca_Kallanka · Model | 3780 triangles | [DE_Inca_Kallanka.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Kallanka.fbx) |
| DE_Inca_SunStone · Model | 144 triangles | [DE_Inca_SunStone.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_SunStone.fbx) |
| DE_Inca_FittedWall · Model | 576 triangles | [DE_Inca_FittedWall.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_FittedWall.fbx) |
| DE_Inca_Cordillera · Model | 2120 triangles | [DE_Inca_Cordillera.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Cordillera.fbx) |
| DE_Inca_AndenesStair · Model | 1792 triangles | [DE_Inca_AndenesStair.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_AndenesStair.fbx) |
| DE_Inca_FarmTerrace · Model | 2532 triangles | [DE_Inca_FarmTerrace.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_FarmTerrace.fbx) |
| DE_Inca_Quinoa · Model | 16880 triangles | [DE_Inca_Quinoa.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Quinoa.fbx) |
| DE_Inca_Quenua · Model | 412 triangles | [DE_Inca_Quenua.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Quenua.fbx) |
| DE_Inca_TreeFern · Model | 504 triangles | [DE_Inca_TreeFern.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_TreeFern.fbx) |
| DE_Inca_Urubamba · Model | 2240 triangles | [DE_Inca_Urubamba.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Urubamba.fbx) |
| DE_Inca_Ichu0 · Model | 1652 triangles | [DE_Inca_Ichu0.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ichu0.fbx) |
| DE_Inca_Ichu1 · Model | 912 triangles | [DE_Inca_Ichu1.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ichu1.fbx) |
| DE_Inca_Ichu2 · Model | 2812 triangles | [DE_Inca_Ichu2.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ichu2.fbx) |
| DE_Inca_Ichu3 · Model | 912 triangles | [DE_Inca_Ichu3.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Ichu3.fbx) |
| Inca · Scenery | 148 placements | [DE_Inca_Scenery.json](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Inca_Scenery.json) |
| DE_Inca_Countryside · Master | Generated | [DE_Inca_Countryside.blend](../../art/blender/source/DE_Inca_Countryside.blend) |
| DE_Inca_Outcrop · Prefab | Rock, 60 triangles | [DE_Inca_Outcrop.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Outcrop.prefab) |
| DE_Inca_Hearth · Prefab | Smoke, 144 triangles | [DE_Inca_Hearth.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Hearth.prefab) |
| DE_Inca_Swallow · Prefab | Flight, 48 triangles | [DE_Inca_Swallow.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Swallow.prefab) |
| DE_Inca_Pennant · Prefab | 3 cloth joints, 100 triangles | [DE_Inca_Pennant.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Pennant.prefab) |
| DE_Inca_Standard · Prefab | Stone, 108 triangles | [DE_Inca_Standard.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Standard.prefab) |
| DE_Inca_AylluHouse · Prefab | Stone, 5076 triangles | [DE_Inca_AylluHouse.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_AylluHouse.prefab) |
| DE_Inca_Kallanka · Prefab | Stone, 3780 triangles | [DE_Inca_Kallanka.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Kallanka.prefab) |
| DE_Inca_SunStone · Prefab | Stone, 144 triangles | [DE_Inca_SunStone.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_SunStone.prefab) |
| DE_Inca_FittedWall · Prefab | Stone, 576 triangles | [DE_Inca_FittedWall.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_FittedWall.prefab) |
| DE_Inca_Cordillera · Prefab | Horizon, 2120 triangles | [DE_Inca_Cordillera.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Cordillera.prefab) |
| DE_Inca_AndenesStair · Prefab | Stone, 1792 triangles | [DE_Inca_AndenesStair.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_AndenesStair.prefab) |
| DE_Inca_FarmTerrace · Prefab | Stone, 2532 triangles | [DE_Inca_FarmTerrace.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_FarmTerrace.prefab) |
| DE_Inca_Quinoa · Prefab | Grass, 16880 triangles | [DE_Inca_Quinoa.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Quinoa.prefab) |
| DE_Inca_Quenua · Prefab | Leaves, 412 triangles | [DE_Inca_Quenua.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Quenua.prefab) |
| DE_Inca_TreeFern · Prefab | Leaves, 504 triangles | [DE_Inca_TreeFern.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_TreeFern.prefab) |
| DE_Inca_Urubamba · Prefab | Water, 2240 triangles | [DE_Inca_Urubamba.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Urubamba.prefab) |
| DE_Inca_Ichu0 · Prefab | Grass, 1652 triangles | [DE_Inca_Ichu0.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ichu0.prefab) |
| DE_Inca_Ichu1 · Prefab | Grass, 912 triangles | [DE_Inca_Ichu1.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ichu1.prefab) |
| DE_Inca_Ichu2 · Prefab | Grass, 2812 triangles | [DE_Inca_Ichu2.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ichu2.prefab) |
| DE_Inca_Ichu3 · Prefab | Grass, 912 triangles | [DE_Inca_Ichu3.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Ichu3.prefab) |
| Practice · IncaCalibration | (160.00, 4.66, 160.00) / 2520 nav triangles / 141 sites / 1680 paths / 151 direct trails / 1 flags | [IncaCalibration.txt](../../art/evidence/Practice/IncaCalibration.txt) |
| DE_Inca_Foothills · Model | 7403 triangles | [DE_Inca_Foothills.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Foothills.fbx) |
| DE_Inca_UrubambaFord · Model | 244 triangles | [DE_Inca_UrubambaFord.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_UrubambaFord.fbx) |
| DE_Inca_UrubambaBank · Model | 3480 triangles | [DE_Inca_UrubambaBank.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_UrubambaBank.fbx) |
| DE_Inca_Foothills · Prefab | Horizon, 7403 triangles | [DE_Inca_Foothills.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Foothills.prefab) |
| DE_Inca_UrubambaFord · Prefab | Horizon, 244 triangles | [DE_Inca_UrubambaFord.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_UrubambaFord.prefab) |
| DE_Inca_UrubambaBank · Prefab | Grass, 3480 triangles | [DE_Inca_UrubambaBank.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_UrubambaBank.prefab) |
| Practice · Inca | (160.00, 4.66, 160.00) / 2530 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Inca.txt](../../art/evidence/Practice/Inca.txt) |
| Practice · IncaDetour | (160.00, 4.66, 160.00) / 2542 nav triangles / 139 sites / 1656 paths / 144 direct trails / 0 flags | [IncaDetour.txt](../../art/evidence/Practice/IncaDetour.txt) |
| Practice · IncaRestored | (160.00, 4.66, 160.00) / 2530 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [IncaRestored.txt](../../art/evidence/Practice/IncaRestored.txt) |
| DE_Greek_Countryside · Texture | 1024 px | [DE_Greek_Countryside.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Greek_Countryside.png) |
| DE_Greek_Outcrop · Model | 60 triangles | [DE_Greek_Outcrop.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Outcrop.fbx) |
| DE_Greek_Hearth · Model | 144 triangles | [DE_Greek_Hearth.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Hearth.fbx) |
| DE_Greek_Swallow · Model | 48 triangles | [DE_Greek_Swallow.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Swallow.fbx) |
| DE_Greek_Pennant · Model | 74 triangles | [DE_Greek_Pennant.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Pennant.fbx) |
| DE_Greek_Standard · Model | 108 triangles | [DE_Greek_Standard.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Standard.fbx) |
| DE_Greek_Acropolis · Model | 1056 triangles | [DE_Greek_Acropolis.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Acropolis.fbx) |
| DE_Greek_WhiteHouse · Model | 1156 triangles | [DE_Greek_WhiteHouse.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_WhiteHouse.fbx) |
| DE_Greek_RuinedShaft · Model | 424 triangles | [DE_Greek_RuinedShaft.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_RuinedShaft.fbx) |
| DE_Greek_OliveTree · Model | 352 triangles | [DE_Greek_OliveTree.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_OliveTree.fbx) |
| DE_Greek_LaurelTree · Model | 288 triangles | [DE_Greek_LaurelTree.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_LaurelTree.fbx) |
| DE_Greek_MarbleCliffs · Model | 696 triangles | [DE_Greek_MarbleCliffs.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_MarbleCliffs.fbx) |
| DE_Greek_CloudBank · Model | 364 triangles | [DE_Greek_CloudBank.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_CloudBank.fbx) |
| DE_Greek_StormMark · Model | 4632 triangles | [DE_Greek_StormMark.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_StormMark.fbx) |
| DE_Greek_Thyme0 · Model | 1460 triangles | [DE_Greek_Thyme0.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Thyme0.fbx) |
| DE_Greek_Thyme1 · Model | 1460 triangles | [DE_Greek_Thyme1.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Thyme1.fbx) |
| DE_Greek_Thyme2 · Model | 1460 triangles | [DE_Greek_Thyme2.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Thyme2.fbx) |
| DE_Greek_Thyme3 · Model | 1460 triangles | [DE_Greek_Thyme3.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Thyme3.fbx) |
| Greek · Scenery | 184 placements | [DE_Greek_Scenery.json](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Greek_Scenery.json) |
| DE_Greek_Countryside · Master | Generated | [DE_Greek_Countryside.blend](../../art/blender/source/DE_Greek_Countryside.blend) |
| DE_Greek_Peristyle · Model | 5088 triangles | [DE_Greek_Peristyle.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_Peristyle.fbx) |
| DE_Greek_Outcrop · Prefab | Rock, 60 triangles | [DE_Greek_Outcrop.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Outcrop.prefab) |
| DE_Greek_Hearth · Prefab | Smoke, 144 triangles | [DE_Greek_Hearth.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Hearth.prefab) |
| DE_Greek_Swallow · Prefab | Flight, 48 triangles | [DE_Greek_Swallow.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Swallow.prefab) |
| DE_Greek_Pennant · Prefab | 3 cloth joints, 74 triangles | [DE_Greek_Pennant.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Pennant.prefab) |
| DE_Greek_Standard · Prefab | Stone, 108 triangles | [DE_Greek_Standard.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Standard.prefab) |
| DE_Greek_Peristyle · Prefab | Stone, 5088 triangles | [DE_Greek_Peristyle.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Peristyle.prefab) |
| DE_Greek_Acropolis · Prefab | Stone, 1056 triangles | [DE_Greek_Acropolis.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Acropolis.prefab) |
| DE_Greek_WhiteHouse · Prefab | Stone, 1156 triangles | [DE_Greek_WhiteHouse.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_WhiteHouse.prefab) |
| DE_Greek_RuinedShaft · Prefab | Stone, 424 triangles | [DE_Greek_RuinedShaft.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_RuinedShaft.prefab) |
| DE_Greek_OliveTree · Prefab | Leaves, 352 triangles | [DE_Greek_OliveTree.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_OliveTree.prefab) |
| DE_Greek_LaurelTree · Prefab | Leaves, 288 triangles | [DE_Greek_LaurelTree.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_LaurelTree.prefab) |
| DE_Greek_MarbleCliffs · Prefab | Horizon, 696 triangles | [DE_Greek_MarbleCliffs.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_MarbleCliffs.prefab) |
| DE_Greek_CloudBank · Prefab | Cloud, 364 triangles | [DE_Greek_CloudBank.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_CloudBank.prefab) |
| DE_Greek_StormMark · Prefab | Cinder, 4632 triangles | [DE_Greek_StormMark.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_StormMark.prefab) |
| DE_Greek_Thyme0 · Prefab | Grass, 1460 triangles | [DE_Greek_Thyme0.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Thyme0.prefab) |
| DE_Greek_Thyme1 · Prefab | Grass, 1460 triangles | [DE_Greek_Thyme1.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Thyme1.prefab) |
| DE_Greek_Thyme2 · Prefab | Grass, 1460 triangles | [DE_Greek_Thyme2.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Thyme2.prefab) |
| DE_Greek_Thyme3 · Prefab | Grass, 1460 triangles | [DE_Greek_Thyme3.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_Thyme3.prefab) |
| Practice · Olympus | (160.00, 4.66, 160.00) / 4485 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Olympus.txt](../../art/evidence/Practice/Olympus.txt) |
| DE_Japanese_Countryside · Texture | 1024 px | [DE_Japanese_Countryside.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Japanese_Countryside.png) |
| DE_Japanese_Outcrop · Model | 60 triangles | [DE_Japanese_Outcrop.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Outcrop.fbx) |
| DE_Japanese_Hearth · Model | 144 triangles | [DE_Japanese_Hearth.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Hearth.fbx) |
| DE_Japanese_Swallow · Model | 48 triangles | [DE_Japanese_Swallow.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Swallow.fbx) |
| DE_Japanese_Pennant · Model | 74 triangles | [DE_Japanese_Pennant.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Pennant.fbx) |
| DE_Japanese_Standard · Model | 108 triangles | [DE_Japanese_Standard.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Standard.fbx) |
| DE_Japanese_Tenshu · Model | 12150 triangles | [DE_Japanese_Tenshu.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Tenshu.fbx) |
| DE_Japanese_Machiya · Model | 2916 triangles | [DE_Japanese_Machiya.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Machiya.fbx) |
| DE_Japanese_VermilionTorii · Model | 624 triangles | [DE_Japanese_VermilionTorii.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_VermilionTorii.fbx) |
| DE_Japanese_Sakura · Model | 628 triangles | [DE_Japanese_Sakura.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sakura.fbx) |
| DE_Japanese_RedPine · Model | 556 triangles | [DE_Japanese_RedPine.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_RedPine.fbx) |
| DE_Japanese_BambooBrush0 · Model | 1984 triangles | [DE_Japanese_BambooBrush0.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_BambooBrush0.fbx) |
| DE_Japanese_SilverGrass1 · Model | 1984 triangles | [DE_Japanese_SilverGrass1.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_SilverGrass1.fbx) |
| DE_Japanese_BambooBrush2 · Model | 1304 triangles | [DE_Japanese_BambooBrush2.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_BambooBrush2.fbx) |
| DE_Japanese_SilverGrass3 · Model | 1384 triangles | [DE_Japanese_SilverGrass3.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_SilverGrass3.fbx) |
| DE_Japanese_BambooBrush4 · Model | 1984 triangles | [DE_Japanese_BambooBrush4.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_BambooBrush4.fbx) |
| DE_Japanese_SilverGrass5 · Model | 1984 triangles | [DE_Japanese_SilverGrass5.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_SilverGrass5.fbx) |
| DE_Japanese_KoiPondFord · Model | 344 triangles | [DE_Japanese_KoiPondFord.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_KoiPondFord.fbx) |
| DE_Japanese_KoiPondBank · Model | 876 triangles | [DE_Japanese_KoiPondBank.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_KoiPondBank.fbx) |
| DE_Japanese_KoiPond · Model | 952 triangles | [DE_Japanese_KoiPond.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_KoiPond.fbx) |
| DE_Japanese_Koi · Model | 776 triangles | [DE_Japanese_Koi.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Koi.fbx) |
| DE_Japanese_Toro · Model | 172 triangles | [DE_Japanese_Toro.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Toro.fbx) |
| DE_Japanese_Sedge0 · Model | 1440 triangles | [DE_Japanese_Sedge0.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sedge0.fbx) |
| DE_Japanese_Sedge1 · Model | 1440 triangles | [DE_Japanese_Sedge1.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sedge1.fbx) |
| DE_Japanese_Sedge2 · Model | 1440 triangles | [DE_Japanese_Sedge2.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sedge2.fbx) |
| DE_Japanese_Sedge3 · Model | 1440 triangles | [DE_Japanese_Sedge3.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Sedge3.fbx) |
| Japanese · Scenery | 224 placements | [DE_Japanese_Scenery.json](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Japanese_Scenery.json) |
| DE_Japanese_Countryside · Master | Generated | [DE_Japanese_Countryside.blend](../../art/blender/source/DE_Japanese_Countryside.blend) |
| DE_Japanese_Madake · Model | 248 triangles | [DE_Japanese_Madake.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_Madake.fbx) |
| DE_Japanese_Outcrop · Prefab | Rock, 60 triangles | [DE_Japanese_Outcrop.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Outcrop.prefab) |
| DE_Japanese_Hearth · Prefab | Smoke, 144 triangles | [DE_Japanese_Hearth.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Hearth.prefab) |
| DE_Japanese_Swallow · Prefab | Flight, 48 triangles | [DE_Japanese_Swallow.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Swallow.prefab) |
| DE_Japanese_Pennant · Prefab | 3 cloth joints, 74 triangles | [DE_Japanese_Pennant.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Pennant.prefab) |
| DE_Japanese_Standard · Prefab | Stone, 108 triangles | [DE_Japanese_Standard.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Standard.prefab) |
| DE_Japanese_Tenshu · Prefab | Stone, 12150 triangles | [DE_Japanese_Tenshu.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Tenshu.prefab) |
| DE_Japanese_Machiya · Prefab | Stone, 2916 triangles | [DE_Japanese_Machiya.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Machiya.prefab) |
| DE_Japanese_VermilionTorii · Prefab | Stone, 624 triangles | [DE_Japanese_VermilionTorii.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_VermilionTorii.prefab) |
| DE_Japanese_Sakura · Prefab | Leaves, 628 triangles | [DE_Japanese_Sakura.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Sakura.prefab) |
| DE_Japanese_RedPine · Prefab | Leaves, 556 triangles | [DE_Japanese_RedPine.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_RedPine.prefab) |
| DE_Japanese_Madake · Prefab | Leaves, 248 triangles | [DE_Japanese_Madake.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Madake.prefab) |
| DE_Japanese_BambooBrush0 · Prefab | Grass, 1984 triangles | [DE_Japanese_BambooBrush0.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_BambooBrush0.prefab) |
| DE_Japanese_SilverGrass1 · Prefab | Grass, 1984 triangles | [DE_Japanese_SilverGrass1.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_SilverGrass1.prefab) |
| DE_Japanese_BambooBrush2 · Prefab | Grass, 1304 triangles | [DE_Japanese_BambooBrush2.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_BambooBrush2.prefab) |
| DE_Japanese_SilverGrass3 · Prefab | Grass, 1384 triangles | [DE_Japanese_SilverGrass3.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_SilverGrass3.prefab) |
| DE_Japanese_BambooBrush4 · Prefab | Grass, 1984 triangles | [DE_Japanese_BambooBrush4.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_BambooBrush4.prefab) |
| DE_Japanese_SilverGrass5 · Prefab | Grass, 1984 triangles | [DE_Japanese_SilverGrass5.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_SilverGrass5.prefab) |
| DE_Japanese_KoiPondFord · Prefab | Horizon, 344 triangles | [DE_Japanese_KoiPondFord.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_KoiPondFord.prefab) |
| DE_Japanese_KoiPondBank · Prefab | Grass, 876 triangles | [DE_Japanese_KoiPondBank.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_KoiPondBank.prefab) |
| DE_Japanese_KoiPond · Prefab | Water, 952 triangles | [DE_Japanese_KoiPond.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_KoiPond.prefab) |
| DE_Japanese_Koi · Prefab | Koi, 776 triangles | [DE_Japanese_Koi.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Koi.prefab) |
| DE_Japanese_Toro · Prefab | Pulse, 172 triangles | [DE_Japanese_Toro.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Toro.prefab) |
| DE_Japanese_Sedge0 · Prefab | Grass, 1440 triangles | [DE_Japanese_Sedge0.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Sedge0.prefab) |
| DE_Japanese_Sedge1 · Prefab | Grass, 1440 triangles | [DE_Japanese_Sedge1.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Sedge1.prefab) |
| DE_Japanese_Sedge2 · Prefab | Grass, 1440 triangles | [DE_Japanese_Sedge2.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Sedge2.prefab) |
| DE_Japanese_Sedge3 · Prefab | Grass, 1440 triangles | [DE_Japanese_Sedge3.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_Sedge3.prefab) |
| Practice · Shrines | (160.00, 4.66, 160.00) / 6864 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Shrines.txt](../../art/evidence/Practice/Shrines.txt) |
| DE_Egyptian_Countryside · Texture | 1024 px | [DE_Egyptian_Countryside.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Egyptian_Countryside.png) |
| DE_Egyptian_Outcrop · Model | 60 triangles | [DE_Egyptian_Outcrop.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Outcrop.fbx) |
| DE_Egyptian_Hearth · Model | 144 triangles | [DE_Egyptian_Hearth.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Hearth.fbx) |
| DE_Egyptian_Swallow · Model | 48 triangles | [DE_Egyptian_Swallow.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Swallow.fbx) |
| DE_Egyptian_Pennant · Model | 74 triangles | [DE_Egyptian_Pennant.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Pennant.fbx) |
| DE_Egyptian_Standard · Model | 108 triangles | [DE_Egyptian_Standard.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Standard.fbx) |
| DE_Egyptian_PylonCourt · Model | 1960 triangles | [DE_Egyptian_PylonCourt.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_PylonCourt.fbx) |
| DE_Egyptian_SolarObelisk · Model | 368 triangles | [DE_Egyptian_SolarObelisk.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_SolarObelisk.fbx) |
| DE_Egyptian_HorizonPyramid · Model | 288 triangles | [DE_Egyptian_HorizonPyramid.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_HorizonPyramid.fbx) |
| DE_Egyptian_DuneSea · Model | 990 triangles | [DE_Egyptian_DuneSea.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_DuneSea.fbx) |
| DE_Egyptian_RiverHouse · Model | 644 triangles | [DE_Egyptian_RiverHouse.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_RiverHouse.fbx) |
| DE_Egyptian_DatePalm · Model | 832 triangles | [DE_Egyptian_DatePalm.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_DatePalm.fbx) |
| DE_Egyptian_ReedBed0 · Model | 4672 triangles | [DE_Egyptian_ReedBed0.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_ReedBed0.fbx) |
| DE_Egyptian_ReedBed1 · Model | 3184 triangles | [DE_Egyptian_ReedBed1.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_ReedBed1.fbx) |
| DE_Egyptian_ReedBed2 · Model | 2272 triangles | [DE_Egyptian_ReedBed2.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_ReedBed2.fbx) |
| DE_Egyptian_ReedBed3 · Model | 4672 triangles | [DE_Egyptian_ReedBed3.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_ReedBed3.fbx) |
| DE_Egyptian_OasisFord · Model | 560 triangles | [DE_Egyptian_OasisFord.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_OasisFord.fbx) |
| DE_Egyptian_OasisBank · Model | 2972 triangles | [DE_Egyptian_OasisBank.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_OasisBank.fbx) |
| DE_Egyptian_Oasis · Model | 2352 triangles | [DE_Egyptian_Oasis.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_Oasis.fbx) |
| DE_Egyptian_OasisGrass0 · Model | 600 triangles | [DE_Egyptian_OasisGrass0.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_OasisGrass0.fbx) |
| DE_Egyptian_OasisGrass1 · Model | 1344 triangles | [DE_Egyptian_OasisGrass1.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_OasisGrass1.fbx) |
| DE_Egyptian_OasisGrass2 · Model | 1344 triangles | [DE_Egyptian_OasisGrass2.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_OasisGrass2.fbx) |
| DE_Egyptian_OasisGrass3 · Model | 1344 triangles | [DE_Egyptian_OasisGrass3.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_OasisGrass3.fbx) |
| Egyptian · Scenery | 150 placements | [DE_Egyptian_Scenery.json](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Egyptian_Scenery.json) |
| DE_Egyptian_Countryside · Master | Generated | [DE_Egyptian_Countryside.blend](../../art/blender/source/DE_Egyptian_Countryside.blend) |
| DE_Eclipse_Countryside · Texture | 1024 px | [DE_Eclipse_Countryside.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_Countryside.png) |
| DE_Eclipse_Armillary · Model | 824 triangles | [DE_Eclipse_Armillary.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Armillary.fbx) |
| DE_Eclipse_Meridian · Model | 48 triangles | [DE_Eclipse_Meridian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_Meridian.fbx) |
| Eclipse · Scenery | 6 placements | [DE_Eclipse_Scenery.json](../../client/Divine%20Eclipse/Assets/Editor/Art/DE_Eclipse_Scenery.json) |
| DE_Eclipse_Countryside · Master | Generated | [DE_Eclipse_Countryside.blend](../../art/blender/source/DE_Eclipse_Countryside.blend) |
| DE_Egyptian_Outcrop · Prefab | Rock, 60 triangles | [DE_Egyptian_Outcrop.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Outcrop.prefab) |
| DE_Egyptian_Hearth · Prefab | Smoke, 144 triangles | [DE_Egyptian_Hearth.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Hearth.prefab) |
| DE_Egyptian_Swallow · Prefab | Flight, 48 triangles | [DE_Egyptian_Swallow.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Swallow.prefab) |
| DE_Egyptian_Pennant · Prefab | 3 cloth joints, 74 triangles | [DE_Egyptian_Pennant.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Pennant.prefab) |
| DE_Egyptian_Standard · Prefab | Stone, 108 triangles | [DE_Egyptian_Standard.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Standard.prefab) |
| DE_Egyptian_PylonCourt · Prefab | Stone, 1960 triangles | [DE_Egyptian_PylonCourt.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_PylonCourt.prefab) |
| DE_Egyptian_SolarObelisk · Prefab | Stone, 368 triangles | [DE_Egyptian_SolarObelisk.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_SolarObelisk.prefab) |
| DE_Egyptian_HorizonPyramid · Prefab | Horizon, 288 triangles | [DE_Egyptian_HorizonPyramid.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_HorizonPyramid.prefab) |
| DE_Egyptian_DuneSea · Prefab | Horizon, 990 triangles | [DE_Egyptian_DuneSea.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_DuneSea.prefab) |
| DE_Egyptian_RiverHouse · Prefab | Stone, 644 triangles | [DE_Egyptian_RiverHouse.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_RiverHouse.prefab) |
| DE_Egyptian_DatePalm · Prefab | Leaves, 832 triangles | [DE_Egyptian_DatePalm.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_DatePalm.prefab) |
| DE_Egyptian_ReedBed0 · Prefab | Grass, 4672 triangles | [DE_Egyptian_ReedBed0.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_ReedBed0.prefab) |
| DE_Egyptian_ReedBed1 · Prefab | Grass, 3184 triangles | [DE_Egyptian_ReedBed1.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_ReedBed1.prefab) |
| DE_Egyptian_ReedBed2 · Prefab | Grass, 2272 triangles | [DE_Egyptian_ReedBed2.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_ReedBed2.prefab) |
| DE_Egyptian_ReedBed3 · Prefab | Grass, 4672 triangles | [DE_Egyptian_ReedBed3.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_ReedBed3.prefab) |
| DE_Egyptian_OasisFord · Prefab | Horizon, 560 triangles | [DE_Egyptian_OasisFord.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_OasisFord.prefab) |
| DE_Egyptian_OasisBank · Prefab | Grass, 2972 triangles | [DE_Egyptian_OasisBank.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_OasisBank.prefab) |
| DE_Egyptian_Oasis · Prefab | Water, 2352 triangles | [DE_Egyptian_Oasis.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_Oasis.prefab) |
| DE_Egyptian_OasisGrass0 · Prefab | Grass, 600 triangles | [DE_Egyptian_OasisGrass0.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_OasisGrass0.prefab) |
| DE_Egyptian_OasisGrass1 · Prefab | Grass, 1344 triangles | [DE_Egyptian_OasisGrass1.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_OasisGrass1.prefab) |
| DE_Egyptian_OasisGrass2 · Prefab | Grass, 1344 triangles | [DE_Egyptian_OasisGrass2.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_OasisGrass2.prefab) |
| DE_Egyptian_OasisGrass3 · Prefab | Grass, 1344 triangles | [DE_Egyptian_OasisGrass3.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_OasisGrass3.prefab) |
| DE_Eclipse_Armillary · Prefab | Orrery, 824 triangles | [DE_Eclipse_Armillary.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Armillary.prefab) |
| DE_Eclipse_Meridian · Prefab | Pulse, 48 triangles | [DE_Eclipse_Meridian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_Meridian.prefab) |
| Practice · Dressed | (160.00, 4.66, 160.00) / 8504 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Dressed.txt](../../art/evidence/Practice/Dressed.txt) |
| Practice · DressingAudit | 762 solids, 1031 passages, 3 narrow pairs for inspection, 3 failures | [DressingAudit.txt](../../art/evidence/Practice/DressingAudit.txt) |
| DE_Eclipse_AltarDeck · Model | 76 triangles | [DE_Eclipse_AltarDeck.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_AltarDeck.fbx) |
| DE_Eclipse_TempleDeck · Model | 124 triangles | [DE_Eclipse_TempleDeck.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_TempleDeck.fbx) |
| DE_Eclipse_CentralDeck · Model | 124 triangles | [DE_Eclipse_CentralDeck.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_CentralDeck.fbx) |
| Practice · Passages | (160.00, 4.66, 160.00) / 8473 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Passages.txt](../../art/evidence/Practice/Passages.txt) |
| Practice · Traversal | 824 solids, 1090 passages, 0 narrow pairs for inspection, 0 failures | [Traversal.txt](../../art/evidence/Practice/Traversal.txt) |
| Practice · DressedFinal | (160.00, 4.66, 160.00) / 8475 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [DressedFinal.txt](../../art/evidence/Practice/DressedFinal.txt) |
| Practice · Exits | 153 trails, 0 dead ends, 0 exitless platforms, 0 broken stairs | [Exits.csv](../../art/evidence/Practice/Exits.csv) |
| Practice · Terrain and clock | 45 cases, 0 failures | [Rules.txt](../../art/evidence/Practice/Rules.txt) |
| Harpy · Atlas | 1024 px | [DE_Harpy_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Textures/DE_Harpy_Atlas.png) |
| Harpy · Model | 1740 triangles | [DE_Harpy_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Models/DE_Harpy_Guardian.fbx) |
| Harpy · Idle | Baked | [DE_Harpy_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Models/DE_Harpy_Guardian.fbx) |
| Harpy · Run | Baked | [DE_Harpy_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Models/DE_Harpy_Guardian.fbx) |
| Harpy · Attack | Baked | [DE_Harpy_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Models/DE_Harpy_Guardian.fbx) |
| Harpy · HitReact | Baked | [DE_Harpy_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Models/DE_Harpy_Guardian.fbx) |
| Harpy · Death | Baked | [DE_Harpy_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Models/DE_Harpy_Guardian.fbx) |
| Harpy · Source | Saved | [DE_Harpy.blend](../../art/blender/source/DE_Harpy.blend) |
| Harpy · Movement | Verified | [Harpy.json](../../art/evidence/Practice/Guardians/Harpy.json) |
| Cyclops · Atlas | 1024 px | [DE_Cyclops_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Textures/DE_Cyclops_Atlas.png) |
| Cyclops · Model | 10040 triangles | [DE_Cyclops_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Models/DE_Cyclops_Guardian.fbx) |
| Cyclops · Idle | Baked | [DE_Cyclops_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Models/DE_Cyclops_Guardian.fbx) |
| Cyclops · Run | Baked | [DE_Cyclops_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Models/DE_Cyclops_Guardian.fbx) |
| Cyclops · Attack | Baked | [DE_Cyclops_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Models/DE_Cyclops_Guardian.fbx) |
| Cyclops · HitReact | Baked | [DE_Cyclops_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Models/DE_Cyclops_Guardian.fbx) |
| Cyclops · Death | Baked | [DE_Cyclops_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Models/DE_Cyclops_Guardian.fbx) |
| Cyclops · Special | Baked | [DE_Cyclops_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Models/DE_Cyclops_Guardian.fbx) |
| Cyclops · Source | Saved | [DE_Cyclops.blend](../../art/blender/source/DE_Cyclops.blend) |
| Cyclops · Movement | Verified | [Cyclops.json](../../art/evidence/Practice/Guardians/Cyclops.json) |
| Kappa · Atlas | 1024 px | [DE_Kappa_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Textures/DE_Kappa_Atlas.png) |
| Kappa · Model | 1820 triangles | [DE_Kappa_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Models/DE_Kappa_Guardian.fbx) |
| Kappa · Idle | Baked | [DE_Kappa_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Models/DE_Kappa_Guardian.fbx) |
| Kappa · Run | Baked | [DE_Kappa_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Models/DE_Kappa_Guardian.fbx) |
| Kappa · Attack | Baked | [DE_Kappa_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Models/DE_Kappa_Guardian.fbx) |
| Kappa · HitReact | Baked | [DE_Kappa_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Models/DE_Kappa_Guardian.fbx) |
| Kappa · Death | Baked | [DE_Kappa_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Models/DE_Kappa_Guardian.fbx) |
| Kappa · Source | Saved | [DE_Kappa.blend](../../art/blender/source/DE_Kappa.blend) |
| Kappa · Movement | Verified | [Kappa.json](../../art/evidence/Practice/Guardians/Kappa.json) |
| Oni · Atlas | 1024 px | [DE_Oni_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Textures/DE_Oni_Atlas.png) |
| Oni · Model | 8402 triangles | [DE_Oni_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Models/DE_Oni_Guardian.fbx) |
| Oni · Idle | Baked | [DE_Oni_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Models/DE_Oni_Guardian.fbx) |
| Oni · Run | Baked | [DE_Oni_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Models/DE_Oni_Guardian.fbx) |
| Oni · Attack | Baked | [DE_Oni_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Models/DE_Oni_Guardian.fbx) |
| Oni · HitReact | Baked | [DE_Oni_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Models/DE_Oni_Guardian.fbx) |
| Oni · Death | Baked | [DE_Oni_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Models/DE_Oni_Guardian.fbx) |
| Oni · Special | Baked | [DE_Oni_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Models/DE_Oni_Guardian.fbx) |
| Oni · Source | Saved | [DE_Oni.blend](../../art/blender/source/DE_Oni.blend) |
| Oni · Movement | Verified | [Oni.json](../../art/evidence/Practice/Guardians/Oni.json) |
| Condor · Atlas | 1024 px | [DE_Condor_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Textures/DE_Condor_Atlas.png) |
| Condor · Model | 1716 triangles | [DE_Condor_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Models/DE_Condor_Guardian.fbx) |
| Condor · Idle | Baked | [DE_Condor_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Models/DE_Condor_Guardian.fbx) |
| Condor · Run | Baked | [DE_Condor_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Models/DE_Condor_Guardian.fbx) |
| Condor · Attack | Baked | [DE_Condor_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Models/DE_Condor_Guardian.fbx) |
| Condor · HitReact | Baked | [DE_Condor_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Models/DE_Condor_Guardian.fbx) |
| Condor · Death | Baked | [DE_Condor_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Models/DE_Condor_Guardian.fbx) |
| Condor · Source | Saved | [DE_Condor.blend](../../art/blender/source/DE_Condor.blend) |
| Condor · Movement | Verified | [Condor.json](../../art/evidence/Practice/Guardians/Condor.json) |
| Puma · Atlas | 1024 px | [DE_Puma_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Textures/DE_Puma_Atlas.png) |
| Puma · Model | 2024 triangles | [DE_Puma_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Models/DE_Puma_Guardian.fbx) |
| Puma · Idle | Baked | [DE_Puma_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Models/DE_Puma_Guardian.fbx) |
| Puma · Run | Baked | [DE_Puma_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Models/DE_Puma_Guardian.fbx) |
| Puma · Attack | Baked | [DE_Puma_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Models/DE_Puma_Guardian.fbx) |
| Puma · HitReact | Baked | [DE_Puma_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Models/DE_Puma_Guardian.fbx) |
| Puma · Death | Baked | [DE_Puma_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Models/DE_Puma_Guardian.fbx) |
| Puma · Source | Saved | [DE_Puma.blend](../../art/blender/source/DE_Puma.blend) |
| Puma · Movement | Verified | [Puma.json](../../art/evidence/Practice/Guardians/Puma.json) |
| Amaru · Atlas | 1024 px | [DE_Amaru_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Textures/DE_Amaru_Atlas.png) |
| Amaru · Model | 12680 triangles | [DE_Amaru_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Models/DE_Amaru_Guardian.fbx) |
| Amaru · Idle | Baked | [DE_Amaru_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Models/DE_Amaru_Guardian.fbx) |
| Amaru · Run | Baked | [DE_Amaru_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Models/DE_Amaru_Guardian.fbx) |
| Amaru · Attack | Baked | [DE_Amaru_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Models/DE_Amaru_Guardian.fbx) |
| Amaru · HitReact | Baked | [DE_Amaru_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Models/DE_Amaru_Guardian.fbx) |
| Amaru · Death | Baked | [DE_Amaru_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Models/DE_Amaru_Guardian.fbx) |
| Amaru · Special | Baked | [DE_Amaru_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Models/DE_Amaru_Guardian.fbx) |
| Amaru · Source | Saved | [DE_Amaru.blend](../../art/blender/source/DE_Amaru.blend) |
| Amaru · Movement | Verified | [Amaru.json](../../art/evidence/Practice/Guardians/Amaru.json) |
| Scarab · Atlas | 1024 px | [DE_Scarab_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Textures/DE_Scarab_Atlas.png) |
| Scarab · Model | 1558 triangles | [DE_Scarab_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Models/DE_Scarab_Guardian.fbx) |
| Scarab · Idle | Baked | [DE_Scarab_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Models/DE_Scarab_Guardian.fbx) |
| Scarab · Run | Baked | [DE_Scarab_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Models/DE_Scarab_Guardian.fbx) |
| Scarab · Attack | Baked | [DE_Scarab_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Models/DE_Scarab_Guardian.fbx) |
| Scarab · HitReact | Baked | [DE_Scarab_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Models/DE_Scarab_Guardian.fbx) |
| Scarab · Death | Baked | [DE_Scarab_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Models/DE_Scarab_Guardian.fbx) |
| Scarab · Source | Saved | [DE_Scarab.blend](../../art/blender/source/DE_Scarab.blend) |
| Scarab · Movement | Verified | [Scarab.json](../../art/evidence/Practice/Guardians/Scarab.json) |
| Sphinx · Atlas | 1024 px | [DE_Sphinx_Atlas.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Textures/DE_Sphinx_Atlas.png) |
| Sphinx · Model | 8264 triangles | [DE_Sphinx_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Models/DE_Sphinx_Guardian.fbx) |
| Sphinx · Idle | Baked | [DE_Sphinx_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Models/DE_Sphinx_Guardian.fbx) |
| Sphinx · Run | Baked | [DE_Sphinx_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Models/DE_Sphinx_Guardian.fbx) |
| Sphinx · Attack | Baked | [DE_Sphinx_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Models/DE_Sphinx_Guardian.fbx) |
| Sphinx · HitReact | Baked | [DE_Sphinx_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Models/DE_Sphinx_Guardian.fbx) |
| Sphinx · Death | Baked | [DE_Sphinx_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Models/DE_Sphinx_Guardian.fbx) |
| Sphinx · Special | Baked | [DE_Sphinx_Guardian.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Models/DE_Sphinx_Guardian.fbx) |
| Sphinx · Source | Saved | [DE_Sphinx.blend](../../art/blender/source/DE_Sphinx.blend) |
| Sphinx · Movement | Verified | [Sphinx.json](../../art/evidence/Practice/Guardians/Sphinx.json) |
| Harpy · Controller | 5 states | [DE_Harpy_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Animations/DE_Harpy_Controller.controller) |
| Harpy · Prefab | Built | [DE_Harpy_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Prefabs/DE_Harpy_Guardian.prefab) |
| Cyclops · Controller | 6 states | [DE_Cyclops_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Animations/DE_Cyclops_Controller.controller) |
| Cyclops · Prefab | Built | [DE_Cyclops_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Prefabs/DE_Cyclops_Guardian.prefab) |
| Kappa · Controller | 5 states | [DE_Kappa_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Animations/DE_Kappa_Controller.controller) |
| Kappa · Prefab | Built | [DE_Kappa_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Prefabs/DE_Kappa_Guardian.prefab) |
| Oni · Controller | 6 states | [DE_Oni_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Animations/DE_Oni_Controller.controller) |
| Oni · Prefab | Built | [DE_Oni_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Prefabs/DE_Oni_Guardian.prefab) |
| Condor · Controller | 5 states | [DE_Condor_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Animations/DE_Condor_Controller.controller) |
| Condor · Prefab | Built | [DE_Condor_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Prefabs/DE_Condor_Guardian.prefab) |
| Puma · Controller | 5 states | [DE_Puma_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Animations/DE_Puma_Controller.controller) |
| Puma · Prefab | Built | [DE_Puma_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Prefabs/DE_Puma_Guardian.prefab) |
| Amaru · Controller | 6 states | [DE_Amaru_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Animations/DE_Amaru_Controller.controller) |
| Amaru · Prefab | Built | [DE_Amaru_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Prefabs/DE_Amaru_Guardian.prefab) |
| Scarab · Controller | 5 states | [DE_Scarab_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Animations/DE_Scarab_Controller.controller) |
| Scarab · Prefab | Built | [DE_Scarab_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Prefabs/DE_Scarab_Guardian.prefab) |
| Sphinx · Controller | 6 states | [DE_Sphinx_Controller.controller](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Animations/DE_Sphinx_Controller.controller) |
| Sphinx · Prefab | Built | [DE_Sphinx_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Prefabs/DE_Sphinx_Guardian.prefab) |
| Harpy · Idle frame | Captured | [Harpy_Idle.png](../../art/renders/Practice/Guardians/Harpy_Idle.png) |
| Harpy · Attack frame | Captured | [Harpy_Attack.png](../../art/renders/Practice/Guardians/Harpy_Attack.png) |
| Cyclops · Idle frame | Captured | [Cyclops_Idle.png](../../art/renders/Practice/Guardians/Cyclops_Idle.png) |
| Cyclops · Attack frame | Captured | [Cyclops_Attack.png](../../art/renders/Practice/Guardians/Cyclops_Attack.png) |
| Cyclops · Special frame | Captured | [Cyclops_Special.png](../../art/renders/Practice/Guardians/Cyclops_Special.png) |
| Kappa · Idle frame | Captured | [Kappa_Idle.png](../../art/renders/Practice/Guardians/Kappa_Idle.png) |
| Kappa · Attack frame | Captured | [Kappa_Attack.png](../../art/renders/Practice/Guardians/Kappa_Attack.png) |
| Oni · Idle frame | Captured | [Oni_Idle.png](../../art/renders/Practice/Guardians/Oni_Idle.png) |
| Oni · Attack frame | Captured | [Oni_Attack.png](../../art/renders/Practice/Guardians/Oni_Attack.png) |
| Oni · Special frame | Captured | [Oni_Special.png](../../art/renders/Practice/Guardians/Oni_Special.png) |
| Condor · Idle frame | Captured | [Condor_Idle.png](../../art/renders/Practice/Guardians/Condor_Idle.png) |
| Condor · Attack frame | Captured | [Condor_Attack.png](../../art/renders/Practice/Guardians/Condor_Attack.png) |
| Puma · Idle frame | Captured | [Puma_Idle.png](../../art/renders/Practice/Guardians/Puma_Idle.png) |
| Puma · Attack frame | Captured | [Puma_Attack.png](../../art/renders/Practice/Guardians/Puma_Attack.png) |
| Amaru · Idle frame | Captured | [Amaru_Idle.png](../../art/renders/Practice/Guardians/Amaru_Idle.png) |
| Amaru · Attack frame | Captured | [Amaru_Attack.png](../../art/renders/Practice/Guardians/Amaru_Attack.png) |
| Amaru · Special frame | Captured | [Amaru_Special.png](../../art/renders/Practice/Guardians/Amaru_Special.png) |
| Scarab · Idle frame | Captured | [Scarab_Idle.png](../../art/renders/Practice/Guardians/Scarab_Idle.png) |
| Scarab · Attack frame | Captured | [Scarab_Attack.png](../../art/renders/Practice/Guardians/Scarab_Attack.png) |
| Sphinx · Idle frame | Captured | [Sphinx_Idle.png](../../art/renders/Practice/Guardians/Sphinx_Idle.png) |
| Sphinx · Attack frame | Captured | [Sphinx_Attack.png](../../art/renders/Practice/Guardians/Sphinx_Attack.png) |
| Sphinx · Special frame | Captured | [Sphinx_Special.png](../../art/renders/Practice/Guardians/Sphinx_Special.png) |
| Practice · Guardians | 49 clips played | [Guardians.csv](../../art/evidence/Practice/Guardians.csv) |
| Practice · Tuning | 16 kits, three camp profiles, climate and progression | [DE_Practice.asset](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Practice.asset) |
| Practice · Roam11 | 11 of 11 roamed, 15 clears, 65 boss hits, 3 boss kills, 3 contested, 194 PvP hits including 10 on player. 2.70 s CPU | [Roam11.csv](../../art/evidence/Practice/Roam11.csv) |
| Practice · Roam3 | 3 of 3 roamed, 7 clears, 47 boss hits, 1 boss kills, 1 contested, 26 PvP hits including 4 on player. 1.40 s CPU | [Roam3.csv](../../art/evidence/Practice/Roam3.csv) |
| Practice · Combat | 128 actions, 169 checks, 0 failures | [Combat.txt](../../art/evidence/Practice/Combat.txt) |
| Practice · Star chart | Original 2,048 × 1,024 sky | [DE_Eclipse_Chart.png](../../client/Divine%20Eclipse/Assets/Art/UI/DE_Eclipse_Chart.png) |
| Practice · Scene | Bound camera, controls, world, weather and roster | [Arena_MVP.unity](../../client/Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) |
| Practice · PracticeOpen | (160.00, 7.82, 160.00) / 9289 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [PracticeOpen.txt](../../art/evidence/Practice/PracticeOpen.txt) |
| Practice · PracticeClosed | (160.00, 7.82, 160.00) / 9317 nav triangles / 141 sites / 1680 paths / 145 direct trails / 0 flags | [PracticeClosed.txt](../../art/evidence/Practice/PracticeClosed.txt) |
| Practice · PracticeRestored | (160.00, 7.82, 160.00) / 9289 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [PracticeRestored.txt](../../art/evidence/Practice/PracticeRestored.txt) |
| DE_Japanese_InlandSea · Model | 216 triangles | [DE_Japanese_InlandSea.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_InlandSea.fbx) |
| DE_Japanese_PineIslands · Model | 2852 triangles | [DE_Japanese_PineIslands.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_PineIslands.fbx) |
| DE_Japanese_InlandSea · Prefab | Water, 216 triangles | [DE_Japanese_InlandSea.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_InlandSea.prefab) |
| DE_Japanese_PineIslands · Prefab | Horizon, 2852 triangles | [DE_Japanese_PineIslands.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_PineIslands.prefab) |
| Practice · Horizon | (160.00, 4.66, 160.00) / 8453 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Horizon.txt](../../art/evidence/Practice/Horizon.txt) |
| Practice · Plateaus | (160.00, 4.66, 160.00) / 8459 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Plateaus.txt](../../art/evidence/Practice/Plateaus.txt) |
| Practice · Floor joins | 392 joins, max 0.00123 m separation 10 mm apart, 313 two-way crossings, 0 failures | [Seams.csv](../../art/evidence/Practice/Seams.csv) |
| Practice · Frontiers | (160.00, 4.66, 160.00) / 8459 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Frontiers.txt](../../art/evidence/Practice/Frontiers.txt) |
| Practice · Citadel | (160.00, 4.66, 160.00) / 8451 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Citadel.txt](../../art/evidence/Practice/Citadel.txt) |
| Practice · LandingProbe | 824 solids, 1090 passages, 0 narrow pairs for inspection, 0 failures | [LandingProbe.txt](../../art/evidence/Practice/LandingProbe.txt) |
| Practice · Sites | 143 measured positions | [Sites.csv](../../art/evidence/Practice/Sites.csv) |
| Practice · ImportOpen | (160.00, 7.82, 160.00) / 9289 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [ImportOpen.txt](../../art/evidence/Practice/ImportOpen.txt) |
| Practice · Geometry | Measured by region | [RegionGeometry.csv](../../art/evidence/Practice/RegionGeometry.csv) |
| Practice · TopDown | Mobile profile | [TopDown.png](../../art/renders/Practice/Map/TopDown.png) |
| Practice · Isometric | Mobile profile | [Isometric.png](../../art/renders/Practice/Map/Isometric.png) |
| Practice · EclipseTopDown | Mobile profile | [EclipseTopDown.png](../../art/renders/Practice/Map/EclipseTopDown.png) |
| Practice · EclipseIsometric | Mobile profile | [EclipseIsometric.png](../../art/renders/Practice/Map/EclipseIsometric.png) |
| Practice · GreekTopDown | Mobile profile | [GreekTopDown.png](../../art/renders/Practice/Map/GreekTopDown.png) |
| Practice · JapaneseTopDown | Mobile profile | [JapaneseTopDown.png](../../art/renders/Practice/Map/JapaneseTopDown.png) |
| Practice · IncaTopDown | Mobile profile | [IncaTopDown.png](../../art/renders/Practice/Map/IncaTopDown.png) |
| Practice · EgyptianTopDown | Mobile profile | [EgyptianTopDown.png](../../art/renders/Practice/Map/EgyptianTopDown.png) |
| Practice · TopDown comparison | Greek, Japanese, Inca and Egyptian | [TopDownComparison.png](../../art/renders/Practice/Map/TopDownComparison.png) |
| Practice · GreekIsometric | Mobile profile | [GreekIsometric.png](../../art/renders/Practice/Map/GreekIsometric.png) |
| Practice · JapaneseIsometric | Mobile profile | [JapaneseIsometric.png](../../art/renders/Practice/Map/JapaneseIsometric.png) |
| Practice · IncaIsometric | Mobile profile | [IncaIsometric.png](../../art/renders/Practice/Map/IncaIsometric.png) |
| Practice · EgyptianIsometric | Mobile profile | [EgyptianIsometric.png](../../art/renders/Practice/Map/EgyptianIsometric.png) |
| Practice · Isometric comparison | Greek, Japanese, Inca and Egyptian | [IsometricComparison.png](../../art/renders/Practice/Map/IsometricComparison.png) |
| Practice · GreekAltar | Mobile profile | [GreekAltar.png](../../art/renders/Practice/Map/GreekAltar.png) |
| Practice · GreekSanctuary | Mobile profile | [GreekSanctuary.png](../../art/renders/Practice/Map/GreekSanctuary.png) |
| Practice · GreekVillage | Mobile profile | [GreekVillage.png](../../art/renders/Practice/Map/GreekVillage.png) |
| Practice · GreekLandmark | Mobile profile | [GreekLandmark.png](../../art/renders/Practice/Map/GreekLandmark.png) |
| Practice · JapaneseAltar | Mobile profile | [JapaneseAltar.png](../../art/renders/Practice/Map/JapaneseAltar.png) |
| Practice · JapaneseSanctuary | Mobile profile | [JapaneseSanctuary.png](../../art/renders/Practice/Map/JapaneseSanctuary.png) |
| Practice · JapaneseVillage | Mobile profile | [JapaneseVillage.png](../../art/renders/Practice/Map/JapaneseVillage.png) |
| Practice · JapaneseLandmark | Mobile profile | [JapaneseLandmark.png](../../art/renders/Practice/Map/JapaneseLandmark.png) |
| Practice · IncaAltar | Mobile profile | [IncaAltar.png](../../art/renders/Practice/Map/IncaAltar.png) |
| Practice · IncaSanctuary | Mobile profile | [IncaSanctuary.png](../../art/renders/Practice/Map/IncaSanctuary.png) |
| Practice · IncaVillage | Mobile profile | [IncaVillage.png](../../art/renders/Practice/Map/IncaVillage.png) |
| Practice · IncaLandmark | Mobile profile | [IncaLandmark.png](../../art/renders/Practice/Map/IncaLandmark.png) |
| Practice · EgyptianAltar | Mobile profile | [EgyptianAltar.png](../../art/renders/Practice/Map/EgyptianAltar.png) |
| Practice · EgyptianSanctuary | Mobile profile | [EgyptianSanctuary.png](../../art/renders/Practice/Map/EgyptianSanctuary.png) |
| Practice · EgyptianVillage | Mobile profile | [EgyptianVillage.png](../../art/renders/Practice/Map/EgyptianVillage.png) |
| Practice · EgyptianLandmark | Mobile profile | [EgyptianLandmark.png](../../art/renders/Practice/Map/EgyptianLandmark.png) |
| Practice · Landmark comparison | Greek, Japanese, Inca and Egyptian | [LandmarkComparison.png](../../art/renders/Practice/Map/LandmarkComparison.png) |
| Practice · Clearance | (160.00, 4.66, 160.00) / 8449 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [Clearance.txt](../../art/evidence/Practice/Clearance.txt) |
| Practice · AltarPass | (160.00, 4.66, 160.00) / 8441 nav triangles / 141 sites / 1680 paths / 152 direct trails / 0 flags | [AltarPass.txt](../../art/evidence/Practice/AltarPass.txt) |
| Preview · Radius_113m | Captured on Mobile | [Radius_113m.png](../../art/renders/Practice/Events/Radius_113m.png) |
| Preview · Edge_113m | Captured on Mobile | [Edge_113m.png](../../art/renders/Practice/Events/Edge_113m.png) |
| Preview · Radius_73m | Captured on Mobile | [Radius_73m.png](../../art/renders/Practice/Events/Radius_73m.png) |
| Preview · Edge_73m | Captured on Mobile | [Edge_73m.png](../../art/renders/Practice/Events/Edge_73m.png) |
| Preview · Radius_53m | Captured on Mobile | [Radius_53m.png](../../art/renders/Practice/Events/Radius_53m.png) |
| Preview · Edge_53m | Captured on Mobile | [Edge_53m.png](../../art/renders/Practice/Events/Edge_53m.png) |
| Preview · Radius_33m | Captured on Mobile | [Radius_33m.png](../../art/renders/Practice/Events/Radius_33m.png) |
| Preview · Edge_33m | Captured on Mobile | [Edge_33m.png](../../art/renders/Practice/Events/Edge_33m.png) |
| Preview · Radius_16m | Captured on Mobile | [Radius_16m.png](../../art/renders/Practice/Events/Radius_16m.png) |
| Preview · Edge_16m | Captured on Mobile | [Edge_16m.png](../../art/renders/Practice/Events/Edge_16m.png) |
| Preview · Radius_4m | Captured on Mobile | [Radius_4m.png](../../art/renders/Practice/Events/Radius_4m.png) |
| Preview · Edge_4m | Captured on Mobile | [Edge_4m.png](../../art/renders/Practice/Events/Edge_4m.png) |
| Practice · Camera stress | 600 frames per profile | [MobileCrowd.csv](../../art/evidence/Presentation/After/MobileCrowd.csv) |
| Practice · Play Mode | 43 checks | [Session.txt](../../art/evidence/Practice/Session.txt) |
| Practice · Cast matrix | 128 casts | [PlayCasts.csv](../../art/evidence/Practice/PlayCasts.csv) |
| Practice · HUD | UI Toolkit fixture passed | [UIStates.json](../../art/evidence/Practice/UIStates.json) |
| Practice · All routes | 5,016 routes, 1,240,302 steps | [Gameplay.json](../../art/evidence/Practice/Gameplay.json) |
| Practice · Ambient movement | 30 moving groups verified | [Ambient.csv](../../art/evidence/Practice/Ambient.csv) |
| Practice · Rival exploration | Eight trials | [Journeys.csv](../../art/evidence/Practice/Journeys.csv) |
| Practice · Amaterasu at spawn | Instantiated in clean import | [Amaterasu.png](../../art/renders/Practice/InArena/Amaterasu.png) |
| Practice · Supay at spawn | Instantiated in clean import | [Supay.png](../../art/renders/Practice/InArena/Supay.png) |
| Practice · Athena at spawn | Instantiated in clean import | [Athena.png](../../art/renders/Practice/InArena/Athena.png) |
| Practice · Ares at spawn | Instantiated in clean import | [Ares.png](../../art/renders/Practice/InArena/Ares.png) |
| Practice · Pachamama at spawn | Instantiated in clean import | [Pachamama.png](../../art/renders/Practice/InArena/Pachamama.png) |
| Practice · Inti at spawn | Instantiated in clean import | [Inti.png](../../art/renders/Practice/InArena/Inti.png) |
| Practice · Horus at spawn | Instantiated in clean import | [Horus.png](../../art/renders/Practice/InArena/Horus.png) |
| Practice · Tsukuyomi at spawn | Instantiated in clean import | [Tsukuyomi.png](../../art/renders/Practice/InArena/Tsukuyomi.png) |
| Practice · Neith at spawn | Instantiated in clean import | [Neith.png](../../art/renders/Practice/InArena/Neith.png) |
| Practice · Ra at spawn | Instantiated in clean import | [Ra.png](../../art/renders/Practice/InArena/Ra.png) |
| Practice · Anubis at spawn | Instantiated in clean import | [Anubis.png](../../art/renders/Practice/InArena/Anubis.png) |
| Practice · Poseidon at spawn | Instantiated in clean import | [Poseidon.png](../../art/renders/Practice/InArena/Poseidon.png) |
| Practice · Susanoo at spawn | Instantiated in clean import | [Susanoo.png](../../art/renders/Practice/InArena/Susanoo.png) |
| Practice · Viracocha at spawn | Instantiated in clean import | [Viracocha.png](../../art/renders/Practice/InArena/Viracocha.png) |
| Practice · Zeus at spawn | Instantiated in clean import | [Zeus.png](../../art/renders/Practice/InArena/Zeus.png) |
| Practice · Raijin at spawn | Instantiated in clean import | [Raijin.png](../../art/renders/Practice/InArena/Raijin.png) |
| Practice · Japanese28 | Populated view | [Japanese28.png](../../art/renders/Practice/Populated/Japanese28.png) |
| Practice · Spawn78 | Populated view | [Spawn78.png](../../art/renders/Practice/Populated/Spawn78.png) |
| Practice · Greek78 | Populated view | [Greek78.png](../../art/renders/Practice/Populated/Greek78.png) |
| Practice · Egyptian28 | Populated view | [Egyptian28.png](../../art/renders/Practice/Populated/Egyptian28.png) |
| Practice · Inca28 | Populated view | [Inca28.png](../../art/renders/Practice/Populated/Inca28.png) |
| Practice · Egyptian78 | Populated view | [Egyptian78.png](../../art/renders/Practice/Populated/Egyptian78.png) |
| Practice · Japanese78 | Populated view | [Japanese78.png](../../art/renders/Practice/Populated/Japanese78.png) |
| Practice · Spawn28 | Populated view | [Spawn28.png](../../art/renders/Practice/Populated/Spawn28.png) |
| Practice · Greek28 | Populated view | [Greek28.png](../../art/renders/Practice/Populated/Greek28.png) |
| Practice · Inca78 | Populated view | [Inca78.png](../../art/renders/Practice/Populated/Inca78.png) |
| Movement · GreekPulse | Paired exposures | [GreekPulse.png](../../art/renders/Practice/Ambient/GreekPulse.png) |
| Movement · GreekGrass | Paired exposures | [GreekGrass.png](../../art/renders/Practice/Ambient/GreekGrass.png) |
| Movement · GreekCloud | Paired exposures | [GreekCloud.png](../../art/renders/Practice/Ambient/GreekCloud.png) |
| Movement · JapaneseBanner | Paired exposures | [JapaneseBanner.png](../../art/renders/Practice/Ambient/JapaneseBanner.png) |
| Movement · GreekSmoke | Paired exposures | [GreekSmoke.png](../../art/renders/Practice/Ambient/GreekSmoke.png) |
| Movement · EgyptianBanner | Paired exposures | [EgyptianBanner.png](../../art/renders/Practice/Ambient/EgyptianBanner.png) |
| Movement · GreekLeaves | Paired exposures | [GreekLeaves.png](../../art/renders/Practice/Ambient/GreekLeaves.png) |
| Movement · EgyptianFlight | Paired exposures | [EgyptianFlight.png](../../art/renders/Practice/Ambient/EgyptianFlight.png) |
| Movement · JapaneseFlight | Paired exposures | [JapaneseFlight.png](../../art/renders/Practice/Ambient/JapaneseFlight.png) |
| Movement · JapaneseKoi | Paired exposures | [JapaneseKoi.png](../../art/renders/Practice/Ambient/JapaneseKoi.png) |
| Movement · IncaLeaves | Paired exposures | [IncaLeaves.png](../../art/renders/Practice/Ambient/IncaLeaves.png) |
| Movement · GreekBanner | Paired exposures | [GreekBanner.png](../../art/renders/Practice/Ambient/GreekBanner.png) |
| Movement · IncaWater | Paired exposures | [IncaWater.png](../../art/renders/Practice/Ambient/IncaWater.png) |
| Movement · IncaBanner | Paired exposures | [IncaBanner.png](../../art/renders/Practice/Ambient/IncaBanner.png) |
| Movement · EclipsePulse | Paired exposures | [EclipsePulse.png](../../art/renders/Practice/Ambient/EclipsePulse.png) |
| Movement · IncaSmoke | Paired exposures | [IncaSmoke.png](../../art/renders/Practice/Ambient/IncaSmoke.png) |
| Movement · IncaGrass | Paired exposures | [IncaGrass.png](../../art/renders/Practice/Ambient/IncaGrass.png) |
| Movement · IncaFlight | Paired exposures | [IncaFlight.png](../../art/renders/Practice/Ambient/IncaFlight.png) |
| Movement · JapanesePulse | Paired exposures | [JapanesePulse.png](../../art/renders/Practice/Ambient/JapanesePulse.png) |
| Movement · JapaneseGrass | Paired exposures | [JapaneseGrass.png](../../art/renders/Practice/Ambient/JapaneseGrass.png) |
| Movement · EgyptianWater | Paired exposures | [EgyptianWater.png](../../art/renders/Practice/Ambient/EgyptianWater.png) |
| Movement · GreekFlight | Paired exposures | [GreekFlight.png](../../art/renders/Practice/Ambient/GreekFlight.png) |
| Movement · JapaneseLeaves | Paired exposures | [JapaneseLeaves.png](../../art/renders/Practice/Ambient/JapaneseLeaves.png) |
| Movement · EgyptianLeaves | Paired exposures | [EgyptianLeaves.png](../../art/renders/Practice/Ambient/EgyptianLeaves.png) |
| Movement · EgyptianSmoke | Paired exposures | [EgyptianSmoke.png](../../art/renders/Practice/Ambient/EgyptianSmoke.png) |
| Movement · JapaneseWater | Paired exposures | [JapaneseWater.png](../../art/renders/Practice/Ambient/JapaneseWater.png) |
| Movement · EgyptianGrass | Paired exposures | [EgyptianGrass.png](../../art/renders/Practice/Ambient/EgyptianGrass.png) |
| Movement · JapaneseSmoke | Paired exposures | [JapaneseSmoke.png](../../art/renders/Practice/Ambient/JapaneseSmoke.png) |
| Practice · Collider alignment | 824 visible meshes, 24441 samples, 16 outside standing band, 1026 inside supports, 0 exposed over 20 cm | [SolidAlignment.csv](../../art/evidence/Practice/SolidAlignment.csv) |
| Practice · Mac player | Exercised two populations in standalone player | [MacPlayer.json](../../art/evidence/Practice/MacPlayer.json) |
| Practice · Eclipse retreats | 256 approaches with 16 champions and 0 failures | [RingRetreat.csv](../../art/evidence/Practice/RingRetreat.csv) |
| DE_Inca_Tambo · Model | 5500 triangles | [DE_Inca_Tambo.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Tambo.fbx) |
| DE_Inca_Incline · Model | 3064 triangles | [DE_Inca_Incline.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_Incline.fbx) |
| DE_Inca_Tambo · Prefab | Stone, 5500 triangles | [DE_Inca_Tambo.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Tambo.prefab) |
| DE_Inca_Incline · Prefab | Stone, 3064 triangles | [DE_Inca_Incline.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_Incline.prefab) |
| Practice · Ridge01 | (160.00, 8.79, 160.00) / 8058 nav triangles / 143 sites / 1704 paths / 149 direct trails / 4 flags | [Ridge01.txt](../../art/evidence/Practice/Ridge01.txt) |
| Practice · Ridge02 | (160.00, 7.82, 160.00) / 8007 nav triangles / 143 sites / 1704 paths / 152 direct trails / 1 flags | [Ridge02.txt](../../art/evidence/Practice/Ridge02.txt) |
| Practice · Ridge03 | (160.00, 7.82, 160.00) / 8008 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Ridge03.txt](../../art/evidence/Practice/Ridge03.txt) |
| Practice · Ridge04 | (160.00, 7.82, 160.00) / 8005 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Ridge04.txt](../../art/evidence/Practice/Ridge04.txt) |
| Zeus · Unity skin | Sampled | [Zeus-skin.json](../../art/evidence/Zeus-skin.json) |
| Ra · Unity skin | Sampled | [Ra-skin.json](../../art/evidence/Ra-skin.json) |
| Amaterasu · Unity skin | Sampled | [Amaterasu-skin.json](../../art/evidence/Amaterasu-skin.json) |
| Inti · Unity skin | Sampled | [Inti-skin.json](../../art/evidence/Inti-skin.json) |
| Zeus · Support profile | Fitted | [DE_Zeus_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Zeus/Prefabs/DE_Zeus_Champion.prefab) |
| Poseidon · Support profile | Fitted | [DE_Poseidon_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Poseidon/Prefabs/DE_Poseidon_Champion.prefab) |
| Ares · Support profile | Fitted | [DE_Ares_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Ares/Prefabs/DE_Ares_Champion.prefab) |
| Athena · Support profile | Fitted | [DE_Athena_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Greek/Athena/Prefabs/DE_Athena_Champion.prefab) |
| Ra · Support profile | Fitted | [DE_Ra_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Ra/Prefabs/DE_Ra_Champion.prefab) |
| Horus · Support profile | Fitted | [DE_Horus_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Horus/Prefabs/DE_Horus_Champion.prefab) |
| Neith · Support profile | Fitted | [DE_Neith_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Neith/Prefabs/DE_Neith_Champion.prefab) |
| Anubis · Support profile | Fitted | [DE_Anubis_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Egyptian/Anubis/Prefabs/DE_Anubis_Champion.prefab) |
| Tsukuyomi · Support profile | Fitted | [DE_Tsukuyomi_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Tsukuyomi/Prefabs/DE_Tsukuyomi_Champion.prefab) |
| Raijin · Support profile | Fitted | [DE_Raijin_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Raijin/Prefabs/DE_Raijin_Champion.prefab) |
| Susanoo · Support profile | Fitted | [DE_Susanoo_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Susanoo/Prefabs/DE_Susanoo_Champion.prefab) |
| Amaterasu · Support profile | Fitted | [DE_Amaterasu_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Japanese/Amaterasu/Prefabs/DE_Amaterasu_Champion.prefab) |
| Inti · Support profile | Fitted | [DE_Inti_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Inti/Prefabs/DE_Inti_Champion.prefab) |
| Viracocha · Support profile | Fitted | [DE_Viracocha_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Viracocha/Prefabs/DE_Viracocha_Champion.prefab) |
| Supay · Support profile | Fitted | [DE_Supay_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Supay/Prefabs/DE_Supay_Champion.prefab) |
| Pachamama · Support profile | Fitted | [DE_Pachamama_Champion.prefab](../../client/Divine%20Eclipse/Assets/Art/Characters/Inca/Pachamama/Prefabs/DE_Pachamama_Champion.prefab) |
| Harpy · Support profile | Fitted | [DE_Harpy_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Harpy/Prefabs/DE_Harpy_Guardian.prefab) |
| Cyclops · Support profile | Fitted | [DE_Cyclops_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Greek/Cyclops/Prefabs/DE_Cyclops_Guardian.prefab) |
| Kappa · Support profile | Fitted | [DE_Kappa_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Kappa/Prefabs/DE_Kappa_Guardian.prefab) |
| Oni · Support profile | Fitted | [DE_Oni_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Japanese/Oni/Prefabs/DE_Oni_Guardian.prefab) |
| Condor · Support profile | Fitted | [DE_Condor_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Condor/Prefabs/DE_Condor_Guardian.prefab) |
| Puma · Support profile | Fitted | [DE_Puma_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Puma/Prefabs/DE_Puma_Guardian.prefab) |
| Amaru · Support profile | Fitted | [DE_Amaru_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Inca/Amaru/Prefabs/DE_Amaru_Guardian.prefab) |
| Scarab · Support profile | Fitted | [DE_Scarab_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Scarab/Prefabs/DE_Scarab_Guardian.prefab) |
| Sphinx · Support profile | Fitted | [DE_Sphinx_Guardian.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Guardians/Egyptian/Sphinx/Prefabs/DE_Sphinx_Guardian.prefab) |
| Practice · Contact | (160.00, 7.82, 160.00) / 8005 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Contact.txt](../../art/evidence/Practice/Contact.txt) |
| Practice · Solids | (160.00, 7.82, 160.00) / 7994 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Solids.txt](../../art/evidence/Practice/Solids.txt) |
| Practice · Flags | Superseded trial with one flagged trail. Follow-up passed 153 trails | [Ties.txt](../../art/evidence/Practice/Ties.txt) |
| Practice · Ties | (160.00, 7.82, 160.00) / 7994 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Ties.txt](../../art/evidence/Practice/Ties.txt) |
| Arena · DE_Greek_StormShelf | Created | [DE_Greek_StormShelf.mat](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Materials/DE_Greek_StormShelf.mat) |
| Practice · StormShelf | (160.00, 7.82, 160.00) / 7994 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [StormShelf.txt](../../art/evidence/Practice/StormShelf.txt) |
| DE_Greek_MeadowWings · Model | 504 triangles | [DE_Greek_MeadowWings.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Greek_MeadowWings.fbx) |
| DE_Egyptian_RiverWings · Model | 777 triangles | [DE_Egyptian_RiverWings.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Egyptian_RiverWings.fbx) |
| DE_Japanese_CherryDrift · Model | 1116 triangles | [DE_Japanese_CherryDrift.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Japanese_CherryDrift.fbx) |
| DE_Inca_ForestWings · Model | 588 triangles | [DE_Inca_ForestWings.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Inca_ForestWings.fbx) |
| DE_Eclipse_VesperWings · Model | 140 triangles | [DE_Eclipse_VesperWings.fbx](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Models/DE_Eclipse_VesperWings.fbx) |
| DE_Greek_MeadowWings · Prefab | Wings, 504 triangles | [DE_Greek_MeadowWings.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Greek_MeadowWings.prefab) |
| DE_Japanese_CherryDrift · Prefab | Blossom, 1116 triangles | [DE_Japanese_CherryDrift.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Japanese_CherryDrift.prefab) |
| DE_Inca_ForestWings · Prefab | Wings, 588 triangles | [DE_Inca_ForestWings.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Inca_ForestWings.prefab) |
| DE_Egyptian_RiverWings · Prefab | Wings, 777 triangles | [DE_Egyptian_RiverWings.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Egyptian_RiverWings.prefab) |
| DE_Eclipse_VesperWings · Prefab | Orbit, 140 triangles | [DE_Eclipse_VesperWings.prefab](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_VesperWings.prefab) |
| Practice · Life01 | (160.00, 7.82, 160.00) / 7994 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Life01.txt](../../art/evidence/Practice/Life01.txt) |
| Practice · Life02 | (160.00, 7.82, 160.00) / 7994 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Life02.txt](../../art/evidence/Practice/Life02.txt) |
| Practice · Canopy | (160.00, 7.82, 160.00) / 7994 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Canopy.txt](../../art/evidence/Practice/Canopy.txt) |
| DE_Eclipse_StoneFinish | Linear finish | [DE_Eclipse_StoneFinish.png](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Textures/DE_Eclipse_StoneFinish.png) |
| Practice · RidgeFinal | (160.00, 7.82, 160.00) / 7994 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [RidgeFinal.txt](../../art/evidence/Practice/RidgeFinal.txt) |
| Presentation · Terrace vision | 192 positions passed | [HighGround.csv](../../art/evidence/Presentation/HighGround.csv) |
| Presentation · Animation keys | 160 clips inspected | [AnimationKeys.csv](../../art/evidence/Presentation/AnimationKeys.csv) |
| Presentation · Grounded sweeps | 16940 grounded contacts on 801 of 824 solids, largest plan gap 0.04322 m | [GroundedSweeps.csv](../../art/evidence/Presentation/GroundedSweeps.csv) |
| Practice · Rounded01 | (160.00, 7.82, 160.00) / 8007 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [Rounded01.txt](../../art/evidence/Practice/Rounded01.txt) |
| Practice · RoundedTrial | (160.00, 7.82, 160.00) / 9294 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [RoundedTrial.txt](../../art/evidence/Practice/RoundedTrial.txt) |
| Practice · RoundedFinal | (160.00, 7.82, 160.00) / 9291 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [RoundedFinal.txt](../../art/evidence/Practice/RoundedFinal.txt) |
| Practice · ColumnsAndTrees | (160.00, 7.82, 160.00) / 9289 nav triangles / 143 sites / 1704 paths / 153 direct trails / 0 flags | [ColumnsAndTrees.txt](../../art/evidence/Practice/ColumnsAndTrees.txt) |
| Integration · Mac integrity | Both builds and local copy passed | [Signatures.json](../../art/evidence/Presentation/Signatures.json) |
| Presentation · Props | Renderer and lightmap bindings preserved | [SurfaceFit.json](../../art/evidence/Presentation/SurfaceFit.json) |
| Presentation · Profiles | Android and iOS use Mobile, Web and Desktop have separate assets | [Presets.csv](../../art/evidence/Presentation/Presets.csv) |
| Presentation · Arena selection | Reviewed crops and icon updates | [Select.png](../../art/renders/Presentation/After/Select.png) |
| Presentation · Field check | 18 checks passed | [Field.txt](../../art/evidence/Practice/Field.txt) |
| Presentation · Against live inputs | 128 practice controls passed | [PlayCasts.csv](../../art/evidence/Practice/PlayCasts.csv) |
| Generator or verification · andes.py | Source | [andes.py](../../art/blender/scripts/andes.py) |
| Generator or verification · arena.py | Source | [arena.py](../../art/blender/scripts/arena.py) |
| Generator or verification · audit.py | Source | [audit.py](../../art/blender/scripts/audit.py) |
| Generator or verification · catalog.py | Source | [catalog.py](../../art/blender/scripts/catalog.py) |
| Generator or verification · champions.py | Source | [champions.py](../../art/blender/scripts/champions.py) |
| Generator or verification · creatures.py | Source | [creatures.py](../../art/blender/scripts/creatures.py) |
| Generator or verification · faces.py | Source | [faces.py](../../art/blender/scripts/faces.py) |
| Generator or verification · fittings.py | Source | [fittings.py](../../art/blender/scripts/fittings.py) |
| Generator or verification · form.py | Source | [form.py](../../art/blender/scripts/form.py) |
| Generator or verification · generate.py | Source | [generate.py](../../art/blender/scripts/generate.py) |
| Generator or verification · gestures.py | Source | [gestures.py](../../art/blender/scripts/gestures.py) |
| Generator or verification · horizons.py | Source | [horizons.py](../../art/blender/scripts/horizons.py) |
| Generator or verification · icons.py | Source | [icons.py](../../art/blender/scripts/icons.py) |
| Generator or verification · landscape.py | Source | [landscape.py](../../art/blender/scripts/landscape.py) |
| Generator or verification · motion.py | Source | [motion.py](../../art/blender/scripts/motion.py) |
| Generator or verification · practice_verify.py | Source | [practice_verify.py](../../art/blender/scripts/practice_verify.py) |
| Generator or verification · presentation.py | Source | [presentation.py](../../art/blender/scripts/presentation.py) |
| Generator or verification · presentation_verify.py | Source | [presentation_verify.py](../../art/blender/scripts/presentation_verify.py) |
| Generator or verification · roster.py | Source | [roster.py](../../art/blender/scripts/roster.py) |
| Generator or verification · routes.py | Source | [routes.py](../../art/blender/scripts/routes.py) |
| Generator or verification · scenery.py | Source | [scenery.py](../../art/blender/scripts/scenery.py) |
| Generator or verification · signals.py | Source | [signals.py](../../art/blender/scripts/signals.py) |
| Generator or verification · studio.py | Source | [studio.py](../../art/blender/scripts/studio.py) |
| Generator or verification · villages.py | Source | [villages.py](../../art/blender/scripts/villages.py) |
| Practice checks · AmbientReview.cs | Review tool | [AmbientReview.cs](../../client/Divine%20Eclipse/ArenaTools/AmbientReview.cs) |
| Practice checks · Exits.cs | Review tool | [Exits.cs](../../client/Divine%20Eclipse/ArenaTools/Exits.cs) |
| Practice checks · Passages.cs | Review tool | [Passages.cs](../../client/Divine%20Eclipse/ArenaTools/Passages.cs) |
| Practice checks · PopulationReview.cs | Review tool | [PopulationReview.cs](../../client/Divine%20Eclipse/ArenaTools/PopulationReview.cs) |
| Practice checks · PracticeFlow.cs | Review tool | [PracticeFlow.cs](../../client/Divine%20Eclipse/ArenaTools/PracticeFlow.cs) |
| Practice checks · PracticeShadows.cs | Review tool | [PracticeShadows.cs](../../client/Divine%20Eclipse/ArenaTools/PracticeShadows.cs) |
| Practice checks · RidgeReview.cs | Review tool | [RidgeReview.cs](../../client/Divine%20Eclipse/ArenaTools/RidgeReview.cs) |
| Practice checks · SolidAlignment.cs | Review tool | [SolidAlignment.cs](../../client/Divine%20Eclipse/ArenaTools/SolidAlignment.cs) |
| Practice checks · StormPlayback.cs | Review tool | [StormPlayback.cs](../../client/Divine%20Eclipse/ArenaTools/StormPlayback.cs) |
| Art tools · DrapeReview.cs | Imported | [DrapeReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/DrapeReview.cs) |
| Art tools · GuardianPipeline.cs | Imported | [GuardianPipeline.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/GuardianPipeline.cs) |
| Art tools · Guardians.json | Imported | [Guardians.json](../../client/Divine%20Eclipse/Assets/Editor/Art/Guardians.json) |
| Art tools · MotionReview.cs | Imported | [MotionReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/MotionReview.cs) |
| Art tools · PracticeAssembly.cs | Imported | [PracticeAssembly.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeAssembly.cs) |
| Art tools · PracticeBindings.cs | Imported | [PracticeBindings.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeBindings.cs) |
| Art tools · PracticeDressing.cs | Imported | [PracticeDressing.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeDressing.cs) |
| Art tools · PracticeReview.cs | Imported | [PracticeReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/PracticeReview.cs) |
| Art tools · PresentationQuality.cs | Imported | [PresentationQuality.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/PresentationQuality.cs) |
| Art tools · PresentationReview.cs | Imported | [PresentationReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/PresentationReview.cs) |
| Art tools · SceneryBudget.cs | Imported | [SceneryBudget.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/SceneryBudget.cs) |
| Art tools · StormReview.cs | Imported | [StormReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/StormReview.cs) |
| Art tools · SupportImport.cs | Imported | [SupportImport.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/SupportImport.cs) |
| Art tools · SupportReview.cs | Imported | [SupportReview.cs](../../client/Divine%20Eclipse/Assets/Editor/Art/SupportReview.cs) |
| Practice UI · Practice.uss | Checked in Play Mode | [Practice.uss](../../client/Divine%20Eclipse/Assets/Scripts/Arena/UI/Practice.uss) |
| Visuals · ArenaStrokes.cs | Imported | [ArenaStrokes.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/ArenaStrokes.cs) |
| Visuals · DivineMotion.cs | Imported | [DivineMotion.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/DivineMotion.cs) |
| Visuals · OlympusStorm.cs | Imported | [OlympusStorm.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/OlympusStorm.cs) |
| Visuals · PennantWind.cs | Imported | [PennantWind.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PennantWind.cs) |
| Visuals · PoseFooting.cs | Imported | [PoseFooting.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PoseFooting.cs) |
| Visuals · PoseSprings.cs | Imported | [PoseSprings.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PoseSprings.cs) |
| Visuals · PracticeActor.cs | Imported | [PracticeActor.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeActor.cs) |
| Visuals · PracticeMarks.cs | Imported | [PracticeMarks.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeMarks.cs) |
| Visuals · PracticeView.cs | Imported | [PracticeView.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/PracticeView.cs) |
| Visuals · SceneryBounds.cs | Imported | [SceneryBounds.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/SceneryBounds.cs) |
| Visuals · SceneryVisibility.cs | Imported | [SceneryVisibility.cs](../../client/Divine%20Eclipse/Assets/Scripts/Visuals/SceneryVisibility.cs) |
| URP · Desktop_RPAsset.asset | Measured on Metal | [Desktop_RPAsset.asset](../../client/Divine%20Eclipse/Assets/Settings/Desktop_RPAsset.asset) |
| URP · Mobile_RPAsset.asset | Measured on Metal | [Mobile_RPAsset.asset](../../client/Divine%20Eclipse/Assets/Settings/Mobile_RPAsset.asset) |
| URP · Web_RPAsset.asset | Measured on Metal | [Web_RPAsset.asset](../../client/Divine%20Eclipse/Assets/Settings/Web_RPAsset.asset) |
| Settings · QualitySettings.asset | Verified platform defaults | [QualitySettings.asset](../../client/Divine%20Eclipse/ProjectSettings/QualitySettings.asset) |
| Camera · Web · Japanese28 | Captured with active practice simulation | [Japanese28.png](../../art/renders/Presentation/Populated/Web/Japanese28.png) |
| Camera · Web · Spawn78 | Captured with active practice simulation | [Spawn78.png](../../art/renders/Presentation/Populated/Web/Spawn78.png) |
| Camera · Web · Greek78 | Captured with active practice simulation | [Greek78.png](../../art/renders/Presentation/Populated/Web/Greek78.png) |
| Camera · Web · Egyptian28 | Captured with active practice simulation | [Egyptian28.png](../../art/renders/Presentation/Populated/Web/Egyptian28.png) |
| Camera · Web · Inca28 | Captured with active practice simulation | [Inca28.png](../../art/renders/Presentation/Populated/Web/Inca28.png) |
| Camera · Web · Egyptian78 | Captured with active practice simulation | [Egyptian78.png](../../art/renders/Presentation/Populated/Web/Egyptian78.png) |
| Camera · Web · Japanese78 | Captured with active practice simulation | [Japanese78.png](../../art/renders/Presentation/Populated/Web/Japanese78.png) |
| Camera · Web · Spawn28 | Captured with active practice simulation | [Spawn28.png](../../art/renders/Presentation/Populated/Web/Spawn28.png) |
| Camera · Web · Greek28 | Captured with active practice simulation | [Greek28.png](../../art/renders/Presentation/Populated/Web/Greek28.png) |
| Camera · Web · Inca78 | Captured with active practice simulation | [Inca78.png](../../art/renders/Presentation/Populated/Web/Inca78.png) |
| Camera · Desktop · Japanese28 | Captured with active practice simulation | [Japanese28.png](../../art/renders/Presentation/Populated/Desktop/Japanese28.png) |
| Camera · Desktop · Spawn78 | Captured with active practice simulation | [Spawn78.png](../../art/renders/Presentation/Populated/Desktop/Spawn78.png) |
| Camera · Desktop · Greek78 | Captured with active practice simulation | [Greek78.png](../../art/renders/Presentation/Populated/Desktop/Greek78.png) |
| Camera · Desktop · Egyptian28 | Captured with active practice simulation | [Egyptian28.png](../../art/renders/Presentation/Populated/Desktop/Egyptian28.png) |
| Camera · Desktop · Inca28 | Captured with active practice simulation | [Inca28.png](../../art/renders/Presentation/Populated/Desktop/Inca28.png) |
| Camera · Desktop · Egyptian78 | Captured with active practice simulation | [Egyptian78.png](../../art/renders/Presentation/Populated/Desktop/Egyptian78.png) |
| Camera · Desktop · Japanese78 | Captured with active practice simulation | [Japanese78.png](../../art/renders/Presentation/Populated/Desktop/Japanese78.png) |
| Camera · Desktop · Spawn28 | Captured with active practice simulation | [Spawn28.png](../../art/renders/Presentation/Populated/Desktop/Spawn28.png) |
| Camera · Desktop · Greek28 | Captured with active practice simulation | [Greek28.png](../../art/renders/Presentation/Populated/Desktop/Greek28.png) |
| Camera · Desktop · Inca78 | Captured with active practice simulation | [Inca78.png](../../art/renders/Presentation/Populated/Desktop/Inca78.png) |
| Camera · Mobile · Japanese28 | Captured with active practice simulation | [Japanese28.png](../../art/renders/Presentation/Populated/Mobile/Japanese28.png) |
| Camera · Mobile · Spawn78 | Captured with active practice simulation | [Spawn78.png](../../art/renders/Presentation/Populated/Mobile/Spawn78.png) |
| Camera · Mobile · Greek78 | Captured with active practice simulation | [Greek78.png](../../art/renders/Presentation/Populated/Mobile/Greek78.png) |
| Camera · Mobile · Egyptian28 | Captured with active practice simulation | [Egyptian28.png](../../art/renders/Presentation/Populated/Mobile/Egyptian28.png) |
| Camera · Mobile · Inca28 | Captured with active practice simulation | [Inca28.png](../../art/renders/Presentation/Populated/Mobile/Inca28.png) |
| Camera · Mobile · Egyptian78 | Captured with active practice simulation | [Egyptian78.png](../../art/renders/Presentation/Populated/Mobile/Egyptian78.png) |
| Camera · Mobile · Japanese78 | Captured with active practice simulation | [Japanese78.png](../../art/renders/Presentation/Populated/Mobile/Japanese78.png) |
| Camera · Mobile · Spawn28 | Captured with active practice simulation | [Spawn28.png](../../art/renders/Presentation/Populated/Mobile/Spawn28.png) |
| Camera · Mobile · Greek28 | Captured with active practice simulation | [Greek28.png](../../art/renders/Presentation/Populated/Mobile/Greek28.png) |
| Camera · Mobile · Inca78 | Captured with active practice simulation | [Inca78.png](../../art/renders/Presentation/Populated/Mobile/Inca78.png) |
| Samples · Mobile · Fixed views | 176 frames | [Mobile.json](../../art/evidence/Presentation/After/Mobile.json) |
| Samples · Mobile · Populated views | 600 frames | [MobileCrowd.csv](../../art/evidence/Presentation/After/MobileCrowd.csv) |
| Samples · Web · Fixed views | 176 frames | [Web.json](../../art/evidence/Presentation/After/Web.json) |
| Samples · Web · Populated views | 600 frames | [WebCrowd.csv](../../art/evidence/Presentation/After/WebCrowd.csv) |
| Samples · Desktop · Fixed views | 176 frames | [Desktop.json](../../art/evidence/Presentation/After/Desktop.json) |
| Samples · Desktop · Populated views | 600 frames | [DesktopCrowd.csv](../../art/evidence/Presentation/After/DesktopCrowd.csv) |
| Samples · Mobile · Frame Debugger | 10 practice frames | [MobileEvents.csv](../../art/evidence/Presentation/After/MobileEvents.csv) |
| Samples · Web · Frame Debugger | 10 practice frames | [WebEvents.csv](../../art/evidence/Presentation/After/WebEvents.csv) |
| Samples · Desktop · Frame Debugger | 10 practice frames | [DesktopEvents.csv](../../art/evidence/Presentation/After/DesktopEvents.csv) |
| Presentation · Replay audit | 50 SRP batch counts confirmed | [CameraEvents.csv](../../art/evidence/Presentation/CameraEvents.csv) |
| Integration · Windowed arena | Both populations, storm, high ground, defeat and restart | [MacPlayer.json](../../art/evidence/Practice/MacPlayer.json) |
| Presentation · Creature trial | Earlier correction, three low shell contacts | [TiltCorrection.csv](../../art/evidence/Presentation/Before/TiltCorrection.csv) |
| Presentation · Creature Travel | 13 rig and role pairs, 3354 poses, 0 outside 0.5 mm, range -0.0042 to 0.0038 mm | [Travel.csv](../../art/evidence/Presentation/Travel.csv) |
| Presentation · Creature HalfSteps | 13 rig and role pairs, 3276 poses, 0 outside 0.5 mm, range -0.0043 to 0.0072 mm | [HalfSteps.csv](../../art/evidence/Presentation/HalfSteps.csv) |
| Presentation · Creature baseline | 398 raised frames on sloped terrain | [Travel.csv](../../art/evidence/Presentation/Before/Travel.csv) |
| Practice checks · TravelReview.cs | In-engine contact checks | [TravelReview.cs](../../client/Divine%20Eclipse/ArenaTools/TravelReview.cs) |
| Presentation · Creature support summary | 6,630 poses on flat ground, stairs and incline | [CreatureTravel.json](../../art/evidence/Presentation/CreatureTravel.json) |
| Integration · Local integrity | Both arm64 players and the local copy passed codesign | [Signatures.json](../../art/evidence/Presentation/Signatures.json) |

## December 20 · Blitz release

- [Merged UI and receipt tests](../agent-log.md) passed with 141 Edit Mode and 4 Play Mode cases. The [new Menu test](../../art/evidence/online/blitz/menu-loopback.txt) completed a simulated room and closed every balance.
- [WebGL, macOS and Android](../22-diagnosis.md#blitz-builds) compiled with zero build errors. The [build handoff](../handoff-presentation.md) lists the local files. The installed Huawei APK matched the build hash and [reconnected over USB](../../art/evidence/online/android-devnet/Rejoined.jpg). These phone captures use the simulated server.
- [Huawei simulated settlement](../../art/evidence/online/android-devnet/room.json) matched 71 distinct events at zero residual. See the [27 captures](../../art/evidence/online/android-devnet/index.json), [short performance sample](../../art/evidence/online/android-devnet/capture.json) and [spectator reconnect limit](../22-diagnosis.md#blitz-on-the-huawei). Funded phone entry remains untested.
- The [WebGL release](../../art/evidence/online/blitz/browser/WhilePlaying.jpg) completed 37 lessons, including [two training altar credits](../../art/evidence/online/blitz/browser/lesson-22.jpg). A game-only viewer kept wallet approval windows private.
- Verified [two unpaid Devnet cancellations](../devnet-evidence.md#unpaid-diagnostic--m1). The [version 1 receipt change](../decisions/2026-12-20-validator-receipts.md) passed the [new server and bridge suites](../../art/evidence/online/blitz/final.json). Neither case moved test USDC.
- The WebGL player returned to Home after a [practice run](../../art/evidence/online/blitz/browser/PracticeFinal.jpg) with [Inti and 11 AI rivals](../../art/evidence/online/blitz/browser/IntiPick.jpg). The [Amaru encounter](../../art/evidence/online/blitz/browser/AmaruStrike.jpg) led to [Vitality](../../art/evidence/online/blitz/browser/AmaruEnd.jpg) and a [fight on Olympus](../../art/evidence/online/blitz/browser/WebCombat.jpg). This was outside the online queue.
- [W01 completed on WebGL](../devnet-evidence.md#w01-winner-payout). [Captured the full split](../../art/evidence/online/blitz/browser/W01Allies.jpg) and [confirmed payout](../../art/evidence/online/blitz/browser/W01Settlement.jpg). The three unpaid rooms are listed separately.
- [W02 confirmed on WebGL](../devnet-evidence.md#w02-funding-refund). Amaterasu entered with zero stake. The unpaid seat left. [Pending](../../art/evidence/online/blitz/browser/W02Cancel.jpg) changed to [confirmed](../../art/evidence/online/blitz/browser/W02Refund.jpg) and the [wallet](../../art/evidence/online/blitz/browser/W02Balance.jpg) showed both the ticket and the 2.00 test USDC refund. See the [handoff](../handoff-presentation.md) and [two-room reconciliation](../../art/evidence/online/blitz/funded-rooms.json).
