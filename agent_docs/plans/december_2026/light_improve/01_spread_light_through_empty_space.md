---
status: Done
subtask_of: plans/december_2026/light_improve/plan.md
---

# Spread Light Through Empty Space

## Goal
Light from a Beacon spreads through the empty tiles around it. A room behind a doorway fills with roughly even light instead of streaks and dark pockets. Each room further from the Beacon is darker than the one before. Enemies' dark levels, the kill radius and repulsion follow, because they read the same light value.

## Context
- Parent plan: `agent_docs/plans/december_2026/light_improve/plan.md` (see DECISIONS). The spread value becomes the canonical light value of an empty tile, for both shading and gameplay.
- Current pipeline: `agent_docs/deep_dives/beacon_light.md`. `TraceLightWindow` writes shortest traced path lengths into `LightWindow.PathLengths`, and `MeasureLightDistance` reads them for empty tiles through `LightMap.PathLengthAt`. `TraceBeaconLight` (in levels) and `BakeLightCache` (the world's cache) both build windows.
- `RepelEnemyFromBeacon` needs the light distance to rise away from the light. Diffusion keeps that gradient, but it becomes shallow inside rooms.
- Solid tiles are out of scope. They keep their straight-line distance until subtask 02.
- `dark_level_bands.json` stays as it is (the user will retune it). Tests must not pin values from content JSON files, including the new tuning file.

## Requirements
1. After tracing, a diffusion pass spreads light over each Beacon window's empty tiles. Light never passes through a solid tile.
2. The window still stores an equivalent distance in tiles, so `MeasureLightDistance`, `MeasureTileBrightness`, `FindDarkLevel`, `KillEnemyNearBeacon` and `RepelEnemyFromBeacon` keep their interfaces and their units.
3. In a closed room holding the Beacon, light is close to even across the room.
4. A room reached only through a narrow opening is darker than the Beacon's room, and rooms in a chain get darker in order.
5. The light distance never decreases away from the Beacon along an open path, so repulsion still finds a way out.
6. A tile that no light can reach (sealed off from the Beacon) stays dark (+∞).
7. The tuning values (absorption, stopping rule, intensity→distance mapping) live in a Content config file, loaded like the others in `src/Content/Config/`.
8. `ComputeBeaconLightKey.LightVersion` is raised and `beacons.light` is rebaked, so `LoadWorldTests` passes against the new cache.
9. The rebaked cache size and the trace + spread time per Beacon are measured and written in the deep dive. If the cache grows past a few MB, quantize the stored lengths (with a format version bump). If the spread costs much more than the trace in a test level, make it faster (multigrid or a convergence bound).
10. The design docs (`tiles_and_light/readme.md` and `monster_difficulty_scaling/readme.md`) describe the light value as spread light, not the shortest path. `deep_dives/beacon_light.md` describes the new pass.

## Implementation Plan
- Add a `SpreadLightWindow` command that runs on a `LightWindow` and its solid window after `TraceLightWindow`, wired into both `TraceBeaconLight` and `BakeLightCache`, so levels and the world cache agree.
- Seed: convert the traced lengths to an intensity with the configured curve (unreached = 0). Diffuse: relax each empty tile toward the average of its empty 4-neighbours, minus absorption, holding the traced direct light as a floor or source term. Convert back to an equivalent distance with the inverse of the curve. The exact scheme is the implementer's choice, as long as the requirements hold.
- Add the tuning to the light key (or raise `LightVersion` whenever it changes, and say so in the deep dive) so that changing the config invalidates the cache.

## Testing Plan
All tests use synthetic text levels, and their expectations are relative (darker than, near-equal to, never less than), so they hold for any sensible tuning.
- Closed room: the spread distance at the far corner of a room holding the Beacon is within a small ratio of its value near the Beacon, which is closer than the old traced lengths gave.
- Doorway: the mean light distance in a side room behind a one-tile opening is greater than in the Beacon's room.
- Chain: in three rooms linked by openings, the mean distance rises from room to room.
- Wall: two empty regions separated by a solid wall: the side without the Beacon stays at +∞.
- Gradient: along a corridor leading away from the Beacon, the distance never decreases. `RepelEnemyFromBeacon` pushes an enemy in that corridor away from the Beacon.
- Agreement: `TraceBeaconLight` and `BakeLightCache` give the same window for the same Beacon.
- Cache round trip: `WriteLightCache` / `ReadLightCache` keep the spread values (quantized within tolerance, if quantization is added).

## Verification Plan
- `dotnet build Beacon.slnx` (rebakes `beacons.light` through the build step).
- `dotnet test Beacon.slnx`: all pass, including `LoadWorldTests` against the rebaked cache.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- The user serves the web build and checks by eye that rooms fill evenly and darken room by room.
