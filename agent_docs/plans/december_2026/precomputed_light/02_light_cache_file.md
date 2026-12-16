---
status: Done
subtask_of: plans/december_2026/precomputed_light/plan.md
---

# Light Cache File

## Goal
Lighting a Beacon in the world is instant: every Beacon's light comes from a precomputed cache file built into the
game, and the world refuses to load if the cache does not match the map.

## Context
- Depends on `01_world_wide_light_trace.md` (solid window over all regions).
- See the parent plan's Decisions for the per-Beacon key and the fail-loudly rule.
- `LightBeacon` traces again today; `StartLevel` traces too. `LightMap.Windows` holds one `LightWindow` (485x485
  floats, about 940 KB raw) per active Beacon.
- The web build is browser-wasm: the hash must be stable across runs and platforms and available there
  (`string.GetHashCode` is randomized; SHA-256 or `System.IO.Hashing` are candidates; check browser-wasm support).
- `LoadWorld` embeds world files via `Beacon.Web.csproj` (`World/*.json`, `World/Regions/*.region`).
- Existing tools live under `tools/`; Core holds shared readers/writers (`ReadRegionTileMap`/`WriteRegionTileMap`).

## Requirements
1. A binary format with its own magic and version, read and written by Core Commands: per Beacon, its tile, its key,
   and its window's path lengths. Store only what the light reaches; measure and record the file size for the
   shipped world in the plan's notes.
2. A command-line tool (e.g. `tools/Beacon.LightBaker`) that loads the saved world from `src/Content/World`, traces
   every Beacon and writes `src/Content/World/beacons.light`. Write via a temporary file and move, like `.region` saves.
3. `Beacon.Web` embeds the file; `LoadWorld` reads it and, for each Beacon in `beacons.json`, recomputes its key and
   compares. A missing file, a missing Beacon or a mismatched key fails the load with a `FormatException` naming the
   file and the Beacon's tile.
4. In the world, `StartLevel` and `LightBeacon` build `LightMap.Windows` from the cached windows of the active Beacons
   and never call the tracer. Test levels 1-3 still trace.
5. The shipped `beacons.light` is generated and committed (by the user) alongside the world files.
6. `beacon_light.md` and `world_map_editor.md` ("Loading in the game") describe the cache.

## Implementation Plan
Core: a key Command (hash of tile, a `LightVersion` constant, and the solid bitmask from subtask 1), a writer and a
reader for the format, and a `LightCache` Model the light Commands consult in the world. Leave the choice between
the cache and the tracer to one place, so levels keep tracing.

## Testing Plan
- Write then read a cache of two Beacons: tiles, keys and every path length come back equal (unreached tiles infinite).
- The reader rejects another magic or version, and a truncated or overlong file, with `FormatException`.
- The key changes when a solid tile inside a Beacon's window changes, when the Beacon moves or `LightVersion` changes,
  and does not change when a tile outside its window changes.
- Loading a world whose cache misses a Beacon, or holds a stale key, throws naming the Beacon; a fresh cache loads.
- In a loaded world, lighting a Beacon fills `LightMap` with its cached window without calling the tracer (e.g. a
  cached window with deliberately distinctive values shows up unchanged).
- Test levels still trace (an existing level test stays green).

## Verification Plan
`dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh` pass. Run the tool, publish and serve: light the
second Beacon with no hitch. Edit a region in the World Map Editor near a Beacon, save, rebuild without running the
tool: the game reports the stale Beacon at load.

## Research
- `TraceBeaconLight` holds the tracer in a private method and writes straight to `LightMap`, so a cache cannot be built
  from it without changing game state. The ray walk moves to `TraceLightWindow`, which takes a solid window.
- The world is told from a level by `ReferenceEquals(tileMap.Regions, world.Loaded)`. Only the new `LightActiveBeacons`
  needs that for light: in the world it takes windows from `LightCache`, otherwise it runs `TraceBeaconLight`.
- `LoadWorld` must check the cache after `ParseWorld` (which fills `WorldStreaming.Regions` and the Beacons).
- The embed uses a wildcard (`World\*.light`), so a missing file is reported by the load, not by MSBuild.
- `SHA256.HashData` is available on browser-wasm.
- Core Commands keep file IO out of Core, so the tool owns the reading and writing of files, with its own test project.

## Results
- `beacons.light` for the shipped world: 222,738 bytes for two Beacons (2026-12-16), against about 940 KB each raw.
- `LightBeacon` and `StartLevel` go through `LightActiveBeacons`; the tracer moved to `TraceLightWindow`.
- Not verified: the Verification Plan's publish-and-serve checks (serving is user-only). `dotnet publish` succeeded.
