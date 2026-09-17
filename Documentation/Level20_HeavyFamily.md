# Level 20: The Heavy Family

## Approved rules

Father 100 kg, Mother 80 kg, Son 60 kg, Daughter 50 kg, Groceries 20 kg. Boat limit 120 kg. All four family members can row; the groceries cannot. The boat cannot cross empty.

The user-approved harder version changes both children's weights and allows them to row. Neither child fits with a parent, so the children must shuttle the boat for the adults.

## Optimal route: nine crossings

| Trip | Crew | Direction | Load |
| --- | --- | --- | --- |
| 1 | Son + Daughter | Right | 110 kg |
| 2 | Son | Left | 60 kg |
| 3 | Father | Right | 100 kg |
| 4 | Daughter | Left | 50 kg |
| 5 | Son + Daughter | Right | 110 kg |
| 6 | Son | Left | 60 kg |
| 7 | Mother + Groceries | Right | 100 kg |
| 8 | Daughter | Left | 50 kg |
| 9 | Son + Daughter | Right | 110 kg |

## Implementation

Uses the shared population weight rules, hints, records, nine-crossing challenge, animated family prefabs, two-seat rowboat, landscape environment, HUD and undo. Two seats cover every load that fits: the lightest three items weigh 130 kg. GroceriesBag reuses the existing cargo model with vegetables, an apple and bread.

Tap to board/unload; GO starts each crossing. Labels show all five weights and the HUD shows the current boat load. Rules open on entry. Level 19 links here and the horizontal level gallery includes a thumbnail.

Scene: Assets/Scenes/Level20_HeavyFamily.unity. Definition: Assets/RiverCrossing/Levels/HeavyFamily.asset. Completion ID: Level21.

## Verification

Play-mode editor menus: River Crossing / Polish / Verify Heavy Family; River Crossing / Levels / Verify Heavy Family Navigation.

Checks cover all load subsets, empty and cargo-only rejection, the exact 120 kg boundary, boarding without travelling, overweight rejection, cargo-first rower seating, click targets, the nine-trip route, live hints, pause, reduced effects, return oar alignment, undo, completion records, challenge, and fresh navigation with opening rules. Tests restore progress preferences.
