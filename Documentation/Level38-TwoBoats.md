# Level 38: Two Boats

Both independent boats and all four people must finish on the right bank.
One boat moves per trip; empty crossings are forbidden. People change boats
only on a bank. Unload the selected boat before selecting the other boat.

| Person | Weight | Rowing permission |
| --- | --- | --- |
| A, Captain | 90 kg | Large |
| B, Navigator | 70 kg | Both |
| C, Scout | 50 kg | Small |
| D, Apprentice | 30 kg | Small |

Large boat: two seats, 100 kg. Small boat: one seat, 70 kg.
Rowing permissions do not prevent someone from riding as a passenger.

## Minimum solution: eight trips

1. Large: A right.
2. Small: B right.
3. Large: B left.
4. Large: B + D right.
5. Large: B left.
6. Small: D left.
7. Large: B + D right.
8. Small: C right.

Three stars: eight trips. Two stars: nine or ten. Otherwise one star.

## Integration

Scene: `Assets/Scenes/Level38_TwoBoats.unity`.
Definition: `Assets/RiverCrossing/Levels/TwoBoats.asset`.
The definition stores weights, capacities, load limits and rower masks.
`TwoBoatsSession` tracks people, both boats, selected boat and trip history.
Its breadth-first hints specify a boat, crew and direction, including from
non-optimal positions. Undo restores both boat locations and selection.
The controller reuses the environment, boat rigs, characters, boarding and
rowing animation, lifecycle, ads, HUD, hint credits and progression.

Create scene: `River Crossing/Levels/Create Two Boats`.
Play-mode verification: `River Crossing/Levels/Verify Two Boats`.
Verification uses an independent transition oracle and shortest-path search
for every reachable state, and checks weight/skills, selection, undo/reset,
the unmoving second boat, seating, live hints and eight-trip completion.
Results and screenshots: `work/two-boats-verification`.
