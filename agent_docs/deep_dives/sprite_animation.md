# Sprite Animation

## Sprite sheet data
- A sheet is an image plus a JSON file of the same name (`src/Content/hero.pixels.png` + `hero.pixels.json`). `hero.png` and `hero2.png` are upscales of the same art and are not used. `src/Content` sits outside both projects: `Beacon.Web` embeds the files by logical name, and the test projects link the JSON into their output.
- An actor's animations may be spread over several sheets: the player has `hero` (idle, walk, jump), `hero-slash` (attack: six frames, widened for the sword arc), `hero-crouch-slash` (crouch_attack: six frames, likewise) and `hero2` (crouch, turn, and `hurt`, which nothing plays yet). `ActorSprite.Sheets` is searched in order (`SheetOf`), and each `SpriteSheet.Image` names the texture to draw from (`SpriteTextures.ByImage`).
- JSON shape: `{ "duration": n, "animations": { "<animation>": { "duration": n, "cells": [ [ frame, ... ] ] } } }`. `cells` is a list of variants (meaning not decided yet), each a list of cells (frames); only variant 0 is read.
- `duration` is optional on the sheet, an animation and a frame: fixed steps (1/60 s) each frame is shown, a positive whole number. The most specific one wins: frame, animation, sheet, then 10 (`SpriteSheet.ResolveDuration`). A sheet's default covers only its own animations. Shipped: `turn` 2, `attack` and `crouch_attack` 3, the rest unset.
- Each frame, in **source image pixels**: `region` `"X,Y,W,H"` relative to the image; `hitbox` `"X,Y,W,H"` and `origin` `"X,Y"` relative to the region. The origin is drawn at the actor's `Position`, so frames line up when their art sits at the same place relative to it. In both hero sheets the origin is on the hitbox bottom (the feet) and under the middle of the hitbox, in every frame, so the feet stay put when the frame changes. Regions need not sit on the 32x48 grid (some are widened to fit a sword). **The shown frame's hitbox is the actor's box**, for tiles, other bodies and combat: hitbox minus origin, hung from `Position`, and mirrored as the art is (`ActorSprite.BodyBox`, used by the player, every enemy and `LevelBeacon`). It is computed, never stored, so it can change on any frame; `tile_collision_and_movement.md` (Frame changes) says what happens when it grows into something. With no frame to show (no sheet, or an animation the sheet lacks) an actor uses its own fixed default box.
- A frame may also have a `damage_hitbox` and a `weakspot_hitbox`, written like `hitbox` (`SpriteFrame.DamageHitbox`, `SpriteFrame.WeakspotHitbox`). The damage box marks where an attack hurts (the weapon): shipped on frames 3-5/6 of the hero's `attack` and `crouch_attack` (the slash, ending behind them) and on the orc's swing. The weakspot box marks where the actor is vulnerable: shipped around the head in every orc frame; a hit on the orc's always puts it in its hurt state (see Orc hurt reaction). `PlaceFrameHitbox` puts either in the world with the art's scale and mirroring, like the body box.
- `ParseSpriteSheet` (Core) reads it; a rectangle or point with the wrong count or a non-number throws `FormatException`.

## Scale
- Sprites are always drawn 1:1. `PlaceSpriteFrame` places a frame so its origin lands on `Position`; the frame hitbox does not affect drawing size.
- `hero-slash.pixels.png` was snapped from `hero-slash.png` with `--pixel-size 9.4`, which makes the art as tall as the hero's idle (34 px). The default run picks a finer grid and draws the hero too large; for new animations use `--match` with a frame in the same pose, see `pixel_snap.md`. `hero-slash.pixels.original.png` is that larger version; its regions do not match the current JSON.
- `hero-crouch-slash.pixels.png` was snapped from `hero-crouch-slash-draft.png` with `--match` against `hero2`'s crouch (28 px). The old four-frame crouch attack is still drawn in `hero2.pixels.png` (second row) but has no JSON entry.
- `hero.pixels.png` is at true pixel size (128x192, a 4x4 grid of 32x48 cells). Hitbox sizes are free to tune and no test checks them.
- The texture is point filtered.

