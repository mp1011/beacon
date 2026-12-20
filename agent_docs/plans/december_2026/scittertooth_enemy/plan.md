---
status: In Progress
---

# GOAL
Implement a new enemy, the Scittertooth.

# Context
- sprite sheet: `src\Content\scittertooth.pixels.png`

# Acceptance Criteria
1. An enemy test map for ScitterTooth is available (see `agent_docs\plans\december_2026\scittertooth_enemy\enemy_test_map.md`)
2. The ScitterTooth enemy is completely functional in game.
2. The enemy behaves according to "State Behavior" (see below)

# State Behavior
General Behavior:
    - the Scittertooth does not walk off ledges. It will either pause before it reaches the edge or turn around. It can still be pushed off.
    - striking the Scittertooth's weak spot will cause it to recoil, potentially pushing it off a ledge
    - it it slow to change direction, which must be considered in its ledge avoidance logic

1. Idle
    - alternates between standing still and randomly pacing back and forth
    - Transitions:
        - Chase, when player is in range
2. Chase
    - moves in the direction of the player
    - if a ledge is reached, it remains stationary at the ledge
    - Transitions:
        - Idle, if player moves away
        - Bite, if player is close
        - Fireball, if player is far
3. Bite
    - standard attack
    - enemy doesn't move while attacking
4. Fireball
    - shoots a small, horizontal fireball which explodes on impact with the background or player
    - the player can avoid this by crouching

# Difficulty Scaling
- Tweak the monster's stamina scaling so the following are true:
- Dark Level 0 and 1 - monster won't chase player and will only bite if the player comes close
- Dark Level 2 - monster chases player, but won't have stamina for fireball attack
- Dark Level 3 - monster can use fireball attack sparingly
- Dark Level 4 - monster can use fireball attack often