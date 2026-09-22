# Level 44: The Picky Boat

Five people (A–E), a three-person boat, and one boat-only restriction: A and B cannot travel together, including with a third passenger. Anyone can row. One to three passengers may travel; an empty boat cannot depart. All bank arrangements are safe.

Optimal route: A + C + D right, C left, B + C + E right. Three crossings earn three stars; five earn two; seven or more earn one. This is intentionally the user's simple rule set, with no added expert constraints.

The shared `IncompatibleCrewRule` is opt-in and supports additional forbidden pairs in future levels. The same rule validates GO and hint candidates. Boarding an incompatible pair is reversible: GO is disabled with an explanation until one steps off. No crossing, failure, or ad credit is consumed by an invalid departure.

Scene: `Assets/Scenes/Level44_PickyBoat.unity`. Reuses the shared river environment, three-person boat, character animation, HUD, ads, hints, undo, and scoring. Linked from Level 43 and included in the catalog, build settings, and thumbnails.

Verification: `River Crossing/Levels/Verify Picky Boat Models`; `PickyBoatVerification.Runtime()` in Play mode. Reports are saved under `work/picky-boat-verification`. Runtime checks restore progress preferences and ad simulation settings. Physical Android testing and publication are separate from this implementation.
