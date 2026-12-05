# CA3 QA test plan

The latest signed APK is **0.9.1 (versionCode 7, build efb9acb7)**. The primary test device was the Pixel 8 Android emulator (Android 16, API 36). See the [APK identity and SHA-256](../CA3/qa/w11/release.json) and the [Week 11 interruption matrix](../CA3/qa/resume-tests.md). Earlier build results are identified in the table so they can be repeated on the final candidate.

| Scenario | Procedure and expected result | Device and build | Result and evidence |
| --- | --- | --- | --- |
| Resume and background | Home for 30 s, return, and Resume. The run stays paused until Resume, and timers restart once. Repeat with notification shade and screen lock. | Pixel 8 emulator, code 7, efb9acb7 and instrumented 6f48de21 | Pass for the exercised paths. [Week 11 results](../CA3/qa/resume-tests.md) |
| Incoming call | Receive and answer a call during play, end it, and return. Check state, audio, and one timer restart. | Pixel 8 emulator, code 7, efb9acb7 | Open. The simulated call left gameplay visible. [Call evidence](../CA3/qa/w11/call-active.png) |
| No network | Cold launch in airplane mode, enter the arena, and toggle airplane mode mid-run. Menu and arena remain usable. | Pixel 8 emulator, code 5, 49ea902f | Pass on code 5. Code 7 airplane-mode retest open. [Week 8 evidence](../CA3/qa/test-plan.md) |
| Rotation | Request landscape while in the arena. Game and HUD stay portrait. | Pixel 8 emulator, code 7, efb9acb7 | Pass. [Rotation evidence](../CA3/qa/w11/rotation.png) |
| Battery Saver | Toggle system Battery Saver in High FPS play. Verify the cap and overlay update and recover. | Pixel 8 emulator, code 5, 0cdfdb9f | Pass in the QA build. Code 7 retest open. [Battery Saver log](../CA3/qa/qa-battery-logcat.txt) |
| Low RAM | Request memory trim, switch apps, and return. If killed, reopen and check persistent progress. | Pixel 8 emulator, code 5, 49ea902f and code 7, efb9acb7 | Code 5 trim passed. Code 7 forced background process death reopened Menu with the saved wallet in a fresh run. [Trim test](../CA3/qa/test-plan.md) · [Code 7 restart](../CA3/qa/resume-tests.md) |
| Cold start | Force-stop, launch using Android activity timing, and verify Menu accepts input. | Pixel 8 emulator, code 5, 49ea902f and code 7, efb9acb7 | Code 5 launches took 1,048 ms and 8,993 ms at the activity layer. Code 7 reached Menu after process death. [Week 8 timings](../CA3/qa/test-plan.md) · [Code 7 Menu](../CA3/qa/w11/death-menu.png) |
| Warm start | Recreate the activity with the process retained and record Android's launch classification and timing. | Pixel 8 emulator, code 5, 49ea902f | A Home relaunch took 193 ms and was classified HOT. An attempted WARM launch returned UNKNOWN. WARM timing remains open. [Startup notes](../CA3/qa/test-plan.md) |
