# Level 34: The One-Way Raft

Four travelers A, B, C and D share an enchanted raft. Everyone can row.
Forward crossings require exactly two people, then exactly one, repeating.
Return crossings always require one person, who must differ from the last
returner. Return crossings do not advance the forward capacity cycle.
The first return can be made by anyone. All four must reach the right bank.

Boarding is reversible. Invalid crews disable GO and show an explanation;
they do not consume a trip or change the enchantment. The HUD displays the
next forward capacity and last returner. Undo restores both values.

## Optimal route: nine trips

1. A + B right.
2. A left.
3. A right (solo forward phase).
4. B left.
5. B + C right.
6. A left.
7. A right (solo forward phase).
8. B left.
9. B + D right.

Three stars: 9 trips; two: up to 11; otherwise one.

## Implementation and verification

Optional `shiftingRaft` definition flag and `ShiftingRaftState` extend the
shared population session. Hints search bank arrangements, forward capacity
and last returner using the same crew restriction and arrival transitions.
The single timber raft reuses the boat movement, rowing and seating code.
Travelers, environment, HUD, ads and progression are reused.

Scene: `Assets/Scenes/Level34_OneWayRaft.unity`.
Create: `River Crossing/Levels/Create One-Way Raft`.
Play-mode verification: `River Crossing/Levels/Verify One-Way Raft`.
Checks cover both forward phases, single returns, repeat-return rejection,
undo/reset, prior-level minimums, progression and live hint-guided victory.
Results and screenshots: `work/one-way-raft-verification`.
