---
status: Ready for Review
plan_order:
  - plans/december_2026/enemy_generalization/01_move_config_and_orc_stats.md
  - plans/december_2026/enemy_generalization/02_jawbat_stats_file.md
  - plans/december_2026/enemy_generalization/03_research_other_hardcoded_config.md
  - plans/december_2026/enemy_generalization/04_move_level_json_to_content.md
  - plans/december_2026/enemy_generalization/05_player_stats_file.md
  - plans/december_2026/enemy_generalization/06_enemy_tuning_consts_to_stats.md
  - plans/december_2026/enemy_generalization/07_knockback_consts_to_config.md
---

# GOAL
Stop hard coding enemy hitpoints and attack strengths, and centralize application configuration.


# Detail
- the file `src\Content\stamina_bands.json` will move to `src\Content\Config`
- rename and move `src\Content\orc.stamina.json` to `src\Content\Config\orc.stats.json` and rework the file so stamina is just one part of it
- build such a stats.json file for the jawbat
- move any hard coded configuration settings into one of these json files

# Research
See if we have any more hard coded game constants, or other json files (besides the sprite sheet json files) that are not part of the Content Folder, and decide with the developer what to do about them