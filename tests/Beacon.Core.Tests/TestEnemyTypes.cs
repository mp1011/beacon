namespace Beacon.Core.Tests;

/// <summary>An enemy type registry written inline, so no test depends on the values of the content JSON.</summary>
internal static class TestEnemyTypes
{
    public const string Orc = "orc";
    public const string JawBat = "jawbat";

    public const string Json = """
        { "types": [
          { "name": "orc", "kind": "orc", "stats": "o.json", "sheet": "o.json", "image": "o.png", "marker": "N", "colour": "000080" },
          { "name": "jawbat", "kind": "jawbat", "stats": "j.json", "sheet": "j.json", "image": "j.png", "marker": "J", "colour": "008080" }
        ] }
        """;

    /// <summary>A registry of an orc marked <c>N</c> and a JawBat marked <c>J</c>, as the shipped levels use.</summary>
    public static EnemyTypeRegistry Registry(string json = Json)
    {
        var registry = new EnemyTypeRegistry();
        new ParseEnemyTypes(registry).Execute(json);
        return registry;
    }

    private static EnemySpawn SpawnOf(string type, TileCoordinate tile) => new(Type: type, Tile: tile);

    public static EnemySpawn BruteAt(int x, int y) => SpawnOf(type: "brute", tile: new TileCoordinate(X: x, Y: y));

    public static EnemySpawn GhostAt(int x, int y) => SpawnOf(type: "ghost", tile: new TileCoordinate(X: x, Y: y));

    public static EnemySpawn OrcAt(int x, int y) => SpawnOf(type: Orc, tile: new TileCoordinate(X: x, Y: y));

    public static EnemySpawn JawBatAt(int x, int y) => SpawnOf(type: JawBat, tile: new TileCoordinate(X: x, Y: y));

    /// <summary>
    /// Fills the provider's registry from the JSON, and its templates with a default one per type running the provider's
    /// state machine of its kind, as startup does.
    /// </summary>
    public static void Seed(IServiceProvider provider, string json = Json)
    {
        provider.GetRequiredService<ParseEnemyTypes>().Execute(json);
        var templates = provider.GetRequiredService<EnemyTemplates>();
        foreach (var type in provider.GetRequiredService<EnemyTypeRegistry>().Types)
        {
            templates.ByType[type.Name] = type.Kind == EnemyKinds.Orc ? OrcTemplate(provider) : JawBatTemplate(provider);
        }
    }

    private static OrcTemplate OrcTemplate(IServiceProvider provider)
    {
        var template = new OrcTemplate();
        template.Prototype.InitialState = provider.GetRequiredService<BuildOrcBehavior>().Execute();
        return template;
    }

    private static JawBatTemplate JawBatTemplate(IServiceProvider provider)
    {
        var template = new JawBatTemplate();
        template.Prototype.InitialState = provider.GetRequiredService<BuildJawBatBehavior>().Execute();
        return template;
    }

    /// <summary>The tiles of the map's spawns of one type, in reading order.</summary>
    public static IReadOnlyList<TileCoordinate> TilesOf(this TileMap map, string type) =>
        [.. map.EnemySpawns.Where(spawn => spawn.Type == type).Select(spawn => spawn.Tile)];

    /// <summary>Templates for the registry's two types.</summary>
    public static EnemyTemplates Templates(OrcTemplate? orc = null, JawBatTemplate? jawBat = null)
    {
        var templates = new EnemyTemplates();
        templates.ByType[Orc] = orc ?? new OrcTemplate();
        templates.ByType[JawBat] = jawBat ?? new JawBatTemplate();
        return templates;
    }
}
