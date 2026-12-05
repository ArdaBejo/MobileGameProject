# Development Journal

## 14 September 2026

### What worked

- Installed Unity 6.6 with Android Build Support.
- Switched the project to Android and configured IL2CPP with ARM64.
- Built and installed the project successfully on an Android emulator using ADB.

### What did not work / issues

- I do not currently own an Android phone, so I am using an Android emulator for testing.
- The first Android build took a long time because IL2CPP compilation was required.
- ADB initially was not recognised in PowerShell, so I used Unity's own ADB path.

### Project shortlist

Project option: 1 – Arena-Survivor Roguelite

Core verb: Move and survive

First feature to cut if the project falls behind schedule: Final boss encounter

---

## 21 September 2026 - Week 3 Lab A

### Part B - CPU profiling

- Worst-frame main thread: 62.03 ms
- PlayerLoop: 61.64 ms
- Largest marker: `PostLateUpdate.FinishFrame` - 19.70 ms
- `PostLateUpdate.ProfilerEndFrame` - 6.18 ms
- `FixedUpdate.PhysicsFixedUpdate` - 4.52 ms
- GC Allocated in Frame: 150 B
- GC.Collect: No

### Part C - Rendering and memory

- SetPass Calls: 2
- Batches / Draw Calls: 0
- Triangles: 3
- Vertices: 7
- Total Reserved Memory: 347.6 MB
- Textures: 57.2 MB
- Meshes: 5.4 KB
- Audio: 1.1 MB
- Largest Unity object category: RenderTexture - 52.6 MB
- Largest object in snapshot: ProfilerScreenshotF - 19.8 MB

### Part D - RenderScaleProbe

- Full render scale frame time: 17.92 ms
- Half render scale (0.5) frame time: 16.72 ms
- Difference: approximately 6.7%
- Verdict: CPU-bound
- Reason: halving the render scale produced only a small improvement, so GPU rendering cost is not the main bottleneck.
- First CPU-side candidate to investigate: `PostLateUpdate.FinishFrame` (~19.70 ms in the earlier worst-frame capture).

### Part E - Frame Debugger

- Frame Debugger capture completed on Android emulator.
- 8 total frame events were observed.
- UI overlay pass observed under `Canvas.RenderOverlays`.

---

## 23 September 2026 - Week 3 Lab B

### Part A - Frame target

- `Application.targetFrameRate = 60`
- `QualitySettings.vSyncCount = 0`
- Optimized Frame Pacing enabled.
- Android emulator used for testing.

### Part B - Frame time baseline

- Menu: 17.33 ms average / 33.33 ms p99
- Steady gameplay: 17.08 ms average / 33.33 ms p99
- Worst-case stress test: 17.72 ms average / 33.33 ms p99
- Target frame time: 16.67 ms for 60 fps.
- Measurements were taken from the Release build on the Android emulator.
- A temporary stress-test scene with moving objects was used for the worst-case measurement because the main gameplay loop is not yet complete.

### Part C - GC allocations

- GC Allocated in Frame: 116 B
- Allocating markers:
  - `RenderPipelineManager.DoRenderLoop_Internal()` - 48 B
  - `NativeInputSystem.NotifyBeforeUpdate()` under `FixedUpdate.NewInputFixedUpdate` - 34 B
  - `FrameEvents.NewInputBeforeRenderUpdate` - 17 B
  - `NativeInputSystem.NotifyBeforeUpdate()` under `PreUpdate.NewInputUpdate` - 17 B
- GC.Collect: none observed during the steady-state capture.

### Part D - Peak memory and rendering

- Peak Unity memory observed: approximately 0.59 GB.
- TOTAL PSS: 364.2 MB.
- Worst-case SetPass Calls: 3.
- Worst-case Batches / Draw Calls: 0.
- Worst-case Triangles: 507.
- Worst-case Vertices: approximately 1.0K.
- TOTAL RSS observed: approximately 467.7 MB.
- TOTAL SWAP PSS observed: approximately 6.7 MB.

### Part E - Cold start and APK size

- Cold start #1: 1327 ms
- Cold start #2: 844 ms
- Cold start #3: 823 ms
- Median cold start: 844 ms
- APK size: 31.93 MB

### Part F - Baseline documentation

- Added `docs/CA2/baseline/baseline-sheet.md`.
- Added `docs/CA2/baseline/w03-sampler-log.png`.
- Week 3 Lab B measurements were recorded as the first performance baseline row.

---

## CA1 retrospective — Week 2 work (14–16 September 2026)

### Release pipeline, gameplay scope and accessibility

- Created a release keystore and configured Android release signing. Recorded the key alias and validity separately from the passwords; credentials must not be committed to the repository.
- Prepared the MDA one-pager and locked the arena-survivor scope on 16 September: one portrait arena, player movement, automatic combat, three weapons, three passive upgrades and a ten-minute run as the vertical-slice target. Additional planets and bosses are stretch goals.
- Added pause/resume and accessibility work to the gameplay scene. The accessibility design includes optional haptics, Small/Normal/Large text-size choices and a Reduce Motion preference.

### Reflection

Separating development and release configurations reduces the risk of submitting a debugging build. Locking the vertical-slice scope makes it easier to prioritize the core gameplay before adding art, extra environments or bosses. A signed APK and reproducible installation process are as important to this assessment as features visible inside the game.

---

## 3 October 2026 — Week 4 / CA1 preparation

### Release build and signing

- Verified the Release Android profile uses IL2CPP and ARM64 with Development Build and Build App Bundle disabled.
- Kept the package name `com.ardabecanim.mobilegame`, advanced the prototype from v0.2.0 (versionCode 2) to v0.3.0 (intended versionCode 3), and used a release keystore with a 50-year validity period.
- Encountered a Gradle `:launcher:packageRelease` failure because the signing key could not be decrypted. As the earlier key password could not be recovered, created a new release keystore and completed the build.
- The existing emulator installation was signed with a different key, so an in-place update failed. Uninstalled the previous application and installed the new APK with ADB. This can erase local app data and shows why securely retaining the release keystore is important.

### Main menu and application flow

- Created a separate `MainMenu` scene with a plain black background, the game title, and working Start Game and Quit buttons. Kept the first menu deliberately simple so functional Android delivery took priority over promotional artwork.
- Used `MainMenuManager.cs` to load `Sample Scene` from Start Game. Added `MainMenu` as build scene 0 and kept `Sample Scene` in the build list.
- Confirmed that the startup splash screen displays and that the Start Game and Quit buttons work on the Android 16 emulator.

### Device testing and known issue

