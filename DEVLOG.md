# Lane Hopper — Dev Log

Small Android prototype to practise integrating an ad SDK (Unity LevelPlay) and analytics (Firebase) into a Unity game.
Unity 6.3 LTS, C#, Input System, built and tested on a real Android phone.
Times are local (UTC+7). Gameplay code (steps up to level complete): written by me, reviewed by an AI assistant.
Ads and analytics code: drafted with AI assistance; I integrated it, reviewed it, tested it on a device and fixed the bugs listed below.

## Decisions

| Decision | Why |
|---|---|
| Simple 3-lane dodge game, one tap left/right | Gameplay is only the base; the goal is the SDK work |
| Unity LevelPlay instead of the old Unity Ads SDK | Unity now recommends LevelPlay (it still serves Unity Ads inside) |
| Rewarded "Continue" after losing, once per level | Player chooses to watch at the moment they most want to keep going |
| Rewarded "x2 coins" at level complete | Gives a real reason to watch, tied to coins |
| Interstitial only after every 3rd completed level | Do not annoy new players |
| No banner | Covers gameplay on a small portrait screen |
| Read input with `Pointer.current` | Same code works with mouse in the Editor and touch on the phone |
| Config in ScriptableObject, player progress in PlayerPrefs | SO changes are not saved at runtime in a build |
| Scope cut (2026-12-06): dropped 5 levels and magnet upgrade | Keep the prototype to 1–2 days and get to the SDK work |

## Log

### 2026-12-04
- **19:27** Chose the idea and plan. Installed Android Build Support (OpenJDK, SDK, NDK) in Unity Hub.
- **19:35–20:02** Created Universal 2D project, switched to Android, set package name `com.hoangkhang.lanehopper`, portrait. Created GitHub repo with Unity `.gitignore` (no `Library/`).

### 2026-12-05
- **22:30–22:38** First Build And Run on my old Android phone (USB-C).
  - Problem: could not find "USB debugging". Cause: Developer options were not enabled yet, so the setting was hidden. Fix: tap Build number 7 times, then enable USB debugging.
  - Set Target Architectures to ARMv7 + ARM64 for the old phone.
- **22:40–23:00** `PlayerLaneMover`: 3 lanes, tap left/right half of the screen, smooth move with `MoveTowards` + `Time.deltaTime`.
  - Problem: clicks did nothing in the Editor. Cause: I used `Touchscreen.current`, which is null on a PC. Fix: `Pointer.current` (mouse + touch).
  - Note: target lane is recalculated every frame, so the player can change direction mid-move (intended, feels responsive).
- **23:10–23:28** Obstacle falling + trigger collision (`OnTriggerEnter2D`, `CompareTag`, kinematic Rigidbody2D on the player).
- **23:30–23:38** `ObstacleSpawner`: timer + random lane + `Instantiate`.
- **23:40–23:57** Moved lane width into `GameConfigSO` with `GetLaneX(lane)`.
  - Bug from the refactor: I kept the old `(lane - 1) *` in front of `GetLaneX`, so the formula was applied twice. Left lane (0) became `(-1) * (-1.5) = +1.5`, so it moved to the right. Fixed in the player, then the same bug in the spawner.

### 2026-12-06
- **14:00–14:33** Game Over panel + Restart (`SceneManager.LoadScene`).
  - `Time.timeScale` is not reset by loading a scene, so `Start()` sets it back to 1.
  - Bug: tapping the RESTART button on the right half also moved the player one lane. Cause: `Pointer.current` reads raw input and does not know about UI. Fix: `IsGameOver` check at the top of `HandleInput`.
- **14:35–15:30** Coins: renamed `Obstacle` → `FallingMover` (reused by coins), coin chance in spawner, coin counter UI, total coins saved in PlayerPrefs at the end of a run.
  - Bug: no coins appeared. Cause: the Coin Prefab field was empty, and `_coinPrefab != null &&` silently skipped coins with no error. Fix: assign the prefab and log warnings in `Start()` for missing references.
