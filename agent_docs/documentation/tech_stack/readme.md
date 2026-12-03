# Tech Stack

Decided 2026-12-02 (interview, `agent_docs/plans/december_2026/tech_stack_decision/plan.md`).

## Summary
| Concern | Decision |
|---|---|
| Language / runtime | C# on .NET 10 (LTS) |
| Shipping targets | Web (WASM) first; native desktop (e.g. Steam) later without a rewrite. Mobile is out of scope. |
| Platform layer | Raylib-cs (thin bindings, one API on desktop and web) |
| Web build | .NET `browser-wasm` + raylib compiled with emscripten, linked through `NativeFileReference` (needs the `wasm-tools` workload) |
| Architecture | Raylib-free `Beacon.Core` library + thin host projects |
| Physics / collision | Custom (tiles, slopes, SAT for convex polygons) |
| Light | Hybrid: CPU gives the authoritative light values for gameplay; GPU shaders only do visual shading |
| Map authoring | Procedural generation plus hand edits (in-repo tooling, no external editor) |
| Tests | xUnit on `Beacon.Core` (`dotnet test`, headless) |
| CI | GitHub Actions: core tests + web publish |
| Performance baseline | 60 fps on a mid-range laptop in current Chrome, Firefox and Safari; WebGL2 is the baseline, so no WebGPU dependency |

## Pinned Versions
| Component | Version | Pinned by |
|---|---|---|
| .NET SDK | 10.0.401 (patch roll-forward) | `global.json` |
| Raylib-cs | 8.1.0 | `src/Beacon.Web/Beacon.Web.csproj` |
| raylib | 6.0 (prebuilt `browser-wasm/native/raylib.a` shipped in the Raylib-cs package) | Raylib-cs version |
| emscripten | 3.1.56 (from the `wasm-tools` workload, manifest 10.0.115/10.0.100) | installed workload |
| Microsoft.Extensions.DependencyInjection | 10.0.12 | project files |

**Native link:** verified (`dotnet build Beacon.slnx` and `dotnet publish src/Beacon.Web -c Release` both link `raylib.a` cleanly; requires `<EmccLinkOptimizationFlag>-O1</EmccLinkOptimizationFlag>` because `raylib.a` carries newer LLVM target features that Emscripten 3.1.56's `wasm-opt` rejects at `-O2` — see `agent_docs/deep_dives/web_host_toolchain.md`).
**Published size (`src/Beacon.Web/bin/Release/net10.0/publish/wwwroot`):**
- Uncompressed assets (18 files): **7.35 MB** (7,708,242 bytes) — largest: `dotnet.native.wasm` (3.06 MB), `System.Private.CoreLib.wasm` (1.11 MB), ICU data shards (2.55 MB combined, only one fetched per locale)
- Gzip (`.gz`): **2.66 MB** (2,784,558 bytes)
- Brotli (`.br`): **2.02 MB** (2,116,146 bytes)
- Total on disk (uncompressed + `.gz` + `.br`, 54 files): **12.02 MB** (12,608,946 bytes)

## Why
- **Web first:** zero-install play, easy playtest sharing, itch.io/portfolio hosting.
- **Raylib-cs over a full engine:** C#-to-web support in full engines is the weak point, and the game's distinctive systems (sparse infinite world, light rays with reflection/refraction, light-driven shading) are custom code anyway. Raylib gives us the window, input, audio, texture/sprite drawing and GLSL shaders on both web and desktop.
- **Custom collision:** platformer feel needs tight control, the tile shapes are limited (full / empty / four right-triangle orientations), and the same ray/polygon math is shared with light ray tracing.
- **Hybrid light:** light changes only on events (beacon lit, obstacle placed or rotated), so a CPU pass that is incremental, deterministic and cached per chunk is cheap and fully unit-testable. Shaders just read the result (a light-value texture per visible chunk plus beacon positions) to darken pixels.

## Project Layout (intended)
```
src/
  Beacon.Core/      pure C#, no raylib reference: sparse chunked world, tile layers,
                    collision, light solver, monsters/difficulty scaling, procgen
  Beacon.Web/       browser-wasm host: raylib-cs, rendering, input, audio, main loop
  Beacon.Desktop/   (later) native host sharing the rendering code with Web
tests/
  Beacon.Core.Tests/  xUnit
```
Rendering code that both hosts would share can move to a `Beacon.Render` library (it references raylib-cs) once the desktop host exists.

## Constraints and Known Risks
- **Main loop on web:** the browser must not be blocked. The frame loop runs as a per-frame callback (emscripten main loop / `requestAnimationFrame`), not as `while (!WindowShouldClose())`. Hosts own the loop; Core exposes `Update(dt)`.
- **Single-threaded:** treat .NET WASM as single-threaded (multithreading is still experimental). The light solver must be incremental and keep its work per frame within budget. Do not rely on `Task.Run` running in parallel.
- **Shader dialects:** web needs GLSL ES (`#version 100`/`300 es`), desktop needs GLSL 330. Keep shader sources per dialect, or generate them from one source.
- **Determinism:** Core must not depend on wall-clock time or unseeded randomness, so that tests and procgen are reproducible.
- **Download size / startup:** watch the published WASM size; enable trimming and AOT/relinking where it helps.
- **Toolchain unproven here:** the Raylib-cs + browser-wasm pipeline has to be confirmed with a spike (see `agent_docs/plans/december_2026/initial_project/01_toolchain_skeleton.md`) before game code depends on it. Fallback if it fails: keep Core unchanged and swap the web host for .NET browser-wasm + JS interop to WebGL2/WebAudio.
