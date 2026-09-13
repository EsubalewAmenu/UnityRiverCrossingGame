# River Crossing — landing page

## Open and run

Open `Assets/Scenes/LandingPage.unity` in Unity 6000.3.23f1 and press Play. The scene is first in Build Settings. The original SampleScene remains available.

The editor also provides **River Crossing > Open Landing Page**. The create command is a one-time setup helper and will not overwrite an existing landing scene.

## Included

- Original low-poly river landscape inspired by the supplied `landing.mp4`, with the wolf, goat and cabbages on the bank.
- Bold title, animated glints, gentle title movement and green Play button.
- Settings, how-to-play, level preview and boat-skin preview panels.
- Original looping music, soft river ambience, button chimes and mute control.
- Saved music/effects volumes, reduced motion, mute state and boat selection using `RiverCrossing.Menu.*` PlayerPrefs keys.
- Pointer/touch-compatible Unity UI Toolkit controls, keyboard navigation, dialog focus containment, Escape/Android Back dismissal, safe-area layout and landscape/portrait styles.

**Scope:** Play opens the level selector. Level 1 now launches the playable introductory crossing; levels 2–12 remain disabled previews. Boat looks are free choices, with no currency, purchases, rewards or ads implemented. The selected hull colour is used by the Level 1 rowboat. The menu landscape remains an illustration with animated UI accents; the level has its own interactive 3D scene. See `Documentation/Level01.md`.

## Where to change things

| File | Purpose |
| --- | --- |
| `Assets/RiverCrossing/Runtime/LandingPage.cs` | Menu composition, navigation, preferences and audio |
| `Assets/RiverCrossing/Runtime/MenuIcon.cs` | Resolution-independent vector icons and boat previews |
| `Assets/RiverCrossing/Resources/LandingPage.uss` | Colours, spacing, typography and responsive layout |
| `Assets/RiverCrossing/Resources/LandingPanelSettings.asset` | 1280×720 reference sizing and runtime theme |
| `Assets/RiverCrossing/Resources/RiverLandscape.png` | Replaceable backdrop |
| `Assets/RiverCrossing/Audio/` | Original theme and ambience WAVs |

The UI is constructed at runtime. Select the **Landing Page** scene object to assign music, ambience or the future level scene. Use Unity's runtime UI Toolkit debugger to inspect controls while playing.

## Connecting levels

Level 1 is already connected as `Level01_FirstCrossing`. For a future replacement scene:

1. Create and save the scene.
2. Add it to Build Settings / the active Build Profile scene list.
3. Set **First Level Scene** on the Landing Page component to the scene name or path.
4. Play → Level 1 will then load that scene asynchronously. Empty or unavailable scene references retain the preview message.

Level 1 saves completion and offers Replay. Future puzzle rules and level unlocking will be added with later levels.

## Verification

In Play mode, run **River Crossing > Verify Landing Page (Play Mode)**. It submits navigation events to actual runtime buttons, checks first-level configuration, locked levels and preference persistence, and renders the UI at 1280×720, 1920×1080, 1080×1920 and 2560×1080. It checks that level tiles remain inside their dialog and important controls remain inside the viewport. Captures and the result are written to `work/verification/` (ignored by Git).

Visual review is still required; geometry and navigation checks do not judge artwork. Device touch input and a packaged player build have not been tested. Desktop UI capture was unavailable on this Windows installation; validation used Unity's own render textures and runtime UI events.

## Artwork and font provenance

The background was generated with the built-in image-generation tool, then copied into `Assets/RiverCrossing/Resources/RiverLandscape.png`. No video frame is shipped as the menu. The prototype was used as visual reference only.

Final generation prompt:

> Use case: stylized-concept. Create a polished game background illustration, 16:9 landscape 1920x1080 or similar. Cheerful low-poly 3D river crossing puzzle game. Broad sparkling turquoise river winds from distant center-left horizon toward bottom center and bottom right, vibrant grassy banks, faceted green deciduous trees and conifers at both sides, gentle polygon mountains behind, blue sky and soft white clouds. At lower left grassy bank a small charming white goat, charcoal gray wolf and two green cabbages, separated and peaceful. Reeds, river stones and a few pink water lilies. Sunny soft ambient lighting, clean colorful premium mobile game aesthetic. Keep center upper third relatively uncluttered to overlay a title and lower center open river to overlay a play button. Landscape fills canvas, no text, no logo, no UI, no buttons, no borders. Reference intent: bright friendly low poly river landscape for a Unity game landing menu.

Roboto Black is included with its Apache 2.0 license and notice in `Assets/RiverCrossing/Fonts/`. Other text uses Unity's runtime theme font. The menu icons are drawn directly in code. The music, ambience and click chime were synthesized for this project.
