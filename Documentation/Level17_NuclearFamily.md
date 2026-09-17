# Level 17: The Nuclear Family

Scene: Assets/Scenes/Level17_NuclearFamily.unity

Father, Mother, Son, Daughter and Dog; two passengers maximum, including the dog. Only parents row. The dog needs Father whenever Mother or either child shares its bank or boat. The dog may wait alone. Boarding is reversible until GO; unsafe crossings fail and can be undone.

## Verified user route: seven crossings

1. Mother + Son right.
2. Mother left.
3. Mother + Daughter right.
4. Mother left.
5. Father + Mother right (dog waits alone on the left).
6. Father left.
7. Father + Dog right.

In steps 1 and 3, Mother also arrives on the right before returning on the next step. The proposed movements are valid; the original position table omitted her on arrival.

## Reuse

Shared family prefabs, environment, rowboat, sessions, hints, undo, records and landscape enforcement. FamilyDog is a reusable prefab with tan fur, floppy ears and a blue collar, using FerryAnimal for walking, head and tail animation. SupervisionRule now optionally checks boat occupants and supplies level-specific failure text. Existing supervision puzzles keep their previous behavior.

## Verification

Play-mode menus: River Crossing/Polish/Verify Nuclear Family and River Crossing/Levels/Verify Nuclear Family Navigation. Checks all reachable boat/bank combinations independently, rowers, dog-alone exemption, two-seat limit, dog-first boarding, user route, minimum hints, click targets, pause, oar alignment, undo, records and challenge. Player preferences are restored. Physical Android testing has not been performed.
