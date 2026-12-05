# MobileGameProject

**Module:** Mobile Game Development (A12581)  
**Project title:** No Stars Remain  
**Project option:** 1 – Arena-Survivor Roguelite  
**Current CA1 release:** 0.3.0

**Current Unity project version:** 1.0.0 (versionCode 8). The CA1 device evidence below remains specific to 0.3.0; it does not verify the current project version.

The current enabled build scenes are `Boot`, `Menu`, `Game`, and `Result`, in that order. `Boot` loads `Menu` on startup. The earlier `MainMenu` and `Sample Scene` names below describe the CA1 release history.

Current combat uses 100 player HP, wave-scaled enemy health and three weapons with percentage Damage Up. See [balance values](docs/CA3/qa/combat-balance.md) and [pause/timer audit](docs/CA3/qa/awaitable-audit.md). The Week 5 sections below describe the original greybox, before the art and balance passes.

## CA3 · Week 11 QA

The latest signed APK is **0.9.1 (versionCode 7, build efb9acb7)**. On the Pixel 8 Android emulator, the clean Wave 3 Perfetto capture recorded **21.08 ms mean** and **38.71 ms p99** app submission intervals. Five of six Week 11 resume scenarios have emulator evidence. The real incoming-call scenario is open.

| Evidence | Document |
| --- | --- |
| Lab A captures and resume checks | [Evidence index](docs/CA3/qa/w11/README.md) |
| Lab B resilience and regression coverage | [Test plan](docs/QA/test-plan.md) |
| Frame-time baseline and retest procedure | [Performance](docs/QA/performance.md) |
| Ranked issues and fix status | [Bugs](docs/QA/bugs.md) |
| Pack 3 response status | [Survey](docs/QA/survey.md) |
| Release permissions and data handling | [Privacy statement](docs/privacy-statement.md) |

Lab B adds an Android Development sampler that logs `[FT]` for active gameplay and avoids reformatting the performance mode label when its displayed values are unchanged. Matched Android before/after runs and the Pack 3 survey export remain open. The signed APK identified above predates these source changes.

## Week 5 Lab B — Part A greybox

`Game` now contains a `GreyboxLane` component which constructs the flat-colour arena, player, pooled shots and gameplay HUD at runtime. These generated objects appear in the Hierarchy during Play Mode. Inspector references connect the existing GameManager, EnemyPool and URP unlit material.

- Touch the blue player and drag it directly under your finger. Release to stop. The arena boundaries clamp movement. In the Editor, mouse dragging and WASD/arrow keys are supported.
- The pistol automatically targets the nearest enemy; enemies have 3 HP.
- The player has 5 HP, with one second of invulnerability after contact damage.
- Three 40-second waves increase enemy speed and spawn frequency. Survive 120 seconds to win; zero HP loses.
- Result shows the outcome, survival time and kills, with Retry and Main Menu buttons.
- Pause/Settings remain available; the HUD has a touch Pause button. Text scaling and optional hit haptics use the existing settings.

The lane uses a 60-enemy prewarm and 32 reusable shots. Gameplay was tested by the project owner in the Editor and the Android build was reported to run; subsequent input/layout revisions still require device verification. Loading-resilience tests, timing measurements and external playtest evidence are the remaining Lab B parts.

## Week 5 Lab B — Part B async loading

Start Play Mode from `Boot`. Its persistent `App` owns `SceneLoader` and a serialized `LoadingCanvas` with a non-interactable, handle-free progress Slider. `Bootstrap`, Start Game, Win/Lose, Retry and Main Menu all use the same loader. No loader is created by searching other scenes.

The Slider displays `AsyncOperation.progress / 0.9f`. Activation is held only until progress reaches 0.9, then released before awaiting completion. The overlay blocks clicks and remains visible until the destination initializes; duplicate load requests are ignored. Gameplay and Escape pause input are gated during loading. Background/focus changes do not cancel the application's exit token. Cleanup always releases the activation gate and hides the overlay.

