---
status: Done
verification: manual
---

# Check the web view's window scaling

## Goal
The 320x180 view fills the window at the largest integer scale, centred, as `agent_docs/deep_dives/camera_and_scaling.md` describes.

## Context
- Seen while verifying `agent_docs/plans/december_2026/player_entity_abstraction.md`: in headless Chrome (1280x720 window, SwiftShader) the Release publish draws the view at 1x in the bottom-left corner.
- The build of commit `a86eb2a` does the same, so it predates that plan.
- Not checked in a headed browser; it may be specific to headless Chrome.

## Requirements
1. Confirm in a normal browser whether the view is scaled and centred.
2. If it is not, fix it.

## Implementation Plan
Reproduce first. Start with `main.js`'s `resize`, `Program.Resize` and `DrawToWindow`.

## Testing Plan
Observe the canvas at two window sizes; any logic extracted from the fix gets an xUnit test.

## Verification Plan
A screenshot of the published build showing the view centred and scaled.

## Outcome
- Scope changed by the user's request: the view now fills the window's width or height (fractional scale), centred on the other axis, replacing the largest-integer-scale Goal above.
- The 1x bottom-left drawing reproduced on first load at a device pixel ratio of 1; resizing the window afterwards hid it. Fixed in `Program.Resize` (see `agent_docs/deep_dives/camera_and_scaling.md`).
- Agent checks used headless Chrome on the Release publish: 1280x720, 1000x900, 1920x400, 320x180, and 1000x900 at ratio 1.5.
- The user checked by hand and confirmed it works correctly (2026-12-03).
- `FitViewToWindow` has an xUnit test. The `Program.Resize` fix has no automated test; the user waived an integration test for it.
