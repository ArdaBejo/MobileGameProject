# No Stars Remain privacy and data use

Reviewed 5 December 2026 for Android sideload release **0.9.1 (versionCode 7, build efb9acb7)**. [Signed build identity](CA3/qa/w11/release.json)

| Question | Game behavior |
| --- | --- |
| What does gameplay collect or share? | Gameplay and preferences are stored locally. The game code has no account, ads, cloud save, multiplayer, or gameplay-telemetry upload. The optional About → Feedback link, when configured, opens Google Forms in the browser. Sending feedback is a separate action. |
| What is stored? | Android PlayerPrefs stores coins, pistol upgrade rank, music and volume, accessibility choices, performance mode, and device-tier override. The app writes `telemetry.log` under `Application.persistentDataPath` and mirrors diagnostics in Android Logcat. Events include version, build ID, device model, OS, tier, a random per-session ID, and gameplay outcomes. Development screenshot captures can also save PNGs to the app's files directory. |
| Why? | Preferences and the wallet persist between launches. Local diagnostics help with QA and balancing. A developer can manually export diagnostics for coursework. |
| Is it optional? | Local saves and event logging run automatically during ordinary play. Feedback and development screenshot capture are optional. |
| Is data encrypted in transit? | Gameplay has no in-app upload. When present, the feedback link opens an HTTPS address handled by the browser. |
| How can it be deleted? | Clear the app's storage or uninstall it to remove the app's local saves, preferences and files. Manually exported copies and feedback submitted through Google Forms are managed separately. |

`aapt dump permissions` on the signed APK reported `INTERNET`, `VIBRATE`, and the app-scoped signature permission `com.ardabecanim.mobilegame.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION`. Vibration supports optional hit feedback. The app-scoped permission protects dynamically registered internal receivers. The Internet permission is present in the merged manifest. Offline gameplay was exercised on code 5, and the same check is open on code 7. [Offline QA evidence](CA3/qa/test-plan.md)

The project uses Unity, Input System, TextMesh Pro and Adaptive Performance. Unity Analytics, Ads, and Cloud Diagnostics reporting are set to off in the project configuration. Engine Diagnostics is a separate setting. It was enabled in the project configuration inspected alongside code 7, and binary network behavior was not captured. The source now disables Engine Diagnostics for the next build. Check the rebuilt APK's effective configuration and runtime traffic before making a store-wide data collection declaration. [Unity Diagnostics settings](https://docs.unity.com/en-us/engine/6000.5/manual/unity-editor/editor-settings-reference/comp-manager-group/diagnostics-settings)
