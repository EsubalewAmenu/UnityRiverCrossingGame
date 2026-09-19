# Level 21: The Timed Mission

Three spies (S1-S3) and three enemy agents (A1-A3). Everyone can row; the shared boat carries one or two people. Agents cannot outnumber spies on either bank with spies present. Agent-only banks are safe.

The mission allows 11 total crossings, including returns. Completing the final delivery on crossing 11 wins; an unfinished mission fails at that point. Loading, unloading, and pausing do not use trips. Undo restores the prior trip count; restart restores all 11. Hints check the shortest remaining solution against the remaining allowance.

Uses the existing environment, boat, character animation rigs, ads, shared hint/undo credits, progression, and star scoring. Unlocks after Level 20. An optimal completion earns three stars. No new Play Store build has been published.

## Verification

In Unity Play mode: River Crossing > Levels > Verify Timed Mission.

Passed session checks for the 11-trip minimum and victory, expiry, empty boat/capacity, unsafe banks, undo/reset, and unlimited-level regression. The live controller completed the BFS solution in 11 trips. Rules/completion retained banner space, header cleared controls, and completion buttons fit in two columns. Budget-aware hints rejected a state requiring 11 trips with only nine remaining.

Local screenshots and results: work/timed-mission-verification/.

Verified route (arrows alternate right/left): A1+A2, A1, A1+A3, A1, S1+S2, S1+A2, S1+S3, A3, A1+A2, A1, A1+A3.
