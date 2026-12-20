---
status: Ready for Review
---

# GOAL
Make sure foreground tiles get a light value. Currently, only exposed foreground tiles get any light level.

For any other foreground tile, compute its light based on the average light level of the neighboring tiles, minus a small amount.