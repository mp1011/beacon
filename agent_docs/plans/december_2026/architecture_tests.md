---
status: Done
---

# Enforce coding guidelines with architecture tests

## Goal
Code that breaks a mechanically checkable rule in `agent_docs/03_coding_guidelines.md` fails `dotnet test Beacon.slnx`, and so the pre-push gate. The failure message names the offending type or file and the guideline it breaks. Rules that need judgement are still left to review.

## Context
- `scripts/work_dot_bat/run-checks.sh` already runs build and tests, so new tests join the gate without changes to `scripts/work_dot_bat/` (managed: do not edit).
- `tests/Beacon.Core.Tests/Composition/BeaconCoreRegistrationTests.cs` and `tests/Beacon.Web.Tests` already validate the container with `ValidateOnBuild`. That catches a *missing dependency* of a registered type, but not a Command or Model that nothing registers at all. Requirement 6 covers that gap.
- `Beacon.Web.Tests` needs the `wasm-tools` workload. Keep the Core rules runnable via `dotnet test tests/Beacon.Core.Tests` without it.
- `tools/Beacon.PixelSnap` is a standalone tool and does not follow the Models/Commands split. It is out of scope, except for requirement 7 (usings), if it already follows that rule.
- Some existing code may already break a rule (most likely the dependency limit). Run each rule once and look before deciding how to handle violations (see Implementation Plan).

## Requirements
Each rule is one test (or one theory). Each applies to `Beacon.Core` and `Beacon.Web`.

1. **Command shape.** Every concrete class in a `*.Commands.*` namespace has exactly one public instance method, named `Execute`, besides those inherited from `object`.
2. **Commands are stateless.** Every instance field of a Command is `readonly`, and a Command has no settable instance properties.
3. **No Service classes.** No type name ends in `Service`.
4. **Extension class naming.** Every static class whose name ends in `Extensions` and extends an interface `IFoo` is named `FooExtensions`. It sits in the same namespace as `IFoo` and in the same source file (checked by a source scan: `FooExtensions` is declared in the file that declares `IFoo`).
5. **Dependency limit.** No public constructor has more than four parameters, unless the class carries a new `[ExceedsDependencyLimit("reason")]` attribute (defined in Core) with a non-empty reason. Document the attribute in `03_coding_guidelines.md` and `agent_docs/deep_dives/dependency_injection.md`, replacing "say why in the class's summary".
6. **Registration completeness.** Every concrete, non-static type in a `*.Commands.*` or `*.Models.*` namespace has a registration in the `IServiceCollection` built by `AddBeaconCore` (Core types) or `AddBeaconCore` + `AddBeaconWeb` (Web types). Exclusions (for example, value-type Models that are created per frame rather than injected) go in an explicit list in the test, each with a one-line reason.
7. **No local usings.** No `.cs` file under `src/` (excluding `bin/` and `obj/`), other than `GlobalUsings.cs`, contains a `using` *directive*. `using` statements and declarations (`using var x = ...`) are allowed.
8. **Test mirroring.** Every test class `XTests` in `Beacon.Core.Tests` / `Beacon.Web.Tests` has a type `X` in the system under test, whose namespace is the test namespace with `.Tests` removed. Test helpers with no `Tests` suffix (e.g. `TestTileMaps`) are exempt.
9. **Folder matches namespace.** A root `.editorconfig` sets `dotnet_diagnostic.IDE0130.severity = error`, and `EnforceCodeStyleInBuild` is on for the `src` projects, so a namespace that doesn't match its folder fails `dotnet build`.
10. Every failure message lists *all* offenders (not just the first) and quotes the guideline, e.g. `Commands must have a single public method named Execute (03_coding_guidelines.md): Beacon.Core.Commands.Light.TraceLight has [Execute, Reset]`.
11. `03_coding_guidelines.md` gets a short note saying which rules are enforced by tests and where those tests live, so an agent who hits a failure knows where to look.

## Implementation Plan
- Put the Core rules in `tests/Beacon.Core.Tests/Architecture/` and the Web rules in `tests/Beacon.Web.Tests/Architecture/`. Share the rule logic through a small helper (for example, a link-compiled `ArchitectureRules.cs`) instead of copying it. Use plain reflection unless a library (NetArchTest, ArchUnitNET) is clearly simpler. If you add one, record it in `agent_docs/documentation/tech_stack/readme.md`.
- Source-scan rules (4 file check, 7) find the repo root by walking up from the test assembly's directory to `Beacon.slnx`. Rule 7 should match directives, not statements: a line-start `using` followed by a namespace or alias and `;`, at file or namespace scope. Make sure `using var` and `using (` don't match.
- Existing violations: fix ones that are cheap and local (a rename, a missing registration, a stray `using`). For anything bigger (for example, a class with six dependencies that needs a composing Command), don't refactor it in this plan. Add the attribute or exclusion with a reason, and write a suggestion under `agent_docs/plans/agent_suggestions/` registered with `plan-status.sh add`.
- Not in scope (left to review): POCO-ness and "simple" computed properties, hierarchical interfaces, Command vs extension-method choice, quality of folder grouping, and "Models with computed properties need tests".

