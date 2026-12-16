---
status: Done
plan_order:
  - plans/december_2026/precomputed_light/01_world_wide_light_trace.md
  - plans/december_2026/precomputed_light/02_light_cache_file.md
  - plans/december_2026/precomputed_light/03_light_cache_build_step.md
---

# Precomputed Light

## Goal
The game never traces Beacon light at runtime in the world. Each Beacon's light is precomputed into a cache file at
build time, and the cache knows when any part of the map it depends on has changed. Walking between regions and
lighting a Beacon no longer pauses the game.

## Context
- Investigation: `agent_docs/plans/december_2026/initial_project/investigate_seamless_loading.md` ("Findings"). The
  pause on streaming is `StreamWorldRegions` re-running `TraceBeaconLight`: 11-55 ms per active Beacon on desktop JIT,
  roughly 10-50x more on the web build's Mono interpreter. About two thirds of it is building the 485x485 solid window
  with one `FindTileType` lookup per tile. Placing regions costs under 1 ms.
- `LightBeacon` also traces again, so lighting a Beacon hitches as well.
- Deep dives: `agent_docs/deep_dives/beacon_light.md`, `tile_regions.md` ("Streaming the world"),
  `world_map_editor.md` ("Loading in the game").

## Decisions (2026-12-16, user)
- **Build step.** A tool regenerates the cache before `Beacon.Web` builds. That catches every change: editor saves,
  hand edits, git pulls and tile sheet edits.
- **Fail loudly.** A missing or stale cache entry stops the world from loading, naming the Beacon, like a broken
  `.region` file. The world never falls back to tracing.
- **World only.** Test levels 1-3 keep tracing when they load: a one-time cost at warp, never mid-play.
- **Per-Beacon invalidation key:** a stable hash of (the Beacon's tile, a light version covering `FalloffRadius`,
  `RayCount` and the algorithm, and the solid bitmask of the Beacon's window over **every** world region). Solid is
  derived through the tile sheet's types, so a change to a region, `regions.json` or `tiles.pixels.json` invalidates
  exactly the Beacons whose light it could change.

## Subtasks
1. `01_world_wide_light_trace.md`: trace against every world region, build the solid window by copying regions, stop
   re-tracing on streaming.
2. `02_light_cache_file.md`: the cache file, a tool command that writes it, and the world loading it instead of tracing.
3. `03_light_cache_build_step.md`: regenerate stale Beacons automatically before `Beacon.Web` builds.

## Out of Scope
- Precomputing light for test levels 1-3.
- Light that changes at runtime other than a Beacon being lit (e.g. tiles destroyed in play).
