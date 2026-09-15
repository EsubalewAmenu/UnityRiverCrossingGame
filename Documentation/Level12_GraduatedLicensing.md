# Level 12: Graduated Licensing

Scene: Assets/Scenes/Level12_GraduatedLicensing.unity

Four family members, two seats. Father and Mother can row; Son and Daughter cannot. Children must cross with a parent. Loading is reversible: a child may board first, but GO requires a parent. No restrictions apply to family members waiting ashore.

Uses the existing shared environment, rowboat, Husband/Wife/Son/Girl prefabs, population controller, non-rower rules, animations, hints, undo, completion records and landscape support. No new runtime gameplay code was needed. Rules display automatically on entry. Animal Kingdom links to this level, and the gallery includes its thumbnail.

## Five-crossing solution

1. Father + Son right.
2. Father left.
3. Father + Daughter right.
4. Father left.
5. Father + Mother right.

## Verification

Play-mode menus: River Crossing/Polish/Verify Graduated Licensing and River Crossing/Levels/Verify Graduated Licensing Navigation.

Checks empty and child-only rejection, both parents rowing with either child, child-first staging and parent seating, capacity, click targets, optimal hints, pause, oar alignment on outward/return trips, undo, records and challenge. Navigation checks the previous level, Home, thumbnail and automatic rules. Tests restore completion preferences. No unfinished puzzle saves. Physical Android testing was not performed.
