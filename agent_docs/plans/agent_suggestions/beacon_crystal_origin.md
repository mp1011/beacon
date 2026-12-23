---
status: Cancelled
---

# Beacon crystal: one frame is drawn a pixel off

## Goal
The lit Beacon's crystal no longer shifts sideways by a pixel as its glow loops.

## Context
Found by `Beacon.SpriteStabilizer check src/Content/beacon.pixels.png crystal`: frames 2 and 3 have nearly the same outline (8 pixels differ) only when moved 1 pixel sideways; as placed now, 156 differ. In `beacon.pixels.json` frame 2's origin is `17,76`, the other three have `16,76`.

## Requirements
1. Frame 2 lines up with the others in game. Setting its origin to `16,76` makes `check` report nothing.

## Implementation Plan
Change the origin in the Animation Editor and look at the loop in game. Frame 1 is ambiguous (its outline differs in shape), so judge it by eye.

## Testing Plan
None: origins are content, which no test may pin.

## Verification Plan
`check` lists no outline pairs for `crystal`, and the user sees no sideways jump.

# CANCELLED
Justification: fixed another way
