---
status: Not Started
---

# Immediate: fix the failing automation(s)

## Goal
Make every automation below pass. The Work script marks this plan Done and clears it once they all do; do not change its status or edit this file.

## AUTOMATION: [light] dotnet test Beacon.slnx
Command: `dotnet test Beacon.slnx`

```
[… output truncated; showing the end]
  Beacon.RegionEditor -> C:\Users\mwpas\source\repos\beacon\tools\Beacon.RegionEditor\bin\Debug\net10.0-windows\Beacon.RegionEditor.dll
  Beacon.AnimationEditor -> C:\Users\mwpas\source\repos\beacon\tools\Beacon.AnimationEditor\bin\Debug\net10.0-windows\Beacon.AnimationEditor.dll
  Beacon.WorldMapEditor -> C:\Users\mwpas\source\repos\beacon\tools\Beacon.WorldMapEditor\bin\Debug\net10.0-windows\Beacon.WorldMapEditor.dll
  Beacon.Core.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\bin\Debug\net10.0\Beacon.Core.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\bin\Debug\net10.0\Beacon.Core.Tests.dll (.NETCoreApp,Version=v10.0)
  Beacon.PixelSnap.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.PixelSnap.Tests\bin\Debug\net10.0\Beacon.PixelSnap.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.PixelSnap.Tests\bin\Debug\net10.0\Beacon.PixelSnap.Tests.dll (.NETCoreApp,Version=v10.0)
  Beacon.TileMaker -> C:\Users\mwpas\source\repos\beacon\tools\Beacon.TileMaker\bin\Debug\net10.0-windows\Beacon.TileMaker.dll
A total of 1 test files matched the specified pattern.
  Beacon.LightBaker.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.LightBaker.Tests\bin\Debug\net10.0\Beacon.LightBaker.Tests.dll
  Beacon.RegionEditor.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.RegionEditor.Tests\bin\Debug\net10.0-windows\Beacon.RegionEditor.Tests.dll
  Beacon.AnimationEditor.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.AnimationEditor.Tests\bin\Debug\net10.0-windows\Beacon.AnimationEditor.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.LightBaker.Tests\bin\Debug\net10.0\Beacon.LightBaker.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.RegionEditor.Tests\bin\Debug\net10.0-windows\Beacon.RegionEditor.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.AnimationEditor.Tests\bin\Debug\net10.0-windows\Beacon.AnimationEditor.Tests.dll (.NETCoreApp,Version=v10.0)
  Beacon.WorldMapEditor.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.WorldMapEditor.Tests\bin\Debug\net10.0-windows\Beacon.WorldMapEditor.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.WorldMapEditor.Tests\bin\Debug\net10.0-windows\Beacon.WorldMapEditor.Tests.dll (.NETCoreApp,Version=v10.0)
  Beacon.TileMaker.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.TileMaker.Tests\bin\Debug\net10.0-windows\Beacon.TileMaker.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.TileMaker.Tests\bin\Debug\net10.0-windows\Beacon.TileMaker.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 144 ms - Beacon.TileMaker.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    74, Skipped:     0, Total:    74, Duration: 208 ms - Beacon.RegionEditor.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   117, Skipped:     0, Total:   117, Duration: 257 ms - Beacon.AnimationEditor.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    88, Skipped:     0, Total:    88, Duration: 1 s - Beacon.PixelSnap.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   321, Skipped:     0, Total:   321, Duration: 750 ms - Beacon.WorldMapEditor.Tests.dll (net10.0)
  Beacon.Web -> C:\Users\mwpas\source\repos\beacon\src\Beacon.Web\bin\Debug\net10.0\Beacon.Web.dll
  Beacon.Web.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.Web.Tests\bin\Debug\net10.0\Beacon.Web.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.Web.Tests\bin\Debug\net10.0\Beacon.Web.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5, Duration: 3 s - Beacon.LightBaker.Tests.dll (net10.0)
[xUnit.net 00:00:00.77]     Beacon.Web.Tests.Commands.Level.LoadWorldTests.ReturnsToTheWorldFromALevelWithItsEnemiesAndLayersGone [FAIL]

Passed!  - Failed:     0, Passed:    56, Skipped:     0, Total:    56, Duration: 4 s - Beacon.Analyzers.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:  1179, Skipped:     0, Total:  1179, Duration: 4 s - Beacon.Core.Tests.dll (net10.0)
  Failed Beacon.Web.Tests.Commands.Level.LoadWorldTests.ReturnsToTheWorldFromALevelWithItsEnemiesAndLayersGone [194 ms]
  Error Message:
   Assert.Empty() Failure: Collection was not empty
Collection: [TileLayer { Order = -10, ParallaxX = 1, ParallaxY = 1, Origin = TileCoordinate { X = 348, Y = -105 }, WorldWidth = 95, WorldHeight = 131, Tiles = System.Int32[,], Sheet = tiles, Anchor = TileCoordinate { X = 348, Y = -105 }, Mask = System.Boolean[,], Width = 5, Height = 5 }, TileLayer { Order = -1, ParallaxX = 0.8, ParallaxY = 0.8, Origin = TileCoordinate { X = 359, Y = -80 }, WorldWidth = 66, WorldHeight = 83, Tiles = System.Int32[,], Sheet = tiles, Anchor = TileCoordinate { X = 359, Y = -80 }, Mask = System.Boolean[,], Width = 2, Height = 2 }]
  Stack Trace:
     at Beacon.Web.Tests.Commands.Level.LoadWorldTests.ReturnsToTheWorldFromALevelWithItsEnemiesAndLayersGone() in C:\Users\mwpas\source\repos\beacon\tests\Beacon.Web.Tests\Commands\Level\LoadWorldTests.cs:line 43
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)

Failed!  - Failed:     1, Passed:    86, Skipped:     0, Total:    87, Duration: 3 s - Beacon.Web.Tests.dll (net10.0)
```

