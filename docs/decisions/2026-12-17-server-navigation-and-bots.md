# Authoritative navigation and bot perception

Recorded on December 17, 2026.

## Context

The server's empty square allowed movement through Unity scenery and the layout predated the Inca rebuild. Snapshot delivery disclosed unseen positions.

## Decision

Sample Arena_MVP at 0.25 m intervals and verify the layout hash at startup. Apply the server's movement, visibility, ability and cooldown checks to every seat. Limit cursor correction to an observed, currently visible target and at most six steps. Use one queue per payment mode. The longest-waiting human sets bot difficulty. Difficulty changes reaction time and aim prediction only.

## Consequences

Re-export the navigation data after layout or collision changes. The [replay](../../art/evidence/online/bots/index.html) uses positions sampled every two seconds and a decision log. It cannot prove device performance. A complete contract grants the documented XP once per completing participant. For an altar, completion occurs at the last paid tick.

## Source section

[Online match rules](2026-12-17-online-rules.md) · [Progression](../04-pantheons-and-champions.md) · [Arena](../05-map-and-eclipse.md) · [Verification](../22-diagnosis.md#bot-calibration)
