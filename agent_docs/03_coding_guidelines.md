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
- a test class `XTests` mirrors a type `X`, or is listed in the test's exclusions with a reason
- a namespace matches its folder (`src/`)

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
- Models only require tests if they have computed properties. Otherwise, all testing occurs through Commands
- a composing Command is tested by constructing it from real sub-commands over hand-built Models and asserting on the combined effect