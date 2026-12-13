---
status: Done
subtask_of: plans/december_2026/player_and_enemy_health/plan.md
---

# GOAL
Add a Heads up Display to the top of the view area, to display the player's health and other metrics.

# Context
- src\Content\hud.pixels.png
- src\Content\hud.pixels.json

# Out of Scope
No game logic for these values is being implemented, only their display.

# Acceptance Criteria
1. the top section of the visible area contains a bordered panel showing the game's Heads up Display
    - build this up with border pieces (vertically flipping the corner pieces to close the box)
    - draw any of the solid tile pieces underneath (you may choose which tiles to use)
2. Inside this panel is a row of three filled hearts representing the player's current and max health
    - if the player presses right alt and minus, subtract one health, displayed by replacing one of the hearts with the empty image
    - opposite for right alt and plus
    - health can't get below 0 or above max
3. The panel contains a light icon, with the number "3" next to it
    - if the player presses right alt and minus or plus, it increments or decrements this number, to a minimum of 0 and max of 9.
    - this is shared with AC #2, this is intentional
4. This top panel is a separate render target, no game sprite or background will ever occupy that area of the screen
# Research
- The window stays 320x180. The HUD takes the top 24 rows in its own render target and the world view is 320x156, so nothing can be drawn under the panel (AC4) and integer window scaling is unchanged.
- HUD art: corners are 12 tall, so 24 = top and bottom corners with no side border between them (requested as a trial look). The 24 px lighthouse fills the whole height and is drawn under the border; the hearts sit 1 px below the middle. In the corner art the horizontal bar starts 1 px down and the left bar 1 px in; the right bar is flush.
- `block_dotted` is the background tile, as requested. The empty heart is a dark outline and is nearly invisible on it.
- The browser reports Right Alt as Left Alt (see `ToggleHitboxViewFromKeys`), so either Alt works. Plus is the `=`/`+` key or keypad add.

# Implementation Plan
- Core: `ScreenLayout` (screen and HUD size), `PlayerVitals` (health 3/3, lights 3), `AdjustPlayerVitals`, `HudSheet` + `ParseHudSheet`, `LayOutHud` (list of `HudPiece`), `SplitScreen` (window placement into HUD and world rects).
- Web: `LoadHudSheet`, `AdjustVitalsFromKeys`, `DrawHud`; a second render target on `VirtualScreen`; embed the two HUD files.

# Testing Plan
- Unit tests for every new Command, with test-chosen sheet values. Raylib drawing (`DrawHud`, `DrawToWindow`) is not observable without a browser and needs a manual look.

# Still to check by eye
`DrawHud` and `DrawToWindow` call raylib, so no test covers what the browser shows. Publish, serve and confirm: the panel is above the world, the bottom border is flipped correctly, and Alt + minus / plus updates the hearts and number.
