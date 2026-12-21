# Responsive movement for distant players · December 20, 2026

## Context

A player reported stiff movement at 185 ms in WebGL. The previous client displayed the server's last heading and run state while extrapolating along the newest direction.

## Decision

Use collision-checked recent displacement for up to 200 ms of prediction. Start local turns and strides immediately when the champion can move. Preserve attack facing during casts, allow an earlier blend to running after release, and smooth camera movement separately. Adjust WebGL rendering after sustained frame pressure. Compare the existing game ping with an additional probe at browser message arrival.

## Consequences

These affect presentation only. The server still controls hits, positions, purchases and the ledger. Existing queues and funded paths stay on the same host. The [regional hosting proposal](../global-latency-proposal.md) needs measurements and cost approval before implementation.

## Source

Player report and team request for five presentation optimizations, following [the first movement update](2026-12-20-responsive-combat.md). Regression coverage lives in [MotionWindowTests](../../client/Divine%20Eclipse/Assets/Scripts/Experience/Tests/MotionWindowTests.cs).
