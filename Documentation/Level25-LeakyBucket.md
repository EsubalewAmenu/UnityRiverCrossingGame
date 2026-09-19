# Level 25: The Leaky Bucket

You row three potions (A, B, C) across in the shared boat. You occupy the rowing seat; up to two potions fit beside you. All three must arrive with at least 2 full containers of total remaining power.

Before every trip, choose an aboard potion with the drain selector. It loses half its current power on departure, including return crossings. The choice is locked while travelling. Loading, unloading and planning cost no power. A return trip must include a potion because every trip needs an aboard drain target.

The shortest solution takes three crossings: A+B across, A back, A+C across, draining A each time. A ends at 12.5%, with B and C at 100%: total 2.125. Other equivalent routes work. Three stars require three crossings.

Power below 2 fails immediately after arrival; at exactly 2, play remains possible but hints can identify a position with no winning continuation. Undo restores power and bank positions; restart restores all potions. Hints search bank positions and individual remaining power without mutating the session.

Reuses the environment, animated rower, boat, crossing controller, HUD, rules, progression, ads and shared hint/undo credits. Adds optional PotionRule/PotionCargo state and potion-specific planning, isolated from existing levels. Level 24 links to this level, and the gallery unlocks it after Level 24.

Unity Play-mode verification: **River Crossing / Levels / Verify Leaky Bucket**. Results and visual captures: `work/leaky-bucket-verification/`. Checks include capacity, drain selection, transit lock, return depletion, free planning, undo/reset, threshold failure, dead-end hints, prior-level solver regression and a live hint-guided 2.125-power victory.

This level has not been built for a physical phone or uploaded to Google Play.
