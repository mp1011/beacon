# Web Host Toolchain

How `Beacon.Web` is put together. Native link (`dotnet build Beacon.slnx`) and Release publish (`dotnet publish src/Beacon.Web -c Release`) are verified with `wasm-tools` 10.0.115/10.0.100 (Emscripten 3.1.56).

## Pieces
- `Microsoft.NET.Sdk.WebAssembly` with `RuntimeIdentifier=browser-wasm`.
- raylib comes from the Raylib-cs package, which adds its own `NativeFileReference` and `-sUSE_GLFW=3`. Do not add a second reference.
- `<EmccLinkOptimizationFlag>-O1</EmccLinkOptimizationFlag>`: `Raylib-cs` 8.1.0's prebuilt `raylib.a` embeds `bulk-memory-opt` and `call-indirect-overlong` in its wasm `target_features` section; Emscripten 3.1.56's bundled `wasm-opt` (invoked by `emcc` at `-O2`) rejects `--enable-bulk-memory-opt`. Linking at `-O1` skips `wasm-opt` while keeping managed trimming and native optimizations.
- The browser owns the loop: `wwwroot/main.js` calls the `[JSExport]` `Program.Frame` from `requestAnimationFrame`. Never call `WindowShouldClose` in a loop or `SetTargetFPS`.
- `main.js` sets `Module.canvas` before `runMain()`, because `InitWindow` runs in `Main`.
- `WasmFingerprintAssets=false` lets `main.js` import `./_framework/dotnet.js` without an import map.
  - The cost: `_framework/` file names never change, so after a republish the browser can mix cached and new files. This shows up as a low-level WASM failure at startup (abort/unreachable/integrity), not a .NET exception. Fix: DevTools → Network → Disable cache + Ctrl+Shift+R, or Application → Clear site data. Rule this out before debugging code.

## Build step: Beacon light
Building or publishing `Beacon.Web` first runs `tools/Beacon.LightBaker` when the world, the tile sheet's types, the tool or Core has changed, updating `src/Content/World/beacons.light` in the source tree before it is embedded. See `beacon_light.md` ("Light cache").

## Fixed step
`AccumulateFixedSteps` returns how many steps are due; the host runs `StepSimulation` that many times. At most 5 steps run per frame, and a longer backlog is dropped.

## Without `wasm-tools`
- Anything that builds the solution fails with `NETSDK1147`.
- Core tests: `dotnet test tests/Beacon.Core.Tests`.
- C# compile check of the host only (output does not run): `dotnet build src/Beacon.Web -p:WasmBuildNative=false`.
