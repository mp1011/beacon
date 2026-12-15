---
status: Not Started
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# GOAL
The JawBat spends a small amount of stamina to flap its wings. If it has no stamina left, it enters a "rest" state.

# Acceptance Criteria
- the jawbat gains a stats sheet in `src\Content\Config` with a stamina cost of 1 for flight
- add a new state "Rest" which occurs when Stamina is 0. This plays the "hurt" animation and the JawBat falls to the ground.
- it remains in this state until either the stamina recovers, or it is attacked by the player