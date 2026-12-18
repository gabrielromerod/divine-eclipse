# Preserve a match when a recording ends · December 17, 2026

## Context

During [the physical restart rehearsal](../22-diagnosis.md#server-restart-on-the-huawei), the host recorder completed one 149.8-second segment. The next segment stopped during startup. Its failed file check closed the controller and its private USB relay. The Android game process survived and rejoined.

## Decision

Keep native Android screen recording within its platform duration limit. Run a host-side scrcpy capture continuously until stop or loss of game focus. An absent, short or failed host recording must report a failure and keep the controller connected. Never count an invalid capture as evidence. Keep audio, remote control and clipboard sharing disabled.

## Consequences

A long recording needs space on the Mac. Review the footage privately and publish only game content. Record disjoint measurement periods separately. A second USB reconnect does not qualify as a radio test.

## Source section

[Android testing](2026-12-17-online-device-qa.md) · [Acceptance](2026-12-17-online-acceptance.md)
