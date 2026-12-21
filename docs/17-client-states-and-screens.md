# 17 · Unity player journey

Open [Menu](../client/Divine%20Eclipse/Assets/Scenes/Menu.unity) in Unity 6000.7.0f1 and press **Play**. The default [MockBackend](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/MockBackend.cs) runs on this device. No server, Solana account, signing key or setup command is needed to play.

**The default journey simulates test USDC with no real value.** In the [funded WebGL queue](devnet-evidence.md#match-receipts), Phantom signs the entry from a linked Devnet wallet. The [ticket and optional stake](07-economy.md) can exceed the final payout. The player can lose the entire entry. Both verified runs used zero stake. The [phone flow](17-wallet-and-solana-sdk.md#limits) still needs a dedicated test device wallet. No game mode handles real funds.

[Screen gallery](../art/evidence/ui/index.html) · [First match](16-gameplay-script.md) · [Narrated course](../art/evidence/ui/tutorial.mp4) · [Opening film](../art/renders/cinematic/intro.mp4) · [Connect to the API](#switch-to-livebackend)

## First match

In a browser, select **Play** on the loading page to activate audio. Keep the same browser profile and site address to resume. Clearing site data also removes local matches. In the Mac player, the first film starts after boot.

1. The [opening film](../art/renders/cinematic/contact-sheet.jpg) plays once. After three seconds **Skip intro** becomes available. Choose **Play** on the title screen, accept the test-funds notice and sign in with a development name. Never enter a secret or seed phrase.
2. Choose a nickname, country or territory, and portrait. The [global profile list](decisions/2026-12-20-global-demo.md) offers 249 ISO entries plus Other. Continue to Home. [Training is optional](decisions/2026-12-20-optional-training.md). The sample wallet is free and separate. Replay from Home or Settings. **Practice** opens the original free arena with all 16 champions. [Sun Trial](../client/Divine%20Eclipse/Assets/Scenes/SunTrial.unity) is a separate short game.
3. On Home, open **Wallet** and request test funds. Choose an armor stake, then **Find a match** to wait for seats or **Play now with bots** for immediate bot fill. In the mock, three bots fill the other seats. Choose among [16 champions](decisions/2026-12-17-sixteen-champion-pick.md) or keep your assignment. Use **Customize armor** to change the initial split by slot, then **Review total**. Selection and payment share one deadline. The expanded roster and [slot pricing](decisions/2026-12-17-armor-items-per-slot.md) are [approved](decisions/2026-12-17-online-rules.md).
4. Review the ticket and stake together. Approve one simulated payment. Watch the champion reveal while the client opens the arena. Movement, combat, contracts, armor and the remaining players determine the result.
5. Select **View results**. Compare the provisional total with the net wallet change after ticket and stake. **Check settlement** retrieves the final receipt. From Home use **History** for that match, **Wallet** for activity, **Profile** for career statistics and **Rankings** for the pantheon table.

| Action | Touch or pointer | Keyboard | Controller |
| --- | --- | --- | --- |
| Navigate | Tap a control, drag a list | Tab or arrows, submit and Escape | Directional pad, submit and cancel |
| Move | Lower left stick | WASD or arrows | Left stick |
| Basic | Tap or hold attack, or click in the arena | Space | West face button |
| H1 / H2 / Ultimate | Drag for direction, release or tap to assist | Tap Q / E / R or 2 / 3 / 4 for the nearest valid offensive target. Hold and release for mouse aim | Aim with right stick, use left shoulder / right shoulder / north button |
| Match options | Match menu | Escape | Cancel |
| Developer tools | Tap the mode label five times in quick succession | F8 | Select |

## Screens and state

[MenuController](../client/Divine%20Eclipse/Assets/Scripts/Menu/MenuController.cs) binds the UI Toolkit [shell](../client/Divine%20Eclipse/Assets/Journey/Shell.uxml) to [PlayerJourney](../client/Divine%20Eclipse/Assets/Scripts/Experience/Flow/PlayerJourney.cs). [AppFlow](../client/Divine%20Eclipse/Assets/Scripts/Experience/Flow/AppFlow.cs) owns navigation. The journey checks the session generation and page visit before applying asynchronous results. This keeps delayed replies from changing a new session. The [match model](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/Models.cs) owns the phase, room, sequence, world, result and provisional balances.

```mermaid
flowchart TD
    Boot -->|First visit| Intro --> Title
    Boot -->|Returning| Title
    Boot -->|Saved mock wallet| Restore[Restore account]
    Boot --> Blocked[Offline / maintenance / update / error]
    Blocked -->|Retry| Boot
    Title --> Notice --> SignIn[Sign in]
    SignIn -->|New| Setup[Profile setup] --> Home
    Home -->|Optional| Tutorial
    Restore -->|Ready| Home
    SignIn -->|Existing profile| Home
    Tutorial --> Home
    Home --> Wallet --> Stake
    Home --> Stake
    Stake --> Queue --> Draft[Champion pick] --> Payment
    Payment --> Loading --> Match
    Home -->|Resume| Phase{Current phase}
    Phase --> Draft
    Phase --> Payment
    Phase --> Loading
    Phase --> Results
    Match -->|Connection lost| Reconnecting
    Reconnecting -->|Resume or watch| Match
    Match --> Eliminated -->|Watch| Match
    Match --> SuddenDeath[Sudden death] --> Match
    Match -->|Voluntary departure| Abandoned --> Home
    Reconnecting -->|Guided expiry| Abandoned
    Match --> Outcome[Victory / defeat]
    Payment --> Cancelled
    Match --> Cancelled
    Outcome --> Results
    Results --> Settlement --> Home
    Cancelled --> Settlement
    Home --> History --> Detail --> Activity
    Home --> Other[Profile / rankings / practice / codex]
    Title --> Settings --> Credits
    Settings --> Intro
    Settings --> Tutorial
    classDef money fill:#443115,stroke:#f5ca72,color:#fff4d6
    classDef field fill:#23234b,stroke:#989dfa,color:#f7f7ff
    classDef failure fill:#4c1929,stroke:#de677c,color:#ffeaef
    class Wallet,Stake,Payment,Results,Settlement,Activity money
    class Home,Loading,Match,Tutorial,SuddenDeath,Outcome field
    class Cancelled,Abandoned,Reconnecting,Blocked failure
```

The diagram shows the principal routes. Every screen supports `Loading`, `Empty`, `Ready` and `Error`. The gallery calls `Ready` success. An empty wallet or history offers a next action. The [screen fallback](../client/Divine%20Eclipse/Assets/Scripts/Experience/UI/ScreenStates.cs) also handles missing data, failed loads and retry on pages where those states are normally too brief to see. The gallery labels these held states and shows successful recovery for interruption screens.

The match lifecycle is **Open → Funding → Delegating → Preparation → Combat → SuddenDeath → Ending → Settling → Settled**. An unresolved room can become **Cancelled**. The prototype can skip delegation, sudden death and a separately observable settling interval. Authoritative snapshots can catch up across phases. Terminal states cannot move backward. The guided presentation shows planned intermediate phases without invoking any chain.

### Screen to backend map

[IGameBackend](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/IGameBackend.cs) groups authentication, profile, wallet, queue, match, shop, records, rankings and configuration. The [screen code](../client/Divine%20Eclipse/Assets/Scripts/Experience/UI) sends player actions to the journey and observes the resulting state. The same data contracts drive both adapters.

| Page | Data and actions |
| --- | --- |
| Boot | `Config`, then optional saved mock `Challenge`, `Verify` and `Me`. Read the adapter before opening a session. |
| Intro | [Unity Timeline](../client/Divine%20Eclipse/Assets/Resources/Journey/TheFirstEclipse.playable), Menu audio, camera and Arena_MVP actors. First-view preference is local. |
| Title | Local animated art. Play starts consent. Settings and Credits work before sign-in. |
| Notice | Local acknowledgement required before signing in. |
| SignIn | `Challenge` and `Verify` with a development identity. In Solana mode, **Connect wallet** requests a Devnet signature through Phantom on supported phones or through the chosen Phantom or MetaMask desktop extension. Retry expired challenges and rejected signatures. |
| Setup | `SaveProfile`. Country list from configuration. Live stores avatar and tutorial progress on the device per address and wallet. |
| Tutorial | `SaveLesson` and `CompleteTutorial`. The player completes an action or answers a question at each step. A fallback appears after repeated failures. Leaving returns to Home or Settings. A saved lesson resumes only when the player opens training again. |
| Home | `Me`, `Match`, `Result` and the current queue, room or unacknowledged result. A saved ID alone cannot determine whether the player can fight. |
| Wallet | `Me`, `Faucet`, recent `Ledger` rows. Grant limits, unavailable funds and simulated SOL warning have separate messages. Solana mode shows the address, Devnet balances and faucet links. |
| Stake | Local durability preview checked against `Quote` before `Queue`. Zero is allowed. Invalid and unaffordable amounts remain on the form. |
| Queue | `Queue`, `Me`, `Match`, `LeaveQueue`. Countdown, bot fill, cancellation and retry. |
| Draft | `Champions`, `Pick`, `Match`. Lock a pantheon and champion or keep the assignment on skip. |
| Payment | Optional `Armor` and `SetLoadout`, then `PaymentIntent`, `PaymentConfirm`, `Match` and confirmed `Leave` during funding. Recheck the room before retry. |
| Loading | `Resume`, local scene load progress, placed actors and first usable world state. A waiting label replaces unknown progress. |
| Match | `Welcome`, `Snapshot`, `PhaseChanged`, `BalanceChanged`, `LedgerEvent`, contract, loot, relic and forge messages. `Input`, `Attack`, `Ability`, `ContractAccept`, `CoopPropose`, `CoopRespond`, `Shop`, `ForgeStart`, `ForgeCancel`. |
| Reconnecting | `Resume` with last applied sequence, replay and a fresh snapshot. The retry clock cannot authorize a forfeit. |
| Abandoned | Confirmed `leave-reviewed`, server expiry or guided expiry. Read the forfeit, protected stake and dropped loot from the match and statement. |
| Eliminated | Snapshot and placement. Watch follows a survivor. Leaving spectator view detaches without sending `Leave`. |
| SuddenDeath | Phase change and configured timer. [Surviving players](../server/src/Divine.Combat/Match/MatchCombat.Events.cs) rank by health percentage, damage dealt, then kills. Wait for server results. |
| Victory, Defeat | `MatchEnded` or `Result` selects the corresponding presentation. |
| Results | Winner banner, standings with each seat's payout and their total once settlement is known (the prize before that), armor return, forfeit shares, provisional payout and net change from `Result` and `Ledger`. |
| Settlement | `Settlement`, then `Acknowledge`. Pending, delayed, failed and retry cases never send another entry. The offline mock has no Explorer link. The [online proof panel](../client/Divine%20Eclipse/Assets/Scripts/Experience/UI/ProofPanel.cs) displays verified links when the server supplies them. |
| Cancelled | Cancellation state and matching refund entries. No placement. |
| History, Detail | `History` restores the champion and date. `Result` supplies the selected match's server-assigned places, including ties. `Ledger` preserves [event times and refund details](decisions/2026-12-17-online-history.md). |
| Activity | `Ledger` plus observed wallet events. Filters preserve timestamps, event IDs and signed test amounts where supplied. |
| Profile | `Me`, lifetime stats where available and history. Edit returns to Setup. |
| Rankings | `Rankings` for pantheon scores. Live also lists player and country rankings. Offline rankings reflect local records only. |
| Codex | 41 illustrated topics. Read active rules from configuration and label future rules separately. |
| Settings | Local music, effects, voice, subtitles, quality, frame rate and replays. `SignOut` clears the active session. |
| Credits | Team, [licenses](art/licenses.md) and AI narration disclosure. |
| Offline, Error, Maintenance, Update | Adapter or configuration error, status text and recovery. Unsupported service gates can be forced in a test session. |
| Practice | Free local Arena_MVP with its own movement surface, actors and camera. No payment or match grants. |

## What a player can earn

The wallet records entry and settlement in integer base units. A provisional credit such as one altar tick (50,000 units, 0.05 test USDC) changes the match statement. It reaches the wallet only through settlement. [LedgerView](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/LedgerView.cs) applies transfers in sequence and rejects repeated event IDs. A gap requires replay. A single join can produce separate ticket and stake lines.

| Source | Prototype behavior |
| --- | --- |
| Public contracts | Hold a purple altar alone for 15 seconds per 0.05 test USDC tick. Interrupted control pauses the interval. All holders share the contract's eight-tick cap. Deliver the Lost Relic to a sanctuary. Divine Alliance completes when every living participant in the locked split meets at the same altar. |
| Bounty loot | Carry a pickup to a green sanctuary. Unsecured loot can drop or go into the final relic fund. |
| Armor | Paid pieces distribute credits when broken. A kill has no fixed bounty. Shopping spends provisional earnings. A cache equips armor directly. |
| The Final Eclipse | Hold the funded relic alone at the center. Its value depends on what remains. |
| Divine Ascension | Actual placement awards use the final prize fund. A first-place finish does not guarantee a net gain. |
| Other participants leaving | Eligible players can receive a share of forfeited earnings, including after combat elimination. |

Compare your payout with ticket **plus** armor stake. Armor returned, a cancellation refund and a faucet grant have distinct meanings. Camps and bosses award experience and combat benefits only. See the [map colors](16-gameplay-script.md#map-colors), [prototype decisions](decisions/2026-12-16-server-combat-and-bots.md) and [full design](07-economy.md).

## Match recovery

- **Simulation.** [MatchRun](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/MatchRun.cs) runs a generated C# snapshot of the local server rules. It reuses the original 30 Hz combat, bots, map objectives, armor and treasury functions with a replayable clock. The server uses [arena geometry and visibility checks](22-diagnosis.md#navigation-and-visibility). Free practice remains local.
- **Persistence.** [JournalStore](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/JournalStore.cs) stores a checksummed file and previous generation per development wallet under `Application.persistentDataPath/Journey/offline`. It saves the profile, lesson and gate, wallet, queue, draw, payment reference, command history, receipts and match digest. Active combat checkpoints approximately every two seconds. Discrete economic actions, lost focus, pause and clean shutdown also trigger saves. A hard kill can lose input since the last completed write. The Web template enables automatic file synchronization with IndexedDB. The [fallback](../client/Divine%20Eclipse/Assets/Plugins/WebGL/JourneySync.jslib) flushes writes if the host does not enable automatic synchronization.
- **Recovery.** Sign in with the same name on the same device. The client verifies the journal, reconstructs the saved simulation, checks its digest and advances through missed ticks before presenting the room. The backup handles a damaged current file. Unusable saves and incompatible simulations fail visibly. Browser storage belongs to that browser and origin. Clearing site data removes local saves. These files provide crash recovery and cannot establish ownership or payment.
- **Leaving.** Voluntary abandonment during play forfeits match earnings. Intact armor can return up to the initial stake. The ticket is lost and unsecured loot drops. Leaving after combat elimination keeps secured earnings. A verified cancellation follows the [refund rules](10-reconnection-and-failures.md).
- **Before leaving.** The [confirmation](22-diagnosis.md#live-exit-estimate) follows current earnings, intact armor, stake, ticket and carried loot. A change between frames and the confirmation tap requires another review. The [server compares the same amounts](15-api-guide-for-unity.md#reviewed-departure) before acting. If an update arrives in transit, Unity shows [Review updated totals](../art/evidence/online/phone/review/ExitConflict-1560.png). Only a new confirmation sends a new request.
- **Checking a return.** After leaving, a player sees the amount protected for settlement. The profile keeps the match ID occupied and distinguishes it from a resumable match. **Check settlement** reloads the exit notice during play. After the match ends the player can review the receipt. The [phone rehearsal](22-diagnosis.md#physical-voluntary-exit) reproduces a partial forfeit and full return of intact paid armor.
- **Latency.** In an online match the player's own windup animation, cast sound and first effect start on the press. The hit, the damage number and the cooldown still arrive from the server, and a refused cast blends back to idle. Other units are drawn 71–100 ms behind the newest frame so they move evenly. The corner line shows **Network** (round trip), **Felt** (press to first response on screen) and **Confirmed** (press to the server's start) as separate numbers. See the [latency decision](decisions/2026-12-21-latency-netcode.md).
- **Disconnecting.** An online champion remains vulnerable. The server enforces a 60-second return window. Expiry forfeits earnings. During downtime the clock pauses. Recovery restores remaining grace for a disconnected player and grants connected players a new window. [§10](10-reconnection-and-failures.md) covers long outages and refunds. The offline journal follows its own replay clock.
- **Completion.** Both the local match and the server resolve multiple survivors automatically. The live client waits for the host result. A result and a wallet credit have different meanings. The [settlement screen](18-money-flow.md#the-output-contract) reports proof, retry and payment status. Keep operator keys out of the client.

### A result changes during review

A provisional Solana result on **Results** or **Settlement** can change to **Cancelled**. On **Match detail**, the receipt updates in place. The [poller](../client/Divine%20Eclipse/Assets/Scripts/Experience/Flow/ProofPolling.cs) checks the current screen visit before changing the view. A delayed response cannot navigate away from a different page. Activity separates a voided provisional payment from the verified refund. Pending amounts stay outside the profile's confirmed totals. Simulated results count even if anchoring is delayed. See [the decision](decisions/2026-12-17-online-receipt-refresh.md) and [test results](22-diagnosis.md#cancellation-after-a-provisional-result).

## Guided demos

Open **Developer tools** on the title screen or Home while using Mock. Choose **Guided demo · Choose a chapter**. The [20 chapters](../client/Divine%20Eclipse/Assets/Scripts/Experience/Guidance) run with a temporary account. **Take control** clears held inputs and retains the current state. **Autoplay** continues from there. **Chapters** starts a fresh example. **End test session** returns to the selected adapter. An active ordinary room or queue blocks adapter changes.

- Start with **Wallet to arena** for the full sequence. Use **Altar of Faith** to show a 15-second tick and **Lost Relic** for sanctuary delivery. **Divine Alliance** demonstrates the agreement timer and completion. Explorer, Guardian and Champion Hunt are preview contracts.
- **At the forge** demonstrates a four-second channel and interruption. Regular purchases are immediate. The relic preview demonstrates progress reset. **Missed reconnect** shows the expiry on an accelerated clock. **Sudden death** and **Settlement retry** show intermediate phases and simulated failures.
- For an isolated failure, select a [scenario](../client/Divine%20Eclipse/Assets/Scripts/Experience/GameSettings.cs) in Developer tools. The [scenario proof](../art/evidence/ui/proof/force-desktop.txt) covers 19 forced cases across boot, signatures, funding, connectivity, abandonment, duplication, cancellation and settlement. These cases cannot change a normal account or the API.

## Switch to LiveBackend

1. Follow the [local service setup](15-api-guide-for-unity.md#1-start-the-server). Verify the base URL serves `GET /config`. Use the development service only. Keep its operator key outside the player.
2. Finish or leave the current room or queue and close any guided session. Choose **Play online** at the title or open the online settings. Enter the loopback or HTTPS address and select **Connect to server**. The saved address contains no credentials.
3. Choose **Simulated** or, on a supported platform with a trusted Devnet configuration, **Wallet · Devnet**. [Wallet setup](17-wallet-and-solana-sdk.md#the-flow) explains the two paths. Local mock balances stay separate. WebGL explains when the extension is missing. On a simulated-only server no extension is needed. An unverified Devnet configuration keeps payment disabled.
4. Confirm the configuration, country list and shop load. Fill a bot room, pick, pay once, watch for `Welcome` and a usable `Snapshot`, move, then reconnect with the last sequence. Compare the result, ledger, settlement and refreshed wallet. Multi-survivor matches finish automatically. Inspect the anchoring status and pending amount.
5. Sign out when done. Choose **Mock** in Developer tools or restore the asset default. Never commit a private endpoint, token or player data.

[LiveBackend](../client/Divine%20Eclipse/Assets/Scripts/Experience/Backend/LiveBackend.cs) wraps the existing [HTTP and WebSocket clients](../client/Divine%20Eclipse/Assets/Scripts/Net). The [API guide](15-api-guide-for-unity.md) lists routes and payloads. Configuration supplies published times, prices, limits and durability. The local [rules](../client/Divine%20Eclipse/Assets/Resources/Journey/Rules.json) and [simulation](../client/Divine%20Eclipse/Assets/Resources/Journey/Simulation.json) supply the mock and describe the encounter and contract fields absent from today's endpoint. A mismatch in a checked quote blocks the queue. Use the [approved two-minute preparation and cache rules](decisions/2026-12-17-online-rules.md).

Live uses player-visible data only. Store the tutorial and portrait preferences locally until the profile service provides fields for them. The player API does not supply a complete wallet history, operator transfer details or a server-side onboarding gate. Show unavailable details honestly. Refer to [§13](13-system-map-and-endpoints.md) for planned capabilities.

## Verification results

The [Forge warning](decisions/2026-12-17-mobile-earnings.md) refers to provisional earnings during play. A shortfall at entry refers to the ticket and stake. The altar card reports the contract total across all players. The HUD balance belongs to the current player.

The [physical Android rehearsal](22-diagnosis.md#physical-android-rehearsal) covers all 37 training steps, the map, the simulated wallet and champion draft on a Huawei MNA-LX9. A [physical cross-play test](22-diagnosis.md#physical-three-client-rehearsal) reached simulated results and settlement with WebGL and a Mac QA player. The [WebGL release](devnet-evidence.md#match-receipts) verified both a payout and a refund on Devnet. Phone approval and funded mobile play remain unverified.

The [online client check](22-diagnosis.md#unity-online-client) covers selection from 16 champions, custom armor, simulated payment, reconnect, settlement, stats and rankings. The [two-platform rehearsal](22-diagnosis.md#webgl-and-native-rehearsal) and [browser wallet check](22-diagnosis.md#phantom-browser-sign-in) cover the release branch. The gallery and earlier build evidence below predate these changes.

These checks use Unity 6000.7.0f1 on a Mac. The player profile, money, room and timing in a scripted test are disposable.

| Check | Evidence |
| --- | --- |
| State and backend | [77 Edit Mode tests](../art/evidence/ui/journey.jsonl) passed. They include navigation, phase changes, adapter types, the 20 chapters, forced errors and replay. The [prototype check](../client/Tools/sync_prototype.py) matches the checked-in server simulation. |
| Input | [Four Play Mode tests](../art/evidence/ui/play-tests.json) passed. They cover arena practice and the three Menu sizes, including correcting a wrong test-funds answer before its error disappears. |
| Layout | [1,320 captures](../art/evidence/ui/gallery.json) decoded. At each of three sizes, 37 pages have four states and additional captures show controls, demos, interaction, training, the codex and Sun Trial. [45 scenario logs](../art/evidence/ui/proof) include [33 hit targets and 15 simulated cutout layouts](../art/evidence/ui/proof/insets-phone.txt) per size. Layout tests cannot measure physical reach or readability in daylight. |
| Course and film | The [course](../art/evidence/ui/tutorial-capture.json) ran 6 min 14 s with 37 spoken steps. The [Timeline export](../art/renders/cinematic/intro-capture.json) ran 80 s at 1920 × 1080 with 16 spoken lines. The [contact sheet](../art/renders/cinematic/contact-sheet.jpg) shows the four councils and sanctuary. |
| Language | [Text and audio audit](../art/evidence/ui/strings.json) checked 64 abilities and 53 recordings against their caption keys and file hashes. The search found no Spanish UI literals. Player names, identifiers, numeric formats and original license texts are data. |
| Recovery | [15 checkpoints](../art/evidence/ui/relaunch.txt) reopened in another Unity process and matched uninterrupted play. [Abandonment detail](../art/evidence/ui/tablet/Detail-forfeited.jpg) shows the credit and its deduction once. The [loopback test](../art/evidence/ui/live-api.txt) exercised Menu through the actual API and socket. |
| Import | A [new Library](../art/evidence/ui/clean-import.json) matched all 1,577 project imports in the [initial Web build](../art/evidence/ui/clean-web-build.json). Subsequent builds reused that cache. |
| Players | The [Apple Silicon build](../art/evidence/ui/mac-check.json) and [Web build](../art/evidence/ui/web-check.json) opened all three scenes with zero import, compiler or build errors. The build reports list [three warnings on Mac](../art/evidence/ui/mac-build.json) and [one on Web](../art/evidence/ui/web-build.json). The batch sessions lacked a Unity Cloud access token. Native symbols were not uploaded. |
| Browser | [45 additional captures](../art/evidence/ui/browser/README.md) cover browser activation, quality presets, resizing, keyboard and emulated touch. The [Web Audio check](../art/evidence/ui/browser/intro-audio.csv) detected all 16 spoken lines. Storage restored the third lesson after reload. [Touch input](../art/evidence/ui/browser/touch.json) reached the arena, handed off control and resumed autoplay with no page errors. |
| Loading | Three [instrumented Mac player runs](../art/evidence/ui/performance/README.md) on Mobile measured 98–103 ms from entering the loading page to the first playable arena frame. The slowest interval was 18.106 ms. The earlier scene preload reached 43.771 ms in that player and 173.816 ms in the Editor. |

The [release bundle hashes](../art/evidence/ui/browser/file-hashes.json) distinguish a Web framework change from a change to the WebAssembly binary. The final Web build includes a fix for [Unity's touch callback issue](https://issuetracker.unity.com/issues/28227). The Mac build and the timing probe predate only that Web change and whitespace cleanup in the Unity source. Check physical phone and tablet performance, touch ergonomics and a hardware controller before release. These checks used a Mac, simulated inputs and Chromium.

## Reproduce the checks

Start in the repository root. The Unity CLI commands require the project open in the Editor, outside Play Mode, with a saved scene.

```sh
python3 client/Tools/sync_prototype.py --check
python3 client/Tools/audit_ui.py
python3 client/Tools/evidence_index.py --decode
cd "client/Divine Eclipse"
export UNITY_PROJECT_PATH="$PWD"
unity recompile --format json
unity command test run --format json -- --mode editor --filter DivineEclipse.Experience.Tests
unity command test run --format json -- --mode playmode --async-tests true --filter HudStates
```

Use `unity command test status --format json -- --id <id>` with the returned Play Mode operation ID.

The [sync tool](../client/Tools/sync_prototype.py) checks the read-only simulation snapshot against the local server sources. The [UI audit](../client/Tools/audit_ui.py) checks player text, voice keys, abilities and serialized labels. [Gallery generation](../client/Tools/evidence_index.py) requires FFmpeg for the full decode. Open the generated HTML from a checkout so it can read the relative images, fonts and videos.

- [Edit Mode results](../art/evidence/ui/journey.jsonl) cover adapter types, all ordered pairs of pages and phases, forced cases, game flow, damaged saves, repeat payment and settlement. [Menu](../art/evidence/ui/journey-controls.txt) and [practice](../art/evidence/ui/arena-controls.txt) exercise the UI in Play Mode.
- [JourneyRecorder](../client/Divine%20Eclipse/Assets/Editor/Journey/JourneyRecorder.cs) runs from **Menu** outside Play Mode. Invoke `DivineEclipse.Tools.JourneyRecorder.Start("player-tablet")` in an Editor script. The profile is disposable. It advances the test clock between actions. Wait for `PASS` in `art/.scratch/journey/player-tablet/progress.txt`. Use `phone`, `tablet` or `desktop` as the suffix. [Published logs](../art/evidence/ui/proof) list the captures. The [matrix fixture](../client/Divine%20Eclipse/Assets/Editor/Journey/StateProof.cs) isolates the non-ready states, including errors that ordinary play cannot force.
- [One unbroken account](../art/evidence/ui/proof/player-desktop.txt) tested the mandatory course, a loss, wallet reconciliation, history, restart and requeue. [First place](../art/evidence/ui/proof/fight-phone.txt) and [two survivors](../art/evidence/ui/proof/tie-tablet.txt) came from ordinary inputs. The arena clock reached 900 s. The second case finished at 960 s of match time with one settlement.
- [Live verification](../client/Tools/verify_live.py) runs a dedicated copy of the unmodified API with disposable SQLite on loopback. Its [log](../art/evidence/ui/live-api.txt) includes a socket rejoin, a return from Home while awaiting operator completion, payment and a closed ledger. The harness advances the service clock. Only the harness calls operator endpoints.
- [Narration](art/licenses.md) uses the same [English text](../client/Divine%20Eclipse/Assets/Resources/Journey/English.txt) as the captions. Review the [37 training lines](../art/evidence/ui/voice-training.json), [16 film lines](../art/evidence/ui/voice-intro.json), [tutorial subtitles](../art/evidence/ui/tutorial.vtt) and [film subtitles](../art/renders/cinematic/intro.vtt). The recordings combine the actual Play Mode render stream and logged audio cues off-line.

### Build the players

Close the Editor on the project being built. Run from the repository root with the target module installed. These commands use the Unity Hub path on macOS. The [build entry points](../client/Divine%20Eclipse/Assets/Editor/Journey/JourneyBuild.cs) check the scene order, missing scripts, available presets and default backend and the [prologue volume](../client/Divine%20Eclipse/Assets/Resources/Journey/PrologueLens.asset) before creating a player. Keep graphics enabled in batch mode. URP checks the graphics device when deciding which depth-of-field variants to include. A clean second checkout for Web avoids changing the active target in the development Editor.

```sh
project="$PWD/client/Divine Eclipse"
editor="/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity"
mkdir -p "$project/Logs"
"$editor" -batchmode -quit -projectPath "$project" -buildTarget StandaloneOSX \
  -logFile "$project/Logs/JourneyMac.log" -executeMethod DivineEclipse.Tools.JourneyBuild.Mac
python3 client/Tools/inspect_build.py mac "$project" Logs/JourneyMac.log
npm ci --ignore-scripts --prefix server/tools/chain
"$editor" -batchmode -quit -projectPath "$project" -buildTarget WebGL \
  -logFile "$project/Logs/JourneyWeb.log" -executeMethod DivineEclipse.Tools.JourneyBuild.Web
python3 client/Tools/inspect_build.py web "$project" Logs/JourneyWeb.log
```

Open `client/Divine Eclipse/Build/Journey/Divine Eclipse.app` to play on Mac. For Web, run `python3 client/Tools/preview_web.py` at the repository root. Open [the local player](http://127.0.0.1:8173/) and press **Play**. Use Ctrl+C to stop. The [preview server](../client/Tools/preview_web.py) only serves the selected build on loopback and sets headers for its compressed files. Build products stay out of Git. Use the [player gateway](15-api-guide-for-unity.md#remote-player-gateway) for online browser play. The Web postprocessor checks the pinned browser bundle. When building from a separate copy, set `DE_SOLANA_WEB3` to the absolute path of `server/tools/chain/node_modules/@solana/web3.js`.

To profile the Mobile preset from a clean Git revision, run `python3 client/Tools/probe_player.py "$editor"` from the repository root. The [runner](../client/Tools/probe_player.py) puts its separate Mac player, three timed samples and 12 screenshots under `art/.scratch/journey/player/`. It reuses completed samples for the same revision and driver. The [browser verification guide](../art/evidence/ui/browser/README.md#repeat-the-touch-path) gives the touch replay command.

To exercise restart parity, invoke `DivineEclipse.Tools.RelaunchProof.Seed()` from an Editor script outside Play Mode. Close that process. Add `-verifyRestarts` to the Mac build in the same checkout, or use `-executeMethod DivineEclipse.Tools.JourneyBuild.VerifyRestarts` on its own. The [fixture](../client/Divine%20Eclipse/Assets/Editor/Journey/RelaunchProof.cs) compares account and combat digests, unique events, wallet reconciliation and repeat settlement.
