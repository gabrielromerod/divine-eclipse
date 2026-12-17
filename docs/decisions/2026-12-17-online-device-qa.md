# Android testing and cross-play evidence · December 17, 2026

## Context

An Android emulator can test a signed player when USB debugging is unavailable. Its temperatures and frame times do not measure the phone. Airplane mode can leave USB sockets active. Unity can restart ADB even during a Mac build.

## Decision

Use [one controller](../../client/Tools/android_run.py) with an exclusive local lock. Scope each command to the dedicated virtual image or the single authorized Huawei USB device. Check the model, architecture, APK digest and foreground application. Use a fresh private output directory and review captures before sharing. Keep credentials, unrelated notifications, recovery screens and raw logs out of the repository.

Start with `python3 -B client/Tools/android_run.py virtual /private/tmp/new-run` on the QA image or replace `virtual` with D01 through D06 for the corresponding phone scenario. Pass `--install` with the release APK path to install a verified build. Add `--launch` to open the game. Finish all builds before opening the room. Check `status` before queueing. If Unity cleared the reverse, `restore` can restore a missing game route only. Resolve a mapping conflict before continuing.

Use `record` only for in-game footage, `measure` for telemetry, `shot NAME` for a frame and `stop` before leaving the game. The recorder segments long captures at 150 seconds. Stop before switching to Phantom. Inspect only the approved fresh test wallet separately. Verify the cluster, recipient and amount each time. Exit with `quit` so the controller restores the screen setting and releases its mapping.

## Consequences

Only D04 uses airplane mode. Its [loopback relay](../../client/Tools/android_relay.py) also closes the game's sockets during `outage 8`. Check the server's disconnect and successful resume. A virtual rehearsal only interrupts the relay. Record actual physical frame times, PSS and battery temperature for every phone slot. Retain missing windows explicitly. Never claim a virtual or local run as a phone or MagicBlock acceptance result.

## Source section

[Recovery](../10-reconnection-and-failures.md) · [Android rehearsal](../22-diagnosis.md#android-virtual-rehearsal) · [Transport](2026-12-17-online-transport.md)
