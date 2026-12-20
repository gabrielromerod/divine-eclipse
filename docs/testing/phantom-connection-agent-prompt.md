# Prompt: test the Phantom connection on Android

Copy everything below the line into Claude Code, opened in the root of the `divine-eclipse` repository on the computer that builds the Android app.

---

You are helping a teammate find out why Divine Eclipse cannot connect to the Phantom wallet on an Android phone. The goal is **evidence**. The only code you write is a small diagnostic, isolated from the game. Guide the person beside you in simple language, one step at a time. They handle the phone and Phantom; you handle the computer.

Read first: `docs/testing/phantom-connection.md` (the plan, isolation rules and log clues), `docs/17-wallet-and-solana-sdk.md`, `client/AGENTS.md`, and the files in `client/Divine Eclipse/Assets/Scripts/Chain/`.

## Rules

- Never ask for, show, log or commit a recovery phrase, private key, `*.key.json`, operator key or tunnel token. Public addresses and transaction signatures are fine.
- Use only Solana **Devnet** and a Phantom wallet with **no real money**.
- Ask before you: switch branches, start the server or tunnel, send a payment, commit, or push.
- Do not edit `Packages/com.solana.unity_sdk` or the game's menus, flow or tests. Add no packages.
- Restore any Player setting a build changes. Never commit APKs, `Library/`, logs or `.env`.
- Report only what you saw. Label anything you could not test.

## Step 0: prepare the working copy

1. Run `git status`. Write down the branch and the changed files. **Do not discard or commit the person's own changes.**
2. If Unity is open on this project, ask the person to close it, then `git fetch` and `git switch test/phantom-connection`. Use this existing copy: a second clone would re-import more than 12 GB. If git refuses because of local changes, stop and ask. Do not use `--force` or `git stash` without agreement.
3. Check that `WalletHost.cs` sets `solanaWalletAdapterOptions`, and note the Unity version (expected 6000.7.0f1, with the Android module).

## Step 1: find out what happened before

Ask the person how the last attempt ended: which screen, which message, and whether it ran in the Editor or on the phone. If it was in the Editor, that explains it: the Editor cannot open Phantom and shows `PHONE_REQUIRED` by design. If logs or an earlier report exist, read them. Write a short summary.

## Step 2: build the diagnostic screen

Add, following `docs/testing/phantom-connection.md`:

- `Assets/Scripts/Chain/Diagnostics/PhantomCheck.cs`: a MonoBehaviour that draws a simple screen with OnGUI or UI Toolkit, with large buttons and a text log.
  - **Connect:** call `WalletHost.Ensure()`, then `Web3.Instance.LoginWalletAdapter()`. Show the public address or the exact error.
  - **Sign:** sign the UTF-8 text `Divine Eclipse Phantom check <UTC time>` with `Web3.Wallet.SignMessage`. Show how many bytes came back. Then verify the last 64 bytes against the message with the SDK's `PublicKey.Verify`, and show whether that passed.
  - **Disconnect:** call `Web3.Instance.Logout()`.
  - Show the app version, Android version, the RPC cluster (must be Devnet) and a timestamp for each step.
  - Copy every message to `Debug.Log` with the prefix `[PhantomCheck]`. Never log the signature or other secret material.
- An Editor menu in `Assets/Editor/` (for example **Divine Eclipse → Build Phantom Check APK**). It creates a temporary scene containing only `PhantomCheck`, builds a Development Build APK to `Builds/PhantomCheck.apk` with that scene alone, then restores the open scene and every Player setting it changed. Do not add the scene to the game's build list.
- Keep each file small and clearly commented as a test tool. It must compile with no new warnings. The game's own scenes and build list must stay unchanged.

Compile, and run the existing Edit Mode tests (`DivineEclipse.Experience.Tests`) to confirm nothing else broke.

## Step 3: phone layers 1 and 2 (no server, no coins)

1. The person checks Phantom: test wallet, Testnet Mode on, Solana Devnet selected (checklist in `docs/testing/phantom-connection.md`).
2. Build the diagnostic APK and install it with `adb install -r`. Its package name is the same as the game's, so it replaces the game on the phone until the game is reinstalled.
3. Run `client/tools/phone-log.ps1`, and also capture lines containing `[MWA]` and `[PhantomCheck]`.
4. Ask the person to tap **Connect**, approve in Phantom, then **Sign** and approve. Afterwards: **Disconnect**, **Connect** again, then try once more and cancel in Phantom.
5. Match the log against the "Clues in the phone log" table in the doc.

If it fails, find the cause from the log and the SDK source. You may change only the diagnostic code; fixes to the game belong in the report. If a fix in `Assets/Scripts/Chain/` is clearly needed and small, describe it with a diff in the report instead of applying it.

## Step 4: game layers 3 and 4 (only if layers 1 and 2 pass)

1. Reinstall the game: build the normal Android APK the way the team usually does.
2. Ask before starting anything. Then check that `server/.env` has `Wallet=solana` and that `OperatorKey` is not `dev-operator-key` (report only yes or no). Start the server and `server/tools/tunnel.ps1`. Check that `https://<tunnel>/config` shows `"walletMode":"solana"` and `"cluster":"devnet"`.
3. In the game, tap the mode label five times, enter the `https://` address, choose **Live adapter**, tap **Connect with Phantom** and approve twice. `BAD_SIGNATURE` means Phantom worked and only the server-side signature format needs fixing. Compare it with the byte count from layer 2.
4. Payment is optional and needs the person's permission. They get test SOL from https://faucet.solana.com and test USDC from https://faucet.circle.com (Solana Devnet) for the Phantom address. Start a match with bots and no armor, then pay and approve. Time the steps from champion to confirmation; the limit is 60 seconds. Stop after the payment is confirmed or refused. **Never pay twice.**

Stop the server and tunnel when finished.

## Report

Write `docs/testing/phantom-connection-report.md`. Start with this table, using Yes, No or Not tested:

| Check | Result |
|---|---|
| Phantom set to Devnet with a test wallet | |
| Diagnostic APK installs and opens | |
| Layer 1: Phantom opens and returns the address | |
| Layer 1: reconnect after disconnect | |
| Layer 2: signature bytes returned (state the number) | |
| Layer 2: signature verifies | |
| Layer 3: game signs in to the Solana-mode server | |
| Layer 4: ticket payment confirmed (state seconds used) | |

Then add: what happened before (Step 1), phone model, Android and Phantom versions, Unity version, exact errors, relevant log lines, the cause you found, and any suggested fix as a diff. Reread it and remove secrets.

Ask before you commit. Then commit only the diagnostic files and the report to `test/phantom-connection`, and ask again before `git push`. Leave the person's own changes uncommitted. Finally, tell the person in plain words what works, what does not, and what to fix next.
