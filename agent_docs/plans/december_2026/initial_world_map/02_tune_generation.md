---
status: Done
subtask_of: plans/december_2026/initial_world_map/plan.md
---

# World Map Editor: Tune Generation Settings

## Goal
In the World Map Editor, the user can change any generation setting, see the world regenerate, roll a new random seed, and save the settings back to `world_generation.json`. This is how the user finds a world shape they like.

## Context
- Parent: `plan.md` (**Generation settings** table: every row is editable). Depends on `01_generate_and_view.md`.
- The user said they expect to settle on a good combination by tweaking the seed and settings, so fast feedback matters more than polish.
- Follow the Region Editor's save conventions (`agent_docs/deep_dives/region_editor.md`): Ctrl+S, an unsaved marker (`*`), and a prompt before closing with unsaved changes. Copy them rather than sharing code.
- Do not pin values from content JSON files in tests.

## Requirements
1. A side panel has one numeric input per setting, grouped as in the parent plan: world bounds, mountains, roughness, limits.
2. Changing a value regenerates the world and redraws it. The view keeps its pan and zoom. Regenerating the default-size world should take well under a second. If it doesn't, regenerate on commit (Enter or leaving the field) instead of on every keystroke.
3. An invalid combination (for example min > max) is shown at the field and is not applied, so the last valid world stays on screen. It can never be saved.
4. A **New seed** button sets a random seed and regenerates. The seed field shows the new value.
5. **Save** (Ctrl+S) writes `world_generation.json` with the same field order and formatting as the file has now. Saving an unedited file leaves it byte-identical.
6. The window title shows `*` while there are unsaved changes. Closing with unsaved changes asks whether to save, discard or cancel.
7. The deep dive `world_map_editor.md` covers the panel.

## Research
- Save conventions come from `Beacon.RegionEditor`: a `Dirty` flag, `ResolveUnsavedChanges` with `UnsavedChoice`, a `Save*` Command.
- `GenerateWorld` is already the runtime entry point, and `WorldView` is separate from the world, so regenerating keeps pan and zoom.
- The form pans on arrow keys, which must not be taken from a text field.
- Typing regenerates on each keystroke, so a slip could ask for a world too large to generate. The validation needs size limits, and `maxStep` must not overflow.
- The config is LF, but `core.autocrlf` can check it out as CRLF, so Save keeps the file's line endings.

## Context
- `tools/Beacon.WorldMapEditor/Commands/Generation/ParseWorldGenerationSettings.cs` (rules to extract)
- `tools/Beacon.WorldMapEditor/Views/EditorForm.cs`

## Implementation Plan
- `FormatWorldGenerationSettings` (settings → JSON text) mirrors the parser. Commands for applying an edit with validation, and for the dirty state.
- Reuse the validation from the parser in 01 (pull it out into a `ValidateWorldGenerationSettings` if needed), so the panel and the file share the same rules.

## Testing Plan
- `FormatWorldGenerationSettingsTests`:
  - Parsing then formatting gives the same text as the input (a hand-written fixture in the test, not the content file).
  - Formatting then parsing gives the same settings.
- Apply-edit tests:
  - A valid edit changes the settings and marks them dirty.
  - An invalid edit (min > max) returns an error and leaves settings and dirty state unchanged.
- New-seed test: with an injected random source, the seed changes to the value it gives and the settings are dirty.
- Save test: saving to a temp path writes text that parses back to the edited settings and clears dirty.
- The unsaved-changes prompt logic (save, discard, cancel) is tested as in the Region Editor's `ResolveUnsavedChanges`.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual:
  - Change mountain count and sharpness, and watch the world change in place.
  - Press New seed a few times.
  - Save, restart the editor, and see the same world.
