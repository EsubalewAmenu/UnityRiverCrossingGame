# Level 11: The Animal Kingdom

Open `Assets/Scenes/Level11_AnimalKingdom.unity` and press Play. Rules open automatically. Available from the level gallery and after Knights and Squires.

The zookeeper stays in the boat. Tap up to two animals/items to board or unload, then press GO. Lion eats Horse and Goat; Horse eats Goat and Hay; Goat eats Hay. These restrictions apply only to a bank without the keeper. They do not apply inside the boat.

## Shortest solution: five crossings

The keeper accompanies every trip:

1. Horse + Goat right.
2. Horse left.
3. Lion + Hay right.
4. Goat left.
5. Horse + Goat right.

The previously discussed seven-trip route also works: Horse+Goat right, Horse left, Horse+Hay right, Horse+Goat left, Lion+Horse right, Horse left, Horse+Goat right.

## Reuse

The existing shared valley, three-person rowboat, staging/GO controls, hints, undo, records, challenge and landscape enforcement are reused. `PopulationLevelDefinition` adds a fixed rower and directed unattended rules. The shared session and hint search enforce these rules on departure and arrival. Other levels retain their existing rules.

Lion, Horse, Goat and Hay are reusable prefabs. `FerryAnimal` animates legs, head and tail through the shared animation clock, respecting pause and reduced motion. Animals use the existing ferry passenger component without a human rig. The keeper remains seated through boarding, unloading, reset and undo.

## Verification

Editor menus: `River Crossing/Polish/Verify Animal Kingdom` and `River Crossing/Levels/Verify Animal Kingdom Navigation` (Play mode).

Verification compares every reachable crossing with an independent safety calculation; checks the approved seven-trip route and optimal five-trip hints; exercises staging, capacity, click targets, unsafe departures, undo, pause, oar alignment in both directions, completion, records and challenge. Preferences are restored after tests. Navigation checks Level 10, Home, the thumbnail gallery and automatic opening rules.

No unfinished puzzle state is saved. Android device testing has not been performed for this change.
