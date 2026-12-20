# Phantom connection test on Android

This branch, `test/phantom-connection`, exists to find out why the game cannot connect to Phantom on an Android phone, and to prove when it can. It changes nothing in the game itself. Give the [agent prompt](phantom-connection-agent-prompt.md) to the Claude agent on the computer that builds the Android app.

Status on December 17, 2026: no Phantom connection, login signature or payment has ever succeeded on a phone. The first attempt failed with `NullReferenceException` in `Web3.CreateWalletAdapter`. [`WalletHost.cs`](../../client/Divine%20Eclipse/Assets/Scripts/Chain/WalletHost.cs) now sets the missing wallet options, but nobody has tried it on a phone. A later agent could not complete the test; the reason was not recorded.

## Why test in layers

The full game adds many things that can fail before Phantom is ever involved: the server address, the HTTPS tunnel, Solana mode on the server, Developer tools, sign-in, profile and tutorial. Each layer below adds one piece, so the first layer that fails shows where the problem is.

| Layer | What it proves | Needs a server | Needs coins |
|---|---|---|---|
| 1. Connect | Unity opens Phantom and receives the public address | No | No |
| 2. Sign | Phantom signs a text and the signature is valid | No | No |
| 3. Game sign-in | The game's real button signs in to a Solana-mode server | Yes, through HTTPS | No |
| 4. Pay | A 2.00 test USDC ticket is sent and the server confirms it | Yes | Test SOL and test USDC |

Layers 1 and 2 run in a small **diagnostic screen**, separate from the game's menus, built into the same Unity project. Layers 3 and 4 use the real game.

## Dependencies: what is isolated and what is shared

| Option | Verdict | Why |
|---|---|---|
| A new Unity project for the test | No | It would need another copy of the Solana SDK, a new import of more than 12 GB and its own Android setup. A pass there would not prove the game works |
| The same project, with the diagnostic in its own folder | **Yes** | It uses the same SDK, Gradle template and Player settings as the game, so a result applies to the game. Removing the folder removes the test |
| A second clone or worktree for building | No | Unity would import everything again. Switch branches in the existing copy instead |
| Running Phantom in the Unity Editor | Not possible | The SDK only supports Mobile Wallet Adapter on Android. The Editor shows `PHONE_REQUIRED` by design |

Rules for the diagnostic code:
- Put it under `Assets/Scripts/Chain/Diagnostics/` for the screen and under `Assets/Editor/` for the build menu.
- Add no packages and change no `Packages/` file.
- Do not touch the game's menus, flow or tests. Do not commit changed Player settings.
- The game's release build must stay the same: the diagnostic runs only from its own Development Build.

## Phone checklist (done by a person)

1. Install **Phantom** from Google Play, if it is not installed.
2. Use a wallet with **no real money**. If the only wallet holds real funds, create a new one inside Phantom.
3. In Phantom, open **Settings → Developer Settings**, turn on **Testnet Mode** and choose **Solana Devnet**. Names can vary slightly between versions.
4. Enable USB debugging on the phone and connect it by USB.
5. Never type or share the recovery phrase. Only the public address may be shared.

## Clues in the phone log

Read the log with [`client/tools/phone-log.ps1`](../../client/tools/phone-log.ps1). The SDK writes these lines:

| Log line | Meaning |
|---|---|
| `Launched chooser intent` or `Launched intent ... targeting` | Unity asked Android to open a wallet |
| `Websocket created with URI ws://127.0.0.1:<port>` | Unity is waiting for the wallet on the phone itself |
| `Focus returned before WS connected` | Phantom returned to the game before it connected |
| `Hello sent` then `Pubkey received, session is encrypted` | The secure session with Phantom works |
| `Timeout or cancelled` | Phantom never answered, or the user cancelled |
| `NullReferenceException` in `CreateWalletAdapter` | The APK does not include the `WalletHost.cs` fix |
| `auth_token not valid` | A saved session expired; disconnect and connect again |
| `MissingMethodException` or `no parameterless constructor` | Code was stripped from the IL2CPP build |

## Known risks to watch

- **Signature format:** Phantom may return the message followed by the signature. The server accepts exactly 64 bytes, so sign-in could fail with `BAD_SIGNATURE` even though Phantom worked. Layer 2 measures this.
- **Network:** the phone needs an `https://` server address, so use [`server/tools/tunnel.ps1`](../../server/tools/tunnel.ps1). Before opening a tunnel, change `OperatorKey` from its default.
- **Time limit:** choosing a champion, choosing armor and approving in Phantom must fit in 60 seconds.
- **Gradle:** `useCustomMainGradleTemplate` is 0 in `ProjectSettings.asset`, although the SDK's `Assets/Plugins/Android/mainTemplate.gradle` exists. Check it only if the build or wallet fails.

## Result

The agent writes [`phantom-connection-report.md`](phantom-connection-report.md) in this folder and commits it to this branch. It contains no secret.
