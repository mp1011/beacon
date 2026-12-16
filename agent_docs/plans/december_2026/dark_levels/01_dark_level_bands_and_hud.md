---
status: Done
subtask_of: plans/december_2026/dark_levels/plan.md
---

# Dark Level Bands and HUD Gems

## Goal
As the player walks away from a lit Beacon, five gems at the right end of the HUD go dark one at a time from the right. The number of dark gems is the Dark Level (0–5) of the tile under the player's origin. The stamina bands become six Dark Level bands, which hold every per-level scaling value the later subtasks use.

## Context
- Parent: `plan.md`. Design: `agent_docs/documentation/design_documents/monster_difficulty_scaling/readme.md` ("Dark Levels").
- Today `src/Content/Config/stamina_bands.json` holds bands of `{ upToDistance, limit }`. It is parsed by `ParseStaminaBands` into the `StaminaBands` model, read through `FindStaminaLimit` (used by `RegulateEnemyStamina`), and loaded by `LoadStaminaBands` in the web host. Tests and the `CoreCodingGuidelines` architecture test refer to these types.
- The Dark Level is found from the light distance (`MeasureLightDistance`) of a tile: it is the index of the first band whose `upToDistance` reaches that distance, or the last band.
- The HUD art already has `gem_full` and `gem_empty` regions in `src/Content/hud.pixels.json`, uncommitted. `LayOutHud` builds the HUD pieces and `DrawHud` draws them.
- Decisions from the interview:
  - Each band holds the full per-level stats.
  - Speed, sight and stamina recovery are **multipliers** on each enemy's own stats.
  - The stamina limit stays an absolute cap.
  - Level 5 is expressed through numbers: damage-taken multiplier 0 and a huge recovery multiplier. Level 0's stamina lock is `staminaLimit: 0`. No special flags.
  - The gems sit at the right of the HUD and go dark from the right.
- Do not pin values from content JSON files in tests (project rule).

## Requirements
1. `stamina_bands.json` is renamed to `dark_level_bands.json` and holds exactly six bands, for Dark Levels 0–5. Every band except the last has `upToDistance`. Each band has:
   - `staminaLimit`
   - `staminaRecoveryMultiplier`
   - `damageTakenMultiplier`
   - `speedMultiplier`
   - `sightMultiplier`
   - `respawnHpLimit`
2. The model, parser, loader and lookups are renamed to Dark Level terms, for example `DarkLevelBands`, `ParseDarkLevelBands`, `LoadDarkLevelBands` and `FindDarkLevel`. The parser rejects bounds that do not ascend, a missing bound on any band but the last, and any band count other than six.
3. `FindDarkLevel` returns a tile's level (0–5) and its band. The stamina-limit lookup goes through it, and enemy stamina behaviour stays as it is today.
4. The HUD shows five gems at its right end. With Dark Level N, the rightmost N gems use `gem_empty` and the rest use `gem_full`. The level comes from the tile under the player's origin and updates every frame.
5. Starting values for the six bands are chosen to match the design readme. Level 0 has `staminaLimit` 0. Level 5 has `damageTakenMultiplier` 0 and a very large `staminaRecoveryMultiplier`. Level 2 uses ×1.0 multipliers. Later subtasks consume the multiplier and respawn fields.
6. The design readme and the "Current state" paragraph of `01_overview.md` mention the Dark Level HUD.

## Implementation Plan
- Rename the stamina-band types and files, extend the band record, and keep `FindStaminaLimit` (or fold it in) so that it reads `staminaLimit` from the band found by `FindDarkLevel`.
- Add a Core command that gives the player's current Dark Level, from the player's origin tile, for `LayOutHud`. Add gem pieces (new `HudRegions` entries) at the right end of the panel, inside the border.
- Update the `CoreCodingGuidelines` exemption entry for the renamed record.

## Testing Plan
- `ParseDarkLevelBandsTests`:
  - Valid JSON with six bands yields six bands with every field read.
  - Bounds that don't ascend, a missing middle bound, and five or seven bands each throw `FormatException`.
- `FindDarkLevelTests`: with a test light map and hand-built bands, tiles at distances inside each band, on each band edge and beyond the last bound return the expected levels 0–5.
- Existing `RegulateEnemyStaminaTests`, `FindStaminaLimitTests` and `BuildOrcBehaviorTests` pass, ported to the new band type, with the same limits.
- `LayOutHudTests`:
  - With the player standing on a tile of level N (test bands and light map), the layout has five gem pieces at the right of the panel, and exactly the rightmost N use the empty-gem region.
  - Levels 0 and 5 are covered.
- `LoadDarkLevelBandsTests` (web): the embedded file loads and gives six bands. It does not assert any values.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual: serve the build, walk down the level 3 hallway, and watch the gems go dark from the right.
