# Level 30: The Ultimate Torch Problem

Four people cross in 1, 2, 7 and 10 minutes. The bridge holds two people.
T1 starts left with 12 minutes; T2 starts right with 19 minutes.
Choose one torch to light per trip. Only that battery drains, by the slower
person's crossing time. Both torches can be carried together; the spare is
unlit and uses no passenger slot. Everyone and both torches must finish right.
Battery power must cover the entire trip; exactly zero on arrival is allowed.

## Optimal example (17 minutes)

| Trip | People | Direction | Lit torch | T1 remaining | T2 remaining |
|---|---|---|---|---|---|
| 1 | A + B | Right | T1 | 10 | 19 |
| 2 | A | Left | T2 | 10 | 18 |
| 3 | C + D | Right | T2 | 10 | 8 |
| 4 | B | Left | T1 | 8 | 8 |
| 5 | A + B | Right | T1 | 6 | 8 |

Leave the other torch behind on each trip in this example.
Three stars require 17 minutes; two stars allow up to 19 minutes.

## Implementation and verification

Uses the existing bridge controller, characters, environment, HUD and scoring.
`BridgeDefinition.dualTorches` opts into separate torch state; earlier bridge
levels retain their original single-battery behavior. Hints search person and
torch locations plus both batteries with Dijkstra's algorithm. Undo snapshots
restore both torches, people, time and crossing count.

Scene: `Assets/Scenes/Level30_UltimateTorch.unity`.
Editor creation menu: `River Crossing/Levels/Create Ultimate Torch`.
Play-mode verification menu: `River Crossing/Levels/Verify Ultimate Torch`.
Verification covers capacity, empty crossings, remote/depleted torches,
insufficient power, spare transport, exact-zero arrival, forgotten torches,
undo/reset, legacy bridge completion, live hints and three-star completion.
Screenshots and results are written under `work/ultimate-torch-verification`.
