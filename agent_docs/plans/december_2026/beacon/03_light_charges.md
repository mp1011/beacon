---
status: Ready for Review
subtask_of: plans/december_2026/beacon/plan.md
verification: manual
---

# Light Charges as a real counter

## Goal
The HUD's light count is the player's Light Charges: a game value that only gameplay changes. The debug health keys no longer move it.

## Context
- Parent: `plans/december_2026/beacon/plan.md` (acceptance criterion 3).
- Today: `PlayerVitals.Lights` (starts 3, `MaxLights` 9) is shown by `LayOutHud` as the light icon + digit. `AdjustPlayerVitals` (driven by `AdjustVitalsFromKeys`, Alt + minus/plus) steps health **and** lights together — a placeholder.
- Decisions: rename to Light Charges throughout (`LightCharges`, `MaxLightCharges`); start value stays 3; it persists across a level restart caused by death only if health does — follow whatever `PlayerVitals` already does on restart. Give it explicit operations (spend one if any, gain one, clamped 0..max) that subtask 04 will call.
- The HUD shows at most one digit (`HudRegions.Digit`), so the max stays 9.

## Requirements
1. `PlayerVitals` exposes Light Charges with spend/gain operations that clamp to 0..9; spending with none left reports failure and changes nothing.
2. Alt + minus/plus steps only health; the light digit stays put.
3. The HUD keeps showing the current Light Charges.
4. Update docs that mention the light count (`01_overview.md`, HUD notes in deep dives if any).

## Implementation Plan
Small, mechanical rename plus two operations; drop the light part of `AdjustPlayerVitals` (and rename it if it then only adjusts health).

## Testing Plan
- `PlayerVitals`: spending from 3 leaves 2 and succeeds; spending from 0 fails and leaves 0; gaining at 9 stays 9.
- Adjusting vitals by +1/−1 changes health and leaves Light Charges unchanged.
- `LayOutHud` with 5 charges lays out the digit-5 region.

## Verification Plan
- `dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests` pass.
- Manual: Alt + minus/plus changes the hearts, not the light number.

## Manual Verification
Covered by unit tests except the visible HUD: in the browser, hold Alt and press minus/plus; the hearts change and the light digit stays at 3.
