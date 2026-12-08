---
status: Not Started
---

# Animation editor: open any sprite sheet

## Goal
The animation editor can edit any sprite sheet, not only the hero's.

## Context
- The first version hard-codes `src/Content/hero.pixels.json` (`LocateHeroSheet`), as `plans/december_2026/animation_editor/plan.md` allowed. The image is the JSON's path with `.png`.
- `OpenAnimationDocument` already takes any path; only the choice of path is fixed.

## Requirements
1. A File > Open menu item (or a command-line path) chooses the JSON; the image beside it is loaded.
2. Opening with unsaved changes asks first, as closing does.

## Implementation Plan
Keep `LocateHeroSheet` as the default; add an open dialog in `EditorForm` that calls `OpenAnimationDocument` and replaces `SheetImage.Image`.

## Testing Plan
`OpenAnimationDocument` is already tested on a path; test any new path-choosing Command (e.g. image path from JSON path).

## Verification Plan
Open a copy of `hero.pixels.json` from another folder, edit, save; the copy changes and the original does not.
