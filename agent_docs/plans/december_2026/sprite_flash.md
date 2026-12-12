---
status: Done
---

# GOAL
When the player or enemy is hurt, have their pixels flash to communicate that they took damage.

# Detail
The precise detail of the effect is up to you, but it should involve a color transformation of the character's sprite that lasts about a second before fading back to the sprite's normal pixels.

# Decisions (interview, 2026-12-12)
- No single flash colour: each pixel's own colour is transformed.
- Transformation: **heat map** (brightness picks a colour from a dark red → orange → pale yellow ramp).
- Burst at full strength, then fade back to normal, 200 ms in all (was about 1 second; shortened after review, first to 400 ms).
- After review: the heat colours also cycle through one full turn of hue over the flash, in 8 steps.
- Same effect for the player and the orc.

# Research
- Hits are recorded by `HitOrcWithPlayerAttack` and `HurtPlayerWithOrcAttack` (both run by `ResolveAttacks`, before `UpdateView` in the same step).
- A raylib tint only multiplies, so it cannot remap by brightness. The sheets' alpha is 0 or 255, so drawing a recoloured copy of the sheet over the original with alpha `s` gives exactly `lerp(original, heat, s)`, with no shader.

# Context
- `src/Beacon.Core/Models/Animation/ActorSprite.cs`
- `src/Beacon.Core/Commands/Animation/AdvanceActorAnimation.cs` (steps both actors)
- `src/Beacon.Web/Commands/Rendering/LoadSpriteTextures.cs`, `DrawSpriteFrame.cs`

# Implementation Plan
1. `ActorSprite`: `HurtFlashStepsLeft` and a computed `HurtFlashStrength` (full, then linear fade), independent of the playing animation.
2. Both hit commands start the flash on the victim's sprite; `AdvanceActorAnimation` counts it down.
3. Web: `MapHeatColor` (pure colour → colour), a heat copy of each actor sheet made at load, drawn over the frame at the flash strength.

# Testing Plan
- Core: strength over the steps, countdown, both hit commands starting the flash, a new hit restarting it, a miss not starting it.
- Web: `MapHeatColor` (ramp ends, alpha kept, brightness only matters).
- The GPU draw itself is checked by eye.