- Installed and tested v0.3.0 on the Android 16 emulator: splash screen, main menu and gameplay worked.
- Installed v0.3.0 on the Android 14 x86-64 Pixel emulator: the menu opens, but starting gameplay causes a native `SIGILL` crash during Unity's asynchronous scene loading. The cause is not yet established. Version 0.2.0 previously worked on this emulator.
- Kept the successful Android 16 test as CA1 evidence and recorded the Android 14 regression in `docs/CA1/device-matrix.md` instead of presenting both configurations as successful.
- Preserved the ADB installation proof and saved a screenshot of the current game running in the emulator.

### Accessibility verification

- Confirmed the Haptics toggle is connected to the `Haptics` script, which stores the setting with `PlayerPrefs`. Physical vibration cannot be verified on the emulator.
- Corrected TextScale coverage so the affected text responds to the Small, Normal and Large selections.
- Added `ReduceMotion.cs` to the existing toggle and confirmed the preference persists between Play Mode sessions. The preference does not yet suppress motion effects; it will be integrated when such effects exist.

### Publication readiness and design changes

- Prepared the store-asset checklist and store-description drafts. The planned icon, feature graphic and promotional screenshots have not yet been created or uploaded.
- Updated the privacy statement to disclose local storage of accessibility preferences using `PlayerPrefs`. Gameplay progress is not currently saved; the build's packages, permissions and network behavior still need a final review before any store publication.
- Simplified planned weapons to Pistol, Laser Sword and Rocket Launcher, and passive upgrades to Damage Up, Speed Up and Shield. This changes the presentation and intended implementation of the features without expanding the locked three-weapon/three-upgrade scope.
- Updated the MDA with the earlier Week 3 profiling baseline. Those measurements do not represent a new profiling run on v0.3.0; the supporting files remain in `docs/CA2/`.

### Reflections and next actions

The packaging failure showed that entering passwords in Unity is not proof that the correct signing key is available: signing must be tested by completing a release build. Changing the key also demonstrated why APK updates require a consistent signing identity. Separating the menu from gameplay made the startup flow easier to maintain, but testing exposed a regression on one emulator. For CA1, documenting the failure accurately is preferable to claiming compatibility that has not been achieved. The next development priorities are investigating that regression, implementing the playable arena-survivor loop, profiling the updated build and making the Reduce Motion preference affect any future motion effects.

---

## 3 October 2026 — Final UI polish and CA1 submission preparation

### UI changes and testing

- Reorganized the pause and settings interfaces into separate panels, with Settings and Back navigation so only the intended panel is shown at a time.
- Enlarged titles, labels, buttons and settings controls for a portrait mobile layout. Updated the main menu to match the Pause and Settings menu styling while retaining its simple black background.
- Applied the existing TextScale component to the main-menu text and checked that saved text-size preferences work across scenes.
- Unity crashed during one layout-editing session; some unsaved scene layout changes were lost. Rebuilt the visual layout without changing the working scripts and saved the scenes before rebuilding.
- Rebuilt the v0.3.0 release APK with the updated interface, reinstalled it on the Android 16 emulator and verified the splash screen, Main Menu, Start, Quit, Pause, Settings and Back navigation.
- Captured updated evidence showing the running game and emulator model and prepared the APK and documentation for CA1 submission.

### Reflection

Keeping panel-navigation logic separate from the visual layout allowed the interfaces to be redesigned without rewriting the settings and pause scripts. The Unity crash reinforced the importance of saving scenes frequently and committing working checkpoints. Verifying the APK after rebuilding was necessary because an earlier APK filename alone would not prove that the updated interface was included.

### Week 5 Lab A - Coroutine Search

Searched project-authored scripts for:

- IEnumerator
- StartCoroutine
- WaitForSeconds

No project-authored coroutines were found.

The only match was:

`Assets/Scripts/Enemy.cs`

which already uses:

`Awaitable.WaitForSecondsAsync(0.1f)`

Coroutine matches found elsewhere were inside TextMesh Pro example/demo scripts and were not modified.

### Week 5 Lab A - Vertical Slice Skeleton

- Created Boot, Menu, Game and Result scene flow.
- Added GameManager state machine with Playing, Paused, Won and Lost states.
- Integrated GameManager with the existing LifecycleGuard pause system.
- Added temporary hit feedback: enemy flashes white when hit.
- Searched project-authored scripts for coroutines.
- No project-authored IEnumerator / StartCoroutine usage was found.
- Enemy.cs already uses Awaitable.WaitForSecondsAsync.
- Added WaveTimer using Awaitable with a linked CancellationToken.
- Added EnemyPool with prewarm, spawn and release.
- Enemies are reused from the pool rather than destroyed.
- Pool hierarchy count remains stable during reuse.
- Typical spawning frame: ~17.09 ms.
- No Instantiate allocation observed on the selected steady-state spawning frame.
- Small allocations remained elsewhere in the frame (17 B / 48 B / 17 B).
- Saved profiler capture as:
  `docs/CA2/baseline/w05-spawner.data`

## 12 October 2026 — Week 5 Lab B, Part A implementation

Lane definition: one fixed, bounded 2D arena with three 40-second survivor waves. The player moves with a virtual joystick (WASD/arrows for Editor testing) and an automatic pistol. Survive 120 seconds to win; losing all five HP ends the run. No boss, XP or upgrades are included in this lab step.

- Added runtime greybox setup to Game: flat floor/boundaries, blue player, red enemies, yellow shots, fixed portrait camera and safe-area gameplay HUD.
- Reused EnemyPool and the Awaitable WaveTimer. Enemies spawn near the arena edges, chase the player and deal contact damage with one second of player invulnerability.
- Added three increasing wave stages, kill count, countdown, shot/hit audio stub, enemy hit flash, player hit flash and optional haptics.
- Prewarmed 60 enemies and 32 reusable pistol shots. Projectile collision checks sweep the travelled segment.
- Added Result outcome, survival time, kills, Retry and Main Menu. Scene transitions still use the existing loading path until Part B.
- The arena, player and UI are generated during Play Mode by GreyboxLane; parameters and scene references are visible in the Inspector.

Validation: initial C# build passed with no errors or warnings. Play Mode/device testing and difficulty tuning are pending. No new performance measurements or neighbour-playtest observations have been recorded. Parts B–E remain pending, and no commit or tag was created by the assistant.

### Part A playtest follow-up

The project owner reported that the gameplay worked in Play Mode, including the implemented flow, but the playable arena felt small. Enlarged the bounded arena from 7.2 x 9.6 to 8.2 x 11.6 world units and kept the camera fixed, with aspect-ratio fitting to preserve the boundaries. HP and current combat values remain unchanged.

Future UI preference: place the timer at the top and display health bars above characters. This is recorded for a later UI pass, not implemented in this step. External neighbour playtest and device verification are still pending.

### Part A touch-control revision

After the Android build ran successfully, the project owner reported that joystick gestures sometimes opened Android's bottom system navigation. Replaced the joystick with direct player dragging at the owner's request: touch near the blue player to grab it, follow the finger without an offset, release to stop. Movement is clamped at the arena boundary. A second finger cannot take over an active drag; UI touches cannot start movement, and pause/focus changes clear the drag. Mouse dragging and WASD/arrows remain available for Editor testing. Direct dragging follows finger position rather than the keyboard movement-speed limit; difficulty may need rebalancing after a device test.

