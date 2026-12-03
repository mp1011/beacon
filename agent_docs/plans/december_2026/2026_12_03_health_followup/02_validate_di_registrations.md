---
status: Done
subtask_of: plans/december_2026/2026_12_03_health_followup/plan.md
---

# Validate DI registrations in light tests

## Goal
A Command or Model missing from registration, in Core or Web, fails `dotnet test` instead of only failing at startup in a browser.

## Context
- Promotes `agent_docs/plans/agent_suggestions/validate_di_registrations.md`. Its Implementation Plan holds the reasoning. The user cancels that suggestion once this is done.
- From `agent_docs/project_health/project_health_2026_12_3.md` §3: `Beacon.Web` has no test project, and its 9 registrations in `src/Beacon.Web/Program.cs` are checked only by a browser run.
- `Beacon.Web` targets browser-wasm. A test project that references it may not build or run on the desktop test host. Find out early.

## Requirements
1. Web's registrations move into an `AddBeaconWeb()` extension. `Program.Main` calls it.
2. A light test builds the full Core + Web provider with `ValidateOnBuild = true` and `ValidateScopes = true`, and resolves `RunFrame` and the startup Commands that `Program.Main` uses.
3. The test runs under `dotnet test Beacon.slnx` without a browser, and without calling Raylib.
4. If Web cannot be referenced from a desktop test project, stop. Set this plan to "Blocked - User Input Required" and list the options (for example, a link-compiled registration file, or a separate non-wasm assembly for the composition root).

## Implementation Plan
Follow the second option in the suggestion. Mirror `tests/Beacon.Core.Tests/Composition/BeaconCoreRegistrationTests.cs`. Update `agent_docs/deep_dives/dependency_injection.md` and the "Register every new Command and Model" line in `03_coding_guidelines.md` to name `AddBeaconWeb`.

## Testing Plan
The new test resolves `RunFrame` from a validated provider and passes. Deleting one Web registration (for example, `DrawActors`) makes it throw `InvalidOperationException` naming the missing service. Show both runs.

## Verification Plan
`dotnet test Beacon.slnx` is green. Show the failing run with a registration removed.

## Outcome (2026-12-03)
- `AddBeaconWeb()` lives in `src/Beacon.Web/Composition/BeaconWebRegistration.cs`, and `Program.Main` calls it.
- The test is in a new project, `tests/Beacon.Web.Tests`, added to `Beacon.slnx`. A desktop test project can reference the browser-wasm host, so requirement 4 did not apply. The project suppresses CA1416 (browser-only API).
- Building that project needs `wasm-tools`. `dotnet test tests/Beacon.Core.Tests` still works without it.
- With `ValidateOnBuild`, removing `DrawActors` throws an `AggregateException` whose inner `InvalidOperationException`s name the missing service, not a bare `InvalidOperationException`: "Unable to resolve service for type 'Beacon.Web.Commands.Rendering.DrawActors' while attempting to activate 'Beacon.Web.Commands.Rendering.DrawWorld'".
- A class that only `Program.Main` resolves is invisible to `ValidateOnBuild`, so the test resolves each by name. Before the registrations moved, it failed with a bare `InvalidOperationException`: "No service for type 'Beacon.Web.Commands.Rendering.CreateVirtualScreen' has been registered."
- Verification: `run-checks.sh --no-tighten` exits 0 (118 Core tests and 1 Web test pass), and the Release publish succeeds. The game was not run in a browser.
