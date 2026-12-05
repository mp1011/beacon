---
status: Not Started
---

# Align the Jump and Attack Frames With the Floor

## Goal
The hero's art does not shift vertically by accident when jump or attack animations are first used.

## Context
- Frames are drawn by their origin. Idle (`16,48`) and walk (`16,46`) put the feet 2 px above the origin.
- Jump and attack still use `16,48`. Their lowest opaque rows end at 44, 40, 35, 44 (jump) and 43 (attack), so attack would float 3 px.
- Some of the jump rows' variation is probably the intended leap in the art, on top of the body's own movement.

## Requirements
1. Attack feet draw at the same height as idle feet.
2. Jump frames have origins chosen by eye against the body's movement.

## Implementation Plan
Set the origin y per frame in `hero.pixels.json` (attack: `45`).

## Testing Plan
Extend `ShippedSpriteSheetTests.IdleAndWalkFramesPutTheirFeetAtTheSameHeightFromTheOrigin` to the attack frames.

## Verification Plan
`dotnet test Beacon.slnx` green; check both animations in the browser.
