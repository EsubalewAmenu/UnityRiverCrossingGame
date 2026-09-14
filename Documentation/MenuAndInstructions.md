# Menu and opening instructions

The landing page no longer includes How to Play. Its level chooser is a horizontal gallery with level numbers, titles, actual scene thumbnails, replay status, and non-playable Coming Soon cards. It supports touch scrolling, mouse wheel, a scrollbar, keyboard focus, and previous/next arrows. It currently includes 50 slots and expands for higher catalog numbers.

Thumbnails live in Resources/LevelThumbnails/LevelN.png. Rebuild them from the current scenes with River Crossing / Presentation / Build Level Thumbnails outside Play mode. Future catalog entries use their scene name and title; until a thumbnail exists, a boat illustration is shown.

Opening a level displays its rules or introduction automatically. The game pauses while the player reads. Start Crossing closes the panel and resumes play. The opening panel includes the objective, capacity, puzzle rules, and boarding/GO instruction. Rules, Help, and Undo use vector icons with tooltips; pause retains its existing symbol. Restart within a level does not force players to reread the opening panel.

Suggested next improvements, based on the current game:

1. Make selections clearer: highlight selected passengers, mark occupied boat seats, and give a gentle response when the boat is full or a passenger is on the opposite bank.
2. Make Help useful during a puzzle: offer a small situational hint first, then an optional next-move hint. Current Help explains controls but does not help a stuck player plan.
3. Add replay goals: save a personal best crossing count and offer a minimum-move challenge after the first completion. Keep the first playthrough free of score pressure.
4. Add more physical feedback: footsteps while boarding, oar splashes, a subtle wake, and distinct arrival/completion sounds.
5. Improve phone readability: review passenger tap areas and badge sizes on real landscape devices, and keep foliage clear of characters on both banks.
6. Add session resume before expanding toward 50 levels: currently completion is saved, but an unfinished puzzle is not restored after leaving it.

These are recommendations; only the requested menu, gallery, opening instructions, and icon changes are implemented in this update.
