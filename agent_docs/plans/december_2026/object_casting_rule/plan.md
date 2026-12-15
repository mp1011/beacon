---
status: Ready for Review
---

# GOAL
Forbid runtime casting of a type that is not guaranteed at compile-time.

# Example
src\Beacon.Core\Commands\Behavior\BuildOrcBehavior.cs
```
    private bool ShouldChase(IEnemy enemy)
    {
        var (offset, inSight) = sensePlayer.Execute(enemy);
        return inSight && Math.Abs(offset) > ((Orc)enemy).AttackDistance;
    }
```

# Acceptance Criteria
1. Adjust the coding guidelines document to avoid casting objects (casting numbers is fine)
2. Add to the automatic code checks rules to avoid object casts like (Foo)bar or "bar as Foo"
3. Provide an override json file to allow a violation of rule #2 

# What to do instead
If you have something like:
```
private void Foo(IBar item)
{
    ((OtherClass)item).Function();
}
```
Consider these possibilities:
- does "Function" logically belong in IBar?
- if not, is there another interface that includes both IBar's properties, and Function, which we could pass instead?
## Context
- `tools/Beacon.Analyzers` is the build-time rule host (`Directory.Build.props` attaches it to every project); the new rule lives there beside `NamedArgumentsAnalyzer` (BEA001/BEA002).
- Analyzers target netstandard2.0 and may not read files directly (RS1035); the override file reaches the analyzer as an `AdditionalFiles` item declared in `Directory.Build.props`.
- Existing casts that the rule reports (enemy behaviors casting `IEnemy` to `JawBat`/`Orc`/`ITargetSeeker`, reflection and WinForms `Tag` unboxing) are allow-listed rather than refactored here; their removal is a separate suggestion plan.

## Research
- A "runtime cast not guaranteed at compile time" is an explicit *reference* conversion (downcast, interface-to-interface/class) or an *unboxing* conversion. Numeric, enum, user-defined and nullable-value conversions, and upcasts written out explicitly (`(IBounded)this`), cannot fail at runtime and stay allowed.
- Roslyn's `IConversionOperation` covers both syntaxes: a `(Foo)bar` cast and `bar as Foo` (`IsTryCast`), and its `Conversion` says whether it is implicit, reference or unboxing.
- Pattern type tests (`x is Foo f`, `switch { Foo f => }`) and `foreach (Foo f in bars)` also test types at runtime, but the acceptance criteria only name the two cast syntaxes. They are left out of scope.

## Requirements
1. `03_coding_guidelines.md` tells writers not to downcast and what to do instead.
2. `dotnet build` fails with **BEA003** on `(Foo)bar` and `bar as Foo` when the conversion can fail at runtime.
3. `agent_docs/cast_exceptions.json` lists allowed violations by containing type (and optionally member), each with a non-blank reason.

## Implementation Plan
- `tools/Beacon.Analyzers/RuntimeCastAnalyzer.cs`: operation action on `OperationKind.Conversion`; report BEA003 when the syntax is a cast or `as` and the conversion is explicit reference or unboxing, unless an exception matches.
- `tools/Beacon.Analyzers/CastExceptions.cs`: reads the additional file whose name is `cast_exceptions.json` (DataContractJsonSerializer, in netstandard2.0). An unreadable file is **BEA004**, so a typo cannot silently turn the rule off.
- Matching: the cast's containing named type's full name (`Namespace.Outer.Inner`), and, when the entry gives `member`, the name of the enclosing member (lambdas and local functions count as their enclosing member).
- `Directory.Build.props`: add `agent_docs/cast_exceptions.json` as `AdditionalFiles` for every analyzed project.

## Testing Plan
`tests/Beacon.Analyzers.Tests/RuntimeCastAnalyzerTests.cs` compiles snippets with the analyzer and an in-memory additional file, then asserts on the reported diagnostic ids:
- downcast, interface cross-cast, `as` downcast, and unboxing are reported;
- numeric, enum, explicit upcast, implicit `as`, and user-defined conversions are not;
- an exception naming the type (no member) silences it; one naming another member does not; one with a blank reason does not;
- malformed JSON reports BEA004.

## Verification Plan
`dotnet build Beacon.slnx` passes with no BEA003 (every existing cast is either allowed by a conversion kind or listed); `dotnet test tests/Beacon.Analyzers.Tests` passes; `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
