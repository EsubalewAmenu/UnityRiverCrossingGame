# Level 3: The Jealous Husbands

Open Assets/Scenes/Level03_JealousHusbands.unity and press Play, choose Level 3 from the landing page, or complete Level 2 and choose Next Level.

Three couples must reach the right bank. H1/W1, H2/W2, and H3/W3 are partners, with matching blue, orange, and purple clothing and badges. Tap up to two people to board; tap again to unload. GO requires at least one person. Either spouse can row. Everyone disembarks automatically.

On either bank, a wife may be with another husband only when her own husband is also there. Wife-only banks are safe. Boarding is reversible until GO. The rules check both the bank left behind and the destination bank. Undo restores the last crossing, including after failure.

The level reuses RiverValley, Rowboat and its two human seats, the animated character rig, the landscape guard, audio, camera, and PuzzleHud. The population session accepts explicit reciprocal spouse IDs; Level 2 retains its population-count rule. Trees use scene placement overrides to preserve the six-person clearing without duplicating the environment prefab.

Validation: an 11-crossing runtime solution, a breadth-first minimum solution search, matching and mismatched partners, unsafe departure and arrival banks, wife-only banks, two-seat capacity, no empty crossings, either spouse rowing, boarding wait, unload/reseat, pause, restart, undo, click targets, hand/oar alignment, saved completion, landscape settings, Rules and Help. Level 2's full regression suite also passes. Physical mobile orientation remains a device-build check.

Verification menus: River Crossing / Levels / Verify Jealous Husbands (Level 3 in Play mode), and Verify Home and Play Navigation (Level 0 in Play mode). Tests restore saved completion preferences.
