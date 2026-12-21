# Laptop ability targeting

## Context

During online testing, a trackpad left the pointer away from nearby opponents. Desktop ability keys used the pointer even for quick presses.

## Decision

Use Unity's configured tap window for Q, E, R and the corresponding number keys 2, 3 and 4. For a quick offensive cast, reuse the same nearest visible target and clear path checks as touch. Keep cursor aim while holding, when no target qualifies, and for friendly abilities. Self casts retain their original rules.

## Consequences

The server still validates range, visibility, cooldowns and impact. No damage or range changes. Right-click still cancels aiming.

## Source

Laptop playtest after m12. Updates the desktop control in [the playtest decision](2026-12-21-playtest.md).