- **15:32** Scope cut: skip 5 levels and upgrade, go to LevelPlay after a simple level complete.
- **18:20–19:13** Environment issue: Console showed `UnityConnectWebRequestException: Token Exchange failed`. I signed out of the Editor to fix it, and Unity then removed my Personal license and asked to close the project. Fix: Unity Hub → Settings → Licenses → Add → free Personal license, then reopen. Lesson: fix sign-in from Unity Hub, not by signing out in the Editor.
- **19:15** Level complete after 30 seconds, Level Complete panel with NEXT.

- **22:15–22:35** LevelPlay dashboard: Android app "Not live yet", COPPA = not directed to children (directed apps only get non-personalised ads, much lower revenue). Ad units `rewarded_continue` (reward Continue x1) and `interstitial_level`.
- **22:40** Installed Ads Mediation (`com.unity.services.levelplay`) 9.7.1 from Unity Registry; it also installs External Dependency Manager (EDM). Chose "Always Resolve".
- **22:44–22:50** `AdsManager`: subscribe to `OnInitSuccess`/`OnInitFailed` before `LevelPlay.Init`; unsubscribe in `OnDestroy` (static events outlive the object).
  - Bug: `Init` ran again on every Restart because the scene reload creates a new `AdsManager`. Fix: static `s_initStarted` / `s_isInitialized` (two flags so a Restart during a slow init does not init twice; reset on failure to allow retry).
- **22:58–23:30** Rewarded Continue + rewarded x2 coins + interstitial every 3rd completed level (skipped if the player just watched x2). Reward is granted in `OnAdRewarded`, not `OnAdClosed`. Buttons only appear when `IsAdReady()`. Ad objects destroyed in `OnDestroy`.
  - Bug: after a revive, coins were added to the saved total twice (5 + 8 instead of 8). Fix: save only the unsaved difference (`_savedCoins`).
  - Bug risk: double tap on CONTINUE. Fix: hide the button before showing the ad.
- Analytics kept behind one `AnalyticsManager` class, so swapping the backend does not touch `GameManager`.

### 2026-12-07
- **14:05–14:18** Firebase Analytics 14.2.0.
  - Problem: installing Firebase `.tgz` packages failed ("Unable to add packages"). Cause: LevelPlay already installed Unity's External Dependency Manager 2.1.1, while the Firebase tarball depends on Google's `com.google.external-dependency-manager`, which is not on the Unity Registry. Fix: import `FirebaseAnalytics.unitypackage` and untick its bundled `ExternalDependencyManager` folder so only one EDM exists.
  - `google-services.json` in `Assets/`. `FirebaseApp.CheckAndFixDependenciesAsync()` in `Awake`, events sent only when ready.
  - DebugView: `adb shell setprop debug.firebase.analytics.app com.hoangkhang.lanehopper` makes the phone send events immediately instead of batching.
- **14:20–16:30** Build And Run on Android 13 phone. Firebase DebugView received all events: `level_start`, `level_fail`, `level_complete`, `ad_rewarded_watched`, `ad_interstitial_shown` (plus automatic `screen_view`, `session_start`, `user_engagement`).
  - Problem: the phone showed **live ads**, not test ads, including a real-money gambling ad. Cause: a "Not live yet" app is not automatically in test mode, and my phone was not registered as a test device. Risks: clicking your own live ads counts as invalid traffic and can get the account banned; gambling ads are not acceptable for a casual game. Fix: register the phone's advertising ID as a test device (and force test mode for Unity Ads), never click live ads on my own app, and block sensitive ad categories before any real release.
- **2026-12-08 15:27–16:14** Fixed test ads. The phone had its Advertising ID deleted (Android 12+ privacy option), so I generated a new one first. Registered it as a test device in Unity Monetization → Settings → Test device and in LevelPlay → Setup → Test devices with network "ironSource Bidding" (the live ads came from ironSource Ads, the only network enabled). After restarting the app, the phone shows "ironSource Demo" test ads (video in README).

## Events

| Event | Parameters | Why |
|---|---|---|
| `level_start` | `level` | Funnel start |
| `level_fail` | `level`, `seconds`, `coins` | Where players die, to tune difficulty |
| `level_complete` | `level`, `coins` | Completion rate per level |
| `ad_rewarded_watched` | `placement` (`continue` / `double_coins`) | Which rewarded placement players value |
| `ad_interstitial_shown` | `level` | Interstitial frequency vs. retention |
