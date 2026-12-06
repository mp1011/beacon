---
status: Cancelled
---

# Verify the web toolchain end to end

## Goal
The moving box from `plans/december_2026/initial_project/01_toolchain_skeleton.md` is seen working in a browser.

## Context
That plan is blocked: the `wasm-tools` workload was not installed, so `Beacon.Web` has never been natively linked or run. Its `## Blocked — Needs User Input` section lists the steps. Subtasks 02 and 03 depend on this.

## Requirements
1. `dotnet publish src/Beacon.Web -c Release` succeeds and the published size is recorded in the tech stack doc.
2. Arrow keys move the box in current Chrome, Firefox and Safari.
3. `scripts/work_dot_bat/run-checks.sh` runs the build and tests.

## Testing Plan
Manual: the user serves the publish output and observes the box moving and stopping.

## Verification Plan
`dotnet test Beacon.slnx` and the publish command both succeed.

# CANCELLED
Justification: not needed
