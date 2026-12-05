# CA3 performance evidence

| Measurement | Device and build | Result |
| --- | --- | --- |
| Release frame submission intervals, normal late Wave 3 | Pixel 8 Android 16 emulator, signed 0.9.1/code 7, efb9acb7, High/Balanced, render scale 1.0 | Mean **21.08 ms**, p99 **38.71 ms**, max **51.18 ms**, 11 of 449 intervals above 33.33 ms. [Clean Perfetto trace and method](../CA3/perf/perfetto-2026-11-23.md) |
| Heavy frame CPU timings, synthetic 60-enemy fixture | Same emulator, Development code 7, 6f48de21, High/Balanced | Active frame 106 lasted **31.79 ms**. Inclusive markers include FinishFrameRendering **25.02 ms** and canvas overlays **2.60 ms**. [Unity Profiler capture and AGI limitations](../CA3/perf/agi-2026-11-23.md) |
| Memory footprint | Same emulator, Week 8 signed code 5, 49ea902f, five-minute capture | **409,367 KiB total PSS**, **476,768 KiB RSS**. Current-build PSS pending. [Memory output](../CA3/qa/pss-five-minutes.txt) |
| GC allocation per frame | Code 7 | Comparable active Wave 3 value pending. |
| Thermals | Pixel 8 emulator | Android thermal trends and physical sustained performance remain open. [Week 7 emulator soak](../CA2/baseline/thermal-soak/README.md) |

## Fix verification

| Candidate | Before | After |
| --- | --- | --- |
| QA-01 · Late-wave pacing | Release p99 38.71 ms on code 7, from EGL submission intervals. Development sampler baseline pending. | Comparable Development capture pending. A/B the arena's post-processing independently of the overlay change. |
| QA-02 · Redundant mode label refresh | The build 6f48de21 heavy frame spent 2.60 ms in the full canvas overlay marker. Code inspection found the mode label formatted every 0.5 seconds even when the displayed values had not changed. | Source now refreshes that label only when the displayed values change, plus initial setup. Display behavior and frame-time delta still need device verification. |

Build the baseline and each candidate as Development APKs with identical sampler instrumentation. Use the same device, tier, frame cap, render scale and Wave 3 route. Capture three consecutive 10-second active windows and record their `[FT]` lines with the build ID and versionCode. Cool the device equally before each run and keep screenshot and profiler capture separate from timing. The sampler excludes paused and loading intervals, starts over at each wave boundary and is installed only in Development players. Release Perfetto intervals and Development Unity samples report different points in the frame pipeline.
