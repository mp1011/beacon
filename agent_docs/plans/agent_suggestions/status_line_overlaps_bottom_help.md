---
status: Not Started
---

# The page's status line lies over the bottom of the game

`src/Beacon.Web/wwwroot/index.html` (and its `enemy_test/*` copies) keeps "Arrow keys move. S jumps…" fixed over the bottom of the window after the game starts. `DrawEnemyTestHelp` draws 2 pixels above the bottom of the screen, so the line can cover it. The world's Alt+M help is drawn higher to stay clear (`DrawWorldHelp.BottomMargin`).

Suggestion: clear or hide the status line once the game is running, then draw both help texts at the same margin.
