# CA3 ranked bug list

Rankings use the documented runs and source inspection. Survey frequency will be added when the exported responses are available.

| ID | Severity | Frequency | Reproduction | Device and versionCode | Status and resolution |
| --- | --- | --- | --- | --- | --- |
| QA-01 | S2 · Major | 11 of 449 submission intervals above 33.33 ms in one clean capture | Play to late Wave 3 on High/Balanced and record a ten-second Perfetto capture without screenshots. | Pixel 8 emulator, code 7, efb9acb7 | In progress, 5 December. Isolate post-processing in matched runs. Capture and p99 in [performance.md](performance.md). |
| QA-02 | S2 · Major | Source refreshed an unchanged mode label every 0.5 s during sampled arena play. The impact on p99 is unknown. | Keep one tier and mode in the arena. Inspect mode-label formatting and the overlay CPU markers. | Pixel 8 emulator, code 7, Development 6f48de21 | Source change ready, 5 December. Verify the label on startup and mode/Battery Saver changes, then measure the candidate's effect. [Performance evidence](performance.md) |
| QA-03 | S3 · Minor | Observed on both recorded code 7 cold launches | Cold-launch the sideloaded APK and inspect Unity Logcat for the Play Asset Pack Manager class lookup. | Pixel 8 emulator, code 7, efb9acb7 | Open. Menu and gameplay still load. [Known issue](../../KnownIssues.md) · [Code 7 log](../CA3/qa/w11/release-logcat.txt) |

## Coverage and regression checks

The incoming-call row is open for a real call on Android. The emulator attempt established a coverage gap, and player impact is unknown. Android GPU passes, overdraw and draw-call totals also need usable counters. The past Battery Saver bug is fixed in the code 5 QA retest and still has a final-build regression check. [Resume matrix](../CA3/qa/resume-tests.md) · [GPU investigation](../CA3/perf/agi-2026-11-23.md) · [Battery Saver evidence](../CA3/qa/test-plan.md)
