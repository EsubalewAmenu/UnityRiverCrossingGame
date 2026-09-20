# Level 39: Magnetic Personalities

P1/P2 are positive; N1/N2 are negative. Boat capacity: two.
An opposite-polarity pair travels either direction for one trip credit.
A solo passenger may return left only, for two credits, at half speed.
Empty boats and matching pairs cannot travel. All four must reach the right
bank within seven trip credits. Banks have no safety restrictions.

## Optimal route

1. P1 + N1 right (1 credit).
2. P1 left (2 credits).
3. P1 + N2 right (1 credit).
4. N1 left (2 credits).
5. P2 + N1 right (1 credit).

Five physical crossings, seven trip credits. Stars and crossing records use
physical crossings, with an optimum of five. The trip budget is separate
from rewarded-ad credits used for hints and undo.

The optional magnetic rule reuses the population session, controller,
environment, actors, HUD, progression and records. Undo restores consumed
trip credits. Weighted shortest-path hints detect insufficient budgets.

Scene: `Assets/Scenes/Level39_MagneticPersonalities.unity`.
Create: `River Crossing/Levels/Create Magnetic Personalities`.
Play-mode tests: `River Crossing/Levels/Verify Magnetic Personalities`.
Test output: `work/magnetic-verification`.
