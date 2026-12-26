---
status: Done
plan_order:
  - plans/december_2026/tools/map_hot_reload/01_reload_map_edits.md
  - plans/december_2026/tools/map_hot_reload/02_keep_progress.md
---

# GOAL
Allow an updated map to be loaded while the game is running, keeping the player in their current position.


# Acceptance Criteria
1. During gameplay, the user can press Alt + M to hot reload the world map
    - help text for this shows on the bottom
2. When the map is hot reloaded, the player will start at the same world position as when the command was pressed
    - all beacons which exist in both the original and new world map will preserve their lit status from when the command was pressed
    - however enemies and player health can be reset