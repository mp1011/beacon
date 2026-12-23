---
status: Done
---

# Sprite Stabilizer: clean up generated animations

## Goal
The user can prompt "stabilize the orc's idle" and an agent does what was done by hand for the hero's walk, using checked-in tools: parts that should not be redrawn become identical pixels in every frame.

## Context
- PixelSnap cleans single images; nothing compares frames. The walk row of `hero.pixels.png` is the accepted example.
- It was made by a temporary script, `walk.py`. When this plan is filed as `agent_docs/plans/december_2026/sprite_stabilizer/plan.md`, the script is saved beside it as reference.
- Code makes every pixel edit. The agent picks the keyframe, masks and offsets, and the user judges the motion.

## Requirements
1. New console tool `tools/Beacon.SpriteStabilizer`, taking a sheet and an animation, with four commands:
   - `inspect`: enlarged frames, plus a letter-per-color pixel map to draw masks from.
   - `offsets`: the best whole-pixel offsets of a given area, from the keyframe to each frame, with scores.
   - `apply`: rebuilds the frames from a recipe; writes the sheet, a before/after image and a looping GIF.
   - `check`: per part, pixels that differ after undoing its offset; also frames whose outline matches only when shifted (the beacon `crystal` origin bug).
2. A recipe, `<sheet>.stabilize.json`, holds per animation: keyframe, parts (mask as row spans, offset per frame), areas kept from the generated frame, and single-pixel color fixes. Anything unmasked stays as generated.
3. Where a part moves away from its neighbor, `apply` bridges the gap as the walk did, and reports any holes left.
4. `apply` always starts from an untouched copy of the sheet, so reruns never stack. It changes only the named animation's frames, never the JSON regions, hitboxes or origins.
5. A `stabilize-animation` skill gives the agent the workflow: inspect, choose a keyframe, find offsets, write the recipe, apply, look at the result, check, then hand over with a list of what to look for in game.

## Implementation Plan
1. Build `inspect` and `offsets`, reusing `ParseSpriteSheet` from Core and PixelSnap's image loading and saving.
2. Build the recipe and `apply`; port the walk's masks into the hero recipe. Take the untouched hero sheet from git commit `f16624d`.
3. Build `check`, then write the skill and its instructions in `agent_docs/instructions/high_trust/`.
4. Add a deep dive, and update the Task Quick Reference and project structure docs.
5. Trial the skill on the hero's idle, as a separate change the user can revert.

## Out of scope
Mask painting in the Animation Editor, automatic masks, and rotating parts. Revisit after a few animations.

## Testing Plan
Small synthetic sheets only, never shipped content: a shifted part is found at its true offset; masked parts come out identical and unmasked pixels untouched; applying twice equals applying once; bad recipes give a clear error; `check` flags a changed pixel and a 1px outline shift.

## Verification Plan
- `dotnet build Beacon.slnx`, the new tests and `run-checks.sh --skip-tests` pass.
- `apply` with the hero recipe reproduces the accepted walk row pixel for pixel, with the rest of the sheet unchanged.
- The user approves the trial idle in game.


## Results
- All four commands, the recipe, the skill, the deep dive (`agent_docs/deep_dives/sprite_stabilizer.md`) and the tests are in place.
- `apply` with the ported walk recipe gives the accepted sheet with 0 of its pixels different.
- `check` compares every pair of frames, not only each with the keyframe: the crystal's first frame has another shape, so the keyframe comparison missed its bug. That bug is still in the shipped JSON; see `agent_docs/plans/agent_suggestions/beacon_crystal_origin.md`.
- No heavy test: the project has no heavy suite, and the tool is covered end to end over files.

## Waiting for the user: the idle trial
Applied to `hero.pixels.png`. Legs, body with head, front arm and knife are identical in every frame; the hair tail and cape are as generated. Judgment call: in frame 2 the generator stretched the hat up by a pixel while the face stayed, and the head now stays with the face. So the idle is a 1px bob (frames 1 and 2 up, 3 and 0 down).

To undo only the idle: in `src/Content/hero.pixels.stabilize.json` leave just `"keyframe": 1` under `idle`, then run `dotnet run --project tools/Beacon.SpriteStabilizer -- apply src/Content/hero.pixels.png idle`. Tested: it gives back the sheet from before the trial exactly.
