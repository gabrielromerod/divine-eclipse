# Game mode

This section defines the full game’s format, controls, modes, and victory condition.

Source: design doc §3 · [Spanish original](source/Divine_Eclipse.es.md)

| Feature | Decision |
| --- | --- |
| Genre | Battle royale with RPG and MOBA elements |
| Visual style | Stylized 3D |
| Camera | Isometric |
| Platforms | Android and iOS |
| Players (full game) | 12 players, 3 per pantheon |
| Characters (full game) | 16 characters, 4 per pantheon |
| Assignment | Random, balanced across pantheons, with a mix of classes and no duplicate characters |
| Duration | 15 minutes, with up to 60 additional seconds for a tiebreaker |
| Preparation | The [two-minute countdown](decisions/2026-12-16-armor-caches-shop-and-short-preparation.md) is implemented and awaits team consensus. |
| Combat | The [server prototype](06-match-flow.md) allows up to 13 minutes of combat, starting at minute 2. The previous five-minute preparation allowed ten. |
| Controls | Touch movement, assisted basic attacks, and manually aimed abilities |
| Respawning | None during combat |
| Modes | Free training and competitive play with a fixed [2.00 USDC wallet ticket](07-economy.md) (Devnet test USDC only for the hackathon) |
| Victory | Last survivor |

---

[Pantheons and champions](04-pantheons-and-champions.md) · [Match flow](06-match-flow.md) · [MVP scope](09-mvp-scope.md) · [Documentation index](README.md)
