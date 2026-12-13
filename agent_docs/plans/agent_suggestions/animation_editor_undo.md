---
status: Cancelled
---

# Animation editor: undo

## Goal
Ctrl+Z undoes the last edit in the animation editor (and Ctrl+Y redoes it).

## Context
- Every edit is one drag: `BeginDrag` records the frame as it was (`DragState.StartFrame`), so a drag is a natural undo step.
- Today a mistaken edit is undone only by closing without saving or by `git checkout` of the JSON.

## Requirements
1. Each finished drag that changed a frame is one undo step, remembering the animation and frame index.
2. Undo shows the frame it changed.

## Implementation Plan
An undo stack Model of (animation, index, before, after) pushed by `EndDrag` when before != after; `UndoEdit`/`RedoEdit` Commands.

## Testing Plan
Through the Commands: a drag then undo restores the frame and selects it; redo reapplies; a click that changed nothing adds no step.

## Verification Plan
`dotnet test tests/Beacon.AnimationEditor.Tests`; in the tool, drag an edge, Ctrl+Z, see it return.

# CANCELLED
Justification: not required
