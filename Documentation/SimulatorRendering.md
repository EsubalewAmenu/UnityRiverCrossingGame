# Simulator speckle fix

The editor runs Intel Iris Xe / Direct3D11 with Android selected and Mobile_RPAsset. White speckles appeared on URP Lit scenery, including flat grass, rocks and distant mountains.

Enabled Soft Shadows in Assets/Settings/Mobile_RPAsset.asset (`m_SoftShadowsSupported: 1`). Original Lit materials and HDR remain unchanged. This applies to every scene using the mobile pipeline, including future levels.

Unity issue UUM-121981 documents the same hardware / renderer combination and this workaround:
https://issuetracker.unity.com/issues/6091/flickering-bright-white-dots-in-the-scene-when-the-android-platform-is-selected-and-dx11-graphics-api-is-used-with-irisr-xe-graphics-gpu

Verified by restarting Play mode with the Android target still selected, waiting for rendering and inspecting camera/UI captures. The white speckles disappeared; shadows render softly. Animal Kingdom gameplay verification passed after the change. Level thumbnails were regenerated. Physical Android device performance has not been measured; soft shadows add some GPU work compared with hard shadows.
