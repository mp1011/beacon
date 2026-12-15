# Coding Guidelines

We distinguish between `Models`, `Commands`, and `Interfaces`

## Rules enforced by tests
Breaking one of these fails `dotnet test` (folder and namespace: `dotnet build`). The tests are in `tests/Beacon.Core.Tests/Architecture/` and `tests/Beacon.Web.Tests/Architecture/`; see `agent_docs/deep_dives/architecture_tests.md`.

- a Command's only public instance method is `Execute`, and it is stateless (readonly fields, no settable properties)
- no type name ends in `Service`
- extensions of `IFoo` named `*Extensions` are called `FooExtensions`, in the namespace and file of `IFoo`
- at most four constructor parameters, unless marked `[ExceedsDependencyLimit]`
- every Command and Model is registered, or listed in the test's exclusions with a reason
- no `using` directives outside `GlobalUsings.cs` (`src/` and `tools/`)
- a test class `XTests` mirrors a type `X`, sits in an `Integration/` folder, or is listed in the test's exclusions with a reason
- a namespace matches its folder (`src/`)

The build also enforces [Named Arguments](#named-arguments) and [No Runtime Casts](#no-runtime-casts).

Everything else here is left to review.

- Models are stateful, ideally POCO.
    - Computed properties are permitted but should be limited only to very simple operations.
    - group similar models by folder structure. Do not rely purely on names for organization.
    - Models representing game state can be registered by the dependency injection framework to be given to Commands

- Commands are stateless and dependency injected
    - a command has only a single public method called "execute". The name of the class signifies what the command does.
    - in terms of nomenclature we don't care to distinguish "queries" from "commands".
    - no "Service" classes. Group related commands using folder structure.

- Interfaces are how common behaviors can be given to models.
    - the model class itself defines the state
    - favor heirarchical interfaces. Example: an interface representing an object with position, and a derived interface representing an object with position and motion

- Behaviors (`Beacon.Core/Behaviors`) are the stateless implementations of enemy states (`IBehaviorState`); register them like Commands. See `deep_dives/enemy_behavior.md`.

# Named Arguments
A call that passes two or more arguments names each one whose purpose the expression does not already show.

```csharp
myObject.Foo(15, "strawberry");                 // no
myObject.Foo(units: 15, label: "strawberry");   // yes
myObject.Foo(units, label);                     // fine: the variables say what they are
myObject.Foo(units: units, label: label);       // overkill
myObject.Play(EnemyAnimations.Hurt);            // fine for `animation`: the value says it is one
myObject.Bar(15);                               // one argument needs no name
```

When the line is long, put each argument and the closing parenthesis on its own line:

```csharp
myObject.Foo(
    units: 15,
    label: "strawberry",
    date: DateTime.Now
);
```

`dotnet build` enforces this (`tools/Beacon.Analyzers`), as errors:
- **BEA001**, name the argument. A name is not needed when the parameter name appears in the value's own names: variable, member chain, called method or constructed type (`EnemyAnimations.Hurt` for `animation`, `new PixelPoint(...)` for `point`). The match must start a word, so `Stop` does not show `top`. Arguments nested inside the value and the text of literals do not count. For one or two letter parameters only the last identifier counts, as the whole name or its ending (`tileX` for `x`, but not `box.Left`).
- **BEA002**, split the call. It applies to a call with named arguments that is longer than 120 characters, or is already split but not one argument per line.

Not required, because C# cannot express it or it says nothing: expanded `params` arguments (the whole call), calls inside expression trees, and library parameters that are only numbered (`val1, val2`). Test code follows the same rule, so `Assert.Equal(expected: 2, actual: count)`.

# No Runtime Casts
Do not cast an object to a type the compiler cannot guarantee: no downcast `(Orc)enemy`, no `enemy as Orc`, no cast between unrelated interfaces, no unboxing `(int)boxed`. Such a cast hides a requirement from the signature and fails only at runtime.

Casts that cannot fail on the type of what they convert are fine: numeric (`(int)3.5`), enum (`(Mood)0`), user-defined conversions, and upcasts written out (`(IBounded)this`).

```csharp
private void Foo(IBar item)
{
    ((OtherClass)item).Function();   // no
}
```

Instead, ask:
- does `Function` logically belong in `IBar`?
- if not, is there another interface that has both `IBar`'s members and `Function`, which could be passed instead?

`dotnet build` enforces this (`tools/Beacon.Analyzers`) as **BEA003**. A deliberate exception (reflection, a framework API that only returns `object`) goes in `agent_docs/cast_exceptions.json`, naming the containing type's full name, optionally a member, and a non-blank reason:

```json
{ "type": "Beacon.Core.Tests.Architecture.ArchitectureRules", "member": "OpCodesByValue", "reason": "Reflection returns object." }
```

An entry without a reason allows nothing; a file that cannot be read is **BEA004**. Pattern tests (`x is Orc orc`) and `foreach (Orc orc in enemies)` are not checked, but the same advice applies.

# Interface Extension Methods
Interface Extension methods are an alternative to Commands.

These are defined in the same file as the interface itself in a static class named after the interface. If the interface is IFoo, the class name is FooExtensions.

## Choosing between Command and Interface Extension Methods
- choose a Command if the operation requires dependencies
- prefer a Command if the operation is complicated
- choose an Interface Extention Method for simple transformations that tightly relate to the interface itself

# Dependency Injection
Constructor parameters are a class's dependencies. Keep the list short enough to read at a glance.

- **Soft limit: four dependencies.** Exceeding it is allowed when splitting would be artificial; mark the class `[ExceedsDependencyLimit("why")]`. A blank reason does not count.
- When a class needs more, try in order:
    1. **Group similar dependencies** into a composing Command named for what the group does (e.g. `ApplyPlayerJump` runs `StartPlayerJump` then `CutPlayerJump`). The composing Command keeps the call order explicit in code.
    2. **Inject every implementation of a common interface** as `IEnumerable<T>` — only when the implementations are interchangeable, or their order does not matter. The container yields them in registration order, so order-sensitive steps would be ordered by the composition root, not by the code that runs them.
- A Model passed to sub-commands does not need to be a dependency of the composing Command too; let each sub-command take what it uses.
- Register every new Command and Model in the composition root (`AddBeaconCore` in `BeaconCoreRegistration` for Core, `AddBeaconWeb` in `BeaconWebRegistration` for Web).

See `agent_docs/deep_dives/dependency_injection.md` for the reasoning and current examples.

# Namespace Imports
- Each project declares every `using` as a `global using` in its `GlobalUsings.cs`; source files have no `using` directives of their own.
- When code needs a new namespace, add it to that project's `GlobalUsings.cs`.

# Unit Test Guidelines
- follow the pattern in which the test project mirrors the structure of the system under test
    - a test of behavior that spans several types (a simulation played out over steps, a rule across many Models, a check of shipped files) goes in the test project's `Integration/` folder. A test of one type does not.
- Models only require tests if they have computed properties. Otherwise, all testing occurs through Commands
- a composing Command is tested by constructing it from real sub-commands over hand-built Models and asserting on the combined effect
- **Never write a test that depends on a specific configuration value**: sprite origins, hitbox dimensions, tile metadata, frame regions and durations, level layouts, speeds, jump heights and the like. These are tuned freely, and tuning one must not break a test.
    - Don't load the shipped content (`src/Content/`, `src/Beacon.Web/Levels/`) to assert on what it says. Build the Model or JSON in the test, with values the test chooses.
    - Don't copy a configured value from code into an assertion or a setup. Set it on a hand-built Model, or derive the expected result from the constant or property that holds it.
    - Some existing tests break this rule (e.g. `ShippedSpriteSheetTests`); they are not a pattern to copy or extend.