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
  Failed Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryHeroFrameHasAPlayerSizedHitboxInsideItsRegion [32 ms]
  Error Message:
   Assert.Equal() Failure: Values differ
Expected: Tuple (12, 24)
Actual:   Tuple (12, 31)
  Stack Trace:
     at Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryHeroFrameHasAPlayerSizedHitboxInsideItsRegion() in C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\Commands\Animation\ShippedSpriteSheetTests.cs:line 82
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)
[xUnit.net 00:00:00.31]     Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(animation: "turn", steps: 1) [FAIL]
  Failed Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(animation: "turn", steps: 1) [2 ms]
  Error Message:
   Assert.All() Failure: 4 out of 4 items in the collection did not pass.
[0]: Item:  0
     Error: Assert.Equal() Failure: Values differ
            Expected: 1
            Actual:   2
[1]: Item:  1
     Error: Assert.Equal() Failure: Values differ
            Expected: 1
            Actual:   2
[2]: Item:  2
     Error: Assert.Equal() Failure: Values differ
            Expected: 1
            Actual:   2
[3]: Item:  3
     Error: Assert.Equal() Failure: Values differ
            Expected: 1
            Actual:   2
  Stack Trace:
     at Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(String animation, Int32 steps) in C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\Commands\Animation\ShippedSpriteSheetTests.cs:line 38
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(Object obj, Span`1 copyOfArgs, BindingFlags invokeAttr)
[xUnit.net 00:00:00.33]     Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(animation: "crouch_attack", steps: 2) [FAIL]
  Failed Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(animation: "crouch_attack", steps: 2) [< 1 ms]
  Error Message:
   Assert.All() Failure: 4 out of 4 items in the collection did not pass.
[0]: Item:  0
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
[1]: Item:  1
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
[2]: Item:  2
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
[3]: Item:  3
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
  Stack Trace:
     at Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(String animation, Int32 steps) in C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\Commands\Animation\ShippedSpriteSheetTests.cs:line 38
   at InvokeStub_ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
[xUnit.net 00:00:00.33]     Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(animation: "attack", steps: 2) [FAIL]
  Failed Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(animation: "attack", steps: 2) [< 1 ms]
  Error Message:
   Assert.All() Failure: 4 out of 4 items in the collection did not pass.
[0]: Item:  0
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
[1]: Item:  1
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
[2]: Item:  2
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
[3]: Item:  3
     Error: Assert.Equal() Failure: Values differ
            Expected: 2
            Actual:   3
  Stack Trace:
     at Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(String animation, Int32 steps) in C:\Users\mwpas\source\repos\beacon\tests\Beacon.Core.Tests\Commands\Animation\ShippedSpriteSheetTests.cs:line 38
   at InvokeStub_ShippedSpriteSheetTests.EveryFrameOfAHeroAnimationLastsItsIntendedSteps(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)

Passed!  - Failed:     0, Passed:    87, Skipped:     0, Total:    87, Duration: 35 ms - Beacon.AnimationEditor.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    61, Skipped:     0, Total:    61, Duration: 315 ms - Beacon.PixelSnap.Tests.dll (net10.0)

Failed!  - Failed:     4, Passed:   361, Skipped:     0, Total:   365, Duration: 244 ms - Beacon.Core.Tests.dll (net10.0)
  Beacon.Web -> C:\Users\mwpas\source\repos\beacon\src\Beacon.Web\bin\Debug\net10.0\Beacon.Web.dll
  Beacon.Web.Tests -> C:\Users\mwpas\source\repos\beacon\tests\Beacon.Web.Tests\bin\Debug\net10.0\Beacon.Web.Tests.dll
Test run for C:\Users\mwpas\source\repos\beacon\tests\Beacon.Web.Tests\bin\Debug\net10.0\Beacon.Web.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    37, Skipped:     0, Total:    37, Duration: 292 ms - Beacon.Web.Tests.dll (net10.0)
```

