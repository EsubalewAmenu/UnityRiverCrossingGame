# Level 37: The Hungry Crew

Captain, sailors S1/S2 and rum casks R1/R2/R3. The approved boat capacity is
three occupants, each sailor or cask occupying one seat. All sailors row;
casks cannot. Bring all six across without losing rum.

On either bank, rum cannot outnumber sailors when sailors are present.
A lone ordinary sailor drinks any rum. Captain alone can guard one cask,
but is still subject to the outnumbering rule. Rum without sailors is safe.
These restrictions apply on departure and arrival, not inside the boat.

## Optimal solution: seven crossings

1. Captain + R1 right.
2. Captain left.
3. Captain + S1 + S2 right.
4. S1 + S2 left.
5. S1 + S2 + R2 right.
6. Captain left.
7. Captain + R3 right.

Three stars: 7 crossings; two: up to 9; otherwise one.

`HungryCrewRule` is optional shared bank validation for gameplay and hints.
The existing population solver, boat, seating, undo, HUD and progression are
reused. Sailors have nautical caps; Captain has gold clothing. Casks use a
shared labeled wooden-barrel prefab.

Scene: `Assets/Scenes/Level37_HungryCrew.unity`.
Create: `River Crossing/Levels/Create Hungry Crew`.
Play-mode tests: `River Crossing/Levels/Verify Hungry Crew`.
Verification checks all 64 bank subsets, departure/arrival failures, cargo
and capacity rules, Captain exception, undo/reset, previous-level minimums,
cargo-first seating and a live seven-trip hint-guided victory.
Results/screenshots: `work/hungry-crew-verification`.
