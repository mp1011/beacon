---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/02_tile_maker_conventions.md
---

# Auto tile field validation runs outside the form

## Goal
The user sees the same validation messages for auto tile fields, now covered by tests.

## Context
- Parent: `02_tile_maker_conventions.md` (requirement 2). Do after 02b. See `deep_dives/tile_maker.md`.
- Validation currently lives in `TileMakerForm.cs`.

## Requirements
1. Field validation is a command or model method with no WinForms dependency; the form displays its result.
2. A list naming a cell the sheet lacks is reported.
3. A tile with no type does not accept auto tile rules.

## Implementation Plan
Extract the validation, return a result with messages, and have the form render them unchanged.

## Testing Plan
- Input: a side list naming a cell absent from the sheet. Output: an error naming the cell.
- Input: a tile with no type plus auto tile rules. Output: rejected with a message.
- Input: valid fields. Output: no errors.

## Verification Plan
`dotnet test tests/Beacon.TileMaker.Tests` passes; `run-checks.sh --no-tighten` exits 0. The user enters a bad cell name in the tool and sees the message.
