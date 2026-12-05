---
status: Not Started
---

# Decide Whether Sprite Hitboxes Drive the Player's Body

## Goal
The player's collision box and the hitbox in its sprite sheet cannot disagree.

## Context
- `Player.Width`/`Height` are constants (12x24). `hero.pixels.json` also stores a hitbox per frame, but it is only used to work out the drawing scale (`PlaceSpriteFrame`). `ShippedSpriteSheetTests` keeps the two consistent (whole multiple, same on both axes).
- If frames ever get different hitbox sizes (crouching, attack lunges), the drawing scale would change per frame and the art would resize.

## Requirements
1. Pick one: the body size stays code-owned and frame hitboxes are only a drawing anchor, or the current frame's hitbox (scaled) becomes the body size and the drawing scale becomes a per-sheet constant.

## Implementation Plan
Needs a user decision first.

## Testing Plan
Depends on the choice; either way a test fails when a frame's hitbox would stretch the art.

## Verification Plan
`dotnet test Beacon.slnx` green.
