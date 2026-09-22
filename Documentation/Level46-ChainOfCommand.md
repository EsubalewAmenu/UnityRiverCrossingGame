# Level 46: The Chain of Command

General, Colonel, Sergeant, Private and Command Radio start left. Boat holds two people/items; all soldiers can row, radio cannot. On either bank, two or more soldiers require the General or radio on that bank. A lone soldier is safe. Aboard occupants no longer supervise the departure bank. The restriction concerns banks, not the boat crew. Everyone and the radio must finish right.

Seven-trip optimum: General + Colonel right; General left; General + Sergeant right; Colonel left; Colonel + Private right; Colonel left; Colonel + Radio right.

Uses the shared population controller, two-seat boat, environment, animated people, hints, undo, ads and scoring. Adds opt-in CommandSupervisionRule and a reusable CommandRadio prefab. Level 45 links to Level46_ChainOfCommand, with catalog/build/thumbnail integration. Seven crossings earn three stars.

Verification: River Crossing/Levels/Verify Chain of Command Models, then ChainOfCommandVerification.Runtime() in Play mode. Reports and previews under work/command-verification. Tests restore saved progress and ad simulation settings. No Android build or store publication included.
