namespace Beacon.Core.Tests.Architecture;

/// <summary><c>agent_docs/03_coding_guidelines.md</c>, enforced on Beacon.Core.</summary>
public class CoreCodingGuidelines
{
    private static readonly Assembly Core = typeof(BeaconCoreRegistration).Assembly;

    /// <summary>Models and Commands that are deliberately not registered, and why.</summary>
    private static readonly Dictionary<Type, string> Unregistered = new()
    {
        [typeof(Orc)] = "Created by OrcTemplate for each orc-kind marker in a level and held by EnemyRoster.",
        [typeof(JawBat)] = "Created by JawBatTemplate for each JawBat marker in a level and held by EnemyRoster.",
        [typeof(Scittertooth)] = "Created by ScittertoothTemplate for each Scittertooth marker in a level and held by EnemyRoster.",
        [typeof(Projectile)] = "Created by ShootFireball for each shot and held by EnemyRoster.Projectiles.",
        [typeof(OrcTemplate)] = "Created by CreateEnemyTemplate for each orc-kind type and held by EnemyTemplates.",
        [typeof(JawBatTemplate)] = "Created by CreateEnemyTemplate for each JawBat-kind type and held by EnemyTemplates.",
        [typeof(ScittertoothTemplate)] = "Created by CreateEnemyTemplate for each Scittertooth-kind type and held by EnemyTemplates.",
        [typeof(EnemyTypeDefinition)] = "Parsed from enemies.json and held by EnemyTypeRegistry.",
        [typeof(EnemySpawn)] = "Built by the level parsers and held by TileMap.EnemySpawns.",
        [typeof(SecondaryLayer)] = "Data of a Secondary Region, read from its file and held by WorldRegion.",
        [typeof(SecondaryRegionTiles)] = "Built by ReadSecondaryRegion for the editor to take apart.",
        [typeof(SpriteFrame)] = "Immutable data parsed from a sprite sheet, held by SpriteSheet.",
        [typeof(SpritePart)] = "Part of a Model built from several sprites, which owns it.",
        [typeof(SpriteSheet)] = "Parsed at load time and held by ActorSprite.Sheets.",
        [typeof(BehaviorTransition<>)] = "Built into an enemy's state machine, owned by the EnemyBehaviorState it leaves.",
        [typeof(DarkLevelBand)] = "Parsed from the Dark Level bands JSON and held by DarkLevelBands.",
        [typeof(EnemyBehaviorState<>)] = "A state machine node, created by the Command that builds the machine.",
        [typeof(TileCoordinate)] = "Value type created wherever a tile is addressed.",
        [typeof(Slant)] = "Value type parsed with a tile sheet and held by TileSheet.Slants.",
        [typeof(TileShape)] = "Value type built by TileSheet.ShapeOf.",
        [typeof(FloorSurface)] = "Value type returned by FindFloorSurface.",
        [typeof(BlockingTile)] = "Value type returned by FindBlockingTiles.",
        [typeof(LayerMask)] = "Part of a TileLayer.",
        [typeof(TileLayer)] = "Parsed from a level's layer file and held by TileMap.Layers.",
        [typeof(LayerPiece)] = "Value type returned by PlaceLayerTiles each frame.",
        [typeof(LevelBeacon)] = "Built by the level parsers and held by TileMap.Beacons.",
        [typeof(KeptProgress)] = "Taken from the old world when a reload is asked for and passed to StartLevel.",
        [typeof(LightWindow)] = "Built by TraceLightWindow or ReadLightCache and held by LightMap.Windows.",
        [typeof(CachedBeaconLight)] = "Built by BakeLightCache or ReadLightCache, one per Beacon.",
        [typeof(TileRegion)] = "Built from level data and held by TileMap.",
        [typeof(TileSheet)] = "Parsed from the sheet JSON at load time and held by TileMap.Sheets.",
        [typeof(WorldRegion)] = "Parsed from regions.json and passed to ParseWorld.",
        [typeof(AutoTileRegion)] = "Parsed from the sheet JSON at load time and held by TileSheet.AutoTiles.",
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

    /// <summary>Test classes that deliberately mirror no type, and why. Integration tests go in Integration/.</summary>
    private static readonly Dictionary<string, string> Unmirrored = [];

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
