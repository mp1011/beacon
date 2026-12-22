---
status: Not Started
---

# Immediate: fix the failing automation(s)

## Goal
Make every automation below pass. The Work script marks this plan Done and clears it once they all do; do not change its status or edit this file.

## AUTOMATION: Duplication Check
Command: `Duplication Check`

```
Duplication check failed: 8 duplicated 8-line blocks (baseline 0).
Top offending file pairs:
  8x  src/Beacon.Core/Models/Actors/Orc.cs <-> src/Beacon.Core/Models/Actors/Scittertooth.cs

Either remove the duplication or accept it deliberately: `work_dot_bat check-duplication update [--allow-regression]`.
```

