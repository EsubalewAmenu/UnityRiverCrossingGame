# AdMob integration

Google Mobile Ads Unity 11.5.0 is pinned through the official documented OpenUPM installation route. Google UMP is included. No purchases or payment SDK are used.

## Placements

- Adaptive top banner during gameplay, hidden on landing and during fullscreen ads, retained on rules/help/pause and result screens. An opaque full-width strip covers the safe-area gaps beside the native banner. The camera always clears the full framebuffer and adjusts its projection to fit gameplay below the strip; the HUD reserves its height and world pointer input ignores it.
- Interstitial after every completion except Level 0. The result is visible for 0.9 seconds before presentation, with navigation temporarily disabled. No 120-second or every-other-level limit. Skip if a rewarded ad closed in the last 30 seconds to avoid consecutive fullscreen ads. If unavailable, continue immediately; do not show a delayed ad later.
- Hints and undos share one persistent credit balance. Watch one rewarded ad for 3 credits. A new suggested crossing or a successful undo costs 1 credit. Reopening the same hint is free until the crossing changes or the attempt resets. The hint dialog shows the suggestion and only OK.
- No free allowance. Both rewarded placements grant the same 3-credit reward, automatically using one for the requested hint or undo. Unused credits persist across scenes, restarts and app sessions. Existing undo balances become shared credits without loss. Toolbar and failure recovery use the same wallet. Restart and rules remain free.
- Rewards are granted only by the SDK reward callback, never by ad close. Duplicate grants are guarded. Closing early or failing to load gives no reward and changes no puzzle state.

## Configuration

Assets/RiverCrossing/Resources/AdSettings.asset now has useTestAds=false. Android test IDs:

- App: ca-app-pub-3940256099942544~3347511713
- Adaptive banner: ca-app-pub-3940256099942544/9214589741
- Interstitial: ca-app-pub-3940256099942544/1033173712
- Hint and undo rewarded placements: ca-app-pub-3940256099942544/5224354917

SDK app IDs are in Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset. The Android App ID is now the supplied production App ID; useTestAds is now disabled and the supplied production units are selected. Editor uses an explicitly labeled interactive simulation; Android requests native Google test ads.

## Consent and lifecycle

UMP updates consent each launch and displays required forms before ad initialization. Ads require CanRequestAds(). Settings contains an Ad Privacy Options entry when UMP requires it. The intended audience is confirmed as ages 13 and above, and child-directed treatment is disabled. This audience declaration does not determine each user's regional age-of-consent status. The test configuration requests G-rated creative content but is not a substitute for configuring child/mixed audiences and the Play Console target-audience declaration.

SDK callbacks are queued onto Unity's main thread. Fullscreen ads suspend game updates and audio. Ads are preloaded, consumed once, expired after 55 minutes, and retried after load failure with a 60-second delay. The service survives scene changes. Undo credits live separately from puzzle completion/best-score preferences at RiverCrossing.Ads.UndoCredits.

## Test and build

- River Crossing / Ads / Create Test Settings
- River Crossing / Ads / Verify Monetization (Play mode)
- River Crossing / Ads / Build Android Test APK (stopped)

The Editor test covers unavailable/cancelled ads, hint gating and reuse, no free undo, three credits, spending, duplicate close, persistence, paid failure recovery, intro exclusion, interstitial eligibility, reward spacing and no-fill continuation. It restores the original undo balance.

Before release, test a physical Android device: test banner placement in landscape/safe areas; both rewarded buttons; early dismissal; app background/foreground; no internet/no fill; native interstitial close; audio resume; UMP debug regions and privacy choices. Editor simulation cannot verify native ad delivery.

## Production configuration

Supplied Android App ID: ca-app-pub-8011674951494696~5350914423. Production units are stored in AdSettings.asset: banner /5079451689, completion interstitial /7266631325, rewarded hint /4536526207, rewarded undo /3223444532 (all under ca-app-pub-8011674951494696). Audience confirmed as ages 13 and above. Production ad units are enabled at the user’s request. Editor ads remain simulated. Use test mode or registered test devices for ad interaction testing. The public privacy-policy URL and applicable UMP messages in AdMob still need to be configured before launch. Previously built APKs do not contain these updated settings.

Official references:
- https://developers.google.com/admob/unity/quick-start
- https://developers.google.com/admob/unity/privacy
- https://developers.google.com/admob/unity/rewarded
- https://developers.google.com/admob/unity/interstitial
- https://developers.google.com/admob/unity/banner
