# Level 10 — Knights and Squires

Two Knights and two Squires form matching pairs: K1/S1 (blue) and K2/S2 (orange). The boat holds two people, and everyone can row. A Squire may share a bank with another Knight only when his own Knight is present. Squires can stay together without Knights.

Open `Assets/Scenes/Level10_KnightsAndSquires.unity`, or select Level 10 in the gallery. Level 9's Next button leads here. Rules open automatically. Tap to board/unload; GO starts the trip. Unsafe departures or arrivals can be undone.

Shortest solution: five crossings. S1+S2 →, S1 ←, K1+K2 →, S2 ←, S1+S2 →. The optional challenge and completed personal best use crossing count.

The existing paired-supervision engine also supports Knight and Squire roles, preserving the existing role enum values and serialized pairing fields for earlier levels. Runtime safety and hints use the same role classifications. Knight is a reusable variant of the existing character, with helmet and shoulder armor; Squires reuse the younger character rig. RiverValley, Rowboat, UI, animations, landscape guard, hints, undo and completed-progress storage remain shared. Unfinished puzzles are not saved.

Play-mode checks:
- River Crossing / Polish / Verify Knights and Squires
- River Crossing / Levels / Verify Knights Navigation
- River Crossing / Polish / Verify Player Experience

Verification independently checks all reachable crossings against both bank conditions, empty and third-passenger rejection, all four rowers, Squire-only banks, failed departure and arrival, Knight-specific feedback, five-crossing solution, click targets, oar alignment, pause, undo, hints, best records and challenge. Navigation checks cover Level 9 → Level 10, Home, gallery thumbnail and fresh opening rules. Tests restore progress preferences.
