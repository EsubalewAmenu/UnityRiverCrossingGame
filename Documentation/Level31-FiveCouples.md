# Level 31: The Five Couples

Five couples (H1/W1 through H5/W5), with matching colors and numbered labels.
The boat carries one to three people. Everyone can row.
A wife cannot share either bank with another husband unless her own husband
is there. A wives-only bank is safe. Bring all ten people to the right bank.

Uses the existing population session, jealousy rules, boat, environment,
husband/wife prefabs, hints, undo and progression. No new runtime rule is needed.
Level 30 links here; completing Level 30 unlocks this level.

## Scoring and example solution

Independent breadth-first search and the in-game solver both find an
11-trip minimum. Three stars: 11 trips; two stars: up to 13; otherwise one.

| Trip | Direction | Passengers |
|---|---|---|
| 1 | Right | H1, W1 |
| 2 | Left | H1 |
| 3 | Right | W2, W3, W4 |
| 4 | Left | W1 |
| 5 | Right | H2, H3, H4 |
| 6 | Left | H2, W2 |
| 7 | Right | H1, H2, H5 |
| 8 | Left | W3 |
| 9 | Right | W1, W2 |
| 10 | Left | W1 |
| 11 | Right | W1, W3, W5 |

## Editor verification

Scene: `Assets/Scenes/Level31_FiveCouples.unity`.
Creation: `River Crossing/Levels/Create Five Couples`.
Play-mode checks: `River Crossing/Levels/Verify Five Couples`.
Checks cover partner definitions, rowing, capacity, empty crossings, jealousy
on departure and arrival, undo/reset, seating, progression, live hints and stars.
Results and screenshots: `work/five-couples-verification`.
