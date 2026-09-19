# Level 28: The Island Stop

Five people A–E travel from Bank A through a central island to Bank B. All can row. The boat carries one or two people and only moves between adjacent stops. At the island, the player selects Bank A or Bank B before GO. Each one-way leg counts as one crossing; there is no timer or interpersonal restriction.

The minimum is 14 crossings: shuttle pairs from A to the island, returning one rower between loads (7 legs), then repeat from the island to B (7 legs). Three stars at 14, two through 16, one for longer routes.

IslandSession tracks three locations, destination, crew and undo snapshots. Its breadth-first search produces both passengers and destination for hints. IslandController reuses the common lifecycle, boat, animated people, HUD, audio, ads, progression and scoring. The shared environment gains a central island and dock in this scene. Level 27 links to Level 28; the gallery includes a thumbnail.

Verification: River Crossing / Levels / Verify Island Stop in Unity Play mode. Artifacts: work/island-stop-verification/. Not yet tested on a physical phone or uploaded to Google Play.