The scope change preserves automatic combat, three waves and the run duration. Android verification of the revised controls is pending.

Drag balance correction: the project owner found direct position following too fast. Drag now sets a target and moves toward it at the same 3 world units/second limit as keyboard movement. No finger offset is applied; releasing still stops immediately. Device retest pending.

Part A layout follow-up: enlarged the fixed arena to 9.2 x 12.8 world units and adjusted camera fitting. Replaced the bottom Pause text button with a 72 x 72 pause icon button at the top-left inside the safe area. Play Mode/device layout check pending.

## 12 October 2026 — Week 5 Lab B, Part B implementation

- Added a singleton SceneLoader component to Boot/App with DontDestroyOnLoad. Its serialized child LoadingCanvas uses Screen Space Overlay, high sort order, a dark input-blocking Image and a non-interactable Slider with no handle.
- Routed Bootstrap -> Menu, Start -> Game, Win/Lose -> Result, Retry -> Game and Main Menu -> Menu through the same Awaitable Load method.
- Normalized real AsyncOperation.progress by 0.9. The loop waits for progress < 0.9, releases allowSceneActivation and then awaits activation. No fake loading delay was added.
- Guarded duplicate requests, blocked gameplay/Escape pause while loading and added cleanup for errors/cancellation so activation cannot remain locked. Only the application exit token is passed; focus/background changes do not cancel it.
- Added Stopwatch scene-load logging for later measurements. Logged duration includes the overlay presentation and destination initialization frames.
- Existing EnemyPool prewarm remains in Awake and shot/UI setup in Start while the overlay is visible. Optional prewarm before activation is not implemented.

Validation: C# build passed with zero errors/warnings; Boot scene document/component references and Slider script GUID were checked. Runtime overlay visibility, destination transitions and singleton persistence still require Play Mode/device testing. No new load-time figures were claimed. The intentional hang and Android Home/Back resilience exercises remain for Part C. No commit or tag was created by the assistant.

## Week 5 Lab B — Part C activation-trap experiment

The project owner ran the temporary Editor-only hang experiment and confirmed that Loading stayed at 100% without activating Game. The experiment used allowSceneActivation=false and while (!operation.isDone), demonstrating that progress stops at 0.9 while isDone remains false. The temporary experiment code was then removed; the loader retains only while (operation.progress < 0.9f) followed by activation. Normal-flow retest and Android mid-load Home/Back tests remain pending.

### Part C verification follow-up

The project owner confirmed that normal loading worked after removal of the hang experiment and that both Android resilience tests were performed successfully: Home mid-load, wait five seconds and return; Android Back during loading. These are owner-reported results, not assistant-observed tests.

## Week 5 Lab B — Part D preparation

Connected device inspected via Unity's bundled ADB: emulator-5554, sdk_gphone64_x86_64, Android 16. Installed package com.ardabecanim.mobilegame reports versionName 0.4.0 / versionCode 4. Launch component was resolved as com.ardabecanim.mobilegame/com.unity3d.player.UnityPlayerGameActivity.

Added MenuReady to log [perf] interactive once, on the first Menu Update after SceneLoader stops blocking input. MainMenuManager attaches it at runtime. SceneLoader already logs Stopwatch duration. C# build passed with zero errors/warnings. A fresh Android build/install is required before collecting all measurements from the same instrumented APK. No new cold-start or interactive figures are recorded yet.

### Part D measured results

Collected three force-stopped cold launches on Android 16 emulator-5554 using the rebuilt v0.4.0 Release IL2CPP ARM64 APK. Installed APK SHA-256 matched Builds/MyGame-0.4.0.apk. Android TotalTime: 3209 / 3469 / 2733 ms, median 3209 ms. Unity MenuReady interactive markers: 9.44 / 8.05 / 8.01 s, median 8.05 s. Boot -> Menu Stopwatch durations: 5416 / 3958 / 4023 ms, median 4023 ms. APK size: 35,674,041 bytes (35.67 MB / 34.02 MiB). Raw launch/perf evidence and a reusable measurement script are saved in docs/CA2/baseline.

The 8.05 s interactive marker exceeds the existing 3 s MDA target. No cause is claimed from these timings alone; startup/activation profiling on a comparable configuration is the next performance task. The old Week 3 timing is a different-build baseline. Menu -> Game measurement is pending a Start Game input in the third measured process. External neighbour playtest remains pending.

Part D completion: captured Menu -> Game load of 1513 ms in PID 22403 (one sample, not a median). Updated the Baseline Sheet and raw/JSON evidence. Part D measurements are complete; startup and transition targets are exceeded, while APK size is within budget.

## Week 5 Lab B — Part E playtest feedback

The project owner relayed feedback from other players: the game was understandable, but currently felt quite simple. Wave 1 felt too easy while Wave 3 felt too difficult. The project owner confirmed that the external playtest lasted two minutes.

Two observations:

1. The current greybox content felt basic. This is feedback about content depth, not evidence that controls or objectives were confusing.
2. The difficulty ramp was uneven: little pressure in Wave 1, excessive pressure in Wave 3.

No specific comprehension confusions were reported; do not invent two to satisfy the worksheet wording. The fixed arena, automatic pistol and survival loop were reported as understandable.

First planned change: smooth the difficulty ramp by slightly increasing Wave 1 pressure and reducing Wave 3 pressure, then retest before choosing final values. Keep the three 40-second waves and 120-second run. No boss, extra weapons or progression systems are added in this lab step. Gameplay values have not yet changed in response to this feedback.

Lab E result: the external playtest lasted two minutes; no comprehension confusions were reported. The two actual observations above are recorded instead of invented confusions. The student will commit and create the worksheet tag v0.3.1-lane; the project version remains 0.4.0. No commit or tag has been created by the assistant.

## Week 6 Lab A - Economy Loop

- Soft currency: Coins
- Earn condition: enemy kill
- Initial coin reward: 10 coins
- Tuned coin reward: 7 coins
- Enemy health: increased from 3 to 4
- First upgrade purchased at approximately 30 seconds
- Coins remaining at the end of the 160-second run: 400
- Total upgrades purchased: 3

The upgrade increases player damage, so the effect is immediately noticeable because enemies require fewer hits after upgrading.

The economy was tuned by reducing the coin reward and increasing enemy health so upgrades remained useful without making enemies feel completely harmless.

## 17 October 2026 — Week 6 Lab B, Part A

