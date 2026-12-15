---
status: Not Started
---

# JawBat bite pacing

## Problem
The bite (`plans/december_2026/jawbat_enemy/05_bite.md`) has no cooldown or stamina cost. The bat climbs clear and bites again at once: a player who stands still is bitten about every 0.6 s.

## Proposal
Playtest after `jawbat_enemy/06_bump_and_recover.md`, whose bounce and Recover state space the bites out. If they are still too frequent, add a bite cooldown (as the orc's `CooldownBehavior`) or a stamina cost from a `jaw_bat.stamina.json`.
