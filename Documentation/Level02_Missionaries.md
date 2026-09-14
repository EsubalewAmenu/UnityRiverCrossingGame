# Level 2: Missionaries and Cannibals

Open `Assets/Scenes/Level02_MissionariesAndCannibals.unity` and press Play, or choose Level 2 from the landing page. Completing Level 1 also offers Next Level.

Tap one or two people to board, then press GO. Tap an aboard person to unload before departure. Both missionaries and cannibals can row; an empty boat cannot leave. Everyone automatically steps ashore after a crossing.

On either bank, cannibals must not outnumber missionaries when missionaries are present. A bank with no missionaries is safe. Boarding remains reversible until GO; departure and arrival bank populations are both checked. Undo restores the previous crossing, including after failure.

Blue M badges identify the three missionaries; red C badges identify the three cannibals. All six reuse the existing animated human rig. The valley, trees, boat, camera, audio, preferences, completion flow, and puzzle HUD are shared with earlier levels. The boat has a reusable second human seat. PopulationCrossingSession contains the independent population rules; PopulationLevelDefinition supplies the roster and capacity.

The entire game is landscape only. Mobile autorotation permits landscape left and right and disables portrait. Desktop defaults to a fixed 1280 x 720 window. A portrait host window shows a rotate-device screen and blocks gameplay until landscape is restored. Physical mobile-device rotation still needs a device build check.

Validation: complete runtime solution in 11 crossings; independent breadth-first search confirms the minimum is 11. Checked capacity, empty boat, both groups rowing, both bank hazards, zero-missionary safety, boarding/unloading/reseating, waiting for GO, pause, undo, restart, click targets, hand-to-oar alignment, completion persistence, and shared Rules/Help/GO/Undo controls. Player and runtime landscape flags pass. Levels 0 and 1 regression checks pass.

Editor verification menus are under River Crossing / Levels. Run Verify Missionaries and Cannibals in Level 2 Play mode. Run Verify Home and Play Navigation from Level 0 Play mode. Verification restores completion preferences.
