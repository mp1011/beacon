---
status: Ready for Review
plan_order:
  - plans/december_2026/basic_enemy/01_orc_in_level.md
  - plans/december_2026/basic_enemy/02_orc_hurt_reaction.md
  - plans/december_2026/basic_enemy/03_orc_chases_player.md
  - plans/december_2026/basic_enemy/04_orc_attacks_player.md
  - plans/december_2026/basic_enemy/05_player_hurt_reaction.md
---

# GOAL
Implement basic enemy behavior.


# Context 
1. We created a DummyTestNPC, we can remove it. It can be kept for unit tests but doesn't need to appear in game.
2. A new sprite sheet, "orc", will represent the first enemy

# Out of Scope
- no hitpoints, neither player or the enemy will die
- no stamina mechanic

# Milestones
1. One orc enemy appears in the level, with gravity and background collision enabled. 
2. Enemy reacts to player attack. When player attack hitbox hits enemy, it goes into "hurt" animation with a short kickback
    - nothing happens upon the player and orc hitboxes colliding. Only the attack hitboxes colliding with the other's main hitbox matters.
3. Enemy has basic behavior.
    - this behavior will likely be rewritten later so don't overengineer it
    - orc will remain idle until player gets close (you decide what "close" means"), then it walks toward the player
    - orc will go into attack animation when near player
4. Player reacts to enemy attack
    - if enemy hitbox hits player, player will go into "hurt" animation
    - no HP or life is implemented in this stage. We're only looking for animations.