Added main-thread, event-based local Telemetry with an eight-character session ID, invariant timestamps/numbers, and percent-encoded metadata values. Bootstrap logs session_start once with app_version, device_model and android. Records are appended to telemetry.log in Application.persistentDataPath and sent to Debug.Log for logcat. File write/access failures warn without interrupting gameplay. SubsystemRegistration resets static session state for Editor sessions with Domain Reload disabled. No SDK or upload was added. Updated the privacy statement to disclose the new local file.

Validation: project C# build passed with zero errors/warnings using an isolated intermediate output directory. A standalone harness compiled the actual logger source with Unity metadata/logging stubs and passed checks for session deduplication/reset, invariant formatting under Turkish locale, encoded metadata, append persistence, and non-fatal file errors. These checks do not replace Unity/Android runtime verification; Android logcat/file verification remains pending.

Async Pack 1 deadline supplied by the lab: Sunday 1 November 2026, 23:59. The Moodle brief and reading links have not yet been provided or reviewed here. Event wiring, event map and wallet persistence evidence remain subsequent lab checkpoints.

### Gameplay UI and arena follow-up

At the project owner's request, replaced the crowded gameplay/economy presentation with a restrained HUD: top-centred timer, wave/kills below, coins at top-right, pause icon at top-left and a compact lower upgrade strip. The upgrade now states Pistol damage, previews current -> next damage per hit and displays its coin cost. HP is shown as a small bar above the player. Text still uses the existing text-scale preference.

The floor fills the camera viewport. Playable bounds adapt to the display and safe area, with space reserved for the header/footer controls. Edge spawning uses the new arena centre/bounds. Drag speed, wallet prices/rewards and wave tuning are unchanged.

Validation: C# build passed with zero errors/warnings. The attempted separate Unity batch smoke-test process exited before running the test; no runtime or visual pass is claimed. Temporary smoke-test assets were removed. Play Mode, text-size layouts, touch controls and new arena pacing still need user verification.

Future progression preference: after a kill threshold, level up, pause gameplay and present upgrade choices in a Vampire Survivors-style run progression. This is recorded for a later design step; today's lab retains the coin-purchase upgrade flow.

### OST checkpoint

Connected the supplied Assets/Resources/Sound/Void Runer.mp3 soundtrack to a BackgroundMusic component on persistent Boot/App. It loops at a low default volume and is not restarted by scene transitions. Playback pauses on gameplay pause, application backgrounding or focus loss and resumes when appropriate. Imported the long track as streaming audio with background loading. Source C# compilation passed; actual audibility, loop transition and Android lifecycle behaviour are pending user testing.

## Week 6 Lab B — Parts B and C implementation

Wired level_start after the loading overlay closes and the lane first enters Playing; pause/resume does not start another attempt. Per-lane attempts reset each application/Editor session. Won/Lost each emit one outcome event, with scaled run time, gross Wallet.Earn credits during the run and kills as the completion score. Current failure cause is hp. Wallet.TryUpgrade captures the actual cost before incrementing Level and logs upgrade_purchased only on success, using upgrade_id=damage to match the implemented mechanic.

Added docs/CA2/Economy_Telemetry_Map.md with the five events, typed parameters, trigger points and balancing questions. Updated the local-only privacy disclosure for the full event set. Coins from a fake pack would count in run credits if that stub is used during an attempt; the map states this explicitly.

Validation: project C# build passed with zero errors/warnings. A standalone harness compiled the actual Telemetry, Wallet and GameManager source against Unity/lifecycle stubs. It passed checks for all five events, one start across repeated pause/resume, one terminal event, failed purchases not logging, pre-increment purchase cost, earned credits independent of spending, retry increment and session attempt reset. Unity lifecycle timing and Android file/logcat behaviour remain runtime verification work.

Next device checkpoint: build/install, observe session_start plus level_start, purchase an upgrade, complete and fail attempts, and pull telemetry.log. Then verify the same coin balance and upgrade level after Home/resume, force-stop and background am kill. No device pass or telemetry evidence has been fabricated. Do not create v0.4.0-economy until the required device proof is collected. Async Pack 1 Moodle review is still pending.

### Player prefab integration

Replaced the runtime blue square with the supplied Assets/Prefabs/Player.prefab, referenced explicitly from Game/GreyboxLane. Kept its sprite, Animator, colour and authored scale. Reused the prefab's existing HealthBar/HealthFill hierarchy and rebound their transient square graphics at runtime, with a world-size bar above the character. Hurt feedback restores the prefab colour instead of forcing blue. Movement boundaries and drag acquisition account for the displayed sprite size. Included the prefab and its referenced Sprite-0002.aseprite source in this checkpoint.

Validation: C# compilation passed with zero errors/warnings. Checked the prefab's root fileID and asset GUID against the scene reference. Play Mode visual/animation and touch verification remain pending.

Player animation follow-up: horizontal movement now sets sprite facing using flipX after Animator evaluation; vertical movement/stopping preserve the previous facing. Walk animation playback is reduced to 0.8x with an Inspector setting; movement speed remains 3 units/second. C# build passed with zero errors/warnings. Runtime visual check pending. Existing user edits to Player.prefab are not included in this code-only checkpoint.

### Runtime feedback and GitHub checkpoint

The project owner reported that the current presentation and player animation now look good. Included the owner's saved Player prefab scale adjustment from 5 to 4. This is general owner runtime feedback; specific Android telemetry event/file checks and wallet lifecycle proof remain pending. The completed checkpoints are being pushed to origin/main at the owner's request.

### Part D — owner-reported wallet lifecycle verification

The project owner confirmed that the wallet was preserved in all three Android lifecycle scenarios: Home/background and resume, force-stop/relaunch, and background am kill/relaunch. Record each as an owner-reported PASS. The assistant did not independently observe the before/after balances or upgrade levels, and no numerical values are invented. Telemetry file retrieval and five-event validation are the next evidence checks.

| Scenario | Result | Evidence type |
| --- | --- | --- |
| Home/background -> resume | PASS | Owner report |
| Force-stop -> relaunch | PASS | Owner report |
| Background am kill -> relaunch | PASS | Owner report |

### Week 6 Lab B — technical completion and evidence

Pulled telemetry.log from the Android 16 emulator's app persistent-data directory. All five event names are present: session_start, level_start, level_fail, level_complete and upgrade_purchased. Example verified purchase: damage level 1, cost 100, coins_left 830. A completed run reports time_s=120.02, coins_earned=950 and score=95. The log includes two session IDs and attempts progressing within a session. Raw device evidence is included in docs/CA2/telemetry/telemetry.log as part of the combined lab-completion commit, not as a separate evidence-only commit.

Wallet persistence passed Home/resume, force-stop/relaunch and background am kill/relaunch according to the project owner's testing (see the Part D table). These are owner-reported lifecycle results; the assistant independently verified event contents in the exported log. Existing logger/event logic checks and project compilation passed earlier.

Audio issue remains open: the owner reported a one-time ring/stutter followed by loss of all audio while gameplay continued near the arena's upper boundary. A repeat attempt did not reproduce it. Logs contained focus/audio-stream stop/start records but no definitive cause; no speculative audio code change was made.

