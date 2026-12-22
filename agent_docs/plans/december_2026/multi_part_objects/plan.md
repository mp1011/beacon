---
status: Ready for Review
---

# GOAL
Allow an Actor to be built from multiple sprites, and use this for the Beacon object.

# Context
- the Beacon sprite has been broken into two parts: "base" and "crystal"

# Acceptance Criteria
1. The Beacon object has two sprites: one for the base, one for the crystal
    - the draw order is Crystal > Base
2. When the Beacon is not lit, the Crystal does not animate and remains on the first frame


# Interview decisions (2026-12-22)
- **Part position:** each part has an offset from the actor's position, set in code. The Beacon's position is its base's foot; the crystal is at (-1, -48) from it, which reproduces the old one-piece sprite exactly.
- **Placement:** Beacons stay where they were: the tile is still at the crystal, where the light is traced from. `beacons.json` and `beacons.light` do not change.
- **Lighting area:** one box around both parts' hitboxes.
- **Lit loop:** bright frames 2-4 only; frame 1 is shown only while unlit.

# Research
- `beacon.pixels.png` now has an opaque magenta background, unlike the other sprite sheets. Tile sheets already have magenta cleared at load (`HideTransparentColor`, `LoadTileImage`), so the Beacon sheet gets the same.
- The World Map Editor draws the Beacon from the same sheet, by the removed `idle` animation, so it must draw the parts too.
- With the parts in place the draw order makes no visible difference: the art does not overlap.

# Implementation Plan
1. `SpritePart` (an `ActorSprite` and an offset) and `IMultiPart` (a position and its parts, back to front; `PartsBox` is the box around them).
2. `LevelBeacon` is an `IMultiPart` of `Base` then `Crystal`; its box is `PartsBox`.
3. `ActorSprite.LoopStartFrame`: the frame a looping animation wraps to.
4. `SelectBeaconAnimations` holds an unlit crystal on frame 1 and loops a lit one from frame 2.
5. `PlaceSpriteFrame` / `DrawSpriteFrame` take an offset; `DrawSpriteParts` draws any `IMultiPart`.
6. World Map Editor: `WorldImages.BeaconParts` in place of `BeaconFrame`.

# Testing Plan
Unit tests with hand-built sheets for each step above; no test pins a value of the shipped sheet.
