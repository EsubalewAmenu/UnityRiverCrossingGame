# Level 43: Time Bomb & Torch

Scene: `Assets/Scenes/Level43_TimeBomb.unity`

Scout (1 minute), Engineer (2), Guard (5), Veteran (10), and a bomb. The bridge has two slots. The bomb occupies one slot and must cross with the Engineer. Every crossing carries the torch and costs the slower traveler's time. Get all four people and the bomb to the destination within 21 minutes. Exactly 21 succeeds; planning and animation do not consume additional time. The bomb may wait alone on either bank.

## Verified optimal route

| Trip | Crew | Direction | Minutes | Total |
|---|---|---|---:|---:|
| 1 | Scout + Engineer | Right | 2 | 2 |
| 2 | Engineer | Left | 2 | 4 |
| 3 | Engineer + Bomb | Right | 2 | 6 |
| 4 | Scout | Left | 1 | 7 |
| 5 | Guard + Veteran | Right | 10 | 17 |
| 6 | Engineer | Left | 2 | 19 |
| 7 | Scout + Engineer | Right | 2 | 21 |

## Integration

Reuses the night valley, bridge, torch, character prefabs, shared bridge controller/session, hints, undo, ads, landscape HUD and minute scoring. The optional time-bomb rule is disabled for existing bridge levels. A bomb is cargo, not an animated humanoid or torch carrier. Level 42 unlocks and links to this scene; the catalog and build settings include Level 43 and its thumbnail. The minimum score is 21 minutes.

Model checks: `River Crossing/Levels/Verify Time Bomb Models`. Runtime checks: `TimeBombVerification.Runtime()` in Play mode on Level 43. Reports are written to `work/time-bomb-verification`. Verification restores saved completion and score preferences. No new Android build or Play Store release is part of this level implementation.
