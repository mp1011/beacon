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
        [typeof(StaminaBand)] = "Parsed from the stamina bands JSON and held by StaminaBands.",
        [typeof(EnemyBehaviorState)] = "A state machine node, created by the Command that builds the machine.",
        [typeof(TileCoordinate)] = "Value type created wherever a tile is addressed.",
        [typeof(TileLayer)] = "Parsed from a level's layer file and held by TileMap.Layers.",
        [typeof(LayerPiece)] = "Value type returned by PlaceLayerTiles each frame.",
        [typeof(TileRegion)] = "Built from level data and held by TileMap.",
        [typeof(TileSheet)] = "Parsed from the sheet JSON at load time and held by TileMap.Sheets.",
        [typeof(TileType)] = "Enum.",
        [typeof(Collision)] = "Part of an actor Model, which owns it.",
        [typeof(IntVector)] = "Part of an actor or camera Model, which owns it.",
        [typeof(Motion)] = "Part of an actor Model, which owns it.",
        [typeof(SByteVector)] = "Part of Motion, which owns it.",
        [typeof(PixelPoint)] = "Value type created per use.",
        [typeof(PixelRect)] = "Value type created per use.",
        [typeof(ViewPlacement)] = "Value type returned by FitViewToWindow each frame.",
        [typeof(ScreenPlacement)] = "Value type returned by SplitScreen each frame.",
        [typeof(HudPiece)] = "Value type returned by LayOutHud each frame.",
    };

    /// <summary>Test classes that cover behavior spanning several types, and why.</summary>
    private static readonly Dictionary<string, string> Unmirrored = new()
    {
        ["Beacon.Core.Tests.Commands.Animation.ShippedSpriteSheetTests"] = "Checks the shipped sprite sheet data, not a type.",
        ["Beacon.Core.Tests.Commands.Level.ShippedLevelTests"] = "Checks the shipped level files, not a type.",
        ["Beacon.Core.Tests.Commands.Simulation.PlayerControlStepTests"] = "Player control played out over StepSimulation.",
        ["Beacon.Core.Tests.Commands.Simulation.StompStepTests"] = "Landing on the orc played out over StepSimulation.",
        ["Beacon.Core.Tests.Models.Spatial.SpatialOwnershipTests"] = "A rule across every owner of the spatial Models.",
    };

    [Fact]
    public void CommandsHaveOnlyExecute() => ArchitectureRules.AssertNone(
        guideline: "Commands must have a single public method named Execute",
        offenders: ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(Core))
    );

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        guideline: "Commands are stateless: instance fields are readonly and there are no settable properties",
        offenders: ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(Core))
    );

    [Fact]
    public void ThereAreNoServiceClasses() => ArchitectureRules.AssertNone(
        guideline: "No \"Service\" classes; group related Commands using folder structure",
        offenders: ArchitectureRules.ServiceTypes(ArchitectureRules.DeclaredTypes(Core))
    );

    [Fact]
    public void InterfaceExtensionsAreNamedAndPlacedAfterTheirInterface() => ArchitectureRules.AssertNone(
        guideline: "Extensions of IFoo are in a static class FooExtensions, in the same namespace and file as IFoo",
        offenders: ArchitectureRules.MisplacedExtensionClasses(ArchitectureRules.DeclaredTypes(Core))
    );

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        guideline: "At most four dependencies, unless marked [ExceedsDependencyLimit(\"reason\")]",
        offenders: ArchitectureRules.OverLimitConstructors(ArchitectureRules.DeclaredTypes(Core))
    );

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        guideline: "Register every new Command and Model in the composition root",
        offenders: ArchitectureRules.UnregisteredTypes(
            assembly: Core,
            services: new ServiceCollection().AddBeaconCore(),
            exclusions: Unregistered
        )
    );

    // Covers every project under src and tools, so a new one is checked without adding a test.
    [Fact]
    public void SourceFilesHaveNoUsingDirectives() => ArchitectureRules.AssertNone(
        guideline: "Source files have no using directives of their own; add a global using to the project's GlobalUsings.cs",
        offenders: ArchitectureRules.LocalUsings("src", "tools")
    );

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        guideline: "The test project mirrors the structure of the system under test",
        offenders: ArchitectureRules.UnmirroredTestClasses(
            tests: typeof(CoreCodingGuidelines).Assembly,
            systemUnderTest: Core,
            exclusions: Unmirrored
        )
    );
}
