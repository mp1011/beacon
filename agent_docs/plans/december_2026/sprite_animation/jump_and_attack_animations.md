---
status: Done
subtask_of: plans/december_2026/sprite_animation/plan.md
---

# GOAL
Implement the jump and attack animations for the player.

# Scope
- We don't need the player attack to be functional, we only need it to play the animation. Don't worry about input buffering, attack hitboxes, or any gameplay considerations.

# Acceptance Criteria
1. When the player jumps, play the jump animation.
2. While in the air, hold the animation at frame 3/4.
3. When the player lands from a jump, play frame 4/4 before returning to the idle animation.
4. If the player walks off a platform, play frame 3/4 of the jump animation.
5. When the player presses the attack button ("A" key), play the attack animation.

