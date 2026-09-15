# Level 9 — Weight Watchers

Final roster: Father 90 kg, Mother 80 kg, Boy 60 kg, Girl 40 kg, Bag 20 kg. Wooden raft limit: 100 kg. All four family members can row; the bag cannot. This follows the revised example permitting children to return the boat.

Open `Assets/Scenes/Level09_WeightWatchers.unity`, or choose Level 9 in the level gallery. Level 8's Next button leads here.

Short rules: Raft limit 100 kg including the bag. Father, Mother, Boy and Girl can row. The bag cannot cross alone. Tap to load/unload; GO starts travel. The load counter updates immediately. Overweight boarding is rejected without changing the current load. Undo restores the previous crossing.

Minimum solution: 9 crossings. Boy + Girl → (100), Boy ← (60), Father → (90), Girl ← (40), Boy + Girl → (100), Boy ← (60), Mother + Bag → (100), Girl ← (40), Boy + Girl → (100).

The level reuses the weight and rowing rules in PopulationCrossingSession. FerryPerson now also represents cargo without a character rig, with a configurable seat offset. CargoBag and Girl are reusable prefabs; WoodenRaft is a variant of Rowboat using its travel, turning and oar animation. Definition-level rule/help text supports concise instructions without copying the controller. Shared valley, UI, hints, undo, landscape protection and completed-best records remain in use. Unfinished puzzles are not saved.

Verification menus in Play mode:
- River Crossing / Polish / Verify Weight Watchers
- River Crossing / Levels / Verify Weight Watchers Navigation
- River Crossing / Polish / Verify Player Experience

Coverage: all 32 possible load groups; 100 kg acceptance and overweight rejection; bag-only rejection; each family member rows; bag-first boarding; cargo without character rig; seat offset; nine-crossing hints and challenge; pause, oar alignment, undo and best records; Level 8 → 9, Home, thumbnail selection and automatic rules. Test progress preferences are restored.
