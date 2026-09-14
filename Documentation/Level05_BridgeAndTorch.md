# Level 5 — The Bridge and Torch

Open `Assets/Scenes/Level05_BridgeAndTorch.unity` and press Play, or choose Level 5 from the landing page. Family Trip's Next button also leads here.

Select one or two people on the torch's bank. They stage at the bridge and wait for GO. The torch travels with the group in either direction. A pair takes the slower person's time: A 1, B 2, C 5, D 8 minutes. Planning and paused time do not consume battery. Everyone must arrive within 17 minutes; exactly 17 succeeds. Undo restores the previous crossing, torch and battery.

The best possible time is 15 minutes: A+B cross (2), A returns (1), C+D cross (8), B returns (2), A+B cross (2). The optional challenge targets 15; ordinary completion permits up to 17. Best completed times are stored separately from other levels' crossing counts. Unfinished puzzles are not saved.

The level shares RiverValley, character rigs, selection feedback, sound, HUD, rules, hints, pause, landscape protection and progression. Night lighting is a scene override; the river uses a dedicated night material. BridgeSession owns deterministic capacity, torch, timing and undo rules; its shortest-path solver supplies contextual hints. BridgeController stages and animates the shared people across the bridge.

Verification menus in Unity Play mode:
- River Crossing / Levels / Verify Bridge and Torch (start in Level 5).
- River Crossing / Levels / Verify Bridge Navigation.
- River Crossing / Polish / Verify Player Experience (previous puzzle regressions).

The bridge checks cover staging, capacity, slower-person timing, torch bank and carrying, return orientation, character screen bounds and click targets, pause, 15-minute hints, exact 17-minute success, failure, Undo, completed best times and opening rules. Test runs restore progress preferences.
