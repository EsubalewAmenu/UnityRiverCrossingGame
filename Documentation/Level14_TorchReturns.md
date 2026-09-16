# Level 14: The Torch Returns

Scene: Assets/Scenes/Level14_TorchReturns.unity

Five people: A (1 minute), B (3), C (6), D (8), E (12). At most two people cross. Every crossing carries the single torch and costs the slower person's time. The battery lasts 30 minutes; planning and animation do not consume extra minutes.

## Optimal route: 29 minutes

1. A + B right: 3 minutes.
2. A left: 1 minute.
3. D + E right: 12 minutes.
4. B left: 3 minutes.
5. A + C right: 6 minutes.
6. A left: 1 minute.
7. A + B right: 3 minutes.

Everyone arrives with one minute remaining.

## Reuse and verification

Reuses the night valley, bridge, torch, character prefabs, staging, GO, pause, undo, completion records and landscape support. BridgeDefinition now supplies crossing times and battery duration. BridgeSession, BridgeController, HUD and Dijkstra hints use that configuration rather than four-person constants. Default values preserve Level 5.

Verification menus: River Crossing/Levels/Verify Torch Returns and Verify Torch Returns Navigation. Run Verify Bridge and Torch on Level 5 for regression coverage. Tests restore player completion preferences. No unfinished state is saved. Physical Android testing has not been performed.