## How hero.pixels.json was measured
- Opaque = alpha > 0 (the sheets' alpha is 0 or 255). Each hitbox's bottom is one row below the frame's lowest opaque row (the feet). Frames that lean move their hitbox x (and origin x) with the body. The values are adjusted by eye in the Animation Editor; overlay the boxes on the image to check.
- The `hero2` animations have not been checked in game.
- Animations sit at different heights in their cells, hence their different origin y. `ShippedSpriteSheetTests` requires every frame's origin to be on its hitbox bottom and under its middle; otherwise the hero floats or sinks on an animation change.

## Facing
- The art faces right (hard-coded). `Player.FacingLeft` mirrors it: `SpriteFrame.SourceRegion` gives `DrawPlayerSprite` a negative-width source rectangle (raylib's way to mirror), `PlaceSpriteFrame` measures the origin from the frame's right edge, and `ActorSprite.BodyBox` reflects the box about the position by the same rule (`ActorSprite.Mirrors`).
- The `turn` art is the exception: it starts facing right and ends facing left. `ActorSprite.MirrorOverride` therefore draws it mirrored by the facing the turn started from, not the current one.
- `TurnPlayer` (run by `ApplyPlayerInput`) sets facing from the held direction, so the sprite flips on the key press, before a sliding player has reversed, and turning against a wall works. No direction held keeps the facing. A change of facing sets `Player.TurnPending`, which `SelectPlayerAnimation` consumes.
- A turn leaves the box where it is and moves `Position` to the mirrored side of it. Mirroring about a fixed position would shift an off-centre box, possibly into a wall. The hero's hitboxes are under the origin, so its position does not move. The turn's art is mirrored by the old facing, and so is its box; an off-centre hitbox there is resolved like any other frame change.

## Animation
- `ActorSprite` (Core Model) holds the sheets, the playing animation's name, the frame index and steps on that frame. It is not player-specific ("Actor" is the term for characters in general): every actor owns one (`IAnimated`). The one registered in DI is `Player.Sprite`, for the commands that need only the player's sprite.
- The Player's animation names are in `PlayerAnimations`.
- `SelectPlayerAnimation` (after the physics) picks the animation and restarts on frame 0 when it changes. In priority order:
    - Attack on `InputState.AttackPressed` (the A key, latched like `JumpPressed`), or CrouchAttack if crouching. Plays once, even if Down is released; presses during it are ignored; no gameplay yet (see the damage hitbox above).
    - In the air (`Collision.IsGrounded` false): Jump, from frame 0 when rising (a jump) or straight on frame 3/4 (index 2) when not (walked off an edge).
    - Turn, once, whenever the facing changes on the ground: moving, standing still, against a wall or crouched. It plays out even if Down is pressed or released meanwhile; turning back mid-turn starts the opposite turn. A facing change in the air or during an attack plays none.
    - `Player.IsCrouching` (Down held on the ground): Crouch, held on frame 3/4. After a CrouchAttack it resumes on that frame; after a Turn (standing art) it goes down again from frame 0.
    - Otherwise Walk when horizontal velocity is non-zero, else Idle (pushing into a wall is Idle, a sliding player still Walk). Landing and standing up first show Jump or Crouch frame 4/4 once; walking on interrupts it.
- `ActorSprite.Loops`, `HoldFrame` and `Finished` carry that: a non-looping animation stops on its last frame and sets `Finished`; `HoldFrame` makes the animation stop on that frame (the airborne Jump and the Crouch hold on index 2).
- `AdvanceActorAnimation` runs once per fixed step from `UpdateView`, after the camera and the selection; each frame shows for `ActorSprite.FrameDuration` steps, then wraps. With no sheet loaded it does nothing, so Core tests need no sheet.
- Selection and advance run in the same step, before drawing, so `StepsOnFrame` includes the current step: the advance moves on only at the start of the step after a frame's time is up. Moving on as soon as the count is reached would drop a step from a new animation's first frame, and never draw it at a duration of 1. `Finished` is set on the last frame's final step.
- Load order in `Program.Main`: `LoadPlayerSprite` (JSON, no raylib) before the window; `LoadSpriteTextures` (raylib `LoadImageFromMemory`, since the browser build has no file system for content) after `InitWindow`.

## The orc
- `orc.pixels` (`idle`, `walk`, `attack`, `hurt`, `dead`; names in `EnemyAnimations`) is embedded and read by `LoadOrcSprite`. Unlike the player, `Orc` owns its `ActorSprite` (`Orc.Sprite`), so it needs no DI registration; `AdvanceEnemyAnimations` steps it (with every other enemy) and `DrawOrcSprite` draws it 1:1 (the art is not mirrored yet).
- Its box is the shown frame's hitbox. It is placed on `TileMap.NpcSpawn` by `SpawnActors` and falls and collides through `MoveActors`; it has no behavior yet. `DummyTestNPC` and `DriveDummyTestNPC` stay registered for their unit tests but nothing spawns, drives or draws them.

## Actors built from several sprites
- `IMultiPart` (Core) is a position and its `Parts`, **back to front**. Each `SpritePart` owns an `ActorSprite`, so parts animate independently, and an `Offset`: where its frame's origin goes relative to the position. The parts may share one sheet, each playing its own animation.
- `IMultiPart.PartsBox` is the smallest box around the parts' shown hitboxes, for an actor whose box is all of it. A part with no frame, or an empty hitbox, does not count.
- `DrawSpriteParts` (Web) draws any `IMultiPart`. It draws neither mirrored parts nor the hurt flash: only the Beacon is built this way so far, and it needs neither. An offset would have to be mirrored too.

## The Beacon
- `beacon.pixels` holds one animation per part: `base` (1 frame) and `crystal` (4 frames, the first dull), names in `BeaconAnimations`. Its background is opaque magenta, which `LoadSpriteTextures` and the World Map Editor's `LoadTileImage` clear, as for tile sheets. The art comes from `src/Content/beacon.png` (2172x724), snapped with `--pixel-size 4` because the sprite is meant to be large and detailed, then split by hand. Do not use the detected grid: the default run picks a 24.92 px "pixel".
- `LevelBeacon` is an `IMultiPart`: `Base`, then `Crystal` over it. `Position` is the base's foot; the crystal's offset puts it in the base's setting. Its box is `PartsBox`. See `beacon_light.md` for placement and draw order.
- `ActorSprite.LoopStartFrame` is the frame a looping animation wraps to. A lit crystal starts and loops from its first bright frame, so the dull one never shows; an unlit crystal is held on the dull frame (`HoldFrame`). `SelectBeaconAnimations` sets both.

## Hitbox view
- Right Alt + H toggles `DiagnosticsState.ShowHitboxes` (`ToggleHitboxViewFromKeys`, fed by `ReadKeyboardInput`). `DrawHitboxView` then draws, after the sprite, the boxes listed by `ListHitboxViewBoxes` (the player's, the orc's and the JawBat's boxes in translucent magenta, the shown frames' damage hitboxes in red and weakspot hitboxes in green) a yellow dot at `Position` (the origin, between the feet, on the box's bottom), and the orc's `stamina/limit` above its box (`ListHitboxViewLabels`).
- Either Alt works. Emscripten 3.1.56's GLFW (`library_glfw.js`, `DOMToGLFWKeyCode`) maps the DOM Alt key code (18) to `LeftAlt` for both sides, so raylib never reports `RightAlt` in the browser. Telling them apart would need `event.code === "AltRight"` from `main.js`.
- Some keyboard layouts report Right Alt as AltGr; the browser may then report Ctrl as well, which does not matter here.

## Editing
- `tools/Beacon.AnimationEditor` edits a sheet's JSON by eye (region, hitbox, damage hitbox, weakspot hitbox, origin); see `animation_editor.md`. Run the tests after saving: it enforces none of the rules above, and the tests do not check hitbox size.
- `tools/Beacon.SpriteStabilizer` edits the image: it makes the parts of a generated animation that flicker the same pixels in every frame. The hero's `walk` and `idle` were done with it, from `hero.pixels.original.png`; see `sprite_stabilizer.md` before editing those frames by hand.

## The JawBat
- `jaw_bat.pixels` (`flying`, `attack`, `hurt`, `dead`) is read by `LoadJawBatSprite`. It mirrors the orc: `JawBat` owns its `ActorSprite`, its box is the shown frame's hitbox, `AdvanceEnemyAnimations` steps it and `DrawJawBatSprite` draws it. Its origin is the centre of its body, not its feet.
- It plays `flying`, and `attack` for its bite (held on `JawBat.BiteHoldFrame`, which is the frame that needs the damage hitbox). It faces the way it drifts, or the player while chasing and biting. Both animations' frame durations are set in code (`ActorSprite.FrameDurationOverride`; see `enemy_behavior.md`). `SpawnActors` places it on `TileMap.JawBatSpawn`; it collides with tiles through `MoveBody`, and passes through the other actors.

## Orc hurt reaction

`HitOrcWithPlayerAttack` (run in `StepSimulation` before the physics) hits the orc when the player's attack frame's damage hitbox overlaps the orc's main or weakspot hitbox; main-vs-main overlap is ignored. `Player.AttackHitRegistered` makes one swing hit once (cleared by `SelectPlayerAnimation` when an attack starts). Every hit damages and flashes, but only a painful one is recorded as a knockback: always on the weak spot, otherwise when the injected `Random` rolls below `Orc.PainChance` (set by `painChance` in `orc.stats.json`). A flashing orc cannot be hit, so it cannot be hurt again either. An orc that feels no pain carries on, including its swing. The player always enters `hurt`. The orc's state machine then plays `hurt` and applies the kickback; its states choose the orc's animation, and `AdvanceEnemyAnimations` only plays it (see `enemy_behavior.md`).

`HurtPlayerWithOrcAttack` is the mirror: when the orc's attack frame's damage hitbox overlaps the player's main hitbox, the player plays `hurt` from the start (no kickback; see Health and damage); `Orc.AttackHitRegistered` (cleared by `MeleeAttackBehavior` when a swing starts) makes one swing hurt once. `SelectPlayerAnimation` lets `hurt` play through (dropping attack presses; movement is not locked), then resumes normal selection. `ResolveAttacks` runs both hit commands from `StepSimulation`.

## Health and damage
- `IHitpoints` (Core) is health and its maximum; change it with `ChangeHealth`, which clamps to 0..maximum. The player's is on `PlayerVitals` (what the HUD shows), the orc's on `Orc` (set from `Config/orc.stats.json`). Each actor's `DamageStrength` (player 10, orc from its stats file) is what one of its hits deducts, in the two hit commands.
- The flash is also the invulnerability: a hit on a flashing victim is ignored altogether (no damage, hurt, kickback or new flash). The swing is not used up, so it can still land if its damage frame outlasts the flash.
- **Orc death:** at 0 health the state machine goes to `DeathBehavior` (see `enemy_behavior.md`). A dead orc neither hurts nor can be hit, and `ICollidable.CollidesWithActors` is false, so `MoveBodiesWithoutOverlap` leaves it out; tiles still stop it.
- **Player death:** there is no death sequence. `RestartLevelOnPlayerDeath` (last in `ResolveAttacks`) runs `StartLevel` again on the same step.
- `StartLevel` runs `ResetActors` before placing them, so a restart or level warp restores full health and revives the orc. Light Charges are kept (`PlayerVitals.LightCharges`, 0-9, start 3: `TrySpendLightCharge` and `GainLightCharge` are the only ways gameplay changes them; the Alt + minus/plus debug keys step health only).

## Hurt flash
- A hit sets the victim's `ActorSprite.HurtFlashStepsLeft` to `HurtFlashSteps` (both hit commands above); another hit restarts it. `AdvanceActorAnimation` counts it down, separately from the animation, so it outlasts `hurt`.
- `ActorSprite.HurtFlashStrength` is 1 until `HurtFlashFadeSteps` are left, then falls linearly to 0.
- The effect is a heat map with a hue cycle: `MapHeatColor` (Web) picks a colour along `Ramp` by each pixel's brightness, and `RotateHue` turns its hue. `ActorSprite.HurtFlashHue` steps through `HurtFlashHues` hues, one full turn over the flash. `LoadSpriteTextures` makes a recoloured copy of every actor sheet per hue once (`SpriteTextures.HeatByImage`), and `DrawSpriteFrame` draws the current one over the frame with alpha = strength. The sheets' alpha is 0 or 255, so that is exactly a blend from the original colour to the heat colour, with no shader. Partly transparent art would break that.
