---
status: Not Started
subtask_of: plans/light_render_enhancements/plan.md
---

# Measure the Beacon light trace in the browser

## Goal
Know how long `TraceBeaconLight` stalls level loading in the interpreted WASM build, and act on it if it's noticeable.

## Context
- From `plans/december_2026/light_mechanic_phase1`. A trace is about 10.3k rays over a 245×245 window, roughly 25 ms under JIT (desktop tests). The web build has no AOT, so it may be one to two orders of magnitude slower.
- It runs once per level load (startup and the 1/2 warp keys).

## Requirements
1. Measure one trace in the published build (e.g. a `Stopwatch` logged to the console while loading level 2).
2. If it is over roughly 200 ms, choose a mitigation: WASM AOT, fewer rays with a gap fill, or spreading tracing over frames.

## Testing Plan
The existing `TraceBeaconLightTests` keep the results the same. The measurement itself is a manual browser check.