## Testing Plan
Each rule is shown to fail on a real violation and pass on the clean tree:
- For each of rules 1–8, temporarily introduce one violation (for example, add a `public void Reset()` to a Command, add a `FooService` class, add a fifth constructor parameter without the attribute, comment out one registration, add `using System.Text;` to a Core file, add an `OrphanTests` class), run the relevant test project, and capture the failure message showing the offender. Then revert the change.
- Rule 7 is also shown to *not* flag a `using var` declaration in a method.
- Rule 9: temporarily put a mismatched `namespace` in one file; `dotnet build Beacon.slnx` fails with IDE0130.
- Record each failing message in the Outcome section.

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` are green on the clean tree.
- `dotnet test tests/Beacon.Core.Tests` runs the Core architecture tests without `wasm-tools`.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- The Outcome section lists, per rule, the induced failure message, plus any attributes, exclusions or suggestions added for pre-existing violations.

## Research
- Roslyn never marks a captured primary constructor parameter `readonly`, and every Command uses primary constructors, so requirement 2 as worded would fail them all. A capture counts as state only if something outside a constructor assigns it (IL scan for `stfld`).
- `TraceBeaconLight` has a private nested `Grid` class, so only top-level types count as Commands (and, for registration, as Commands or Models).
- Extension receivers are read as the first parameter of a static method, which also covers C# 14 `extension(...)` blocks. Only Beacon interfaces count: a framework interface's file is not ours.
- `tools/Beacon.PixelSnap` already has no `using` directives, so requirement 7 scans it too.

## Outcome
Implemented with plain reflection; no new library. See `agent_docs/deep_dives/architecture_tests.md`.

Deviation from the Implementation Plan: requirement 7 is one test in Core that scans all of `src/` and `tools/`, not one per test project, so a new project is covered without a new test.

### Pre-existing violations
- Rules 1-5, 7 and 9: none. No `[ExceedsDependencyLimit]` was needed.
- Rule 6: no unregistered Command. 12 Core Models are excluded with reasons in `CoreCodingGuidelines.Unregistered`: `SpriteFrame`, `SpriteSheet`, `TileCoordinate`, `TileRegion`, `TileType`, `Collision`, `IntVector`, `Motion`, `SByteVector`, `PixelPoint`, `PixelRect`, `ViewPlacement`.
- Rule 8: 4 cross-cutting test classes are excluded with reasons in `CoreCodingGuidelines.Unmirrored`: `ShippedSpriteSheetTests`, `ShippedLevelTests`, `PlayerControlStepTests`, `SpatialOwnershipTests`. Suggestion: `agent_docs/plans/agent_suggestions/mirror_cross_cutting_tests.md`.

### Induced failures
Each violation was temporary and the file was restored afterwards. Each message ends the failing test's output; `(03)` below stands for `(03_coding_guidelines.md)`.

| Rule | Violation | Message |
|---|---|---|
| 1 | `Reset()` on `TraceBeaconLight` | `Commands must have a single public method named Execute (03): Beacon.Core.Commands.Light.TraceBeaconLight has [Reset, Execute]` |
| 2 | field and property on `LaunchJump` | `Commands are stateless: instance fields are readonly and there are no settable properties (03): Beacon.Core.Commands.Movement.LaunchJump has non-readonly field _calls, settable property Calls` (rule 1 also failed) |
| 3 | `FooService` | `No "Service" classes; group related Commands using folder structure (03): Beacon.Core.Composition.FooService` |
| 4 | `MoverExtensions` on `IWalker`; `PositionedExtensions` in its own file | `Extensions of IFoo are in a static class FooExtensions, in the same namespace and file as IFoo (03): Beacon.Core.Interfaces.Spatial.MoverExtensions extends IWalker, so it must be named WalkerExtensions; Beacon.Core.Interfaces.Spatial.PositionedExtensions is not in the file that declares IPositioned` |
| 4 | property-only `extension(IWalker)` block in `StriderExtensions` | `... Beacon.Core.Interfaces.Spatial.StriderExtensions extends IWalker, so it must be named WalkerExtensions` |
| 5 | fifth parameter on `RunFrame` | `At most four dependencies, unless marked [ExceedsDependencyLimit("reason")] (03): Beacon.Web.Commands.Loop.RunFrame has 5 constructor parameters` |
| 6 | `TraceBeaconLight` registration commented out | `Register every new Command and Model in the composition root (03): Beacon.Core.Commands.Light.TraceBeaconLight` |
| 6 | `ShadeColor` registration commented out | `Register every new Command and Model in the composition root (03): Beacon.Web.Commands.Rendering.ShadeColor` |
| 7 | `using System.Text;` in `ParseSpriteSheet.cs` (which also has a `using var`, not reported) | `Source files have no using directives of their own; add a global using to the project's GlobalUsings.cs (03): src/Beacon.Core/Commands/Animation/ParseSpriteSheet.cs:1 has "using System.Text;"` |
| 8 | `OrphanTests` in each test project | `The test project mirrors the structure of the system under test (03): Beacon.Core.Tests.OrphanTests has no Beacon.Core.Orphan` (and the same for Web) |
| 9 | mismatched namespace in a Core file, then a Web file | `error IDE0130: Namespace "Beacon.Core.Models.Elsewhere" does not match folder structure, expected "Beacon.Core.Models.Light"` (and the same for Web) |

Heavy-test regression: skipped, none configured.
