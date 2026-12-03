---
status: Not Started
---

# GOAL
Replace floating point motion calculation with integer pixels with subpixel bytes. This avoids some floating point inaccuracies while also keeping closer to retro video game mechanics.

# Model
Position is represented in two parts, rather than a float
- int pixel
- byte subpixel, representing values from -127 to +127 (ignoring one possible value for symettry)

"Pixel" indicates where the sprite is actually drawn and what position is actually has for collision and game logic.

Fractional motion can be written to the subpixel property. If the subpixel is about to be changed such that it would roll over, the pixel increments or decrements accordingly

