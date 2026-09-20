# Level 35: The Weight-Sensitive Bridge

Knight 85 kg, Sorceress 55 kg, Rogue 70 kg, Dwarf 120 kg, Elf 50 kg.
Every crossing carries one or two people totaling at most 140 kg.
The shared lantern must accompany every crossing and return. Anyone carries
it; it has no weight and no timer. All five travelers must reach the right.

## Optimal route: nine crossings

1. Knight + Sorceress right (140 kg).
2. Knight left (85 kg).
3. Dwarf right (120 kg).
4. Sorceress left (55 kg).
5. Knight + Sorceress right (140 kg).
6. Knight left (85 kg).
7. Knight + Elf right (135 kg).
8. Sorceress left (55 kg).
9. Sorceress + Rogue right (125 kg).

Three stars: 9 crossings; two: up to 11; otherwise one.

The shared BridgeDefinition/Session/Controller support optional weights.
Weighted mode has no battery limit and records BestCrossings. Earlier bridge
levels continue to record BestMinutes. The solver filters overweight crews
and minimizes crossings in weighted mode. Undo restores people and lantern.

Scene: `Assets/Scenes/Level35_WeightBridge.unity`.
Create menu: `River Crossing/Levels/Create Weight-Sensitive Bridge`.
Play-mode verification: `River Crossing/Levels/Verify Weight-Sensitive Bridge`.
Checks cover all pairs, exact 140 kg, capacity, lantern bank, 40 crossings
without a timer failure, undo/reset, timed bridge regressions and live hints.
Captures and results: `work/weight-bridge-verification`.
