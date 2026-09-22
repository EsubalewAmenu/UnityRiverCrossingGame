# Level 45: The Fuel Crisis

Four rowers (A–D) and two 3-liter cans (F1/F2) start on the left. The two-seat boat starts with 3 liters; each crossing costs one liter. Full and empty cans each occupy a seat. The tank holds 6 liters. Refueling requires the boat and full can at the right dock, with room for all 3 liters. All four people and both cans must finish right.

## Nine-crossing route

1. A + B right (2 L remain).
2. A left (1 L).
3. A + F1 right (0 L). Refuel F1 (3 L).
4. A left (2 L).
5. A + F2 right (1 L). Refuel F2 (4 L).
6. A left (3 L).
7. A + C right (2 L).
8. A left (1 L).
9. A + D right (0 L). Both empty cans remain right.

Planning, boarding, and refueling consume no crossing fuel. Zero-fuel arrival is legal; departure is blocked until fuel is available. A stranded player can undo or restart. Undo restores the last crossing or refueling action, including tank volume and can contents. Hints search bank positions, tank volume, and both cans' contents; refueling actions cost zero crossings. Nine crossings earn three stars.

Scene: `Assets/Scenes/Level45_FuelCrisis.unity`. Reuses the population controller/session, boat, environment, human prefabs, HUD, ads, records and navigation. Adds a reusable fuel-can prefab and opt-in fuel state. Linked from Level 44 and included in the build settings/catalog/thumbnail.

Verification: `River Crossing/Levels/Verify Fuel Crisis Models`, then `FuelCrisisVerification.Runtime()` in Play mode. Reports: `work/fuel-crisis-verification`. Runtime checks restore progress and ad simulation settings. No Android build or store upload is included.
