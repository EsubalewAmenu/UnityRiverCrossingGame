# Level 7 — The Unskilled Laborer

Open `Assets/Scenes/Level07_TheUnskilledLaborer.unity` and press Play, or choose Level 7 from the landing page. Level 6's Next button leads here.

Bring the Boss, Workers W1/W2, and the Intern to the right bank. The boat holds two people. The Boss and both Workers can row; the Intern cannot. There are no restrictions on who waits together on either bank.

Passengers wait for GO after boarding. The Intern may board first and waits in the passenger seat; a skilled teammate automatically takes the rowing seat when they join. Removing the skilled rower disables GO until another joins. Empty crossings and an Intern-only return are also rejected. Undo restores the prior crossing.

The shared population definition now supports a per-person `cannotRow` flag and independent bank restrictions. The session, hint solver, seat assignment and seat feedback honor rowing ability. Existing levels retain their previous behavior. This level reuses RiverValley, Rowboat, the character rigs, HUD, landscape protection, rules, help, sound and progression. No unfinished puzzle is saved.

The minimum is five crossings. Example: Boss + Intern cross; Boss returns; Boss + W1 cross; Boss returns; Boss + W2 cross. Completed best scores and the optional five-crossing challenge use the existing system.

Verification menus in Play mode:
- River Crossing / Polish / Verify The Unskilled Laborer
- River Crossing / Levels / Verify Laborer Navigation
- River Crossing / Polish / Verify Player Experience
- River Crossing / Polish / Verify A Different Boat

Checks cover both boarding orders, Intern-only rejection in both directions, all three qualified rowers, removing/replacing a rower, two-person capacity, safe waiting banks, oar alignment, click targets, pause, undo, contextual hints, five-crossing completion, best records and challenge replay. Navigation checks verify Level 6 → Level 7, Home, thumbnail selection, and fresh opening rules. Test runs restore progress preferences.
