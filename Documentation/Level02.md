# Level 2 — The Original

Open `Assets/Scenes/Level02_TheOriginal.unity` and press Play, choose **Play → Level 2** on the landing page, or finish the intro and choose **Next Level**.

## Playing

Choose the wolf, sheep or cabbage by clicking its model or card, then choose **Cross**. The farmer always rows and the boat carries at most one item. Choose **Farmer only** for an empty return trip. Boarding and unloading happen automatically. You can bring items back.

The wolf and sheep cannot be left together without the farmer; neither can the sheep and cabbage. Both banks are checked when the farmer departs. An unsafe trip shows an explanation after docking. **Undo** restores the previous banks and crossing count; **Restart** resets the puzzle. Rules and Pause freeze the crossing. Completion is saved only when everyone reaches the right bank.

## Shared foundation

All paths below are under `Assets/RiverCrossing/`.

| Component | Reuse |
| --- | --- |
| `Prefabs/RiverValley.prefab` | Both levels instantiate the same terrain, river, lighting, camera, audio, dock, shore anchors and vegetation. |
| `Prefabs/BroadleafTree.prefab`, `PineTree.prefab` | Branching tapered trunks, overlapping shaded foliage and layered pine canopies. Nested in the valley prefab. |
| `Prefabs/Traveller.prefab`, `Rowboat.prefab` | Same character and animated rowboat in both levels. A separate cargo seat keeps the farmer's original seat intact. |
| `Runtime/Levels/CrossingLevelController.cs` | Shared input, camera framing, pause, movement clock, audio, river animation, completion and scene navigation. |
| `Runtime/Levels/RiverEnvironment.cs` | Shared scene references and lighting. |
| `Runtime/Levels/RiverPuzzleSession.cs` | Engine-independent bank state, single-item capacity, configurable unsafe pairs, return trips, undo and completion. |
| `Runtime/Levels/RiverPuzzleController.cs` | Reusable boarding, rowing and unloading in either direction. |
| `Runtime/Levels/CrossingPassenger.cs` | Passenger placement, cargo attachment, selection and walking animation. |
| `Runtime/Levels/RiverPuzzleDefinition.cs` | Passenger IDs, names, prefab references and unsafe pairs, plus inherited level metadata and timings. |
| `Resources/PuzzleHud.uss` | Imports the intro HUD styling and adds passenger cards and puzzle controls. |
| `Levels/LevelCatalog.asset` | Landing-page entries for the two playable levels. |

For another puzzle with the same one-item capacity, create a puzzle definition, set its passengers/rules, reuse the valley/farmer/boat prefabs, and give each passenger a slot on each bank. Assign the definition and passengers to the controller, add the scene to Build Settings, and add its catalog entry. No copy of the river, character animation, input or boat movement code is needed. Different capacities or rule types require extending the rules model.

The intro retains its deliberate three-action teaching flow through `TutorialCrossing` and `CrossingSession`. Its camera and environment are now shared with Level 2.

## Verification

In Level 2 Play mode, run **River Crossing → Levels → Verify and Record The Original (Play Mode)**. It checks capacity, invalid/repeated inputs, opposite-bank selection, both hazards on both banks, farmer protection, undo, pause, restart, actor selection targets and saved completion. It submits real UI events for a full playthrough and captures the actual Unity camera and HUD. A breadth-first search independently verifies that the shortest solution takes seven crossings.

Solution: sheep right, farmer left alone, wolf right, sheep left, cabbage right, farmer left alone, sheep right.

**Verify Intro Regression (Play Mode)** checks that the intro still works with the shared foundation. **Verify Home and Play Navigation (Play Mode)** starts in Level 1 and checks Home, both level tiles and the intro completion's Next Level button. **Verify Puzzle Presentation (Play Mode)** checks right-bank click targets, Rules pause/resume, and landscape/portrait control bounds.

Temporary screenshots and frame sequence are in `work/level02-verification/`. The test restores the user's prior completion preference. `Level02Preview.mp4` shows the full solution; `Level02Preview.png` shows the starting layout. The preview is a recording of the Unity scene, with the project's existing music and ambience mixed in.

The main design follows the landscape prototype. Desktop Play-mode verification does not replace testing touch input on a physical device or a packaged player build.
