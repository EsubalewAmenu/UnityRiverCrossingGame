# Level 42: The Island of Distrust

Three couples, boat capacity two, standard jealousy rules on both banks.
All six can row. Pairs are safe from the shark. Solo crossings require the
lantern aboard and consume one of its four charges. Pairs may transport it
without spending charges. It occupies no seat and stays where delivered.
The goal is all people across; the lantern need not finish on the right.

Choose CARRY or LEAVE before each crossing. Undo restores lantern location,
remaining charges and carry selection alongside the previous bank state.
Invalid solo crossings are blocked before departure. Hints search passenger
positions, boat position, lantern position and charges together.

## Optimal route

1. H1 + W1 right, carry.
2. H1 left, carry (charge).
3. W2 + W3 right, carry.
4. W1 left, carry (charge).
5. H2 + H3 right, leave.
6. H2 + W2 left, leave.
7. H1 + H2 right, carry.
8. W3 left, carry (charge).
9. W1 + W2 right, carry.
10. H3 left, carry (charge).
11. H3 + W3 right, carry or leave.

Eleven crossings, four charges. Three stars at eleven, two through thirteen.

Scene: `Assets/Scenes/Level42_IslandDistrust.unity`.
Create menu: `River Crossing/Levels/Create Island of Distrust`.
Play-mode checks: `River Crossing/Levels/Verify Island of Distrust`.
Results/screenshots: `work/island-distrust-verification`.

Reuses the population ferry, jealousy checks, actors, environment, HUD, ads,
undo and records. SharkLanternState supplies optional resource state and BFS
hints. SharkLanternVisual places the lantern and animates a shark fin.
