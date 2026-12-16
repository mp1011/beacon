namespace Beacon.Core.Tests;

/// <summary>
/// An open map lit from a Beacon on the origin, with bands whose level 0 reaches <see cref="Bound"/> tiles and locks
/// stamina, a kill distance and a push speed.
/// </summary>
internal sealed class TestLevelZero
{
    public const int Bound = 10;
    public const int KillDistance = 3;
    public const int PushSpeed = 500;

    public TestLevelZero()
    {
        Map = TestTileMaps.Open();
        Map.SetBeacon(x: 0, y: 0);
        new TraceBeaconLight(tileMap: Map, lightMap: Light, findTileType: Map.TypeFinder()).Execute();
        Distance = new MeasureLightDistance(tileMap: Map, lightMap: Light, findTileType: Map.TypeFinder());
    }

    public TileMap Map { get; }

    public LightMap Light { get; } = new();

    public MeasureLightDistance Distance { get; }

    public DarkLevelBands Bands { get; } = new()
    {
        Bands = [new(UpToDistance: Bound, StaminaLimit: 0), new(UpToDistance: null, StaminaLimit: 100)],
        KillDistance = KillDistance,
        PushSpeed = PushSpeed,
    };

    /// <summary>Puts an enemy's box centre in the middle of a tile.</summary>
    public static void Place(IEnemy enemy, int tileX, int tileY)
    {
        enemy.BoxLeft = tileX * TileMap.TileSize + TileMap.TileSize / 2 - enemy.Width / 2;
        enemy.BoxTop = tileY * TileMap.TileSize + TileMap.TileSize / 2 - enemy.Height / 2;
    }

    /// <summary>The light distance of the tile under an enemy's box centre.</summary>
    public float DistanceOf(IEnemy enemy) => Distance.Execute(new TileCoordinate(
        X: (int)Math.Floor(enemy.BoxCentreX / (double)TileMap.TileSize),
        Y: (int)Math.Floor(enemy.BoxCentreY / (double)TileMap.TileSize)
    ));
}
