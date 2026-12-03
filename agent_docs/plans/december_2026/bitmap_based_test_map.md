---
status: Blocked - User Input Required
---

# GOAL
We currently have a way to create test maps from a text file. Add the ability to create a test map from a 16 color bitmap.

This does not remove the ability to portray test maps as text files.

# How it works
- one pixel = one tile
- color of pixel determines tile
    - (128,0,0) = solid
    - (0,0,0) = background
    - (0,128,0) = player start
    - (0,0,128) = npc start

# Manual Verification
- let the user press "1" or "2" to warp to a lavel
    - 1 = src\Beacon.Web\Levels\level01.txt
    - 2 = src\Beacon.Web\Levels\level02.bmp

# Research
- `level02.bmp` is a 1024x1024, 4 bits per pixel, uncompressed (`BI_RGB`), bottom-up Windows bitmap with the standard 16 colour palette. It holds 3042 solid pixels within x 0..84, y 0..63, one player start at (12,28) and one NPC start at (19,25).
- Core is platform-free and the web host has no `System.Drawing`, so the bitmap is decoded by hand in Core, where it can be tested without a browser.
- The text parser's rules (exactly one player start, at most one NPC start, NPC defaults to the player, unknown content is an error) apply to bitmaps too.
- Warping reloads a level at runtime, so state that was only ever initialised once must be reset: `Collision.IsGrounded` and the NPC's jump timer.

# Context
- `src/Beacon.Core/Commands/Level/ParseLevelMap.cs` - text parser
- `src/Beacon.Web/Program.cs` - loads the embedded level at start-up
- `src/Beacon.Web/Commands/Loop/RunFrame.cs` - already has four dependencies

# Implementation Plan
1. Core `ParseBitmapLevelMap`: bitmap bytes to `TileMap`. Only 4 bpp uncompressed is accepted.
2. Core `InputState.RequestedLevel`; `PlaceOnTile` clears grounded; `SpawnActors` restarts the NPC jump timer.
3. Web `LoadLevel`: level number to embedded file, parser, spawn, camera. Used by `Program.Main` and by warping.
4. Web `ReadKeyboardInput` latches keys 1 and 2; `WarpToRequestedLevel` consumes the request.
5. Web `RunDueSteps` groups the step loop so `RunFrame` stays at four dependencies.

# Testing Plan
- Core: parser tests over bitmaps built in the test; reset tests; `level02.bmp` settles its actors like `level01.txt`.
- Web: `LoadLevel` loads each embedded level; `WarpToRequestedLevel` consumes a request.
- Manual (user): the key presses themselves and the drawing, which need a browser.

# Outcome
- Implemented as planned, plus `RequestLevelFromKeys` so that the key mapping is testable without raylib.
- 146 light tests pass (135 Core, 11 Web), the build has no warnings and the Release publish succeeds.
- The NPC on level 2 starts on a ledge and drops one tile within its first second, walking toward the player.
- Not verified in a browser (the dev server is the user's to run): the real key presses, the warp in the running game and how level 2 looks.
- `02_project_structure.md` was regenerated with the new files added to a temporary git index, because the script only lists files git knows about.
- Heavy tests: none configured.

## Blocked — Needs User Input
`scripts/work_dot_bat/run-checks.sh --skip-tests` fails on the Duplication Check only: 3 duplicated 8-line blocks (baseline 1). The two new ones are `global using` lines shared by `src/Beacon.Web/GlobalUsings.cs` and `tests/Beacon.Web.Tests/GlobalUsings.cs`; the new tests need every one of those imports. This is the same kind of overlap as the Core one already in the baseline.

Options:
1. (Recommended) Accept it: `scripts/work_dot_bat/check-duplication.sh update --allow-regression`.
2. Ask for the duplication to be removed another way.
