# Lane Hopper

A small Android prototype made to practise **integrating an ad SDK and an analytics SDK into a Unity mobile game**.
One-tap 3-lane dodge game: tap left/right to change lane, avoid obstacles, collect coins, survive 30 seconds to clear a level.

<img src="Docs/demo.gif" width="270" alt="Gameplay with LevelPlay test ads">

![Firebase DebugView](Docs/debugview.png)

## What it shows

- **Unity LevelPlay (Ads Mediation 9.7.1)**, test mode
  - Rewarded **Continue** after losing (once per run)
  - Rewarded **x2 coins** after clearing a level
  - **Interstitial** after every 3rd cleared level (not right after a rewarded ad)
- **Firebase Analytics 14.2.0**: `level_start`, `level_fail`, `level_complete`, `ad_rewarded_watched`, `ad_interstitial_shown`, checked in DebugView
- Tested on a real Android 13 phone (events verified in Firebase DebugView, screenshot above)

## Ad placement choices

| Placement | Type | Reason |
|---|---|---|
| Continue after losing | Rewarded | Player chooses to watch when they most want to keep going |
| x2 coins on level clear | Rewarded | Clear value tied to the coin economy |
| Every 3rd level clear | Interstitial | Natural break; new players are not interrupted early |
| — | No banner | Would cover gameplay on a small portrait screen |

## Code structure

| Script | Role |
|---|---|
| `GameManager` | Run state (playing / lost / cleared), coins, panels, calls ads and analytics |
| `AdsManager` | Wraps LevelPlay: init once per launch, load/show rewarded and interstitial, callbacks |
| `AnalyticsManager` | Wraps Firebase: init, one method per event |
| `PlayerLaneMover` | Input (`Pointer.current`, works with mouse and touch) and lane movement |
| `ObstacleSpawner`, `FallingMover` | Spawning and falling items |
| `GameConfigSO` | Shared config (lane width) as a ScriptableObject |

## Notes

- Ad and analytics SDKs are hidden behind one class each, so the game logic never calls a vendor API directly.
- Problems met during integration and how they were fixed: see [DEVLOG.md](DEVLOG.md).
- Ads and analytics code was drafted with AI assistance, then integrated, reviewed, tested on device and debugged by me.

## Run

Unity 6.3 LTS, Android Build Support. Open `Assets/Scenes/SampleScene`, Build And Run on an Android device.
Your own `google-services.json` and LevelPlay app key / ad unit IDs are needed to see ads and events.
