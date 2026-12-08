---
status: Done
---

# GOAL
Integrate additional player animations.

# Context
New animations are here: `src\Content\hero2.pixels.png`

# Acceptance Criteria
1. An Actor can have its animations defined in multiple sprite sheets
    - "hero" and "hero2" files both apply to the player
2. The animation editor has a way to choose the file being editted
    - if there are unsaved changed, the user is prompted to save them or discard them
3. The user can press Down while on the ground to enter the crouching animation
    - the animation remains on frame 3/4 as long as down is pressed
4. if the user is crouching an attacks, the "crouch_attack" animation is played
5. The player cannot move while crouched but they can change direction
6. If the user was going right and then turns left, or vice versa, the "turn" animation is played

# Out of Scope
- there is a "hurt" animation but we won't be implementing it yet

# Research
- The `turn` art starts facing right and ends facing left, so it is mirrored by the facing the turn started from.
- The committed `hero.pixels.json` (and `hero2`) put the origin on the hitbox bottom, with regions off the 32 px grid. Three tests still expected the old 2 px offset and grid and failed before this work; they are updated to the data.

# Decisions (recommended answers to open questions)
- No jumping while crouched; the press is dropped. Pressing Down stops the player at once. The collision box does not shrink.
- Releasing Down shows crouch frame 4/4 once, as landing does for jump.
- A crouch attack plays to the end even if Down is released.
- (User) "turn" plays any time the player is on the ground and their direction changes, standing still and crouched included.
- The editor gets File > Open (Ctrl+O), which also covers `agent_suggestions/animation_editor_open_any_sheet.md`.

# Implementation Plan
1. `ActorSprite.Sheets` (a list; each `SpriteSheet` names its image); load and draw `hero` and `hero2`.
2. `InputState.DownHeld`, `Player.IsCrouching` (`SetPlayerCrouch`); velocity and jump respect it.
3. `SelectPlayerAnimation`: crouch, crouch attack, turn (with `ActorSprite.MirrorOverride`).
4. Editor: `OpenSpriteSheet` and `ResolveUnsavedChanges` Commands, File > Open.

# Testing Plan
Command tests in Core, Web and the editor; fixed-step tests for crouching.

# Manual Verification
Not yet played in a browser (starting the server is the user's job). Publish and serve per `00_start_here.md`, then:
1. Hold Down: the hero crouches and stays low; Left/Right turn them without moving; Space does nothing. Release: they stand.
2. Hold Down and press A: crouch attack, then back to the held crouch.
3. Run right, then press Left (and the reverse): the turn goes from the old facing, through the back view, to the new one. Also turn from a standstill and while crouched.
4. Check no animation floats or sinks against the floor.
5. `dotnet run --project tools/Beacon.AnimationEditor`: edit a frame, Ctrl+O, pick `hero2.pixels.json`; try Cancel, No and Yes.
