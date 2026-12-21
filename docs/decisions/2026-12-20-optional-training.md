# Optional training · December 20, 2026

## Context

The team wants first-time players to join friends immediately after profile setup.

## Decision

Open Home after setup or sign-in. Both the mock and online adapters allow matchmaking without a completed lesson. Players can open Tutorial from Home or Settings, leave without signing out and resume their saved lesson voluntarily.

## Consequences

Skipping a course does not mark it complete. The test-funds notice, authentication, balance checks and payment approvals still apply. The release requires a new client build. No server restart is necessary.

## Source

Team request to remove mandatory training. See the [screen flow](../17-client-states-and-screens.md) and [queue and recovery tests](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/DurabilityTests.cs).
