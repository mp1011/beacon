---
status: Done
subtask_of: plans/december_2026/2026_12_05_health_followup/plan.md
---

# Extend the static analysis to the tool and the tests

## Goal
Every project in `Beacon.slnx` is held to the same mechanical rules, and the jump arithmetic has a direct test.

## Context
- From `agent_docs/project_health/project_health_2026_12_5.md` §1. See `agent_docs/deep_dives/architecture_tests.md`.
- `src/Directory.Build.props` (`EnforceCodeStyleInBuild`, which makes `.editorconfig`'s IDE0130 namespace rule a build error) applies under `src/` only. `tools/Beacon.PixelSnap` and the three test projects are not covered.
- `tools/Beacon.PixelSnap` (29 files) uses the Commands/Models layout but has no architecture tests. `ArchitectureRules` is already link-compiled into `Beacon.Web.Tests`, so the same can be done for `Beacon.PixelSnap.Tests`.
- `LaunchJump` (`src/Beacon.Core/Commands/Movement/LaunchJump.cs`) turns a jump height into a launch speed by searching a stepped arc. It is tested only through `StartJumpTests`, `StartPlayerJumpTests` and friends. `UpdateView` (pure composition) is covered by `StepSimulationTests` and needs nothing.

## Requirements
1. The namespace-matches-folder rule is a build error in every project. Move `Directory.Build.props` to the repository root, or add equivalents; fix any namespaces this exposes, without behaviour changes. If the tests' layout makes the rule a poor fit for test projects, exclude them and record why.
2. `Beacon.PixelSnap.Tests` runs the architecture rules that fit a CLI tool (at least: Commands have only `Execute`, Commands are stateless, dependency limit, test mirroring). Any rule that does not fit is left out with a one-line reason in the test class. If PixelSnap has no DI composition root, the registration rule is skipped.
3. `LaunchJumpTests` checks the observable promise of `LaunchJump`: for several jump heights, a body launched from rest and stepped under `ApplyGravity` peaks at exactly that height in pixels (not one subpixel short), and a launch one speed unit slower falls short.
4. Existing tests pass unchanged.

## Implementation Plan
Follow `Beacon.Web.Tests/Architecture/WebCodingGuidelines.cs` for the PixelSnap test class. Update `agent_docs/deep_dives/architecture_tests.md` with the new scope.

## Testing Plan
- The new PixelSnap guideline tests pass. Temporarily adding a public non-`Execute` method to a PixelSnap Command makes `CommandsHaveOnlyExecute` fail with that type named; show the failure, then revert.
- A test file with a namespace not matching its folder fails the build; show the error, then revert.
- `LaunchJumpTests` as in requirement 3.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --no-tighten` exits 0.
