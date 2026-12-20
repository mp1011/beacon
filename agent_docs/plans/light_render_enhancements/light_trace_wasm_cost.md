---
status: Not Started
subtask_of: plans/light_render_enhancements/plan.md
---

# Measure the light work that is left in the browser

## Goal
Know how long the web build spends on Beacon light when it loads a test level (warp keys 1 to 3) and when it reads the world's light cache, and act on it if it is noticeable.

## Context
- `plans/december_2026/precomputed_light` (Done) moved the world's light into `beacons.light`: `LightActiveBeacons` takes each Beacon's window from `LightCache` and never traces in the world. `LoadWorld` reads the file once through `LoadLightCache`.
- Test levels 1 to 3 still trace on load (`LoadLevel` then `StartLevel` then `LightActiveBeacons` then `TraceBeaconLight`, which now also runs `SpreadLightWindow`). `LightBeacon` in a level re-traces too. A trace was 11-55 ms per Beacon on desktop JIT before the spread pass, and the web build's Mono interpreter has no AOT, so it may be 10-50x slower.
- The browser also does `LoadLightCache.Execute`, which reads every Beacon's window and recomputes each key from `BuildSolidWindow`, once at world load. That cost was never measured in the browser.

## Requirements
1. Measure in the published build, with a `Stopwatch` logged to the console: (a) loading test level 2 or 3, (b) `LoadLightCache` at world load.
2. If either is over roughly 200 ms, pick a mitigation: for levels, WASM AOT or a smaller window; for the cache read, skip recomputing keys in the browser (the build step already guarantees freshness) or read lazily.

## Testing Plan
The existing `TraceBeaconLightTests`, `SpreadLightWindowTests` and `LoadLightCacheTests` keep the results the same. The measurement itself is a manual browser check.
