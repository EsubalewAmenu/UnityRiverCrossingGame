# Level 18: Orcs and Goblins

Eight passengers share the existing three-seat boat and river environment: four Orcs (O1–O4), one Goblin Chief, and three ordinary Goblins (G1–G3).

## Rules

- Carry one to three passengers, including at least one Orc or the Chief to row.
- Where Orcs are present, Goblins must not outnumber them on either bank.
- The Chief counts as a Goblin. A bank with only Goblins is safe.
- Tap to board or leave the boat; GO starts the crossing. Safety is checked while the crew is away and upon arrival.

## Shortest solution: nine crossings

| Trip | Crew | Direction |
| --- | --- | --- |
| 1 | O1, Chief | Right |
| 2 | O1 | Left |
| 3 | O1, O2, G1 | Right |
| 4 | O1, G1 | Left |
| 5 | O1, O3, O4 | Right |
| 6 | Chief | Left |
| 7 | Chief, G1 | Right |
| 8 | Chief | Left |
| 9 | Chief, G2, G3 | Right |

The original Orc-only rowing restriction is unsolvable with a three-seat boat. The user-approved Chief exception retains the capacity and makes the puzzle solvable.

## Reuse and presentation

Uses PopulationLevelDefinition, PopulationCrossingSession, CrossingHints, the shared animated character rig, ThreePersonRowboat, and the common river environment. No new runtime rule engine is needed. Internal Missionary/Cannibal roles represent the protected/outnumbering groups; player-facing copy consistently uses Orcs and Goblins.

Reusable Orc, Goblin, and GoblinChief prefabs have green skin and pointed ears. Orcs are larger with shoulder armor and tusks; the smaller Chief wears purple and a gold crown, with a Chief badge. Head details follow the shared idle animation. Oar reach, staged boarding, pause, reduced motion, undo, records, and challenge mode remain shared.

Scene: Assets/Scenes/Level18_OrcsAndGoblins.unity. Definition: Assets/RiverCrossing/Levels/OrcsAndGoblins.asset. Completion ID: Level19. Level 17 links here; the landscape gallery includes a thumbnail and fresh rules appear on entry.

## Verification

Editor menus: River Crossing / Polish / Verify Orcs and Goblins, and River Crossing / Levels / Verify Orcs and Goblins Navigation (Play mode).

Verification exhaustively compares reachable crew transitions to independent bank-count and rowing checks; tests non-rowers, capacity, failure/undo, the nine-crossing solution, live hints, input targets, pause, selected feedback, reduced motion, oar alignment, completion records, challenge, and navigation. Player progress is restored after gameplay verification.
