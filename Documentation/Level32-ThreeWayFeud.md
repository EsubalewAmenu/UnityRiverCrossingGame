# Level 32: The Three-Way Feud

Two members each of Clans A, B and C, plus neutral Mediator M.
The boat carries one or two people. Everyone can row.

On a bank without M, A attacks B when A outnumbers B, B attacks C when B
outnumbers C, and C attacks A when C outnumbers A. Equal numbers are safe;
an absent target clan cannot be attacked. M protects only their current bank,
and protects neither bank while aboard. All seven people must reach the right.

The original six-person version with two seats has no solution. The approved
Mediator version has an 11-trip optimum (three stars); up to 13 trips earns
two stars, and longer solutions earn one.

## Example optimal route

1. A1 + A2 right.
2. A1 left.
3. A1 + C1 right.
4. A1 left.
5. A1 + C2 right.
6. C1 left.
7. B1 + M right.
8. A1 left.
9. A1 + B2 right.
10. A1 left.
11. A1 + C1 right.

## Implementation

`ClanFeudRule` is optional level data shared by the population session and
hint solver. It checks bank occupants after excluding departing passengers
and again on arrival. Existing levels retain their original rule paths.
The scene reuses the environment, boat, animated people, HUD and progression.
Clan members have matching colors and A/B/C labels; M wears a neutral color.

Scene: `Assets/Scenes/Level32_ThreeWayFeud.unity`.
Create: `River Crossing/Levels/Create Three-Way Feud`.
Play-mode verification: `River Crossing/Levels/Verify Three-Way Feud`.
Checks cover all 128 possible bank subsets against an independent oracle,
capacity/rowing, Mediator departure, undo/reset, earlier rule regressions,
the optimal route, live hints and stars. Captures and results are written to
`work/three-way-feud-verification`.
