---
status: Done
---

# GOAL
Let animation cells define a secondary hitbox. It's first use case will be the player's sword for attack animations

# Acceptance Criteria
1. A cell can define a "secondary_hitbox", using the same logic as the regular hitbox
    - this is optional and only needs to be defined for "attack" and "crouch_attack"
2. When hitboxes are displayed in game, the secondary hitbox displays in red
3. The animation editor supports picking "secondary hitbox" as one of the edit options

# Research
- `ParseSpriteSheet`/`SpriteFrame` (Core) are shared by game and editor, so the field starts there.
- The art is drawn scaled by `PlaceSpriteFrame` (frame hitbox to body size). The secondary box must use the same scale and mirroring to stay on the art.
- `DrawHitboxView` is raylib calls only, so the choice of boxes and colours needs its own Command to be testable.
- In both attack animations the slash is on frame 3 of 4.

# Context
- Open questions, decided: only the strike frame of each attack gets a box (values measured from the art, to be tuned by eye). In the editor a missing box is created by dragging, and Delete removes it. No gameplay reads the box yet.

# Implementation Plan
1. `SpriteFrame.SecondaryHitbox` (optional, region-relative), read from `"secondary_hitbox"`.
2. `PlaceSecondaryHitbox` (Core): the box in world pixels.
3. `ListHitboxViewBoxes` (Web): body box in magenta, secondary in red; `DrawHitboxView` draws them.
4. Editor: `SecondaryHitbox` edit mode (create, move, resize, remove), drawing, status line, save, region-edge shifting.
5. Add the boxes to the hero sheets.

# Testing Plan
- Parsing: a frame with and without the key; a malformed value throws.
- Placement: world rectangle facing right, mirrored, and scaled.
- Hitbox view: the listed rectangles and colours, off and on.
- Editor: handles, drags, removal, saved JSON, pixel colours, status text.
- Shipped sheets: both attacks have a secondary hitbox inside the region.

# Manual Verification
Not yet seen in the browser (the dev server is the user's to run).
1. Publish and serve, press Alt+H, attack standing and crouched, facing both ways: a red box shows on the slash.
2. In the Animation Editor, choose Edit > Secondary Hitbox: drag to create, move and resize; Delete removes; save.

No heavy test: none is configured.
