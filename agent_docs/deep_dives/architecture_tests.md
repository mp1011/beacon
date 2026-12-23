# Architecture Tests

The mechanically checkable rules of `agent_docs/03_coding_guidelines.md`, run as part of `dotnet test` and so of the pre-push gate.

## Where
- `tests/Beacon.Core.Tests/Architecture/ArchitectureRules.cs`: the rule logic, link-compiled into `Beacon.Web.Tests` and `Beacon.PixelSnap.Tests`. Plain reflection and file scans; no library.
- `CoreCodingGuidelines.cs` / `WebCodingGuidelines.cs` / `PixelSnapCodingGuidelines.cs`: one test per rule, and the exclusion lists with their reasons.
- `ToolCodingGuidelines.cs`: the rule tests shared by the editors, link-compiled into `Beacon.AnimationEditor.Tests`, `Beacon.RegionEditor.Tests`, `Beacon.TileMaker.Tests` and `Beacon.SpriteStabilizer.Tests`; each derives from it with its own exclusion lists.
- `ArchitectureRuleDetection.cs`: hand-built offenders for the detection that is easy to get wrong.
- Folder and namespace: not a test. The root `.editorconfig` makes IDE0130 an error and the root `Directory.Build.props` turns on `EnforceCodeStyleInBuild`, so every project in `Beacon.slnx` (src, tools and tests) fails `dotnet build`.

Run the Core rules alone (no `wasm-tools` needed): `dotnet test tests/Beacon.Core.Tests --filter FullyQualifiedName~CodingGuidelines`.

- Named arguments: not a test either. `tools/Beacon.Analyzers` is a Roslyn analyzer that `Directory.Build.props` attaches to every project, so violations fail `dotnet build`. Its tests are `tests/Beacon.Analyzers.Tests`.

## Named argument analyzer
- It needs parameter names, so it works from the semantic model; a text scan cannot do this.
- A project that fails stops its dependents from compiling, so the first error list after a large change can be incomplete. Rebuild after fixing.
- BEA002 judges only calls that already have a named argument; fix BEA001 first.
- It compiles against Roslyn 4.14. Raising that version past the compiler in the SDK pinned by `global.json` stops the analyzer loading (warning CS9057), which silently turns the rule off.

## Runtime cast analyzer
- BEA003 (`RuntimeCastAnalyzer`) works on `IConversionOperation`s whose syntax is a written `(T)x` or `x as T`, and reports when the C# conversion is explicit and a reference or unboxing conversion. Compiler-inserted conversions never count.
- The exception list `agent_docs/cast_exceptions.json` reaches every project as an `AdditionalFiles` item from `Directory.Build.props` (analyzers may not read files themselves). It is parsed with `DataContractJsonSerializer`, which netstandard2.0 has; System.Text.Json would need shipping beside the analyzer.
- Matching is by the containing type's full name without type arguments (`Namespace.Outer.Inner`) and the member of the operation block: a lambda or local function counts as its enclosing member, an accessor as its property, a field initializer as its field.
- Test projects are covered too, since the analyzer runs on every project. A link-compiled file keeps its namespace, so one entry covers every project that compiles it.

## Behavior worth knowing
- A **Command** is a top-level concrete class in a `*.Commands.*` namespace. Nested helpers (e.g. `TraceLightWindow.Grid`) are not checked. A public property counts as a second public method.
- **Primary constructor captures are never `readonly`** in compiled code, so statelessness cannot be read from the field alone. A capture counts as state only when something outside a constructor assigns it, found by looking for `stfld` in the IL of the class and its closures. Passing a capture by `ref` is not detected.
- **Extensions**: the receiver is the first parameter of a static method, which covers both `this` parameters and `extension(...)` blocks. Only Beacon interfaces count. A class not named `*Extensions` is not checked.
- **Usings**: one test in Core scans all of `src/` and `tools/`, so a new project is covered without a new test. It is a line match, so a line reading `using X;` inside a block comment or raw string is also reported.
- **Test mirroring**: only classes named `*Tests` are checked; fixtures, helpers and the `*CodingGuidelines` classes have other names. A class with `Integration` in its namespace is exempt, so tests spanning several types need no exclusion.

- **PixelSnap**: runs Commands-have-only-Execute, stateless, dependency limit, registration and test mirroring. The dependency limit covers Commands only, since its Models are data records whose parameters are fields, not dependencies; the Models are all excluded from registration for the same reason. The Service and interface-extension rules are not run (no subject).

## When a rule fails
Fix the code. Where the exception is deliberate (architecture tests, and `agent_docs/cast_exceptions.json` for BEA003; named arguments have no escape hatch beyond those in the coding guidelines): add `[ExceedsDependencyLimit("why")]`, or add the type to `Unregistered` or `Unmirrored` with a one-line reason. The other rules have no escape hatch.
