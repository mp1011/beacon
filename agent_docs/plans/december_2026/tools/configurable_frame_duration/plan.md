---
status: Done
---

# GOAL
Add the ability to specify the frame duration of an animation from.

# Acceptance Criteria
1. The json animation files (such as `src\Content\hero.pixels.json`) as reformatted so that we can apply a frame duration at the following levels:
    - for the whole sheet
    - for a specific animation
    - for a specific frame
2. The duration of a frame is taken from the most specific place it is filled: individual frame > animation default > sheet default > global default (10 frames)
3. Adjust the "turn" animation duration to be one frame
4. Adjust the "attack" and "crouch_attack" durations to 2 frames

# Research
- Durations are in fixed game steps (1/60 s): the "10 frames" global default is today's `ActorSprite.FrameSteps`.
- Criteria 3 and 4 are read as per sprite frame, set at the animation level: each `turn` frame lasts 1 step (4 in all), each attack frame 2 (8 in all).
- `UpdateView` selects the animation and advances it in the same step, before drawing. `AdvanceActorAnimation` therefore showed a new animation's first frame for one step too few. At a duration of 1 that frame was never drawn, so the advance has to change: a frame is shown for exactly its duration.
- The Animation Editor rewrites the whole JSON, so it must carry all three levels or a save would drop them.

# Context
- `ParseSpriteSheet`, `SpriteSheet`, `ActorSprite`, `AdvanceActorAnimation` (Core); `OpenAnimationDocument`, `FormatAnimationJson`, `AnimationDocument`, `EditorState`, `EditorForm` (editor).

# Implementation Plan
- JSON: `{ "duration"?: n, "animations": { "<name>": { "duration"?: n, "cells": [ [ frame ] ] } } }`; a frame may have `"duration": n`. A duration is a positive whole number, else `FormatException`.
- `SpriteSheet` keeps the three levels as written and resolves them (`ResolveDuration`); `SpriteFrame.Duration` is the frame level.
- The editor round-trips the levels and animates at the resolved durations. It does not edit them.

# Testing Plan
- Parser: each level is read; bad values throw.
- `ActorSprite.FrameDuration`: frame > animation > sheet > 10.
- `AdvanceActorAnimation`: each frame stays for exactly its duration.
- Shipped sheets: resolved durations are 1 (turn), 2 (attack, crouch_attack), 10 (all others).
- A whole step (`StepSimulation`): a 1-step turn shows all of its frames.
- Editor: formatting keeps all levels; an unedited shipped sheet is unchanged; `EditorState.FrameMilliseconds` follows the duration.

# Verification Plan
`dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh --skip-tests` pass.