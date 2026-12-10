namespace Beacon.Core.Tests.Architecture;

/// <summary><c>agent_docs/03_coding_guidelines.md</c>, enforced on Beacon.Core.</summary>
public class CoreCodingGuidelines
{
    private static readonly Assembly Core = typeof(BeaconCoreRegistration).Assembly;

    /// <summary>Models and Commands that are deliberately not registered, and why.</summary>
    private static readonly Dictionary<Type, string> Unregistered = new()
    {
        [typeof(SpriteFrame)] = "Immutable data parsed from a sprite sheet, held by SpriteSheet.",
        [typeof(SpriteSheet)] = "Parsed at load time and held by ActorSprite.Sheets.",
        [typeof(BehaviorTransition)] = "Built into an enemy's state machine, owned by the EnemyBehaviorState it leaves.",
        [typeof(EnemyBehaviorState)] = "A state machine node, created by the Command that builds the machine.",
        [typeof(TileCoordinate)] = "Value type created wherever a tile is addressed.",
        [typeof(TileRegion)] = "Built from level data and held by TileMap.",
        [typeof(TileType)] = "Enum.",
        [typeof(Collision)] = "Part of an actor Model, which owns it.",
        [typeof(IntVector)] = "Part of an actor or camera Model, which owns it.",
        [typeof(Motion)] = "Part of an actor Model, which owns it.",
        [typeof(SByteVector)] = "Part of Motion, which owns it.",
        [typeof(PixelPoint)] = "Value type created per use.",
        [typeof(PixelRect)] = "Value type created per use.",
        [typeof(ViewPlacement)] = "Value type returned by FitViewToWindow each frame.",
    };

    /// <summary>Test classes that cover behavior spanning several types, and why.</summary>
    private static readonly Dictionary<string, string> Unmirrored = new()
    {
        ["Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests"] = "Checks the shipped sprite sheet data, not a type.",
        ["Beacon.Core.Tests.Commands.Level.ShippedLevelTests"] = "Checks the shipped level files, not a type.",
        ["Beacon.Core.Tests.Commands.Simulation.PlayerControlStepTests"] = "Player control played out over StepSimulation.",
        ["Beacon.Core.Tests.Models.Spatial.SpatialOwnershipTests"] = "A rule across every owner of the spatial Models.",
    };

    [Fact]
    public void CommandsHaveOnlyExecute() => ArchitectureRules.AssertNone(
        "Commands must have a single public method named Execute",
        ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(Core)));

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        "Commands are stateless: instance fields are readonly and there are no settable properties",
        ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(Core)));

    [Fact]
    public void ThereAreNoServiceClasses() => ArchitectureRules.AssertNone(
        "No \"Service\" classes; group related Commands using folder structure",
        ArchitectureRules.ServiceTypes(ArchitectureRules.DeclaredTypes(Core)));

    [Fact]
    public void InterfaceExtensionsAreNamedAndPlacedAfterTheirInterface() => ArchitectureRules.AssertNone(
        "Extensions of IFoo are in a static class FooExtensions, in the same namespace and file as IFoo",
        ArchitectureRules.MisplacedExtensionClasses(ArchitectureRules.DeclaredTypes(Core)));

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        "At most four dependencies, unless marked [ExceedsDependencyLimit(\"reason\")]",
        ArchitectureRules.OverLimitConstructors(ArchitectureRules.DeclaredTypes(Core)));

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        "Register every new Command and Model in the composition root",
        ArchitectureRules.UnregisteredTypes(Core, new ServiceCollection().AddBeaconCore(), Unregistered));

    // Covers every project under src and tools, so a new one is checked without adding a test.
    [Fact]
    public void SourceFilesHaveNoUsingDirectives() => ArchitectureRules.AssertNone(
        "Source files have no using directives of their own; add a global using to the project's GlobalUsings.cs",
        ArchitectureRules.LocalUsings("src", "tools"));

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        "The test project mirrors the structure of the system under test",
        ArchitectureRules.UnmirroredTestClasses(typeof(CoreCodingGuidelines).Assembly, Core, Unmirrored));
}
