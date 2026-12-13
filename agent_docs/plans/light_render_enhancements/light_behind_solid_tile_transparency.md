---
status: Not Started
---

# GOAL
Decide how layers behind a solid tile's transparent pixels are shaded.

# Context
- The tiles and light design shades transparent Main Layer pixels by the tile's light path value. Solid tiles have no traced path, so layers are shaded by the tile's straight-line brightness (`DrawTileLayers`).
- Only matters for solid tiles whose art has transparent pixels.
