---
status: Done
---

# GOAL
Add a standalone tool to tweak the parameters of an animation.

# Detail
- to be located in tools\Beacon.AnimationEditor
- still .NET, using whatever project type is simplest for a windows application
- follows the same coding guidelines as the rest of the project

# Scope
- the purpose of the tool is to edit the json files that contain animation information.
- currently the only example is `src\Content\hero.pixels.json`, for the first iteration of the tool it's okay to simply hard-code that this is the animation to change

# UI
- display one frame of animation, scaled up so its easier to place the borders
- scaling must have any anti-aliasing. We're expecting a grid of pixels
- top menu bar:
    Select Animation (choose which animation to edit, such as "idle" or "walk")
    Select Frame (user can also press left/right to go to previous or next frame, wrapping from 0)
    Edit (choose which part to edit)
        None
        Region
        Hitbox
        Origin
    Animate?
        - if checked, cycles through frames
        - automatically sets "Edit" mode to "None"
    Save (writes current valuse to the json)

# Editing
- in Region edit mode, draw a border around the cell. Let the user drag any side of this border to grow or shrink the cell region
- in Hitbox edit mode, the user can click the hitbox to move it to another location, or drag one of the four corners to resize it
- in Origin edit mode, the user clicks on the desired origin location


# Interview decisions (2026-12-06)
- Framework: WinForms (`net10.0-windows`, native MenuStrip, nearest-neighbor scaling).
- Dragging the region's left/top edge keeps the hitbox and origin on the same sheet pixels (their region-relative numbers are adjusted).
- Free editing: no enforcement of `ShippedSpriteSheetTests` rules (12x24 hitbox, feet height); the tests catch a bad save.
- The view shows the region's pixels only (no surrounding sheet).
- Defaults taken: "must have any anti-aliasing" read as "must *not*"; Animate plays at the game rate (1/6 s a frame); only variant 0 is edited, other variants are written back unchanged.

## Research
- Core already has the data types and reader: `SpriteFrame(PixelRect Region, PixelRect Hitbox, PixelPoint Origin)` and `ParseSpriteSheet`. The editor references `Beacon.Core` and reuses them, so the editor and the game cannot disagree on the format.
- Points are grid intersections, not pixel centres (origin `16,48` sits on the bottom edge of a 48-high region), so every mouse position is rounded to the nearest grid line, not floored.
- `hero.pixels.json` is LF, 4-space indented, with `"name":` and `[` on separate lines; the writer reproduces that exactly so an unedited save is byte-identical.
- PixelSnap (`tools/Beacon.PixelSnap`) is the pattern for a tool: Commands/Models folders, a `*Registration` composition root, its own test project with an architecture test linking `ArchitectureRules.cs`.

## Implementation Plan
- `tools/Beacon.AnimationEditor` (WinExe, `net10.0-windows`, `UseWindowsForms`), references `Beacon.Core`.
- Models/Editing: `EditorState` (the one registered Model: document, animation name, frame index, edit mode, animating, dirty, drag, image size), `AnimationDocument`, `EditMode`, `DragHandle`, `DragState`; Models/Viewing: `FrameView` (scale + screen position of sheet pixel 0,0).
- Commands/Files: `LocateHeroSheet`, `OpenAnimationDocument`, `FormatAnimationJson`, `SaveAnimationDocument`.
- Commands/Navigation: `SelectAnimation`, `StepFrame` (wraps), `SetEditMode` (stops animating), `ToggleAnimation` (sets mode None).
- Commands/Editing: `FindDragHandle` (also drives the cursor), `BeginDrag`, `ContinueDrag`, `EndDrag`.
- Commands/Viewing: `FitFrameView` (integer scale, centred, with a margin so edges can be grabbed; fixed during a drag), `DrawFrameView` (nearest neighbor, checkerboard behind transparency, overlays), `DescribeFrame` (window title / status text).
- Views: `EditorForm` + `PixelCanvas` — thin wiring of menus, keys, mouse and a 1/6 s timer to the Commands.

## Testing Plan
- `tests/Beacon.AnimationEditor.Tests` mirrors the tool; architecture rules as for PixelSnap.
- Format: the shipped `hero.pixels.json` parsed then formatted is the same text; an edited frame shows its new values.
- Save: writes the file and clears Dirty; reopening it gives the edited frame.
- Navigation: step wraps both ways; select animation resets to frame 0; animate sets mode None; choosing a mode stops animating.
- Editing (through `BeginDrag`/`ContinueDrag` with screen points and a known `FrameView`): each region edge grows/shrinks the region, left/top keep hitbox and origin on the art; hitbox move and each corner resize; origin click snaps to the nearest grid intersection; points away from any handle start no drag; edits set Dirty; clamping to the image and to 1 px minimum.
- Draw: render a synthetic sheet into a Bitmap; each scaled source pixel is exactly its source colour (no blending at block borders); the hitbox outline and region border appear where `FrameView` maps them.
- The form's wiring is not unit tested; verified by running the tool.

## Review feedback (2026-12-08)
- While animating, the origin stays at the same place on screen in every frame, using the first frame's position (and scale) as the basis: `ChooseFrameView`, tested by `ChooseFrameViewTests`.
