# Shared game polish

This replaces the earlier automatic-loading prototype. No additional puzzle levels were added.

## Play

- **Level 0 — Introduction:** `Assets/Scenes/Level00_Introduction.unity`. Tap the farmer to board, then press **GO**. Arrival automatically takes him ashore.
- **Level 1 — The Original:** `Assets/Scenes/Level01_TheOriginal.unity`. Tap the farmer and an item to board them in either order. They wait at the bank. Tap an aboard item to unload it, or tap another available item to replace it. Tap the seated farmer to step off. Press **GO** to depart once the farmer is seated.
- Only **GO** remains at the bottom; the instruction banner, cargo summary and caption are removed from puzzle levels. The introduction retains its teaching guidance. Rules, Help, Undo and Pause are at the top right. Help explains boarding and controls; Rules explains bank safety. Undo is enabled after a crossing and disabled during movement. Restart remains in Pause, and the failure dialog also offers Undo.
- Both banks are checked only when GO starts the trip. Clicking the farmer first never starts a trip or triggers a failure. Empty trips are allowed when deliberately confirmed with GO.

## Visual changes

The shared broadleaf and evergreen prefabs now have branching trunks, roots and individual leaf clusters, including the distant forest. Geometry is combined by material into four renderers per tree. This is a stylized leafy treatment rather than photorealistic vegetation.

The farmer has rounded forms, overalls, a neckerchief, a straw hat and expressive eyes. The wolf has a lighter chest and larger eyes; the sheep has softer wool and a wool fringe. Cabbage leaves are smooth with raised veins. All use the same shared prefabs in both levels.

`LivingCharacter` adds visual-only breathing, glances, blinking, ear twitches and tail movement. The farmer and both animals use different timing offsets. Idle motion runs on the same pausable level clock as walking and rowing, respects Reduced Motion, and leaves root positions, colliders and boarding state intact. It also animates passengers waiting on either bank.

On return trips the boat turns 180 degrees with its seated passengers attached. The farmer keeps the same local seat orientation and both hands follow the moving oar grips, so return rowing uses the same pose alignment as outbound rowing.

## Reuse and saved progress

`RiverPuzzleController` separates dock loading from actual trips. `RiverPuzzleSession` retains its configurable passenger IDs and unsafe pairs. `CrossingLevelController`, `CrossingCharacter`, `CrossingBoat` and `RiverValley.prefab` remain shared. Art is authored in the editor and saved as meshes and prefabs; no forest generation runs during play.

The catalog and scene names now expose Level 0 and Level 1. Existing completion identifiers are retained explicitly in the definitions (`Level1` for the introduction, `Level2` for The Original), so renumbering does not erase or swap saved completion. The definition asset filenames remain stable to preserve references.

## Verification

**River Crossing → Polish → Verify Boarding and Capture** checks waiting after farmer-first and item-first boarding, cargo replacement/unloading, farmer exit, disabled GO without a farmer, no bank failure before GO, return rotation, hand/grip distances, both unsafe pairs, undo, pause, restart, the seven-trip solution and aboard-item click targets. It also exercises the Rules panel and captures landscape and portrait layouts.

**Verify Intro Regression (Play Mode)** and **Verify Home and Play Navigation (Play Mode)** start in the introduction. The latter checks Home → Level 0 → Next Level → Level 1 → Home → Level 1.

**Record Boarding and Return** records the actual scene and HUD. `PolishedPreview.mp4` demonstrates boarding, waiting for GO and turning for the return trip. `PolishedPreview.png` is the current opening view, and `ReturnCrossing.png` shows the rotated boat. Earlier Level01/Level02 videos document the previous interaction design.

These checks run in Unity Editor. Physical-device touch input and packaged-player performance still need device testing.
