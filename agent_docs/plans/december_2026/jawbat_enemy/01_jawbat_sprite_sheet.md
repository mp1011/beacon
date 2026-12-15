---
status: Ready for Review
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# JawBat sprite sheet

## Goal
`src/Content/jaw_bat.png` becomes a true-pixel sprite sheet with its four animations, hitboxes, origins and a damage box on the bite frame, and it opens correctly in the Animation Editor.

## Context
- Parent: `plans/december_2026/jawbat_enemy/plan.md` (acceptance criterion 1).
- Read `agent_docs/deep_dives/pixel_snap.md`, `sprite_animation.md` and `animation_editor.md` first. Follow the orc's sheet (`src/Content/orc.pixels.json`) for the JSON format, including `damage_hitbox` (`SpriteFrame.DamageHitbox`).
- Size: the bat should be about as wide as the player and roughly half as tall. The player's hitbox is 12x24 (`Player.Width`/`Height`), so the bat's hitbox should be about 12 wide and 12 tall; the art may be wider (wings).
- "Frame 3/4" means the third of four frames (index 2) of `attack`. It is the only frame with a damage box. It is also the frame Bite holds on (subtask 05).
- The origin should be at the centre of the body. A flying actor has no feet, and the flap boost and target height are measured from it (subtask 03).
- Memory rule: no test may pin values read from the content JSON. Test parsing logic with synthetic sheets only.

## Requirements
1. Run PixelSnap on `src/Content/jaw_bat.png` to produce `src/Content/jaw_bat.pixels.png`. Check the report and `--debug` grid, and rerun with overrides if the grid is off.
2. Write `src/Content/jaw_bat.pixels.json` with four animations: `flying` (looping), `attack`, `hurt` and `dead`, using the names in `EnemyAnimations` where they already exist. Add a `Flying` name to `EnemyAnimations` if needed.
3. Every frame has a `hitbox` of about 12x12 around the body and an `origin` at the body's centre, consistent across frames so the bat does not jitter.
4. Only `attack` frame 3 (index 2) has a `damage_hitbox`, covering the jaws.
5. The sheet loads in the Animation Editor without errors and every animation plays there.

## Implementation Plan
PixelSnap first, then hand-write or edit the JSON (the Animation Editor can adjust boxes and origins). No game code is needed beyond an `EnemyAnimations` constant, if one is added.

## Testing Plan
No new automated tests: this is content. If `EnemyAnimations` gains a constant, the existing sheet-parsing tests already cover loading.

## Verification Plan
- `dotnet build Beacon.slnx` passes.
- Open `jaw_bat.pixels.json` in the Animation Editor. All four animations play, the hitbox stays on the body, the origin stays at the body's centre across frames, and only attack frame 3 shows a damage box.
