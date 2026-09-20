# Level 36: Tiered Rowing

Three seats; Master, Adepts A1/A2 and Novices N1/N2.
Master can row any load at most twice. Adepts row exactly two occupants.
Novices cannot row. The Adepts share one single-use permit for a solo trip.
An exhausted Master can ride as a passenger. There are no bank restrictions.

An Adept automatically rows a two-person crew, preserving Master stamina.
Master rows three-person crews or travels alone; a solo Adept uses the permit.
Boarding/unloading changes no resources. Undo restores both resource counters.
The HUD displays the selected rower, Master trips remaining and permit status.

## Optimal five-trip solution

1. Master + A1 right; A1 rows.
2. Master left; first Master trip.
3. A2 + N1 right; A2 rows.
4. A1 left; shared solo permit used.
5. Master + A1 + N2 right; second Master trip.

Three stars: 5 trips; two stars: up to 7; otherwise one.

The optional TieredRowingRule/State extends the shared population session.
Hints search bank positions, Master usage and permit usage, using the same
rower-selection and resource transitions as gameplay. Three-seat boat,
environment, animated people, UI and ads are reused.

Scene: `Assets/Scenes/Level36_TieredRowing.unity`.
Create: `River Crossing/Levels/Create Tiered Rowing`.
Play-mode verification: `River Crossing/Levels/Verify Tiered Rowing`.
Checks cover crew restrictions, resource use, shared permit, rower selection
after boarding/unloading, exhausted passengers, undo/reset, prior-level
regressions, live hints and three-star victory.
Results and screenshots: `work/tiered-rowing-verification`.
