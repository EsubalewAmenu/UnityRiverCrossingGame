# Level 6 — A Different Boat

Open `Assets/Scenes/Level06_ADifferentBoat.unity` and press Play, or choose Level 6 from the landing page. The Bridge and Torch also leads here through its Next button.

Four missionaries (M1–M4) and four cannibals (C1–C4) must reach the right bank. The boat carries one to three people; anyone can row. On either bank, cannibals must never outnumber missionaries when missionaries are present. A bank containing only cannibals is safe.

Tap people to board or unload, then press GO. Both banks are checked on departure and arrival, following Level 2's rules. Undo restores the previous crossing. Opening rules, contextual hints, pause, landscape-only play, completed personal bests and the optional nine-crossing challenge use the shared systems. Unfinished puzzles are not saved.

The level uses the shared PopulationLevelDefinition, PopulationCrossingSession and PopulationCrossingController. ThreePersonRowboat is a variant of Rowboat: a longer hull and floor, with a third seat. Extra passenger seat anchors and capacity-aware feedback support later boats without copying the controller. RiverValley and both character prefabs remain shared.

Minimum solution: 9 crossings. One valid group sequence is CC →, C ←, CCC →, C ←, MMM →, MC ←, MM →, C ←, CCC →. Identities within each group are interchangeable.

Verification menus (Play mode):
- River Crossing / Polish / Verify A Different Boat
- River Crossing / Levels / Verify Different Boat Navigation
- River Crossing / Polish / Verify Player Experience

Coverage includes three seats and fourth-passenger rejection; unloading/reloading the middle passenger; empty and wrong-bank rejection; unsafe departure and arrival; rower hand/oar alignment; all eight left-bank click targets; full nine-crossing hint solution; selection feedback; pause; undo; best records and challenge replay; Level 5 → Level 6 navigation; Home and level-gallery replay with opening rules. Verification restores existing progress preferences.
