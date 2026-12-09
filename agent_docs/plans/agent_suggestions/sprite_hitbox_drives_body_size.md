---
status: Not Started
---

# Decide Whether Sprite Hitboxes Drive the Player's Body

## Goal
The player's collision box and the hitbox in its sprite sheet cannot disagree.

## Context
- `Player.Width`/`Height` are constants (12x24). `hero.pixels.json` also stores a hitbox per frame, but nothing reads it for drawing any more (`PlaceSpriteFrame` draws 1:1). No test keeps the two consistent.
- The shipped sheets now have hitbox heights from 24 to 32, which used to squash the art; sprites are now always drawn 1:1 (see `plans/december_2026/pixel_scaling/plan.md`).

## Requirements
1. Pick one: the body size stays code-owned and frame hitboxes are only a drawing anchor, or the current frame's hitbox (scaled) becomes the body size and the drawing scale becomes a per-sheet constant.

## Implementation Plan
Needs a user decision first.

## Testing Plan
Depends on the choice; either way a test fails when a frame's hitbox would stretch the art.

## Verification Plan
`dotnet test Beacon.slnx` green.
