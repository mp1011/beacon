---
status: Ready for Review
subtask_of: plans/december_2026/beacon/plan.md
verification: manual
---

# Several Beacons per level, active and inactive

## Goal
A level can hold several Beacons, each either active (glowing animation, emits light) or inactive (idle animation, no light). The Light Test Map (level 3) shows a second, unlit Beacon further down the hallway, where it is dim but not black.

## Context
- Parent: `plans/december_2026/beacon/plan.md` (acceptance criteria 4 and 5). Depends on `01_beacon_sprite.md`.
- Today a level has exactly one Beacon: `TileMap.BeaconTile` (about 25 references across src and tests), `B` in text maps (`ParseLevelMap`), (128,128,0) in bitmap maps (`ParseBitmapLevelMap`). `TraceBeaconLight` traces one Beacon into `LightMap` (a dense window around it); `MeasureLightDistance` uses straight-line distance to that Beacon for solid tiles; orc stamina bands read light distance. Read `agent_docs/deep_dives/beacon_light.md` first.
- Level 3 is `src/Beacon.Web/Levels/level03.txt`: 160 tiles wide, Beacon at x=2, falloff radius R = 120 tiles.
- Decisions: existing Beacon markers (`B`, (128,128,0)) mean **active**. Add a marker for an inactive Beacon (suggest `b` in text maps and one new bitmap colour; document it). Combined light: a tile's light distance is the minimum over all active Beacons (path length for empty tiles, straight-line for solid tiles). An inactive Beacon contributes nothing. A level with no active Beacon is entirely dark.
- Re-tracing during play is subtask 04's need: make the trace a command that can be rerun over the current set of active Beacons (it will be called again when a Beacon is lit).

## Requirements
1. `TileMap` holds a list of Beacons (tile + active flag + its own sprite state) instead of the single `BeaconTile`; parsers fill it from both map formats; the old "at most one" rule goes.
2. Light combines over all active Beacons as stated above; with one active Beacon every current light value is unchanged.
3. Each Beacon plays `glowing` when active and `idle` when inactive, and all Beacons are drawn.
4. Level 3 gets a second, inactive Beacon about 70–90 tiles right of the first, in the hallway (so it is visibly dim but not black).
5. Docs: `beacon_light.md` (pipeline, markers, "Not yet done" list), `01_overview.md` current state.

## Implementation Plan
- Generalise the trace to accumulate the minimum path length from each active Beacon. The simplest correct approach is a light window covering all active Beacons' reach (or one window per Beacon combined on lookup); pick the one that keeps the web build's trace cost reasonable and note the cost in the deep dive.
- Keep existing light tests passing with one Beacon; replace `BeaconTile` uses mechanically.

## Testing Plan
- Parser tests: a text map with `B` and `b` yields two Beacons with the right tiles and active flags; same for a bitmap with both colours.
- Light tests: with two active Beacons, a tile nearer the second gets the second's distance (min); with the second inactive, the tile's distance is the first's; with none active, every empty tile is unreached.
- Animation selection: an active Beacon's sprite plays `glowing`, an inactive one `idle`.
- Manual: level 3 shows the second Beacon as the idle (dull) crystal in a dim stretch of hallway.

## Verification Plan
- `dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests` pass.
- Manual in browser: levels 1–3 look lit exactly as before around the first Beacon; level 3's second Beacon is dull and its surroundings are not brighter than before.

## Manual Verification
1. Publish and serve (user only), open level 3 (Light Test Map).
2. The first Beacon at the left glows as before and the hallway around it is lit exactly as before.
3. Walk right about 80 tiles: a second Beacon shows the dull `idle` crystal (not animated) in a dim, not black, stretch of hallway; its surroundings are not brighter than the plain falloff from the first Beacon.
4. Levels 1 and 2 look lit exactly as before around their one active Beacon.
