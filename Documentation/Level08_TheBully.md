# Level 8 — The Bully

Open `Assets/Scenes/Level08_TheBully.unity` and press Play, or select Level 8 from the landing page. Level 7's Next button leads here.

The accepted capacity is up to two people, including Adult + Child. Adult, B, C and D can row; A cannot. A may remain alone on a bank, but needs the Adult whenever B, C or D is also there. The restriction applies to riverbanks. Boarding waits for GO; bank safety is checked on departure and arrival.

Short in-game rules:
- A needs the Adult when with other children.
- A may stay alone on a bank.
- Adult, B, C and D can row. A cannot.

The shared SupervisionRule contains the supervisor, subject and protected passenger IDs. The population session and hint solver use the same rule. Existing rowing-ability data puts A in the passenger seat even when selected first. The scene reuses RiverValley, Rowboat, Husband/Son character rigs, HUD, landscape enforcement, hints, undo and completed-best records. No unfinished game is saved.

The minimum is seven crossings: B+C →, B ←, B+D →, B ←, Adult+B →, Adult ←, Adult+A →. The user's nine-crossing route is also valid, inserting Adult+A → and Adult+A ← after the fourth crossing. Replay challenge: seven crossings.

Play-mode verification menus:
- River Crossing / Polish / Verify The Bully
- River Crossing / Levels / Verify Bully Navigation
- River Crossing / Polish / Verify Player Experience
- River Crossing / Polish / Verify The Unskilled Laborer

Checks include all 32 bank compositions, solitary exemption, unsafe departures and arrivals, empty and A-only rejection, capacity two, Adult+A pairing, rowing-seat assignment, both supplied routes, the optimal hint route, pause, oar alignment at child scale, undo after failure, best records and challenge replay. Navigation checks cover Level 7 → Level 8, Home, the chooser thumbnail and automatic opening rules. Test progress preferences are restored.
