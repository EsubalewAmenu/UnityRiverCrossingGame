# Level 16: The Corporate Retreat

Scene: Assets/Scenes/Level16_CorporateRetreat.unity

Three managers (M1–M3), one senior developer (SD), two junior developers (JD1/JD2). Boat capacity two. Managers and SD can row; juniors cannot. If managers are present on a bank, developers must not outnumber them. Banks without managers are safe, as specified in the supplied examples.

Reuses population safety, non-rower rules, environment, boat, character rigs, staging/GO, hints, undo, records and landscape support. Corporate character prefab variants provide office clothing and badges. Custom outnumbering failure text keeps this level's terminology separate from Level 2.

## Shortest solution: 13 crossings

1. M1 + JD1 right.
2. M1 left.
3. SD + JD2 right.
4. SD left.
5. M1 + M2 right.
6. M1 + JD1 left.
7. M1 + SD right.
8. M1 + JD2 left.
9. M1 + M3 right.
10. SD left.
11. SD + JD1 right.
12. M1 left.
13. M1 + JD2 right.

The proposed 11-step table loses SD after step 5; SD cannot return from the right bank in step 8. An independent breadth-first search with the stated rowing restrictions gives 13 as the minimum.

## Verification

Play-mode menus: River Crossing/Polish/Verify Corporate Retreat and River Crossing/Levels/Verify Corporate Retreat Navigation.

Tests all reachable departures/arrivals against independent count and rower checks; the manager-free exemption; junior-first staging and rower seating; capacity; corporate failure text; 13-trip route and optimal hints; click targets; pause; oar alignment; undo; completion records and challenge. Player preferences are restored. Physical Android testing has not been performed.
