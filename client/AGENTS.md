# Unity client

Work from `client/Divine Eclipse/` with Unity Editor 6000.7.0f1. Start in [Menu](Divine%20Eclipse/Assets/Scenes/Menu.unity) for the [player journey](../docs/17-client-states-and-screens.md). Mock is the default. Use [Live adapter](../docs/17-client-states-and-screens.md#switch-to-livebackend) only for a connected test. Open [Arena_MVP](Divine%20Eclipse/Assets/Scenes/Arena_MVP.unity) directly for local practice. The [training scene](Divine%20Eclipse/Assets/Scenes/SunTrial.unity) uses Universal 3D, the Input System, and UI Toolkit.

- Run `unity open "$PWD"` and `unity status --until-ready --timeout 300` from the Unity project folder.
- Check `unity command console status` before and after changes. In Play Mode verify start, movement, relic pickup, delivery, pause, timeout, and retry.
- To build locally with the Editor open and outside Play Mode, run `unity command build run --target StandaloneOSX --output-path "Build/Divine Eclipse.app" --confirm true`. Check the returned operation with `unity command build status --id <build-id>`.
- Route Menu actions through `IGameBackend`. Keep simulated wallets isolated from live accounts. Never send operator credentials to Unity. Edit player text in `Assets/Resources/Journey/English.txt`.
- From the repository root run `python3 client/Tools/sync_prototype.py --check` and `python3 client/Tools/audit_ui.py`. Refresh generated snapshots through the sync tool when the server rules change. Keep written configuration, tests and [§17](../docs/17-client-states-and-screens.md) in sync.
- Commit each asset with its Unity metadata. Keep generated caches, logs, and builds out of Git.
- Preserve the [root rules](../AGENTS.md). Training times are noncompetitive. Keep payouts and authoritative match logic outside this client.
- The [telemetry registry](Divine%20Eclipse/Assets/Resources/Telemetry/telemetry_registry.ugtr) covers the training scene only. Revalidate changed IDs and check sandbox captures before release.

For Android sessions, follow the [device checklist](../docs/decisions/2026-12-17-online-device-qa.md). Use one controller at a time. Recheck the USB mapping after any Unity build. Keep personal accounts and unreleased captures out of the worktree.

## Solana SDK

`Packages/com.solana.unity_sdk` is an embedded, pinned copy of the Solana Unity SDK with one patch. Do not edit it by hand; reinstall it with `client/tools/vendor-solana-sdk.ps1`. Read [wallet screens and the SDK](../docs/17-wallet-and-solana-sdk.md) first. Only `Assets/Scripts/Chain` and the wallet screens use it.
