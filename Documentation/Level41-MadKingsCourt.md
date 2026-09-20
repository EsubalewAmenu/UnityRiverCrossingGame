# Level 41: The Mad King's Court

King, Queen, Knight, Jester and Crown. Two seats; only King and Knight row.
King/Jester and Queen/Knight cannot share the boat or be the only two people
on a bank. A third person keeps the peace; cargo never counts as a person.
The Crown travels only with King. Jester steals it on a bank without King,
even if Queen or Knight is present. Everyone and Crown must reach the right.

## Optimal route: seven crossings

1. Knight + Jester right.
2. Knight left.
3. King + Queen right.
4. King left.
5. King + Knight right.
6. King left.
7. King + Crown right.

Three stars: seven crossings; two stars: up to nine; otherwise one.

CourtRule provides shared bank/boat incompatibility validation. Existing
CargoEscortRule and GuardedCargoRule provide Crown escort and theft rules.
The population controller, BFS hints, environment, boats, rigs, ads, undo,
progression and records are reused. RoyalCrown is reusable cargo artwork.

Scene: `Assets/Scenes/Level41_MadKingsCourt.unity`.
Create menu: `River Crossing/Levels/Create Mad Kings Court`.
Play-mode verification: `River Crossing/Levels/Verify Mad Kings Court`.
Results/screenshots: `work/court-verification`.
Checks cover all bank subsets, theft despite other people, forbidden boat
pairs, rower and escort requirements, departure/arrival failures, undo/reset,
an independent seven-trip route, live hints, seating and three-star victory.
