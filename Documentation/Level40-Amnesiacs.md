# Level 40: The Amnesiacs

Four people A-D; one randomly selected hidden boatman per attempt.
Exactly two travel right; exactly one returns left. Only crews containing
the boatman cross successfully. Other crews drift back, leaving all banks
unchanged and adding a mistake. Two mistakes are allowed; the third fails.

Success intersects the candidate set with the crew. Failure eliminates that
crew from the candidates. The HUD shows the remaining candidates and error
count; hints explain the latest clue and suggest a test without reading the
hidden identity. Undo restores successful crossings but never knowledge or
mistakes. Restart resets the mystery; random selection may pick the same
person again. The third-error failure requires a restart.

Test A+B. If they drift, test C+D. After a successful pair crosses, test one
member returning alone. A failed return identifies the other member. This
guarantees discovery within two mistakes. Then ferry remaining people with
the boatman. Five successful crossings earns three stars; failed tests are
tracked separately as mistakes, not successful crossings.

Scene: `Assets/Scenes/Level40_Amnesiacs.unity`.
Create menu: `River Crossing/Levels/Create Amnesiacs`.
Play-mode verification: `River Crossing/Levels/Verify Amnesiacs`.
Results/captures: `work/amnesiacs-verification`.

Reuses the population session, controller, environment, boat, character
rigs, HUD, ads, progression and records. AmnesiacState owns the private
identity and public deduction state. Tests cover every identity, guaranteed
discovery, invalid crews, drifting, preserved knowledge, third failure,
restart, live hint-driven completion and previous-level scoring.
