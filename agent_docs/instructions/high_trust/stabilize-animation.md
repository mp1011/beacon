# GOAL
Make the parts of one generated animation that should not be redrawn (face, clothes, weapon) the same pixels in every frame, keeping the motion the generator drew. Code makes every pixel edit; you choose the keyframe, masks and offsets; the user judges the motion.

Read `agent_docs/deep_dives/sprite_stabilizer.md` first: it has the recipe format. Do not ask the user anything until the handover.

```sh
dotnet run --project tools/Beacon.SpriteStabilizer -- <inspect|offsets|apply|check> src/Content/<name>.pixels.png <animation> [options]
```

1. **Before you start**: run `git status`. If the sheet has uncommitted changes, say so at the handover. If `<name>.pixels.original.png` exists, compare it with the sheet: `apply` puts the animation's frames back to that copy first, so an edit made by hand to those frames since would be lost. If there is one, stop and ask.
2. **Inspect**: run `inspect`, view the picture and read the pixel map. Decide what moves, what only flickers, and what should stay as generated (hair, capes, legs in a walk).
3. **Keyframe**: pick the frame with the cleanest face, outline and clothes. It is copied everywhere, so list its smudges for `fixes`.
4. **Offsets**: run `offsets --keyframe <k> --area x,y,w,h` for each candidate part (head, torso, legs, weapon, arm). Areas with the same best offsets in every frame are one part. If the best two scores are close, prefer the offsets of the neighboring part and look at the result.
5. **Recipe**: add the animation to `<name>.pixels.stabilize.json`. Draw masks from the pixel map, generous into empty space so leftovers are cleared. Use `null` for a frame where a part really is drawn differently, `attached_to` for a part that moves apart from its neighbor, and `keep` where something passes in front.
6. **Apply** and look at the `.compare.png` it writes. Look for seams between parts, doubled edges, leftovers beside a part, and generated areas that no longer join. Fix the recipe and apply again; it always starts over from the untouched copy. Explain or fix every WARNING.
7. **Check**: run `check`. Every part must report 0 differing pixels. Outline pairs it lists are origin or region problems: report them, do not edit the JSON.
8. **Hand over**: do not say it is done. Give the paths of the `.compare.gif` and `.compare.png`, what was made identical and what was left as generated, any judgment calls, and a short list of what to look for in game (the loop's last-to-first frame, the change to and from other animations, seams at the parts' edges). To undo: leave only `"keyframe"` in the animation's recipe and apply again.