The coding, event map, privacy update and telemetry/lifecycle verification for this lab are complete. Async Pack 1 is separate reading/reflection work due Sunday 1 November 2026 at 23:59. Its actual Moodle brief and linked readings have not yet been supplied or reviewed, so the lab's Moodle brief-review step remains outstanding. Do not mark the reflection or brief review as completed. This completion checkpoint will be tagged v0.4.0-economy; the application version remains 0.4.0.

## 19 October 2026 — Week 7 Lab A, Part A provider setup

Installed/resolved Adaptive Performance and Adaptive Performance Android through Unity Package Manager. The public registry still advertises 5.1.6, but this project's Unity 6000.6.0f1 resolves both packages as built-in 6.0.0: AP core has been integrated into the engine since Unity 6.3. Aligned the manifest pins with the actually resolved 6.0.0 packages and kept Unity's generated lockfile rather than manually inventing dependency records.

Created the provider configuration under Assets/Settings/AdaptivePerformance and registered it in EditorBuildSettings. Enabled Unity 6.6's global AP feature switch, Android initialization on startup, automatic loader start, provider/global logging, and the Indexer. Kept all scaler settings disabled; thermal/performance action delays remain the defaults (10 s / 4 s). Enabled PlayerSettings Frame Timing Stats as required by the installed Android provider. No runtime performance-mode or FPS changes are included in this checkpoint.

Added explicit Tools/Performance setup and validation menu commands. These do not run automatically or overwrite later release logging choices on every import. The assets and configuration references travel with Git; a clone does not depend on editor-local selection state.

Validation: two Unity batch runs resolved/compiled the actual installed packages and executed setup. The final run exited 0 and logged [AP Setup] PASS after verifying the global feature switch, Frame Timing Stats, Android loader/startup, logging, Indexer and disabled scalers. Batch shutdown emitted a provider StopSubsystems-before-initialization warning because the Android loader was configured but no Android runtime was started; no provider-active or thermal-device claim is made. Optional Desktop Simulator setup has not been added. Next: Part B runtime thermal/bottleneck event hooks and Android provider-activity validation.

### Week 7 Lab A — Part B event hooks

Added AdaptiveBootstrap on the persistent Boot/App object through Bootstrap.Awake, matching the existing music-component setup without modifying an open scene. Start reads Holder.Instance and subscribes to thermal and performance-bottleneck changes only when the provider is active. Startup, thermal and bottleneck messages use the lab's [AP] prefix; numeric thermal values use invariant formatting. OnDestroy removes the subscriptions. Unsupported runtimes report provider inactive instead of dereferencing a missing provider.

Validation: Unity 6000.6.0f1 batch compilation and AdaptivePerformanceSetup.Validate passed with exit code 0. This verifies the installed Unity 6.6 API and configuration, not device thermal support. Android startup/activity and event evidence remain pending; the Balanced/High FPS controller and settings toggle are the next checkpoint.

### Week 7 Lab A — Part C performance mode and settings toggle

Added persistent PerformanceMode on Boot/App. It restores perf_mode before Menu loads, applies Balanced (60 fps, render scale 1.0) or HighFps (120 fps, 0.8), saves explicit changes, disables vSync and logs each application. Removed the scene-local forced 60 fps assignment; direct Game-scene testing creates a separate persistent controller. Editor teardown restores the original URP asset scale. Set the authored URP render scale from 0.5 to the lab's Balanced default 1.0.

Settings navigation creates a High FPS uGUI Toggle row at runtime inside the existing panel (650 x 64 reference pixels, between text-size choices and Back). It displays ON/OFF, connects the dynamic bool to SetHighFps and uses SetIsOnWithoutNotify on opening. Existing scenes require no saved-file edits. Added the local perf_mode preference and diagnostic logs to the privacy statement.

Validation: Unity batch compilation and AdaptivePerformanceSetup.Validate passed, exit code 0. Static inspection confirms only PerformanceMode assigns targetFrameRate. Runtime UI layout, touch interaction, preference persistence and actual Android frame rate/render-scale evidence still require Play Mode/device checks. A 120 fps target is a request; device refresh rate and system policy can cap the result.

### Week 7 Lab A — emulator verification and evidence checkpoint

**Test environment: Android Emulator (emulator-5554), Google sdk_gphone64_x86_64, Android 16 / API 36, 1080 x 2400, 60 Hz virtual display.** All Week 7 measurements, AP events and mode screenshots in this checkpoint were captured on the emulator.

Saved owner-supplied Settings screenshots for High FPS ON/OFF and an ADB logcat excerpt from test PIDs 25592/25744. Both target/render-scale combinations are logged, AP reports active and thermal/bottleneck events, and a new process restores HighFps. Added perf-modes.md with approximately 30 seconds of samples per mode: Balanced 16.74 ms mean, highest window p99 16.67 ms; High FPS 16.83 ms mean, highest window p99 33.33 ms. Window choices, pause-sampling limitations and the distinction from a pooled p99 are documented.

The connected emulator has a 60 Hz display; this is not physical-phone thermal or 120 Hz verification. Settings screenshots prove toggle states but contain no performance overlay, so the lab's overlay-visible screenshot requirement remains open. Installed APK signing/Development Build status was not verified. Moodle exit ticket remains pending. Include Unity-generated Basic/Simulator settings assets and their registrations plus Android provider preloaded references so the current project configuration has no missing GUID references on a fresh checkout; no new provider selection was made in this checkpoint.

Current status: Parts A–C are implemented; Part D has emulator verification and Part E has the emulator comparison, log excerpt and Settings screenshots. The latest evidence supersedes earlier entries that described runtime checks as pending. Next steps are overlay-visible evidence, physical-phone verification when available, and the owner-submitted Moodle exit ticket. Week 7 Lab B's thermal soak is a separate next lab; emulator AP readings do not demonstrate physical thermal behaviour.

### Week 7 Lab A — on-screen performance readout

Added a non-interactive overlay to the persistent PerformanceMode controller, visible only in Game. It uses the existing safe-area canvas layout and shows a half-second real-time frame average (FPS and milliseconds), selected mode, requested target and active URP render scale. Pause/loading/background intervals are excluded from new samples; pausing preserves the last gameplay readout for screenshots. Changing mode clears the sample and requests Resume before measuring the new mode. Existing FrameTimeSampler logcat evidence is unchanged.

Validation: git diff --check passed and source/API references were inspected. A separate Unity batch validation could not run with the project already open in the owner's Editor; no new compilation or Android runtime success is claimed. Next: let the open Editor import/compile, build Android, play briefly after each mode switch and capture fresh overlay-visible screenshots.

### Week 7 Lab A — High FPS overlay screenshot verified

