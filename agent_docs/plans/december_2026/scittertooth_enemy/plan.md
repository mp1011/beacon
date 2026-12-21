---
status: Done
plan_order:
  - plans/december_2026/scittertooth_enemy/01_in_test_map.md
  - plans/december_2026/scittertooth_enemy/02_idle_movement.md
  - plans/december_2026/scittertooth_enemy/03_chase.md
  - plans/december_2026/scittertooth_enemy/04_bite.md
  - plans/december_2026/scittertooth_enemy/05_fireball.md
---

# GOAL
Implement a new enemy, the Scittertooth: a ground enemy that paces, chases, bites up close and shoots fireballs from afar, and gets more dangerous with the Dark Level.

# Context
- Enemy sheet: `src\Content\scittertooth.pixels.png` (`idle`, `walk`, `attack`, `hurt`, `dead`; 32px cells). It has no fireball or turn animation.
- Projectile sheet: `src\Content\fireball.pixels.png` (`small_flying`, `small_impact`; the large ones are not used).
- How enemies work, and the steps for adding a kind: `agent_docs\deep_dives\enemy_behavior.md`.
- Names: class `Scittertooth`, type and kind `scittertooth`.

# Acceptance Criteria
1. An enemy test map for the Scittertooth is available at `/enemy_test/Scittertooth` (see `enemy_test_map.md`), with ledges to test on.
2. The Scittertooth is completely functional in game: it can be hit, stomped, recoiled, killed and respawned.
3. It behaves according to "State Behavior" and "Difficulty Scaling" below.

# State Behavior
General:
- It does not walk off ledges, but can be pushed off. Knockback and the Beacon's push ignore ledges.
- It is slow to change direction: it speeds up and slows down gradually, so it slides before reversing. Ledge avoidance brakes early to allow for this, at every speed multiplier.
- Only a weak spot hit makes it recoil; there is no random pain chance. Every animation it can be hit in has a weak spot, including `idle`.
- Its body is solid to the player and can be stomped, as the Orc's. Touching it does no damage.

1. Idle
    - Alternates between standing still and randomly pacing. At a ledge it pauses or turns around.
    - To Chase, when the player is in sight.
2. Chase
    - Moves toward the player. At a ledge it waits there.
    - To Idle if the player leaves its sight, Bite if they are close, Fireball if they are far.
3. Bite
    - Standard attack; it stands still.
4. Fireball
    - Used when the player is 5-10 tiles away, roughly level, with no solid tile between them. It stands still.
    - Plays `attack` with a longer windup and its bite hitbox off, then releases a small horizontal fireball.
    - The fireball explodes on a solid tile or the player. It passes through enemies, and the sword does nothing to it.
    - The player can avoid it by crouching, once its height is adjusted (see Decisions).

# Difficulty Scaling
- Level 0: the existing rule stays. No stamina, no attacks, pushed away from the Beacon.
- Level 1: does not chase; bites only if the player comes close.
- Level 2: chases and bites. Its stamina cannot reach the fireball's cost.
- Level 3: a fireball about every 3.5 seconds.
- Level 4: two quick shots, then one about every 1.5 seconds.

# Starting Values
All in `src\Content\Config\scittertooth.stats.json`, to be tuned in game.
- 40 hitpoints (so it respawns from level 3), bite damage 5, fireball damage 4.
- Sight 10 tiles to each side.
- Maximum stamina 200, recovery 20 per second; bite costs 30, fireball 100.

# Decisions
- **Chase is gated by sight, not stamina.** The shared multipliers in `dark_level_bands.json` stay as they are; the Scittertooth's stats file may override the sight multiplier per Dark Level.
- **Fireball height is left to the user.** It is a stats value starting at the mouth. The mouth is lower than the crouching player's 24px hitbox, so crouching is expected not to work until the user adjusts it.
- **Placement:** enemy test map only. The user places it in the world.
- **Out of scope:** pathfinding, the large fireball, the three test levels.

# Subtasks
1. `01_in_test_map.md`
2. `02_idle_movement.md`
3. `03_chase.md`
4. `04_bite.md`
5. `05_fireball.md`
