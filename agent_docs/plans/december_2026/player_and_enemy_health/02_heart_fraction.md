---
status: Done
subtask_of: plans/december_2026/player_and_enemy_health/plan.md
---

# GOAL
Allow hearts in the HUD to represent 10 player hitpoints, and represent fractional hearts with darker shades of red 

# Acceptance Criteria
1. The player starts with 30 hitpoints which displays as three full hearts.
2. Each heart represents 10 hitpoints.
3. If the player's health is not a multiple of ten, the last non-empty heart is colored according to the remainder. Change the red pixels of the heart image to progressively fade from red to black
4. A heart with no hitpoints left is drawn with the `heart_empty` region.

# Context
- `src/Beacon.Core/Commands/Hud/LayOutHud.cs`, `src/Beacon.Web/Commands/Rendering/LoadSpriteTextures.cs` and `DrawHud.cs`

# Research
- `heart_full` has three opaque colours: red (252,64,53), a cream highlight and a navy outline. Only the red fades.
- Alt + minus / plus still steps health by 1 (now one hitpoint), so each shade can be checked by hand.
- The fade is linear: a heart holding n of its 10 hitpoints keeps n/10 of its red.

# Implementation Plan
- Core: `PlayerVitals` 30/30 and `HitpointsPerHeart`; `HudPiece.MissingHitpoints`; `LayOutHud` draws a heart per 10 maximum hitpoints.
- Web: `FadeHeartRed` colour command; `LoadSpriteTextures` uploads a faded HUD copy per missing count; `DrawHud` picks the copy.

# Testing Plan
- Unit tests for `LayOutHud` (heart count, full / part / empty) and `FadeHeartRed`.
- Texture upload and drawing call raylib, so they need a manual look in the browser.