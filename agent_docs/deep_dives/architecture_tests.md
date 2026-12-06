# Architecture Tests

The mechanically checkable rules of `agent_docs/03_coding_guidelines.md`, run as part of `dotnet test` and so of the pre-push gate.

## Where
- `tests/Beacon.Core.Tests/Architecture/ArchitectureRules.cs`: the rule logic, link-compiled into `Beacon.Web.Tests` and `Beacon.PixelSnap.Tests`. Plain reflection and file scans; no library.
- `CoreCodingGuidelines.cs` / `WebCodingGuidelines.cs` / `PixelSnapCodingGuidelines.cs`: one test per rule, and the exclusion lists with their reasons.
- `ArchitectureRuleDetection.cs`: hand-built offenders for the detection that is easy to get wrong.
- Folder and namespace: not a test. The root `.editorconfig` makes IDE0130 an error and the root `Directory.Build.props` turns on `EnforceCodeStyleInBuild`, so every project in `Beacon.slnx` (src, tools and tests) fails `dotnet build`.

Run the Core rules alone (no `wasm-tools` needed): `dotnet test tests/Beacon.Core.Tests --filter FullyQualifiedName~CodingGuidelines`.

## Behavior worth knowing
- A **Command** is a top-level concrete class in a `*.Commands.*` namespace. Nested helpers (e.g. `TraceBeaconLight.Grid`) are not checked. A public property counts as a second public method.
- **Primary constructor captures are never `readonly`** in compiled code, so statelessness cannot be read from the field alone. A capture counts as state only when something outside a constructor assigns it, found by looking for `stfld` in the IL of the class and its closures. Passing a capture by `ref` is not detected.
- **Extensions**: the receiver is the first parameter of a static method, which covers both `this` parameters and `extension(...)` blocks. Only Beacon interfaces count. A class not named `*Extensions` is not checked.
- **Usings**: one test in Core scans all of `src/` and `tools/`, so a new project is covered without a new test. It is a line match, so a line reading `using X;` inside a block comment or raw string is also reported.
- **Test mirroring**: only classes named `*Tests` are checked; fixtures, helpers and the `*CodingGuidelines` classes have other names.

- **PixelSnap**: runs Commands-have-only-Execute, stateless, dependency limit, registration and test mirroring. The dependency limit covers Commands only, since its Models are data records whose parameters are fields, not dependencies; the Models are all excluded from registration for the same reason. The Service and interface-extension rules are not run (no subject).

## When a rule fails
Fix the code. Where the exception is deliberate: add `[ExceedsDependencyLimit("why")]`, or add the type to `Unregistered` or `Unmirrored` with a one-line reason. The other rules have no escape hatch.
