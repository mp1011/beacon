---
status: Done
plan_order:
  - plans/december_2026/dark_levels/01_dark_level_bands_and_hud.md
  - plans/december_2026/dark_levels/02_defense_and_stamina_recovery.md
  - plans/december_2026/dark_levels/03_speed_and_sight.md
  - plans/december_2026/dark_levels/04_respawn.md
  - plans/december_2026/dark_levels/05_level_zero.md
---

# GOAL
Implement Dark Levels

# Reference
- agent_docs\documentation\design_documents\monster_difficulty_scaling\readme.md
    - see "Dark Levels"

# Acceptance Criteria
1. The file `src\Content\Config\stamina_bands.json` is renamed to `dark_level_bands.json` and given six values
2. The HUD shows the current "Dark Level" by rendering five crystals and turning one of them dark for each level
3. The monster scaling rules specified in the reference document are implemented, INCLUDING respawn.

# Technical Detail
- the "Dark Level" is calculated by finding the light level in the tile that the player's origin occupies, and looking up which band matches