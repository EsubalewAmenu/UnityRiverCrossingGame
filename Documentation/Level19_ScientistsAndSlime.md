# Level 19: The Scientists and the Slime

Two Scientists (S1, S2) and two sentient Slimes (L1, L2) use the existing two-seat boat and river environment.

## Rules

- One or two passengers per crossing; only Scientists can row.
- Slimes must not outnumber Scientists on either bank where Scientists are present.
- A bank with only Slimes is safe.
- Tap to board/unload, then GO. Bank safety is checked during departure and after arrival.

## Optimal solution: five crossings

The user-provided route is valid and shortest:

| Trip | Crew | Direction |
| --- | --- | --- |
| 1 | S1, L1 | Right |
| 2 | S1 | Left |
| 3 | S1, S2 | Right |
| 4 | S1 | Left |
| 5 | S1, L2 | Right |

## Shared implementation

PopulationLevelDefinition, PopulationCrossingSession, CrossingHints, CrossingBoat, the river environment, HUD, staging, undo, records, and challenge remain shared. Internal Missionary/Cannibal counting roles represent Scientist/Slime; all level-facing rules, hints, and failures use the new names.

Reusable Scientist and ScientistWoman prefabs use the existing animated humanoid rig with lab coats and goggles. GelatinousSlime is a reusable non-rowing passenger with a collider, badge, rounded glossy body, and expressive eyes. FerrySlime supplies squash/stretch and blinking through FerryPerson.Pose, driven by the level clock; it has no independent Update. Pause freezes it and reduced motion restores a still pose. Existing humanoid and animal animation paths remain intact.

Scene: Assets/Scenes/Level19_ScientistsAndSlime.unity. Definition: Assets/RiverCrossing/Levels/ScientistsAndSlime.asset. Completion ID: Level20. Level 18 links here; the landscape gallery includes a thumbnail and rules open automatically on entry.

## Verification

Play-mode menus: River Crossing / Polish / Verify Scientists and Slime; River Crossing / Levels / Verify Scientists and Slime Navigation.

Checks independently enumerate reachable bank/crew states, enforce Scientist-only rowing and capacity, replay the supplied solution, solve through hints, and verify failure/undo, click targets, oar alignment, animation/pause/reduced motion, personal records, challenge, and navigation. Progress preferences are restored. Nuclear Family verification covers the unchanged humanoid and animal pose paths.
