---
status: Cancelled
---

# Validate DI registrations at build time

## Goal
A Command or Model missing from registration is caught by `dotnet test`, not only when the game first runs in a browser.

## Context
- Found while writing `agent_docs/plans/december_2026/di_guidelines.md`: splitting `DrawFrame` added two Web registrations in `src/Beacon.Web/Program.cs` that nothing but a browser run resolves.
- Core is covered indirectly (`StepSimulationTests` resolves the pipeline), Web is not: Beacon.Web has no test project.

## Requirements
1. A missing registration anywhere in the Core or Web graph fails a light test or the build.

## Implementation Plan
Options: build the provider with `new ServiceProviderOptions { ValidateOnBuild = true }` in `Program.Main` (fails at startup, still browser-only); or move Web's registrations into an `AddBeaconWeb()` extension that a test resolves `RunFrame` from (constructors only store dependencies, so no Raylib call happens). The second makes it testable without a browser.

## Testing Plan
Remove a registration, resolve `RunFrame` from a provider built with `ValidateOnBuild`, and observe the `InvalidOperationException`; restore it and observe success.

## Verification Plan
`dotnet test Beacon.slnx` green.

# CANCELLED
Justification: Not needed
