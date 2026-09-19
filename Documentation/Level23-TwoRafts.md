# Level 23: The Two Rafts

Four people (A-D); everyone can row. Two wooden rafts are tied together and always move together. Each has one passenger seat. One person can tow the empty second raft on either an outward or return trip. Empty transport cannot move. There are no bank safety restrictions.

Reuses PopulationCrossingSession, PopulationCrossingController, CrossingBoat, character animation rigs, shared environment, ads, credits, hints, and scoring. The LinkedRafts prefab contains two separate platforms and seats beneath one moving/bobbing visual root, with visible connecting ropes. The first occupied seat controls the oars. Boarding waits for GO.

Unlocks after Level 22. Minimum five crossings (three outward, two returns); five earns three stars, up to seven earns two, and longer solutions earn one. No trip limit. This is a shorter puzzle than Level 22 under the requested rules.

Verified route: A+B right, A left, A+C right, A left, A+D right.

## Verification

Unity Play mode menu: River Crossing > Levels > Verify Two Rafts.

Passed empty transport rejection, capacity two, everyone rows, staging without sailing, solo crossing, bank availability, undo/reset, separate passenger seats, linked raft motion, shortest-path hints, five-trip live controller victory, and landscape UI layout checks. Rules and completion retain banner space. Screenshot review confirmed two visible rafts and three-star completion.

Results/screenshots: work/two-rafts-verification/. Test preserves completion and best-score preferences. Not yet tested on a physical phone or published to Google Play.
