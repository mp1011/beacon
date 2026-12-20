---
status: Not Started
---

# JawBat bite pacing

## Problem
The bite (`plans/december_2026/jawbat_enemy/05_bite.md`) has no cooldown or stamina cost. The bat climbs clear and bites again at once: a player who stands still is bitten about every 0.6 s.

## What to look for in a playtest
- Let a JawBat reach you and stand still for 10 seconds.
- Count the bites. With the bounce and Recover from `06_bump_and_recover.md`, are they spaced enough to react to (roughly one every 1.5 s or more), or still back to back?
- Settled if the spacing is fair: cancel this suggestion. If it is still relentless, take the cooldown or stamina cost below.

## Proposal
Playtest after `jawbat_enemy/06_bump_and_recover.md`, whose bounce and Recover state space the bites out. If they are still too frequent, add a bite cooldown (as the orc's `CooldownBehavior`) or a stamina cost from a `jaw_bat.stamina.json`.
