# Lane Hopper — Dev Log

Small Android prototype to practise integrating an ad SDK (Unity LevelPlay) and analytics (Firebase) into a Unity game.
Unity 6.3 LTS, C#, Input System, built and tested on a real Android phone.
Times are local (UTC+7). I wrote the code myself, with code review and guidance from an AI assistant.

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

## Next
- Integrate Unity LevelPlay (test mode): rewarded Continue, rewarded x2 coins, interstitial.
- Integrate Firebase Analytics: `level_start`, `level_complete`, `level_fail`, `ad_rewarded_watched`, `ad_interstitial_shown`.
- Build APK, record a short video of ads + Firebase DebugView, write README.
