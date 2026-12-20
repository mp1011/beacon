---
status: Not Started
---

# JawBat sight near the Beacon

## Goal
A JawBat in a low Dark Level keeps chasing a player it has noticed.

## Context
- With the shipped values, `jawbat.stats.json` has `aggroRangeY` 80 and `heightAbovePlayer` 40, and Dark Levels 0 and 1 have `sightMultiplier` 0.5 (`dark_level_bands.json`). The scaled vertical range, 40 px, equals the chase height.
- `deep_dives/enemy_behavior.md` asks for a vertical range comfortably larger than the chase height, or the bat drops the chase on arriving. The flap bobs a few pixels around its target.
- Found by reading the values while doing `plans/december_2026/dark_levels/03_speed_and_sight.md`; not reproduced in play.

## What to look for in a playtest
- Stand in Dark Level 0 or 1 (near a Beacon) and let a JawBat notice you, then move so it has to follow.
- Does it lock on and swoop, or flicker between hovering and chasing, dropping the chase as it reaches its height above you?
- Settled if it chases steadily: cancel this suggestion. If it flickers: tune `aggroRangeY` or `heightAbovePlayer` in `jawbat.stats.json`, or scale only the horizontal range for flyers.

## Recommendation
Play it first. If the bat flickers between hovering and chasing, either tune the values or scale only the horizontal range for flyers.
