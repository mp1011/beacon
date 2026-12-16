---
status: Done
subtask_of: plans/december_2026/initial_project/plan.md
---

# GOAL
Determine if its practical to load new areas without a noticable frame rate drop. Presently, the game pauses a moment while a new area loads.

We could possibly load new areas a little at a time instead of in a single frame.
# Findings (2026-12-16)
Measured with a throwaway desktop (JIT, Release) benchmark on the shipped world. The web build runs on the Mono
**interpreter** (no `RunAOTCompilation`), which is typically 10-50x slower than these numbers.

| Step of one streaming transition | Desktop JIT |
|---|---|
| `PlaceNearbyRegions` / `PlaceTileRegions` (incl. id validation) | 0.02-0.6 ms |
| `TraceBeaconLight`, one active Beacon | 11-55 ms |
| ...of which: building the 485x485 solid window (235k `FindTileType` calls) | ~32 ms |
| ...of which: 20,571 rays | the rest (small here, because the world is small and mostly "outside") |

- **The pause is the light re-trace, not the region load.** `StreamWorldRegions` re-traces every active Beacon whenever
  the loaded set changes. `FalloffRadius` is 240 tiles, so each trace builds a 485x485 window and casts 20k rays. Cost
  grows linearly with active Beacons, and the ray part grows as the world gets more open space.
- Streaming saves little today: `WorldStreaming.Regions` already holds every decoded region in memory, and lookups go
  through the cell index whatever is placed.
- Unloaded regions are solid to light, so the light currently depends on where the player stands (a 20-tile load radius
  against a 240-tile falloff).

## Options, cheapest first
1. **Trace light against every world region, not the loaded ones.** Then streaming never re-traces, and the pause on
   streaming disappears. Light changes only when a Beacon lights. Also fixes the quirk above.
2. **Build the solid window by copying each overlapping region's tiles into a solid-filled array** instead of a lookup
   per tile. Roughly two thirds of today's trace cost, and it helps Beacon lighting too.
3. **Time-slice the trace** (N rays per step, swap in the new `LightMap` when done) for what remains, e.g. lighting a
   Beacon. Single-threaded wasm rules out a background thread without enabling wasm threads.
4. **Try AOT** (`RunAOTCompilation`) as an experiment: a big speedup for compute loops, at the cost of build time and
   download size, and it may interact with the `-O1` emcc workaround.

Not measured in a browser: no agent runs the game. A `Stopwatch` log around `StreamWorldRegions` in the web build would
confirm the interpreter numbers.
