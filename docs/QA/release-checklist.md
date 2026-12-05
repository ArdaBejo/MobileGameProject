# Week 12 Lab A · Android release rehearsal

Source candidate **1.0.0 (versionCode 8)**. The most recent verified signed binary is still **0.9.1 (code 7, efb9acb7)**. [Signed code 7 identity](../CA3/qa/w11/release.json)

| Check | Source value and evidence |
| --- | --- |
| Version | Project set to **1.0.0 / 8**. Highest previous versionCode in the verified project releases was 7. |
| Signing | Custom release keystore selected in source. Final APK acceptance requires the signer SHA-256 to match the verified code 7 APK. |
| Release profile | Android Release disables development, profiler connection, deep profiling and debugging. Capture and frame sampler have runtime Development gates and are not serialized into the game scenes. |
| Navigation | Menu, Game, and Result expose no Quit/Exit action. About closes with the on-screen Back control or the existing Escape/Back binding. |
| About | Main-menu About reports app version, build ID, device, OS and Unity. The signed build command embeds the UTC build date and Git revision in the existing panel. The APK still needs a device check. |
| Permissions | Code 7 requested INTERNET, VIBRATE and the app-scoped receiver permission. Inspect the new merged manifest and installed package before recording final values. [Permission audit](../privacy-statement.md) |
| Target API | Unity Target API on Automatic, with Android 17 (API 37.0) the highest installed platform on the workstation. Minimum API remains 26. The Google Play floor for new phone apps and updates is API 36 at review time. Confirm the final APK's effective target. [Google Play policy](https://support.google.com/googleplay/android-developer/answer/11926878) |
| Icon | Project uses the configured Week 10 adaptive foreground and background. Verify the signed candidate on the launcher. [Existing artwork and evidence](../CA3/qa/arsenal/README.md) |

Use **Tools → Distribution → Build Final Signed APK** with Android Release active. The build command uses IL2CPP ARM64, an APK output, and no Development options. Output is `Builds/Final/NoStarsRemain-1.0.0-arm64.apk`. Build metadata stamps are embedded in the binary and the source asset is restored after the build. A `+dirty` Git label indicates build-relevant working tree changes.

| Final device evidence | State |
| --- | --- |
| APK size, SHA-256 and signer | Pending signed build |
| Two Android installs, package flags, permissions, and cold starts | Pending device tests. [Performance evidence](performance.md) |
| About, launcher icon, resume and Back | Pending runtime tour |
| Playthrough of up to 90 seconds | Pending capture of the signed APK |
