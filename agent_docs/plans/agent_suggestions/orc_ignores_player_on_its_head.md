---
status: Not Started
---

# Orc ignores a player standing on its head

Since actor collision, the player can stand on the orc. The orc's box is 38 px tall and `DriveOrc.AggroRangeY` is 32 px (bottom to bottom), so a player on its head is out of range: the orc idles and cannot attack, which makes the head a safe perch.

Options: shake the player off (slide off the top), raise the vertical aggro range, or keep it as a feature.

Related: `agent_docs/plans/december_2026/basic_enemy/second_round/fsm_behavior.md`.