The owner supplied a new Android Emulator gameplay screenshot showing the overlay at 60 FPS / 16.8 ms, High FPS target 120 and render scale 0.8. Saved it as docs/CA2/baseline/perf-modes/high-fps-overlay.png. This confirms that the overlay is visible in the owner's running build; no separate batch-compilation result is claimed. Updated perf-modes.md to distinguish the new screenshot from the earlier logcat table. Balanced overlay evidence, physical-phone verification and the Moodle exit ticket remain pending. This documentation/evidence addition will be included with the next combined checkpoint.

### Week 7 Lab A — both overlay modes captured

Saved the owner's Balanced gameplay screenshot as docs/CA2/baseline/perf-modes/balanced-overlay.png: 58 FPS / 17.3 ms, target 60 and render scale 1.0 during Wave 3. Both modes now have Settings-state screenshots and overlay-visible gameplay screenshots. Updated perf-modes.md; the original logcat table remains unchanged. The gameplay screenshots are instantaneous samples at different wave stages and do not establish a controlled performance improvement. This entry supersedes earlier notes that overlay screenshots were pending.

Validation: inspected both supplied screenshots, preserved their original image files, and ran git diff --check. Emulator implementation/evidence is complete for this checkpoint. Physical-phone verification, installed APK signing/Development Build verification and the owner-submitted Moodle exit ticket remain outstanding. Week 7 Lab B thermal soak remains separate work.

### Week 7 Lab A — lecturer permits emulator submission

The project owner confirmed that the lecturer permits emulator testing. Treat the documented Android Emulator run as the accepted platform for this lab; physical-phone verification is no longer a pending requirement. This supersedes earlier entries listing physical-device checks as mandatory outstanding work. The results remain explicitly labelled emulator measurements and do not demonstrate physical-device heating, thermal throttling or 120 Hz performance. No physical thermal soak was performed or claimed.

Lab A implementation and emulator evidence are complete. The owner-submitted Moodle exit ticket remains pending; release signing/Development Build configuration of the tested APK has not been independently verified. Updated perf-modes.md with the lecturer-permission context, attributed to the owner report.

### Week 7 Lab A — exit ticket submitted

The project owner confirmed that the Moodle exit ticket was submitted. Record submission as owner-reported completion; the assistant did not independently inspect the post. This supersedes earlier pending exit-ticket notes. Week 7 Lab A implementation, accepted emulator testing, evidence documentation and owner-reported submission are complete. The existing note that the installed APK signing/Development Build configuration was not independently verified remains unchanged.

### Week 7 Lab B — thermal readout and evidence preparation (3 November 2026)

Added ThermalLabel to the Game safe-area overlay beside the Lab A FPS/frame-time readout. It polls Adaptive Performance twice per second, displays warning, normalized level and trend, and reports AP inactive when the provider is unavailable. No gameplay or scaler settings changed.

Prepared the Thermals section and capture checklist. Sustained budget remains unmeasured. After collecting comparable before/after samples, use the observed p99 to decide whether to reduce render scale or keep the current Balanced budget. Emulator readings must be labelled and do not establish physical-device heating.

Coursework dates from the lab sheet: Reading Week was 26–30 October; Week 8 resumed 2 November. Async Pack 1 (Monetisation Models & Ethics; one-page reflection plus five mapping bullets) was due 1 November on Moodle; submission is not verified. CA2 is due 15 November 2026 at 23:59. Prepare reflective journal bullets for Weeks 5–7 from actual project evidence.

Unity batch compilation completed successfully and the AP validation command passed. The Pixel 8 Android 16 emulator was connected; ADB screen capture returned a valid PNG and the guest battery service exposed a temperature reading. This was a tooling smoke check, not the start of the timed soak. Added an optional ADB collector for timestamped 0/5/10-minute screenshots, Unity logs and the end battery dump while the owner plays; the two Profiler captures remain separate.

The Android Development APK built successfully and installed as com.ardabecanim.mobilegame.soak beside the release. Runtime log verified Development/IL2CPP arm64, Balanced 60/1.0 and AP active. The arena screenshot verifies both HUD panels and NoWarning/level 0.90/trend 0.00. Saved as overlay-smoke.png, separate from the still-pending timed screenshots. No sustained budget or before/after measurements are claimed.

### Script folder cleanup

Grouped root scripts under Core, Gameplay, UI, Accessibility, Audio and Performance. Moved each Unity .meta alongside its script so GUID references remain intact. Script contents and gameplay behaviour are unchanged.

### Week 7 Lab B — resumed emulator soak recorded (3 November 2026)

Completed a new 600.08-second Balanced emulator window with automated Retry, after excluding the interrupted attempt. Saved logcat, battery readings, timed screenshots and both Android Player Profiler captures. Virtual battery stayed at 25.0 °C (delta 0.0 °C); AP reported NoWarning, maximum normalized level 0.90. The minute 10 screenshot landed on loading; the later arena overlay is stored separately. Before p99 was 5394.11 ms (18 frames); after p99 was 14207.69 ms (10 frames). Tiny samples, profiler overhead, scene transitions and concurrent host workload prevent a reliable sustained budget. Next change: repeat on a quiet host using a consistent arena route before adjusting Balanced settings. Moodle exit ticket remains pending.

### Week 8 Lab A — peer release preparation (8 November 2026)

Prepared version 0.8.0 / Android version code 5, with an About panel on the title screen and under Pause Settings. About and session_start share the Unity build GUID prefix. A normal Unity quit can log session_end; missing end events are not proof of a crash. Added a signed ARM64 release build command that requires the responder URL and existing signing credentials in the Editor. The QA matrix and survey plan distinguish the emulator from real peer phones. Async Pack 3 requires at least 10 real responses, an anonymous CSV and 5–8 evidence-based insights by 29 November 2026; those results are not yet available.

Created the anonymous Google Form directly in the owner’s signed-in Forms editor. Verified responder link access setting, email collection off, no one-response sign-in requirement, rating grids and consent. Prepared a private Builds folder in the same Drive. GitHub is public: the responder URL, download link and generated APK QR stay outside public commits. The release verifier accepted the existing 0.4.0 release and rejected the Week 7 diagnostic APK; it checks signature continuity, non-debuggable manifest, version, ARM64, IL2CPP and SHA-256.

### Week 8 Lab A — signed release and distribution verification (8 November 2026)

Built the ARM64 IL2CPP release APK, version 0.8.0 / code 5, with the previous release signer and Development Build off. Build ID is 49ea902f. The Drive copy was downloaded while signed out and matched the local APK byte count and SHA-256. The QR decoded to the exact viewer URL. The anonymous responder page opened while signed out. The Pixel 8 Android 16 emulator installed the APK as an update, then showed a Unity Graphics API initialization error on its first startup. About and session_start require a successful launch before they can be matched. Android form submission and removal of a marked smoke response, two peer installs and reciprocal tests, and the Moodle exit ticket remain pending.

