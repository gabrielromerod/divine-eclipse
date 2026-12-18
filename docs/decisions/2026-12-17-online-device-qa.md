# Android testing and cross-play evidence · December 17, 2026

> The [approved allocation](2026-12-17-online-acceptance.md) supersedes the relay instructions for D04. Pass `--secure-origin https://<assigned-host>.trycloudflare.com` and use `endpoint` in the focused server-address field. Verify the HTTPS origin in the game and the WSS connection at the gateway. D04 refuses USB forwarding. Only start `outage` during combat. Check the server observed the disconnect and return.

> [Host recording](2026-12-17-android-recording.md) supersedes the 150-second segment rule for scrcpy. Native Android recordings keep their time limit.

## Context

An Android emulator can test a signed player when USB debugging is unavailable. Its temperatures and frame times do not measure the phone. Airplane mode can leave USB sockets active. Unity can restart ADB even during a Mac build.

## Decision

Use [one controller](../../client/Tools/android_run.py) with an exclusive local lock. Scope each command to the dedicated virtual image or the single authorized Huawei USB device. Check the model, architecture, APK digest and foreground application. Use a fresh private output directory and review captures before sharing. Keep credentials, unrelated notifications, recovery screens and raw logs out of the repository.

Start with `python3 -B client/Tools/android_run.py virtual /private/tmp/new-run` on the QA image or replace `virtual` with D01 through D06 for the corresponding phone scenario. Pass `--install` with the release APK path to install a verified build. Add `--launch` to open the game. Finish all builds before opening the room. Check `status` before queueing. If Unity cleared the reverse, `restore` can restore a missing game route only. Resolve a mapping conflict before continuing.

Use `record` only for in-game footage, `measure` for telemetry, `shot NAME` for a frame and `stop` before leaving the game. The recorder segments long captures at 150 seconds. Stop before switching to Phantom. Inspect only the approved fresh test wallet separately. Verify the cluster, recipient and amount each time. Exit with `quit` so the controller restores the screen setting and releases its mapping.

On a physical phone, use `baseline` for an initial installation of the exact original APK and `handset` for an uncounted release rehearsal. Neither can toggle airplane mode. On this model the USB link can report AC charging. Keep the display on during capture and restore the previous setting when done. If Android lacks `screenrecord`, run [scrcpy](../../client/Tools/android_host_video.py) inside the same controller in video-only mode. Disable input, clipboard sync, audio and playback. Never record wallet onboarding. The [training helper](../../client/Tools/android_training.py) only selects a visible highlighted quiz control after confirming the expected lesson number on the measured landscape layout.

The physical `handset` rehearsal can delay one response by 1.5 seconds via `latency` during simulated pre-queue testing. The flag expires after six seconds. This makes the real waiting state observable on loopback. The controller cannot enable this option in D01–D06. Continue checking foreground and sample timing during scripted pauses.

## Consequences

Only D04 uses airplane mode. Its [loopback relay](../../client/Tools/android_relay.py) also closes the game's sockets during `outage 8`. Check the server's disconnect and successful resume. A virtual rehearsal only interrupts the relay. Record actual physical frame times, PSS and battery temperature for every phone slot. Retain missing windows explicitly. Never claim a virtual or local run as a phone or MagicBlock acceptance result.

## Source section

[Recovery](../10-reconnection-and-failures.md) · [Android rehearsal](../22-diagnosis.md#android-virtual-rehearsal) · [Transport](2026-12-17-online-transport.md)
