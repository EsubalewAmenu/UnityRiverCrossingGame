# Store artwork and gameplay captures

Prepared 2026-09-19 for version 1.1.0 closed testing.

`FeatureGraphic.png` is the submitted 1024×500 PNG. `FeatureGraphic-source.png` preserves the original generated artwork. The existing River Crossing icon was used as the visual reference. Tool: built-in imagegen; final formatting resized the output to Google's required dimensions. The icon and feature graphic were labeled as AI-created in Play Console.

Generation prompt:

> Create a Google Play feature graphic for River Crossing matching the provided existing app icon (reference for brand/characters only, not a screenshot). Wide landscape 1024 by 500 pixels exactly. Friendly illustrated 3D farmer with straw hat rowing a wooden boat with a sheep on a vivid blue river, lush green banks. Compose the farmer and sheep on the right half. On left half large beautifully legible title text exactly 'RIVER CROSSING' in cream and warm yellow with subtle dark teal shadow. No other text, ratings, awards, claims, download buttons, store logos or UI. Keep all text and faces comfortably inside edges. This is promotional artwork, retain existing icon character identity and bright palette. Deliver PNG exactly 1024x500.

`Gameplay-1.png` through `Gameplay-4.png` are unedited 1920×1080 Unity gameplay captures of The Original, Bridge and Torch, Two Rafts, and Vampire Hunters. Three phone screenshots were present in the saved Play listing at final review. These gameplay captures were not labeled AI-created.

Capture command in Unity Play mode: **River Crossing / Release / Capture Store Screenshots**. The editor utility saves screenshots without making crossings or changing level progress.

## iOS screenshots — November 13, 2026

`iOS/iPhone-1.png` through `iPhone-3.png` are 2622×1206 landscape gameplay renders for Apple's iPhone with Dynamic Island (medium display) slot. `iOS/iPad-1.png` through `iPad-3.png` are 2752×2064 renders for the 13-inch iPad slot. Both sets show The Original, Bridge and Torch, and Vampire Hunters, in that order.

These are unedited captures of the game's actual camera and UI Toolkit HUD, rendered at each target aspect ratio using the existing `LevelRenderCapture` utility. All six images were visually inspected. No puzzle moves or progress changes were made. They are gameplay captures, not generated promotional artwork or physical-device screenshots.

To reproduce, invoke `RiverCrossing.Editor.Levels.IOSStoreScreenshotCapture.Batch` with Unity's normal graphics editor and `-executeMethod`; do not use `-batchmode` or `-nographics`. The helper opens Game view, enters Play Mode, captures both sets, and exits Unity. `iOS/capture-result.txt` records the capture result.
