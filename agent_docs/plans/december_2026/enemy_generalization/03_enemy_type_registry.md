---
status: Done
subtask_of: plans/december_2026/enemy_generalization/enemy_generalization.md
---

# Enemy type registry

## Goal
A designer adds a new enemy type by editing content only, as long as it reuses an existing kind of AI. For example, a tougher "brute" orc with its own stats file and sprite sheet gets an entry in `src/Content/Config/enemies.json` with a new level marker, and placing that marker in a level spawns it. No C# changes are needed. Orcs and JawBats themselves are defined through the same registry instead of being hard-coded.

## Context
- Parent: `enemy_generalization.md`. Depends on subtasks 01 and 02 (roster, per-type templates, many instances).
- Interview decisions (2026-12-15):
  - Each **kind** (the C# class plus its behavior graph: today `Orc` / `BuildOrcBehavior` and `JawBat` / `BuildJawBatBehavior`) stays in code.
  - A **content registry** maps each **type** to a kind, a stats file, a sprite sheet, an ASCII level character and a bitmap level colour.
  - Levels mark spawns with the marker each type declares. The existing `N` / `0x000080` (orc) and `J` / `0x008080` (JawBat) keep working because the registry declares them.
- Hard-coded today: the marker constants in `ParseLevelMap` and `ParseBitmapLevelMap`; per-kind loaders `LoadOrcStats` / `LoadJawBatStats` / `LoadOrcSprite` / `LoadJawBatSprite` and their calls in `Program.cs`; per-kind textures in `LoadSpriteTextures`; per-kind spawn lists on `TileMap`; and whatever per-kind dispatch subtasks 01 and 02 leave in the roster loops (`DrawActors`'s switch, `UpdateView`, `ResolveAttacks`, `MoveActors`).
- Reserved markers: `#`, `.`, `P`, `B`, `b` in ASCII, and the player, wall, empty and Beacon colours in bitmaps. The registry must not reuse them.
- Content JSON is embedded from `src/Content/Config` (see `src/Beacon.Web/Beacon.Web.csproj`). Tests must not pin values from content JSON: feed registry JSON inline.

## Requirements
1. `src/Content/Config/enemies.json` lists enemy types. Each entry gives a type name, a kind (`orc` or `jawbat`), a stats file, a sprite sheet (JSON and PNG), an ASCII marker character and a bitmap marker colour.
2. Both level parsers look up enemy markers in the registry and record typed spawns (type plus tile) on `TileMap`, replacing the per-kind spawn lists. An unknown character still fails with today's `FormatException` message. A registry entry that duplicates a reserved or already-used marker, or names an unknown kind, fails at load with a clear message.
3. At startup, each registered type's stats and sheet are loaded into its template, and its texture is loaded once. Spawning builds an instance of the type's kind from that template.
4. Two types of the same kind with different stats (e.g. `orc` and a test-only `brute`) can coexist in one level, each with its own stats.
5. Adding a new kind takes one C# kind implementation (class, behavior graph, per-kind hooks such as drawing and hit rules) and its registration, with no edits to the roster loops, level parsers or loaders. The section "Adding to it" in `agent_docs/deep_dives/enemy_behavior.md` says exactly this.
6. Orcs and JawBats in the shipped levels behave exactly as before.

## Implementation Plan
- Parse the registry into a model (e.g. `EnemyTypeRegistry`) loaded before the level.
- Introduce a per-kind abstraction (e.g. `IEnemyKind`) that the roster loops dispatch through, replacing the remaining `Orc`/`JawBat` switches.
- Leave the shape of the per-kind hooks to the implementer. Keep stats parsing per kind, because the stats schemas differ.

## Testing Plan
- Registry parsing: inline JSON with two types yields both, with their kind, files and markers. A duplicate marker, a reserved marker (`P`) or an unknown kind each throws with a message naming the entry.
- Level parsing: with an inline registry that maps `X` to a `brute` orc type, an ASCII map containing `X` and `N` yields a `brute` spawn and an `orc` spawn at the right tiles. The same works for a bitmap with the registered colours. An unregistered character still throws.
- Spawning: given templates with different inline health for `orc` and `brute`, spawning both creates two `Orc` instances with their own type's health.
- Dispatch: a roster containing both kinds draws, animates and resolves attacks for each (observed through the existing hit, hurt and draw-order tests running with registry-built enemies).

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual (user): add a second orc-kind entry to `enemies.json` with a copy of `orc.stats.json` at different hitpoints and a new marker. Place it in `level01.txt`, publish and serve: it appears and takes more or fewer hits to kill.
