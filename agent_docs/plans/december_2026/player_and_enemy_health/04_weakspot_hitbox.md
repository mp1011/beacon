---
status: Done
subtask_of: plans/december_2026/player_and_enemy_health/plan.md
---

# GOAL
Replace the "secondary hitbox" concept with two distinct hitboxes:
- damage_hitbox
- weakspot_hitbox 

# Out of Scope
- handling of weak spots is not implemented in this task.

# Acceptance Criteria
1. The existing json files are updated to rename `secondary_hitbox` to `damage_hitbox`
2. The orc enemy sprite sheet adds a `weakspot_hitbox` around the character's head
3. When hitboxes are displayed, show weakspot hitboxes colored green

# Research
- `secondary_hitbox` is read by `ParseSpriteSheet`, placed by `PlaceSecondaryHitbox` (attacks and hitbox view) and edited by the Animation Editor. It is in `hero`, `hero2` and `orc` JSON.
- `FormatAnimationJson` writes only the fields it knows, so the editor must learn `weakspot_hitbox` or a save drops it.

# Context
- `src/Beacon.Web/Commands/Rendering/ListHitboxViewBoxes.cs`, `tools/Beacon.AnimationEditor/Commands/`

# Implementation Plan
1. Rename the secondary hitbox to the damage hitbox (code, JSON, docs).
2. Add `SpriteFrame.WeakspotHitbox`, parsed from `weakspot_hitbox`; one `PlaceFrameHitbox` places either box.
3. Hitbox view lists weakspot boxes in green.
4. Animation Editor: Weakspot Hitbox edit mode (green); save, status bar, drag and Delete support it.
5. Add head boxes to every orc frame.

# Testing Plan
- Red-green on parsing, the hitbox view and the editor Commands with hand-built frames.
- No test pins content values: the orc head boxes are checked by overlaying them on the art.