The loader logs `[perf] scene <name> loaded in <milliseconds> ms`, including its overlay and scene-initialization frames. Small scenes may load too quickly to show intermediate percentages. No artificial delay is added. Verify the overlay, Retry/Main Menu flow and a single persistent App in Play Mode and on Android. The intentional hang experiment and Home/Back tests belong to Part C; new cold-start and interactive measurements belong to Part D.

## Project overview

No Stars Remain is a portrait-oriented arena-survivor roguelite for Android. Touch the player and drag to move. The pistol attacks automatically. Kill thresholds pause the run for a choice of weapon or passive upgrade. Open Pause → Settings to adjust audio, accessibility and the device tier. Pause → Restart starts a fresh run and clears coins and pistol upgrades. The current weapons are:

- Pistol
- Laser Sword
- Rocket Launcher

Run passives offered at level-up:

- Damage Up
- Speed Up
- Shield

The current arena lasts two minutes with three waves. Pistol starts equipped. Laser Sword and Rocket Launcher unlock through kill-based choices. Damage Up, Speed Up and Shield last for the current run. Coin purchases still upgrade the pistol and retain their existing save rules. Restart clears the wallet and starts with the default arsenal.

The CA1 build includes a splash screen, a separate `MainMenu` scene with working Start Game and Quit buttons, and the existing gameplay prototype in `Sample Scene`. Settings and pause/resume controls are available in the gameplay scene.

## Android test devices

**Primary CA1 test configuration (v0.3.0):**

- Device model: `sdk_gphone64_x86_64` emulator (Pixel 8 profile)
- Android: Android 16 / API 36
- Resolution: 1080 × 2400 at 420 dpi
- Graphics API: OpenGLES3 (recorded Week 3 baseline)
- Result: APK installed and the splash screen, main menu, Start Game, gameplay scene and Quit functionality were tested successfully.

**Earlier compatibility test (v0.2.0):**

- Device profile: Pixel emulator
- Android: Android 14 / API 34
- Resolution: 1080 × 1920
- Result: v0.2.0 installed and the pause/settings interface worked; no visible safe-area or aspect-ratio issues were observed.

A physical Android device was not available. Emulator testing was permitted by the lecturer. Full test history is recorded in `docs/CA1/device-matrix.md`. The earlier Android 14 results do not establish compatibility of v0.3.0.

For current Android targets, Low uses a 30 FPS target, Mid uses 60, and High allows the High FPS toggle. The game selects a tier at startup from RAM and CPU core count. A Settings override takes effect on the next launch. See [Known Issues](KnownIssues.md) and the [Week 8 QA results](docs/CA3/qa/test-plan.md) for tested configurations.

## Build profiles

### Android (development)

Used for Unity Profiler, Frame Debugger, GC allocation checks and development testing.

- Development Build: ON
- Autoconnect Profiler: ON
- Deep Profiling: OFF

### Release Android

Used to generate the release-signed APK for CA1.

- Development Build: OFF
- Build App Bundle (Google Play): OFF (output is an APK)
- Scripting Backend: IL2CPP
- Target Architecture: ARM64

## Signing

The release APK is signed with a custom release keystore. The original keystore was replaced after its key password could not be recovered.

- Keystore: kept outside the repository
- Key alias: `nostarsremain`
- Keystore path, validity dates and SHA-256 fingerprint: record the **new release keystore's** verified values in private signing notes; do not reuse the old keystore's details without checking.
- Back up the new keystore and its passwords securely. The same signing key is required for future updates signed outside Play App Signing.
- Never commit keystores or passwords.

The repository should ignore signing files:

```gitignore
*.keystore
*.jks
```

## Build instructions

For Week 12 Lab A, follow the [signed release checklist](docs/QA/release-checklist.md). Use **Tools → Distribution → Build Final Signed APK** to stamp the About screen and build `Builds/Final/NoStarsRemain-1.0.0-arm64.apk`. The instructions below describe the previous signed 0.9.1 build.

