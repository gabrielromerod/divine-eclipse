# Game mode

This section defines the full game’s format, controls, modes, and victory condition.

Source: design doc §3 · [Spanish original](source/Divine_Eclipse.es.md)

| Feature | Decision |
| --- | --- |
| Genre | Battle royale with RPG and MOBA elements |
| Visual style | Stylized 3D |
| Camera | Isometric |
| Platforms | Android and iOS. The [online release](22-diagnosis.md#player-builds) also targets WebGL and native macOS. |
| Online prototype | [Four seats, one per pantheon, with 16 champions available](09-mvp-scope.md#prototype-coverage) |
| Players (full game) | 12 players, 3 per pantheon |
| Characters (full game) | 16 characters, 4 per pantheon |
| Assignment | Random, balanced across pantheons, with a mix of classes and no duplicate characters |
| Duration | 15 minutes, with up to 60 additional seconds for a tiebreaker |
| Preparation | The [approved online rules](decisions/2026-12-17-online-rules.md) give players two minutes of preparation. |
| Combat | The [server prototype](06-match-flow.md) allows up to 13 minutes of combat, starting at minute 2. The previous five-minute preparation allowed ten. |
| Controls | Touch movement, assisted basic attacks, and manually aimed abilities |
| Respawning | None during combat |
| Modes | Free training and competitive play with a fixed [2.00 USDC wallet ticket](07-economy.md) (Devnet test USDC only for the hackathon) |
| Victory | Last survivor |

---

[Pantheons and champions](04-pantheons-and-champions.md) · [Match flow](06-match-flow.md) · [MVP scope](09-mvp-scope.md) · [Documentation index](README.md)
