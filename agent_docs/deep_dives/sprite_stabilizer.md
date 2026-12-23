# Sprite Stabilizer: the same pixels in every frame

`tools/Beacon.SpriteStabilizer` is a console tool (plan `december_2026/sprite_stabilizer`). An image generator redraws the whole sprite in every frame, so faces and clothes flicker. This tool copies chosen parts from one keyframe into the others, moved by whole pixels. It is run by an agent through the `stabilize-animation` skill (`agent_docs/instructions/high_trust/stabilize-animation.md`).

```
dotnet run --project tools/Beacon.SpriteStabilizer -- inspect src/Content/hero.pixels.png idle
dotnet run --project tools/Beacon.SpriteStabilizer -- offsets src/Content/hero.pixels.png idle --keyframe 1 --area 14,15,13,11
dotnet run --project tools/Beacon.SpriteStabilizer -- apply   src/Content/hero.pixels.png idle
dotnet run --project tools/Beacon.SpriteStabilizer -- check   src/Content/hero.pixels.png idle
```
Exit codes: 0 ok (`check` findings and `apply` warnings too: read the report), 1 a file or the recipe is missing or wrong, 2 bad arguments. Pictures go to `--out`, by default `beacon-sprite-stabilizer` in the temp folder.

## Files
- `<name>.pixels.png`: the sheet the game draws. Only `apply` writes it, and only the named animation's regions.
- `<name>.pixels.original.png`: the untouched copy, made by the first `apply`. `apply` puts the animation's regions back to it before rebuilding, so reruns never stack and other animations keep their results. `inspect` and `offsets` read it when it exists. The hero's was taken from commit `f16624d`.
- `<name>.pixels.stabilize.json`: the recipes.
- The last two names miss the `*.pixels.png` / `*.pixels.json` patterns on purpose: `Beacon.Web` embeds those.
- **Making a sheet anew, or editing a stabilized animation by hand, leaves the untouched copy out of date**, and the next `apply` brings the old frames back. For a new sheet, delete the copy. The tool only notices a change of size.
- Only variant 0 of an animation is used. The JSON is never written.

## Recipe
Frames are numbered from 0. Pixels are relative to the frame's **region**, not its origin.
```json
{ "animations": { "walk": {
  "keyframe": 1,
  "parts": [
    { "name": "body",  "mask": { "0-22": "0-31", "23": "10-31" }, "offsets": ["0,1", "0,0", null, "0,1"] },
    { "name": "knife", "mask": { "24-25": "26-31" }, "attached_to": "body", "offsets": ["1,1", "0,0", "1,0", "0,1"] } ],
  "keep":  [ { "frame": 2, "mask": { "30-32": "14-17,20" } } ],
  "fixes": [ { "frame": 1, "at": "17,33", "color": "#ccb090" } ] } } }
```
- `mask`: rows to columns in the keyframe, numbers or inclusive ranges. A pixel in several masks belongs to the last part, so a big part need not cut out the small ones on it.
- `offsets`: one per frame, from the keyframe to that frame; the keyframe's is `0,0`. `null` leaves the part as generated there.
- `attached_to`: an earlier part. When the two move differently, the pixels uncovered on the side facing that part are filled with the part's own edge (the bridge); those on the far side are emptied.
- `keep`: pixels of that frame that go back to how they were generated, over any part.
- `fixes`: `"#rrggbb"` or `"transparent"`. A keyframe fix is made before copying, so it reaches every frame.
- An animation with only a `keyframe` gets its generated frames back: that is how to undo one.
- Unknown fields are errors, so a typo is not ignored.

## How `apply` works (`RebuildFrame`)
Empty the area under every mask at its new place, copy the parts' opaque pixels in order (each after its bridge), put the kept areas back, make the fixes. Every pixel's origin is remembered (`PixelOwner`); `check` and the hole finder use that.
- **Holes** (`FindHoles`): transparent pixels newly shut in, or cleared from generated art between two pieces of different origin. A one-pixel notch in the outline is not found, so look at the picture too.
- **Overlapping regions** (the hero's `attack`): only pixels a frame changes are written, so an unchanged pixel does not undo the other frame's change. If both change one differently, the later frame wins and a warning says so.
- Opaque magenta counts as transparent, as in the game, and is written back as magenta on sheets that use it.

## Reading `offsets` and `check`
- A score of 1 is identical. Redrawn parts score about 0.7 to 0.95 at the right offset, with a clear drop to the next one.
- `check` compares only pixels the part owns; it says how many it skipped (covered, kept, fixed or outside).
- `check` also compares every pair of frames placed by their origins: if two outlines match (2% of the outline) only when moved by 1 or 2 pixels, an origin or region is off. It compares all pairs because the beacon `crystal` starts with a differently shaped dull frame; only its two bright frames 2 and 3 show the problem.

## Tests
`tests/Beacon.SpriteStabilizer.Tests` draw tiny sprites as text (`TextSprite`); none reads shipped content. That the hero recipe reproduces the accepted walk row was verified by hand when it was ported.
