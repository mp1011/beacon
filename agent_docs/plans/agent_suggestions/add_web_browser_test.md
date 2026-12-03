---
status: Not Started
---

# Add a browser test for the web host

## Goal
An automated check that the published web build sizes its view to the window on first load.

## Context
- `Program.Resize` works around an Emscripten GLFW quirk that no xUnit test can observe (see `agent_docs/deep_dives/camera_and_scaling.md`).
- No heavy tests are configured.
- Headless Chrome can load the publish folder through DevTools request interception, so no dev server is needed.

## Requirements
1. Load the published build at a device pixel ratio of 1 and check where the view is drawn, without resizing first.
2. Fail if the view is drawn at 1x in the bottom-left corner.

## Implementation Plan
Decide the tool (a script over the DevTools protocol, or Playwright) and register it as the heavy test.

## Testing Plan
The check must fail with the workaround removed and pass with it.

## Verification Plan
Both runs shown.
