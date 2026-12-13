---
status: Ready for Review
---

# Decide where cross-cutting tests live

## Goal
Tests that cover behavior spanning several types have a convention, instead of each being an exclusion from the test mirroring rule.

## Context
`CoreCodingGuidelines.Unmirrored` excludes `ShippedSpriteSheetTests`, `ShippedLevelTests`, `PlayerControlStepTests` and `SpatialOwnershipTests`: none has a type of the same name. Found while adding the architecture tests (`agent_docs/deep_dives/architecture_tests.md`).

## Requirements
1. Either the exclusions are confirmed as the intended convention, or these tests move somewhere the rule recognises (for example, a dedicated folder it exempts) and the exclusion list is empty.

## Implementation Plan
A decision first. Renaming a class to dodge the `Tests` suffix would hide it from the rule rather than satisfy it.

## Testing Plan
`dotnet test tests/Beacon.Core.Tests` passes, and an `OrphanTests` class elsewhere still fails the mirroring rule.

## Verification Plan
`dotnet test Beacon.slnx` green.

## Outcome
Integration tests live in a test project's `Integration/` folder, which the mirroring rule exempts. Five classes moved there (`StompStepTests` had joined the four above), and the Core exclusion list is empty.
