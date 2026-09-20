# Level 33: The Unstable Isotope

Scientist, Assistant, Layman and two isotope containers (I1, I2).
The boat holds two people/items. Assistant rows without a limit; Scientist
can row twice. If both board, Assistant automatically rows. After both rowing
trips, Scientist can still ride with Assistant. Layman and containers cannot row.

Each container has a separate exposure counter. At the end of every crossing,
sharing Scientist's bank resets exposure to zero; otherwise it increases by
one, capped at two. At exposure two, people on that container's bank are
irradiated. Empty banks have no victims. Scientist's arrival resets exposure
before danger is checked. Planning, boarding and animation time do not count.
All five passengers/items must arrive right. Undo restores exposure and rowing.

## Optimal solution: seven trips

| Trip | Direction | Crew | Scientist rows remaining | I1 exposure | I2 exposure |
|---|---|---|---|---|---|
| 1 | Right | Assistant + I1 | 2 | 1 | 0 |
| 2 | Left | Assistant | 2 | 2 | 0 |
| 3 | Right | Scientist + Assistant | 2 | 0 | 1 |
| 4 | Left | Scientist | 1 | 1 | 0 |
| 5 | Right | Scientist + I2 | 0 | 0 | 0 |
| 6 | Left | Assistant | 0 | 0 | 0 |
| 7 | Right | Assistant + Layman | 0 | 0 | 0 |

Three stars: 7 trips; two: up to 9; otherwise one.

## Implementation and checks

Optional `IsotopeRule` and `IsotopeState` extend the shared population session.
Hints include both exposure counters and Scientist rowing usage in their BFS
state, and use the same arrival transition as gameplay. The existing boat,
environment, animated Scientist models, HUD, ads and progression are reused.
New labeled canisters use a shared prefab.

Scene: `Assets/Scenes/Level33_UnstableIsotope.unity`.
Create menu: `River Crossing/Levels/Create Unstable Isotope`.
Play-mode test menu: `River Crossing/Levels/Verify Unstable Isotope`.
Checks include capacity, rowers, exposure, irradiation, empty banks, safe
arrival ordering, exhaustion, passenger exemption, undo/reset, prior rule
regressions and a complete seven-trip hint-guided run with three stars.
Results and screenshots: `work/isotope-verification`.
