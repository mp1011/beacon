---
status: Ready for Review
---

# GOAL
Add a new tile collision type which acts as a floor, but the player can pass through otherwise.

# Acceptance Criteria
1. In `src\Content\tiles.pixels.json`, add a new option for type: "platform"
    - i have applied this to tile DG, which we'll use for testing
2. In the World Map Editor, when in "Tile" mode, replace the right side with a grid of available tiles, so the user can choose which type of tile to draw
3. In game, the player can land on a Platform tile and it will be treated as ground. However, a player won't collide with a platform tile from the side
4. If the player is on a platform tile, they can fall down through a platform by holding down while jumping.

## Research
- `tiles.pixels.json` already marks DG `platform`; `ParseTileSheet` rejects that, which fails 8 shipped-content tests.
- Every collision, sight and light check asks for `TileType.Solid`, so a new type is passable to all of them by default.

## Context
- `Commands/Movement/MoveWithTileCollision.cs`, `SeparateBodies.cs`, `StartPlayerJump.cs`
- World Map Editor: `PaintTiles`, `DrawWorldView`, `RenderWorldOverview`, `OpenWorld`, `Views/EditorForm.cs`

## Implementation Plan
1. `TileType.Platform`, parsed from `"platform"`.
2. `FindPlatformTops`: platform tiles whose top edge lies in a span of pixel rows. A body lands or rests on one only
   when moving down with its bottom at or above that edge, so sides and undersides never block.
3. `Collision.OnPlatform`, and `DropThroughPlatform`: a jump press while crouching there moves the player down 1 px.
4. Editor: `EditorState.TileSheet`/`SelectedTile`, a palette that replaces the settings panel in Tiles mode, and
   drawing of any tile id.

## Testing Plan
Unit tests on the Commands above, over hand-built maps; no test reads the shipped sheet's values.

## Decisions
- Platforms hold every actor, not just the player.
- Platforms let light and sight through.
- Standing partly on solid ground, down and jump does nothing.
