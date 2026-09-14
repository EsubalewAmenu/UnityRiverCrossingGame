# Player experience improvements

## Selection and capacity feedback

Selected or boarding passengers get gold rings. Boat seats have subtle empty markers and turn green when occupied/reserved. Clicking an unavailable passenger or trying to overfill a two-person boat produces a brief explanation. These indicators use the shared controller and do not add colliders or change puzzle rules.

## Hints

Help first gives a gentle planning prompt. Show a Suggested Crossing reveals one safe next move from the current bank positions; Show Controls retains the original instructions. Hints do not move passengers or change history. They take Undo and staged passengers into account, and wait for an in-progress trip to finish. A bounded breadth-first search supplies the next crossing and the minimum target for existing puzzles.

## Atmosphere

The shared feedback component adds soft procedural footsteps, oar splashes, a dock sound, expanding water ripples and a trailing boat wake. The existing completion chime remains distinct. Effects honor the saved effects-volume/mute settings. The level clock drives the water visuals so pause freezes them. Reduced motion hides the wake and ripples. Generated audio clips and materials are released when the scene closes.

## Replay goals

Completed runs save a personal-best crossing count. The completion screen and level gallery show the best. After completing a puzzle, players can opt into its minimum-move challenge: 7 crossings for The Original and 11 for each existing six-person puzzle. The target appears only during a challenge. Players can still finish above the target and try again; there is no extra failure condition. Normal replay exits challenge mode. Hints and Undo remain available during challenges.

Only completed-run best scores are added to persistent storage. Unfinished puzzle positions and challenge sessions are not saved or resumed.

## Verification

Run River Crossing / Polish / Verify Player Experience in Play mode. It follows live hints through all three puzzle models, verifies minimum solutions and Undo adaptation, preserves staged passengers, checks selection rings, pause/reduced-motion behavior, personal-best writes, and optional challenge completion. It restores completion and score preferences afterward. Verify Intro Experience is available in the introduction scene.
