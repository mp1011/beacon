---
status: Ready for Review
subtask_of: plans/december_2026/beacon/plan.md
verification: manual
---

# Lighting a Beacon

## Goal
In level 3 the player walks to the unlit Beacon, sees a prompt, holds the attack button for three seconds, and the Beacon lights: it starts glowing, a Light Charge is used, and the hallway around it brightens.

## Context
- Parent: `plans/december_2026/beacon/plan.md` (acceptance criterion 6). Depends on 01, 02 and 03.
- **Ambiguity resolved by the planner:** the parent says "once lit, one light charge is added", but it also requires the player to *have* charges to light one, and `01_overview.md` says the player *spends* Light Charges lighting Beacons. This plan therefore **spends** one charge. Flag this in the final report so the user can confirm; reversing it is a one-line change.
- Input: attack is the A key, latched as `InputState.AttackPressed` and consumed by `SelectPlayerAnimation` (starts the attack animation). Holding needs a held state (`AttackHeld`) read in `ReadMovementKeys`. Decide and document whether the attack animation plays at the start of the hold (simplest: allowed, the hold keeps counting while the button stays down).
- Overlap: the player's body box against the Beacon's frame hitbox placed in the world (reuse `PlaceFrameHitbox`-style placement from subtask 01).
- Re-trace: call the generalised trace from subtask 02 after the Beacon becomes active. One trace is about 25 ms under JIT and slower in the interpreted web build; a one-off hitch at the moment of lighting is acceptable. Note the measured cost in `beacon_light.md`.
- Fixed step is 60 Hz, so three seconds = 180 steps.

## Requirements
1. While the player overlaps an inactive Beacon and has at least one Light Charge, a prompt is shown (e.g. small text or icon above the Beacon: "Hold A to light"), with visible progress while the button is held.
2. Releasing the button, or leaving the Beacon, before 180 steps resets the progress.
3. After 180 consecutive held steps: one Light Charge is spent, the Beacon becomes active and switches to `glowing`, and the level's light is re-traced, so tiles near it brighten (and orc stamina bands follow the new light).
4. No prompt and no lighting with zero Light Charges, or at an already active Beacon.
5. Docs: `beacon_light.md` (runtime re-trace, lighting rules), `01_overview.md` current state.

## Implementation Plan
- Core: a lighting-progress model (which Beacon, steps held) and a per-step command `UpdateBeaconLighting` that takes overlap + held input + charges and advances/resets/completes; on completion it spends the charge, activates the Beacon and runs the trace.
- Web: read the held key; draw the prompt and progress over the Beacon (after actors so it is readable).

## Testing Plan
- `UpdateBeaconLighting` with the player overlapping an inactive Beacon, 1 charge, and attack held for 179 steps: Beacon still inactive, charges 1. On step 180: Beacon active, charges 0, and a tile next to that Beacon that was previously far from light now reports a light distance under 2 tiles.
- Releasing at step 100 then holding again: needs another full 180 steps.
- Zero charges: holding 180+ steps changes nothing; prompt state reports "not shown".
- Not overlapping: prompt not shown, no progress.
- Already active Beacon: no prompt, no change.
- Manual: the prompt's look and the brightening in the browser.

## Verification Plan
- `dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests` pass.
- Manual in browser (level 3): walk to the second Beacon, the prompt appears; hold A for 3 s; it glows, the light digit drops by one, the hallway around it is lit.

## Manual Verification
1. Publish and serve (user only); open level 3 (Light Test Map) with the default 3 Light Charges.
2. Walk right about 80 tiles to the dull second Beacon. When your body overlaps its crystal, "Hold A to light" and an empty bar appear above it. No prompt at the first (lit) Beacon.
3. Hold A: the player swings once, the bar fills over about three seconds. Release early: the bar empties; hold again: it starts from zero.
4. Hold A for the full three seconds: the Beacon switches to the glowing animation (with a brief hitch while the light is retraced), the HUD light digit drops from 3 to 2, the hallway around it brightens, and the prompt disappears.
5. Use Alt + minus/plus: only hearts change. Repeat on a level with no unlit Beacon: no prompt.
6. With 0 Light Charges (temporarily start `PlayerVitals.LightCharges` at 0): no prompt at the unlit Beacon.
