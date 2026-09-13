# Level 1 — The First Crossing

Open `Assets/Scenes/Level01_FirstCrossing.unity` and press Play, or use Play → Level 1 from the landing page.

## Play

1. Tap the traveller on the left bank to board.
2. Tap the boat to row to the right bank.
3. Tap the traveller at the dock to step ashore and complete the level.

The green action button provides the same actions. UI buttons support keyboard navigation. Pause freezes the crossing and audio; restart resets both the scene and crossing state. Completion is saved and Level 1 becomes Replay in the landing selector. Future levels stay locked until implemented.

The user-supplied video is a visual reference, not a runtime dependency or source of instructions. This implementation uses an actual 3D scene with generated meshes, interactive objects and UI. The three deliberate taps teach the reusable interaction pattern; this is a playable adaptation rather than a frame-for-frame reproduction of the reference animation.

## Reusable pieces

| Asset / script | Purpose |
| --- | --- |
| `Prefabs/Traveller.prefab` | Low-poly traveller, hit target, articulated arms and legs |
| `Prefabs/Rowboat.prefab` | Open hull, benches, passenger seat, animated oars, hit target |
| `Runtime/Levels/CrossingSession.cs` | Pure state transitions; rejects duplicate and out-of-order actions |
| `Runtime/Levels/CrossingBoat.cs` | Boat movement, bobbing, rowing and saved boat colour selection |
| `Runtime/Levels/CrossingCharacter.cs` | Walking, seated, rowing and celebration poses |
| `Runtime/Levels/CrossingLevelDefinition.cs` | Level metadata, durations, completion key, menu and next-scene links |
| `Runtime/Levels/CrossingLevelController.cs` | Shared input, camera, pause, audio and movement clock for both levels |
| `Runtime/Levels/TutorialCrossing.cs` | Intro-specific boarding, crossing and disembarking flow |
| `Prefabs/RiverValley.prefab` | Shared environment, river, camera, audio, lighting and improved trees |
| `Runtime/Levels/TutorialHud.cs` | Step guidance, progress, action buttons, pause and completion panels |
| `Resources/TutorialHud.uss` | Reusable HUD styling |
| `Shaders/StylizedRiver.shader` | Flowing faceted water, controlled by the pause/reduced-motion clock |

Paths above are relative to `Assets/RiverCrossing/`.

`Levels/Level01.asset` exposes boarding, crossing and disembarking durations. Select **Level 01 Controller** in the scene to inspect the definition, camera, HUD, traveller, boat and shore anchors. Moving the four anchors changes the crossing route without changing animation code. The rowboat and traveller are saved as prefab instances. Environment meshes and materials are saved assets, authored by editor helpers; no landscape generation runs during gameplay.

The intro crossing session represents one traveller and a left-to-right introduction. Level 2 uses the separate reusable `RiverPuzzleSession` for single-item capacity, return journeys, bank safety rules and failure conditions, while sharing the environment and movement foundation. See `Level02.md`.

## Integration

- Landing page `First Level Scene` points to `Level01_FirstCrossing`.
- LandingPage and both playable level scenes are in Build Settings, with LandingPage first.
- Level completion uses `RiverCrossing.Progress.Level1`.
- Music, effects, mute, reduced-motion and boat-colour choices reuse existing `RiverCrossing.Menu.*` preferences.
- `nextLevelScene` points to `Level02_TheOriginal`; the completion screen now offers Next Level.
- The existing how-to-play panel now explains the introductory crossing instead of prematurely describing the wolf/goat/cabbage puzzle.

## Verification and preview recording

In the Level 1 scene in Play mode, run **River Crossing → Levels → Verify and Record First Crossing (Play Mode)**. It checks invalid/repeated actions, boarding attachment, pause, restart during crossing, the distinction between arriving and completing, and completion persistence. It then submits real UI-button navigation events and records a deterministic full playthrough using the actual scene camera and UI. It restores the previous completion preference afterward, so the test does not falsely complete the user's level.

Output is `work/level01-verification/`, including screenshots, 435 PNG frames at 1280×720/30 fps and `result.txt`. Generated working files are ignored by Git. `Documentation/Level01Preview.mp4` is the 14.5-second playthrough with the project's music and ambience mixed in. `Documentation/Level01Preview.png` is the opening frame, and `Documentation/Level01Verification.txt` contains the passing results.

**Verify Home and Play Navigation (Play Mode)** additionally checks both 3D interaction targets and the round trip from Level 1 Home → landing Play → Level 1. This passed with the level returning to its initial tutorial state.

The primary layout is landscape, following the prototype. HUD safe-area and portrait rules are included, but physical-device touch testing and a packaged player build remain to be done. The local Windows desktop-capture tool was unavailable; screenshots and recording come from Unity's render pipeline.
