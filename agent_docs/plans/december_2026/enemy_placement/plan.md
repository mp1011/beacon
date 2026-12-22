---
status: Ready for Review
plan_order:
  - plans/december_2026/enemy_placement/01_place_and_save_enemies.md
  - plans/december_2026/enemy_placement/02_drag_and_delete_enemies.md
  - plans/december_2026/enemy_placement/03_snap_to_floor.md
  - plans/december_2026/enemy_placement/04_game_spawns_placed_enemies.md
---

# GOAL
Add an "Object Placement" mode to the level editor

# Acceptance Criteria
1. When "Object Placement" mode is selected, the user can choose from the main layer regions.
2. The right side contains a dropdown with the available enemy types and an "add" button which adds the enemy to the center of the visible area
3. The user can drag an enemy to a new location
4. On the right side is a "snap to floor "checkbox". If checked, the enemy will automatically move down to be placed on the nearest floor
5. The user can press "delete" to remove an enemy
6. When the map is saved, the enemy placements are saved within the region files.

# Decisions
Answered by the user on 2026-12-21:
- **The game is in scope:** placed enemies must also appear in the game, following region streaming.
- **Snap to floor is one editor-wide toggle, not saved.** It acts on an enemy when it is added or dropped. Ticking it, or editing tiles later, does not move enemies already placed.
- **Snap applies to every enemy type**, the flying JawBat included.
- **Enemies keep their world position**, like drawn tiles, when a region is moved, resized or deleted. Each is saved in the file of the main region that covers it. Those outside every region are not saved, and the status line counts them.

# Subtasks
In order; each depends on the ones before it, except that 04 needs only 01.
1. `01_place_and_save_enemies.md`: the mode, the region list, the dropdown and Add, saving (criteria 1, 2, 6)
2. `02_drag_and_delete_enemies.md`: selecting, dragging, deleting (criteria 3, 5)
3. `03_snap_to_floor.md`: the checkbox (criterion 4)
4. `04_game_spawns_placed_enemies.md`: the enemies in the game
