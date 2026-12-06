---
status: Cancelled
---

# Draw the Hero From the 1:1 Snapped Sheet

## Goal
The game loads `src/Content/hero.pixels.png` (128x192, one pixel per art pixel, 25 colors) instead of the 1024x1536 `hero.png`, so the hero is crisp, true pixel art that matches the world's pixel grid.

## Context
- Made by `tools/Beacon.PixelSnap` (`agent_docs/deep_dives/pixel_snap.md`): size 8, offset 7,7. The grid offset means art pixel column `i` covers source x `7 + 8i`, so source coordinates map to snapped ones as `(s - 7) / 8`, not `s / 8`. Check the frame cells (256x384 source, 32x48 snapped) still fall on whole snapped pixels.
- `hero.json` regions, hitboxes and origins are in source pixels (`agent_docs/deep_dives/sprite_animation.md`); `ShippedSpriteSheetTests` requires hitboxes to be whole multiples of the player's 12x24. At 1:1, the 96x192 hitboxes become 12x24.
- Coordinate with `sprite_origin_collision` and the in-flight sprite_animation work.

## Requirements
1. `Beacon.Web` embeds and draws `hero.pixels.png`; `hero.json` describes it in snapped pixels.
2. The hero looks the same size in game, without blur.

## Implementation Plan
Either rewrite `hero.json` in snapped pixels, or keep it in source pixels and add a sheet scale. Prefer the rewrite: no scale anywhere.

## Testing Plan
`ShippedSpriteSheetTests` against the new JSON: every region lies within 128x192, hitboxes are whole multiples of 12x24 and equal on both axes.

## Verification Plan
`dotnet test Beacon.slnx` green; the user checks the idle hero in the browser.

# CANCELLED
Justification: already done
