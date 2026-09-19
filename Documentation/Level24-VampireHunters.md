# Level 24: Vampire Hunters

Three Hunters (H1-H3), three Vampires (MV, V1, V2), and a sealed relic chest. Capacity two seats; the relic occupies one. All Hunters and only MV among Vampires can row. Hunters cannot be outnumbered on either bank containing Hunters. Vampire-only banks are safe. The relic counts as neither faction and can remain safely on either bank, but can cross only with a Hunter.

This adds a cargo scheduling constraint to the original six-character puzzle. The verified minimum increases from 13 to 15 crossings. No timer. Shared scoring awards three stars at 15, two through 17, one for longer solutions. Unlocks after Level 23.

## Implementation

Uses the existing environment, boat, controller, character animation rigs, ads, shared credits, undo, and progression. Added a neutral Cargo role at the end of the serialized enum and reusable CargoEscortRule definitions. Both session validation and BFS hints enforce the same escort rule. All six people and the chest must arrive to complete the level.

Hunters wear olive leather with brass insignia. Vampires have pale faces and capes; the Master wears crimson and a medallion. The chest is a selectable cargo prefab with gold bindings.

## Verification

Unity Play mode menu: River Crossing > Levels > Verify Vampire Hunters.

Passed minimum 15; cargo neutrality; empty/capacity checks; ordinary Vampires cannot row; Master-plus-relic rejected; Hunter escorts cargo loaded first; unsafe bank failure; undo/reset; live hint-guided completion in 15; and minimum-score regression for Levels 21, 22, and 23. Inspected header, rules, and three-star completion screenshots at 1560x720, with banner space retained.

Verified route (alternating right/left): H1+V1, H1, MV+V2, MV, H1+H2, H1+V1, H1+MV, H1+V2, H1+H3, MV, MV+V1, H1, H1+Relic, H1, H1+V2.

Results/screenshots: work/vampire-hunters-verification/. Not yet tested on a physical phone or published to Google Play.
