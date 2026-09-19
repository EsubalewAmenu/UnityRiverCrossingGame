# Internal and closed testing

## Current release — 2026-09-19

- Version: **1.1.0 (version code 2)**, Levels 0–24.
- Internal: published and verified **Available to internal testers**.
- Closed Alpha: submitted; Play shows **Changes in review**, with automated quick checks still running at submission. Closed availability depends on approval.
- Both tracks use the existing **hermaapps** email list (4 members).
- Ads: configured production AdMob units, not test units.
- Bundle: `work/release/RiverCrossing-1.1.0-internal.aab`.
- SHA-256: `0D91C7E5F5E75740D27402E17890AD89DF95DF173E7256D4AA1CB6089F481708`.
- Signed non-development arm64 build; minimum API 25, target API 36; landscape orientation.
- Build completed with zero errors. Native debug symbols uploaded. Java minification is disabled, so no R8 mapping file is produced.
- Internal opt-in: https://play.google.com/apps/internaltest/4701440052121941472
- Closed opt-in (after approval): https://play.google.com/apps/testing/com.herma.rivercrossinggame

The English store listing, Puzzle category, icon, feature graphic and gameplay screenshots were supplied for closed review. Existing app-content declarations and country selection were retained. Production was not released.

The release builder now respects the version configured in Player Settings and derives the bundle filename from it. Increment Android version code for each future upload.

## Historical first internal test

- App: River Crossing
- Package: com.herma.rivercrossinggame
- Version: 1.0.0 (version code 1)
- Audience: ages 13 and above
- Ads: Google test units enabled for internal testing
- Build: River Crossing / Release / Build Internal Test AAB
- Output: work/release/RiverCrossing-1.0.0-internal.aab
- Build status: work/release/build.txt

The shared reward wallet grants 3 credits for either rewarded placement. Each new hint or successful undo costs 1 credit; reopening the same hint is free. Previously earned undo credits retain their value.

The generated app icon is in Assets/RiverCrossing/Art/Branding/RiverCrossingIcon.png. The Play-sized export is work/release/play-icon-512.png. Generation details are in Branding.md.

## Signing

The upload keystore and its password file are stored in .local-tools/signing, excluded from Git. Back up that directory securely outside the repository before distributing further builds. The release builder reads these local files; it does not store the password in project settings or source code. This is the upload key; Google Play manages the separate app-signing key when Play App Signing is enabled.

## Phone verification

Check the banner side gaps on the affected phone in both landscape directions, app background/resume, readable and tappable controls, shared hint/undo balance, early ad close, and completion flow. The Editor suite verifies shared-wallet behavior and full-frame camera rendering, but cannot reproduce a physical Android GPU's presentation behavior.

Internal testing does not complete the public launch requirements. The public store listing, privacy policy, regional audience/consent configuration and remaining Play Console declarations must be completed before production launch.

Bundle verification: SHA-256 C5098209E590BAC8760EACEF78302FB369CACCA0BEF7D694927F2506AB0B1973. Signed non-development AAB, API 36 target, arm64, Google test ads. Native symbols uploaded to Play Console. Java minification is disabled, so there is no R8 mapping file.

Published to the active internal testing track on 2026-09-19. Play Console status: Available to internal testers. Opt-in link: https://play.google.com/apps/internaltest/4701440052121941472. The public store listing remains unfinished; Play currently shows a temporary unreviewed package name.
