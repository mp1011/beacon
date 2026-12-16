---
status: Done
plan_order:
  - plans/december_2026/enemy_generalization/01_many_orcs_per_level.md
  - plans/december_2026/enemy_generalization/02_many_jawbats_per_level.md
  - plans/december_2026/enemy_generalization/03_enemy_type_registry.md
---

# GOAL
Avoid hard coding the Orc and Jawbat enemy and provide a way to have an arbitrary list of Enemy types.

# Decisions (interview, 2026-12-15)
- A level can hold many instances of each enemy type; enemies live in a runtime roster, not DI singletons.
- Kinds (C# class + behavior graph) stay in code; a content registry (`src/Content/Config/enemies.json`) maps types to a kind, stats file, sprite sheet and level markers.
- Each type declares its own ASCII character and bitmap colour; `N`/`J` and their colours keep working.
- `enemy_stamina_show.md` (stamina labels for every enemy) is folded into subtasks 01 and 02.