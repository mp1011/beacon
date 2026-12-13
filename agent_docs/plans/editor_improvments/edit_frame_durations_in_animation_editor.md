---
status: Not Started
subtask_of: plans/editor_improvments/plan.md
---

# Edit frame durations in the Animation Editor

## Goal
Set the sheet, animation and frame durations from the Animation Editor instead of editing the JSON by hand.

## Context
The editor already reads, saves and previews all three levels (`AnimationDocument`, `FormatAnimationJson`, `EditorState.FrameMilliseconds`); see `agent_docs/deep_dives/animation_editor.md`. Its preview uses a WinForms timer, too coarse to show durations of one or two steps accurately.

## Requirements
1. Each of the three durations can be set and cleared, and a change marks the document unsaved.
