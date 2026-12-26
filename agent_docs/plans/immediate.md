---
status: In Progress
---

# Immediate: fix the failing automation(s)

## Goal
Make every automation below pass. The Work script marks this plan Done and clears it once they all do; do not change its status or edit this file.

## AUTOMATION: [light] dotnet test Beacon.slnx
Command: `dotnet test Beacon.slnx`

```
[… output truncated; showing the end]
  Beacon.SpriteStabilizer -> C:\Users\mwpas\source\repos\beacon\tools\Beacon.SpriteStabilizer\bin\Debug\net10.0\Beacon.SpriteStabilizer.dll
  Beacon.TileMaker -> C:\Users\mwpas\source\repos\beacon\tools\Beacon.TileMaker\bin\Debug\net10.0-windows\Beacon.TileMaker.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\bin\Debug\net10.0\Beacon.Core.Tests.dll (.NETCoreApp,Version=v10.0)
  Beacon.PixelSnap.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.PixelSnap.Tests\bin\Debug\net10.0\Beacon.PixelSnap.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.PixelSnap.Tests\bin\Debug\net10.0\Beacon.PixelSnap.Tests.dll (.NETCoreApp,Version=v10.0)
  Beacon.LightBaker.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.LightBaker.Tests\bin\Debug\net10.0\Beacon.LightBaker.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.LightBaker.Tests\bin\Debug\net10.0\Beacon.LightBaker.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Beacon.WorldMapEditor.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.WorldMapEditor.Tests\bin\Debug\net10.0-windows\Beacon.WorldMapEditor.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.WorldMapEditor.Tests\bin\Debug\net10.0-windows\Beacon.WorldMapEditor.Tests.dll (.NETCoreApp,Version=v10.0)
  Beacon.AnimationEditor.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.AnimationEditor.Tests\bin\Debug\net10.0-windows\Beacon.AnimationEditor.Tests.dll
  Beacon.TileMaker.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.TileMaker.Tests\bin\Debug\net10.0-windows\Beacon.TileMaker.Tests.dll
  Beacon.SpriteStabilizer.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.SpriteStabilizer.Tests\bin\Debug\net10.0\Beacon.SpriteStabilizer.Tests.dll
  Beacon.RegionEditor.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.RegionEditor.Tests\bin\Debug\net10.0-windows\Beacon.RegionEditor.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.AnimationEditor.Tests\bin\Debug\net10.0-windows\Beacon.AnimationEditor.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.SpriteStabilizer.Tests\bin\Debug\net10.0\Beacon.SpriteStabilizer.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.TileMaker.Tests\bin\Debug\net10.0-windows\Beacon.TileMaker.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.RegionEditor.Tests\bin\Debug\net10.0-windows\Beacon.RegionEditor.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    74, Skipped:     0, Total:    74, Duration: 265 ms - Beacon.RegionEditor.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   117, Skipped:     0, Total:   117, Duration: 356 ms - Beacon.AnimationEditor.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   103, Skipped:     0, Total:   103, Duration: 660 ms - Beacon.SpriteStabilizer.Tests.dll (net10.0)
[xUnit.net 00:00:01.93]     Beacon.Core.Tests.Architecture.StructureDocRuleDetection.TheRealStructureDocMatchesTheRepository [FAIL]
  Failed Beacon.Core.Tests.Architecture.StructureDocRuleDetection.TheRealStructureDocMatchesTheRepository [370 ms]
  Error Message:
   agent_docs/02_project_structure.md matches src/ (run scripts/work_dot_bat/update-project-structure.sh) (03_coding_guidelines.md): src/Beacon.Core/Models/Level/LayerMask.cs is not in the doc; src/Content/World/Regions/island_temple.region is not in the doc; src/Content/World/Regions/sky.secondary is not in the doc
  Stack Trace:
     at Beacon.Core.Tests.Architecture.ArchitectureRules.AssertNone(String guideline, IReadOnlyList`1 offenders) in C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\Architecture\ArchitectureRules.cs:line 166
   at Beacon.Core.Tests.Architecture.StructureDocRuleDetection.TheRealStructureDocMatchesTheRepository() in C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\Architecture\StructureDocRuleDetection.cs:line 76
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)

Passed!  - Failed:     0, Passed:   101, Skipped:     0, Total:   101, Duration: 833 ms - Beacon.TileMaker.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   542, Skipped:     0, Total:   542, Duration: 1 s - Beacon.WorldMapEditor.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   105, Skipped:     0, Total:   105, Duration: 2 s - Beacon.PixelSnap.Tests.dll (net10.0)
  Beacon.Web -> C:\Users\mwpas\source\repos\beacon\src\Beacon.Web\bin\Debug\net10.0\Beacon.Web.dll
  Beacon.Web.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.Web.Tests\bin\Debug\net10.0\Beacon.Web.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.Web.Tests\bin\Debug\net10.0\Beacon.Web.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    56, Skipped:     0, Total:    56, Duration: 5 s - Beacon.Analyzers.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 5 s - Beacon.LightBaker.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   106, Skipped:     0, Total:   106, Duration: 3 s - Beacon.Web.Tests.dll (net10.0)

Failed!  - Failed:     1, Passed:  1422, Skipped:     0, Total:  1423, Duration: 11 s - Beacon.Core.Tests.dll (net10.0)
```