The project owner reported that P1 installed and launched build 49ea902f on Android 16 / API 36 and liked the game. This was verbal feedback. A separately marked synthetic desktop submission reached the Google Forms confirmation screen and is excluded from peer results.

The project owner flagged the title-screen coin purchase button and said the current game felt too easy. Removed the purchase button from Menu and added Restart to the in-game Pause panel using the existing asynchronous scene loader. The difficulty observation is recorded as owner feedback. Reciprocal build testing and the Moodle exit ticket were omitted at the owner's request.

Two peers tested build 49ea902f on Lenovo devices. Both installed it on their first attempt and played for approximately 2–3 minutes. The owner confirmed consent to anonymous use. Google Forms confirmed both proxy submissions. P1 found the game too easy and P2 requested Restart in the Pause menu. Unreported ratings were left blank. The synthetic smoke response remains excluded from peer counts.

Closed Week 8 Lab A within the agreed scope. Both peer sessions used Lenovo TB361FU tablets with 7807 MB RAM as reported by the owner. The device matrix records the two submitted responses. Reciprocal build testing and the Moodle exit ticket were outside the agreed scope.

### Week 8 Lab B — initial Android QA and music controls (8 November 2026)

Tested signed release 0.8.0 build 49ea902f on the Pixel 8 emulator. Recorded launch timings and an early arena PSS sample in the CA2 baseline. Offline launch and the in-game airplane-mode transition passed. A landscape request preserved the portrait HUD. One 30-second Home cycle resumed the arena, and a short memory-trim return reached the pause menu. Filed the repeatable Play Asset Delivery class lookup error. The raw emulator capture stays local, and the QA folder contains the relevant Logcat excerpt and screenshots.

Added a persistent soundtrack toggle and volume slider to the title menu and Pause Settings. Unity C# compilation passed. Play Mode audio interaction and a new Android build were not verified in this checkpoint.

### Week 8 Lab B — release resilience follow-up

The original 49ea902f release passed offline and portrait-lock checks, ten 30-second Home cycles, force-stop wallet recovery, and the exercised memory-pressure returns on the Pixel 8 Android emulator. Cold launch was 1048 ms and Android classified the 193 ms Home relaunch as HOT. PSS after roughly 302 seconds of accumulated arena play was 409367 KiB. The 60-second SurfaceFlinger sample under Battery Saver produced p99 82.40 ms with 14.3% of frame intervals within 16.7 ms. Android reported Saver ON, while the app still targeted 120 FPS. The failing release result is preserved in KnownIssues.

Moved Music controls into the Pause Settings panel and tuned early waves after peer feedback. These source changes are newer than the original release evidence.

Battery Saver fix verified on local Android QA build 0cdfdb9f. Toggling Android Saver changed the game target 120 → 60 → 120 in the same arena and changed the overlay label. The original signed peer release remains the source of the baseline and initial failure. The QA build also confirmed that the Music controls appear within Pause Settings and accept toggle and slider input. Music Off and volume 80% remained visible after force-stop and relaunch. The slider handle height was corrected after this capture and passed Android C# compilation.

Week 8 Lab B is closed with Android emulator evidence. The agreed scope excludes physical-device testing and Moodle submission.

### Week 9 Lab A — device tiers and arena art

Added distinct Low, Mid and High URP profiles and set Android's default to Mid. Boot selects a tier from RAM and CPU core count, and the Settings dropdown saves an override for the next launch. Session telemetry records the active tier. High FPS remains available on High, and Battery Saver respects the Low tier's 30 FPS cap.

Started the arena art pass with a tiled spacecraft deck, muted cyan boundary accents and tier-dependent camera effects. Added an Android ASTC 6×6 override for the deck texture and set the streamed Vorbis soundtrack to mono. The player walk animation now stops when the player does not move. Android C# compilation passed. In-game Android verification, sprite atlas work, Memory Profiler measurements and the release-candidate tag are pending.

### Week 9 Lab A — Android art and budget capture (11 November 2026)

Packed Arena, Menu, HUD and InGameUI Sprite Atlas v2 assets with Android ASTC 4×4. The Development APK installed on the Pixel 8 Android 16 emulator, selected Low automatically and rendered the new deck and HUD in Game. Logcat captured session_start, level_start and level_fail. After 60.05 active arena seconds across three attempts, the snapshot recorded 4.80 MB of Texture2D objects and 0.17 MB of AudioClip objects. Managed heap was 7.37 MB used and 8.80 MB reserved. All three captured categories are inside the budgets. Frame time was 49.02 ms mean and 166.67 ms p99 across 1,225 frames. Rendering counters returned zero despite visible draws, so they cannot establish draw counts. The raw snapshot stays local and the compact evidence is in the CA2 baseline.

The CA2 handout adds a signed candidate, physical-device proof, a gameplay video, the reflective journal and a final submission ZIP. Updated the README, baseline and checklist against those deliverables. The captured numbers are for the emulator Development build.

Verified Pause Settings tier persistence by selecting Mid, force-stopping and relaunching, then repeating with Low. Logcat confirmed the 60 and 30 FPS targets. Drafted the CA2 reflection from recorded project history for owner review.

Signed ARM64 IL2CPP candidate 620b79a5 was built from 9b09d48, verified against the previous signing certificate and tested on the Pixel 8 emulator. It retained the wallet through the update, reached Game and completed ten Pause → Resume cycles. The Week 9 baseline contains the build hash and lifecycle evidence.

Pushed v0.2-rc1 at the exact source commit for the signed APK. A 60-second attached Android Profiler retest collected 1,784 frames but returned unavailable draw calls and zero batches, so the baseline marks both counters unverified. The Week 9 checklist includes the emulator exit-ticket figures. Moodle posting and showcase confirmation remain pending.

The Windows Editor Game View captured 7,186 active arena frames over 60.17 seconds at Low. Draw calls averaged 23.08 per frame (21–25). The Editor batch counter returned zero throughout. Android draw calls and a valid batch count remain open.

### Week 9 Lab B — final-sprint setup (12 November 2026)

The project owner excluded the live showcase, so this lab produced no showcase survey or ranked showcase fixes. Existing Week 8 peer feedback documents a request for Restart and an observation that the opening felt easy. Restart was implemented and the early waves were tuned before this lab. The CA3 targets use the measured performance baseline and resilience plan. The Async Pack 2 checklist records the 17 November deadline. The CA2 video plan covers the signed Android candidate from the launcher through a complete run and relaunch. Recording is pending.

### Week 10 Lab A — store assets and capture tooling (25 November 2026)

