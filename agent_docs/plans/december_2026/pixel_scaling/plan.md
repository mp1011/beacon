---
status: Ready for Review
---

# GOAL
Unwanted pixel scaling is causing entire sprite sheet pixels to get dropped, which shows we are not handling scale properly.

# Desired Behavior
1. Draw the game first to a 320x180 buffer. Sprites and all other data are drawn in real pixel size.
2. Scale this buffer itself to fit the available viewing area, preserving aspect ratio, using a scaling method that avoids anti aliasing
3. Sprites are always drawn 1:1 onto the buffer, they are not resized in any way.