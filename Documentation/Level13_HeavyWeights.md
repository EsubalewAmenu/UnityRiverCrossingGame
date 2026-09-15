# Level 13: The Heavy Weights

Scene: Assets/Scenes/Level13_HeavyWeights.unity

Four golems weigh 100, 200, 300 and 400 kg. The boat holds at most 400 kg. Every golem can row; the boat cannot travel empty. Tap golems to load/unload and press GO. Overweight selections are rejected before travelling.

Uses the existing weight-limited population session, shared environment, rowboat, HUD, hints, undo, records and landscape enforcement. The reusable StoneGolem prefab uses the shared character rig for idle, walking, rowing and celebration. Size and weight labels distinguish the four golems. The two physical seats accommodate every legal load: even the lightest three weigh 600 kg.

## Seven-crossing solution

1. 100 + 300 right.
2. 100 left.
3. 100 + 200 right.
4. 100 left.
5. 400 right.
6. 200 left.
7. 100 + 200 right.

## Verification

Play-mode menus: River Crossing/Polish/Verify Heavy Weights and River Crossing/Levels/Verify Heavy Weights Navigation.

Checks every initial load combination, empty rejection, the exact 400 kg boundary, all golems rowing, staged loading, click targets, the seven-trip solution, optimal hints, pause, oar alignment, undo, completion records and challenge. Navigation verifies the previous level, Home, thumbnail and automatic rules. Completion preferences are restored. Physical Android testing has not been performed.