Started the store listing asset pass. The first promotional art draft used ImageGen. After owner feedback, replaced both assets with compositions of the original astronaut, moon-bat and deck sprites. Exported a 512×512 RGBA icon and 1024×500 RGB feature graphic. Prepared two 76-character short descriptions and a long description limited to the implemented arena loop, upgrades, settings and local storage. Added Development-only capture tooling that hides the runtime canvases and world health bar and exports a central 9:16 image. Android Development build dada9b08 verified the capture trigger. Saved five HUD-free RGB PNGs from the Pixel 8 emulator, then kept four distinct moments at 1080×1920. The final icon uses the exact owner-supplied astronaut portrait. Store asset dimensions, copy lengths and capture provenance are recorded in docs/store/asset-checklist.md. A two-second recognition response from another person and the Moodle post remain human activities.

### Week 10 Lab B — owner critique and adaptive launcher (25 November 2026)

Prepared icon, screenshot and copy pairs. The owner chose the automatic-fire screenshot first and short description B. Recorded these as owner preferences. Generated separate 432×432 launcher layers from the supplied portrait, with the full silhouette inside the central 264×264 area, and assigned the adaptive slots in Unity. The launcher label is now No Stars Remain. A connected Drive search did not find the survey file; the current count and raw CSV remain unverified.

### Three-weapon progression

Implemented the original Pistol, Laser Sword and Rocket Launcher plan alongside kill-based level-up choices. Added Damage Up, Speed Up and a rechargeable single-hit Shield. Choices pause the arena and preserve touch readability. The two-minute arena remains the initial balancing configuration. Android QA build 1759cd51 passed the local regression script for thresholds, choice/Back handling, unlocks, passives, area damage, automatic hits and Restart reset. The scripted kill credits are test inputs. Signed release verification follows.

Signed release dd2cd44e (0.9.0 / 6) passed APK signature, ARM64 IL2CPP and non-debuggable verification, then installed on the Pixel 8 emulator. A normal arena run reached five kills and selected Laser Sword successfully. Added release identity and screenshots to the arsenal QA folder. The existing asset-pack class lookup warning remains tracked.


### Combat balance — 25 November 2026

Moved player health to 100 and enemy spawn health to 30/45/60 across the three waves. Pistol, sword and rocket now have distinct two-digit base damage, with +20% Might ranks instead of flat +1 to all weapons. Paid pistol purchases add two base damage and stop at five ranks; legacy saves retain coins/rank while the effective bonus is capped. HUD previews use the combat calculation. The last-wave spawn interval is now 0.95 seconds, reducing the previous jump from 1.23 to 0.8. Runtime QA assertions passed for all three wave HP/contact outcomes. The signed 0.9.1 / 7 release efb9acb7 passed signer, ARM64 IL2CPP and non-debuggable verification and ran on the emulator.

### Week 11 Lab A — traces and resume robustness (25 November 2026)

Applied a shared ResumeGuard to the real wave spawner. Every pause source cancels its old wait before a fresh interval starts. Enemy hit feedback cancels and restores colour; fake purchase work now accepts a linked token and cannot award coins after cancellation. Save is flushed on all pause sources and reloaded before resume subscribers run. Loading and development screenshots deliberately remain able to finish while gameplay is paused; the audit records why.

Recorded a ten-second release Perfetto trace during a normal Wave 3 run after the background builds finished. App SurfaceFrame and CPU frequency tracks were unavailable. Used 549 app eglSwapBuffers entries to calculate 548 submission intervals: average 17.35 ms, nearest-rank p99 40.14 ms, maximum 51.30 ms, 12 intervals above 33.33 ms. These are emulator submission-cadence results, not physical thermal or GPU timing. A local plot, raw trace, SQL, CSV and summary are filed under docs/CA3/perf. Automatic approval review blocked opening the local trace in external Perfetto UI; explicit owner permission for that screenshot is pending.

Ran the six-row release resume tour and added clean instrumented Home, shade and active screen-lock retests. Home/shade held clock, HP, enemy count and audio pause state; process death changed PID and restored 270 coins into a fresh run. Emulator call commands did not create a reliable full-screen interruption, so the incoming-call row remains unverified. Audio checks cover engine state, not recorded speaker output.

AGI frame capture is unavailable on the emulator setup. The attached Unity Profiler fallback captured 577 frames from a separate synthetic 60-enemy Development fixture. Its draw counter was -1 (unavailable) and batch counter zero despite visible work; no zero-draw or batching improvement is claimed. The later upgrade-choice frames are paused and excluded from any sustained-performance claim. Render passes, measured overdraw and CPU-versus-GPU attribution remain open. The next investigation is the release pacing tail, rather than an invented GPU bottleneck. No Moodle post was made.


### Week 11 Lab A follow-up — Perfetto UI and measurement quality (25 November 2026)

Owner approved opening the trace in Perfetto UI. Saved genuine UI screenshots with a SQL-derived submission-interval track, clearly labelled rather than calling it a native SurfaceFrame track. Found eight screenshot processes in the original capture: 10 of its 12 >33.33 ms intervals overlapped their scheduled spans. This is a measurement confound, not proof that all spikes were caused by screenshots.

Repeated the release measurement in normal Wave 3 without screenshots, Logcat polling or input injection inside the ten-second window. The host GPU backend matched the earlier NVIDIA translator. A discarded headless SwiftShader startup could not initialize Unity; no measurement from that path was used. The accepted clean trace has zero screenshot processes and no nonzero trace error/data-loss stats. Its 449 submission intervals averaged 21.08 ms with nearest-rank p99 38.71 ms, maximum 51.18 ms and 11 intervals >33.33 ms. Different runs, upgrade choices and uncontrolled host load prevent claiming a controlled improvement; a host game was also visible at later inspection. These remain emulator results.

Inspected active frame 106 of the saved Android Development profile: 31.79 ms total, 25.02 ms inside FinishFrameRendering, 9.93 ms in presentation waiting and 2.60 ms in canvas overlay rendering. Exported the real inclusive CPU samples and a plot; nested marker times are not added. This provides a quantified rendering investigation for Lab B without inventing GPU timings, pass counts or overdraw. The native window-capture path returned the unrelated foreground game rather than Unity, so no false Profiler screenshot was retained. Official AGI documentation confirms emulators are unsupported. Real-call interruption and GPU-specific questions remain unverified. Prepared the exit-ticket text and screenshot locally; nothing was posted to Moodle.

### Week 11 Lab B - QA evidence pack (5 December 2026)

Created the CA3 QA test plan, performance baseline, ranked bug list and survey status in `docs/QA/`. Linked verified code 7 measurements and kept earlier regression results tied to their own builds. Added a ten-second Development frame sampler and cached the overlay's displayed mode values to avoid formatting the same text twice a second.

Verified the signed APK SHA-256 and inspected merged Android permissions. Documented local storage, the optional browser feedback link and the diagnostics settings. Disabled Engine Diagnostics in the project for the next build. The signed APK predates those changes.

ADB could not initialize its socket on this host. Matched Android before/after capture and the code 7 airplane-mode retest remain open. Pack 3 findings are pending the raw export.