1. Clone the repository and open the project in Unity 6.6 (`6000.6.0f1`) with Android Build Support.
2. In **File → Build Profiles**, select and activate **Release Android**.
3. Check **Edit → Project Settings → Player → Android → Other Settings**:
   - Package name: `com.ardabecanim.mobilegame`
   - Version: `0.9.1`
   - Bundle Version Code: `7`
   - Minimum API Level: Android 8.0 / API 26
   - Target API Level: Automatic (highest installed)
   - Scripting Backend: IL2CPP
   - Target Architecture: ARM64
4. Confirm **Development Build** and **Build App Bundle** are both disabled.
5. In **Publishing Settings**, select the new release keystore and key alias; provide the passwords locally. Do not add secrets to the repository.
6. In the Build Profiles Scene List, enable the scenes in this order:
   - `0` — `Boot`
   - `1` — `Menu`
   - `2` — `Game`
   - `3` — `Result`
7. Click **Build** and save the release APK as:

```text
Builds/NoStarsRemain-0.9.1-arm64.apk
```

8. With an authorized Android device or emulator connected, install the APK using ADB (adjust paths as needed):

```powershell
& "D:\UNITY\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" devices
& "D:\UNITY\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r "C:\Users\probe\OneDrive\Desktop\MobileGameProject\Builds\NoStarsRemain-0.9.1-arm64.apk"
```

9. Verify the installed version:

```powershell
& "D:\UNITY\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" shell dumpsys package com.ardabecanim.mobilegame | Select-String "versionCode|versionName"
```

Expected values are `versionCode=7` and `versionName=0.9.1`. Use the About panel or Logcat to identify the build.

**Update note:** An APK signed using the new keystore cannot replace an installation signed with the old key. If Android reports `INSTALL_FAILED_UPDATE_INCOMPATIBLE`, uninstall the older installation before installing the new APK; uninstalling removes the app's local data.

## Accessibility and UI

The gameplay prototype includes pause/resume, lifecycle handling, a SafeArea-aware interface and the following accessibility controls:

- Haptics toggle, saved locally with `PlayerPrefs`; physical vibration has not been verified on an emulator.
- Small, Normal and Large text-size settings.
- Reduce Motion toggle, saved locally with `PlayerPrefs`. Motion-effect suppression is planned for when those effects are implemented.

The main menu uses a simple black background and functional Start Game and Quit buttons. Further visual polish is planned after CA1. Detailed accessibility notes are in `docs/CA1/accessibility-pass.md`.

## Performance baseline

Week 3 measurements were collected on an earlier build; these figures are **not new v0.3.0 benchmarks**.

- Full render scale: 17.92 ms
- Half render scale: 16.72 ms (~6.7% improvement)
- Menu: 17.33 ms average / 33.33 ms p99
- Steady gameplay: 17.08 ms average / 33.33 ms p99
- Worst-case stress test: 17.72 ms average / 33.33 ms p99
- Steady-state GC allocation: 116 B per frame
- TOTAL PSS: 364.2 MB
- Median measured cold start: 844 ms
- Earlier APK size: 31.93 MB

The render-scale comparison suggests prioritizing CPU-side investigation, especially `PostLateUpdate.FinishFrame`. These findings are preliminary and should be rechecked as gameplay develops.

Profiling records and screenshots remain in `docs/CA2/`, including the baseline, profiler capture, frame screenshots and bottleneck analysis.

## CA1 documentation

- `docs/CA1/install-proof.txt` — ADB installation evidence
- `docs/CA1/device-screenshot.png` — screenshot of the running release
- `docs/CA1/device-matrix.md` — emulator test history
- `docs/CA1/accessibility-pass.md` — accessibility checks and limitations
- `docs/CA1/store-assets-checklist.md` — planned store graphics and screenshots
- `docs/CA1/descriptions.md` — draft short and long store descriptions
- `docs/CA1/privacy-statement.md` — current data-use and privacy statement
- `docs/CA1/mda-onepager.md` — MDA, scope lock, risks and performance budget
- `docs/dev-journal.md` — development decisions, testing and reflections

No app-store upload is required for CA1.
