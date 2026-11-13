# iOS and TestFlight release

Apple app: **River Crossing** — App Store Connect ID `6834216275`.
Bundle ID: `com.herma.rivercrossinggame`. Team: `827LZW9HU5` (DATA S TRADING PLC).
Initial iOS version: `1.3.0`, build `1`.

The requested release order is TestFlight first, then a separate App Store distribution submission. The owner will add TestFlight testers. Do not submit a public release as part of the TestFlight upload.

## Verified status — November 13, 2026

- Version `1.3.0`, build `1`, uploaded successfully and processed by Apple.
- Export-compliance declaration completed in App Store Connect.
- The existing `internal group` contains the build with status **Testing**, six testers, and a 90-day build lifetime. Tester membership was managed by the owner.
- TestFlight description, feedback address, review contact details, and the existing privacy-policy URL are saved.
- Device and simulator compilation succeeded. The signed archive is retained in `work/ios-release/RiverCrossing.xcarchive`; native build caches were cleared to recover storage.
- Public App Store distribution has not been submitted. Physical-device gameplay and advertising verification remain part of beta testing.

[Open the internal TestFlight group](https://appstoreconnect.apple.com/teams/b5d3725b-ebb6-499f-92ab-f40caa37997b/apps/6834216275/testflight/groups/a748cedc-0611-461a-af49-4a2642c2576d/builds).

## Building

Use Unity `6000.3.26f1` with iOS Build Support and Xcode `26.3` or compatible installed versions. CocoaPods is required for Google Mobile Ads and UMP.

1. Run **River Crossing / Release / Build iOS App Store Project**, or invoke `RiverCrossing.Editor.Levels.IOSRelease.Build` in Unity batch mode with `-buildTarget iOS`.
2. Open `work/ios-release/Xcode/Unity-iPhone.xcworkspace` in Xcode. Use the `Unity-iPhone` scheme, Release configuration, and a generic iOS device destination to archive.
3. Distribute the archive to App Store Connect. After Apple processes it, complete any export-compliance questions in TestFlight.
4. Assign the build to the existing internal group. Tester invitations are managed by the owner.

The export configures the bundle ID, Apple team, automatic signing, IL2CPP, iOS 15 minimum, and app icons. It preserves the configured iOS build number, defaulting to `1` for an unconfigured project. Increment the iOS build number before subsequent uploads.

The postprocessor uses CocoaPods' CDN instead of cloning its complete Specs repository. It also adds Apple's tracking-permission description and framework, and delays Google app measurement initialization until the consent flow initializes ads.

## Privacy and ads

Use the existing policy at <https://datascienceplc.com/privacy-policy>, including the link in the game's Settings dialog. No new privacy page is to be published.

iOS has separate AdMob app and ad-unit IDs in `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset` and `Assets/RiverCrossing/Resources/AdSettings.asset`. Android IDs are retained. The owner is handling AdMob account and consent-message configuration.

The iOS ad service now runs the consent/initialization/retry lifecycle and requests Apple's tracking permission before SDK initialization. The game remains usable when tracking permission is declined. Actual ad delivery, consent behavior in relevant regions, touch interaction, safe-area layout, progression, and stability should be checked on physical iOS devices through TestFlight.

Generated Xcode projects, archives, and build caches are under ignored `work/` directories. Keep several gigabytes free during native compilation and archive export.
