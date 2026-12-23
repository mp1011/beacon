---
status: Done
---

# GOAL
When PixelSnap is used to add extra animations to an existing character, we should ensure the image is resized such that the character remains the same size.

# Reference
- use `src\Content\hero-crouch-slash-draft.png` as the image to test

# Research
- The default run picks the grid the generator drew on, which says nothing about the character's size: the draft gives pixel size 3.86.
- First attempt, rejected by the user: match the size of the head. The draft came out 32 px tall next to a shipped crouch of 28, because its body is larger for its head.
- Height against a frame in the same pose is the right measure. For `hero-slash.png` it gives 9.41, the size picked by hand (9.4).

# Implementation Plan
- `--match <image> --match-region <x>,<y>,<w>,<h>`: a frame of an existing sheet holding the same pose. Both are required together, so a pose is never matched to the wrong frame by default. Not with `--pixel-size` or `--tiles`.
- `Commands/Matching`: `FindFirstSprite` (bounds), `ConvertMatchedImage` (size from the two heights, then the existing `ConvertImage`).

# Testing Plan
Synthetic art only. A sheet with a standing and a crouching frame, and a larger crouch: the output is as tall as the crouching frame. Also sprite finding, argument errors, unreadable sheet, region outside the sheet or empty.

# Verification Plan
Run the draft against the crouch in `hero2.pixels.png` and `hero-slash.png` against the idle in `hero.pixels.png`, and compare side by side.
