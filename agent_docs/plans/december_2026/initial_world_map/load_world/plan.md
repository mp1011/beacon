---
status: Done
plan_order:
  - plans/december_2026/initial_world_map/load_world/01_start_in_world.md
  - plans/december_2026/initial_world_map/load_world/02_stream_regions.md
---

# GOAL
When the game starts, spawn the player near the first saved Beacon, and load maps from the saved regions


# Acceptance Criteria
1. The existing test maps can be accessed by pressing 1, 2, or 3, but the game by default will launch to the real world map.
2. The player begins at the location of the first saved Beacon
3. The region which contains the first Beacon is loaded
4. As the player moves, regions will be loaded or unloaded as the player gets near
    - pick an approach that won't cause a region to repeatedly load and unload if the player move back and forth between the "loading seam"

# Decisions (from the 2026-12-16 interview)
- **Source:** the game loads the World Map Editor's saved files (`src/Content/World/regions.json`, `beacons.json`, `Regions/*.region`), embedded in the web build like the levels. There is no HTTP fetching.
- **Beacons:** every Beacon in `beacons.json` is placed. The first one, where the player spawns, starts lit; the rest start unlit. Beacons in regions that are not loaded stay in the world. Their light stops at the solid space outside the loaded regions.
- **Spawn:** the player appears on the first Beacon's tile, standing on the ground below it, the way a level's Spawn tile is used.
- **Streaming:** distance with hysteresis. A region loads when the player is within L tiles of its rectangle and unloads only beyond U > L tiles (about one screen width and two screen widths).
- **Return key:** 0 reloads the world and respawns the player at the first Beacon, as on a fresh launch.
- **Enemies:** none in the world for now.

# Subtasks
- `01_start_in_world.md`: launch into the world at the first Beacon, with key 0 returning there (criteria 1–3).
- `02_stream_regions.md`: load and unload regions near the player (criterion 4).