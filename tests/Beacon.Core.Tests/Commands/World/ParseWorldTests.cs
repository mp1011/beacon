namespace Beacon.Core.Tests.Commands.World;

public class ParseWorldTests
{
    private static readonly WorldRegion West = TestWorlds.Region(name: "west", x: -40, y: -10);
    private static readonly WorldRegion East = TestWorlds.Region(name: "east", x: 100, y: 5, height: 30);
    private static readonly TileCoordinate First = new(X: -30, Y: -5);
    private static readonly TileCoordinate Second = new(X: 105, Y: 8);

    private readonly TileMap _map = new TileMap().WithSheet();

    /// <summary>Loads far enough to reach both regions from either Beacon.</summary>
    private readonly WorldStreaming _world = new() { LoadDistance = 1000, UnloadDistance = 2000 };

    private static Dictionary<string, byte[]> Files() => new()
    {
        [West.Name] = TestWorlds.File(West, new TileCoordinate(X: -37, Y: -6)),
        [East.Name] = TestWorlds.File(East, new TileCoordinate(X: 102, Y: 30)),
    };

    private void Parse(Dictionary<string, byte[]>? files = null, params TileCoordinate[] beacons) =>
        TestWorlds.Parser(map: _map, world: _world).Execute(
            regions: [West, East],
            regionFiles: files ?? Files(),
            beacons
        );

    private TileType TileAt(int x, int y) => _map.TypeFinder().Execute(new TileCoordinate(x, y));

    [Fact]
    public void PlacesEveryRegionsTilesAtItsOrigin()
    {
        Parse(beacons: First);

        Assert.Equal(expected: TileType.Solid, actual: TileAt(x: -37, y: -6));
        Assert.Equal(expected: TileType.Empty, actual: TileAt(x: -36, y: -6));
        Assert.Equal(expected: TileType.Solid, actual: TileAt(x: 102, y: 30));
        Assert.Equal(expected: TileType.Empty, actual: TileAt(x: 102, y: 29));
    }

    [Fact]
    public void PlacesOnlyTheRegionsNearTheSpawnAndKeepsTheRest()
    {
        _world.LoadDistance = 4;

        Parse(beacons: First);

        Assert.Equal(expected: West.Bounds.X, actual: Assert.Single(_map.Regions).Origin.X);
        Assert.Equal(expected: 2, actual: _world.Regions.Count);
    }

    [Fact]
    public void RefusesARegionFarFromTheSpawnWithTilesTheSheetLacks()
    {
        _world.LoadDistance = 4;
        var files = Files();
        files[East.Name] = new WriteRegionTileMap().Execute(East.Bounds, sheets: ["missing"], tileAt: (_, _) => 1);

        Assert.Throws<ArgumentException>(() => Parse(files, First));
    }

    [Fact]
    public void TakesTheEnemiesOfEveryRegionLoadedOrNot()
    {
        _world.LoadDistance = 4;
        var west = TestEnemyTypes.OrcAt(x: -35, y: 2);
        var east = TestEnemyTypes.JawBatAt(x: 110, y: 9);
        var files = Files();
        files[West.Name] = TestWorlds.FileWithEnemies(West, solid: [], west);
        files[East.Name] = TestWorlds.FileWithEnemies(East, solid: [], east);

        Parse(files, First);

        Assert.Single(_map.Regions);
        Assert.Equal(expected: [west, east], actual: _map.EnemySpawns);
    }

    /// <summary>A slant at the last column of a region, and maybe one that goes on from it at the first of the next.</summary>
    [Theory]
    [InlineData(1, false, false)]
    [InlineData(0.5, false, true)]
    [InlineData(0.5, true, false)]
    public void RefusesASlantThatBreaksOffAndKeepsTheMap(double height, bool goesOn, bool refused)
    {
        var east = TestWorlds.Region(name: "east", x: West.Bounds.Right, y: West.Bounds.Y);
        var slant = _map.SlantTile(TileType.SlantFloor, left: 0, right: height);
        var next = goesOn ? _map.SlantTile(TileType.SlantFloor, left: height, right: 1) : 0;
        var row = West.Bounds.Y + 2;
        byte[] FileOf(WorldRegion region) => new WriteRegionTileMap().Execute(
            region.Bounds,
            sheets: [TileSheet.DefaultName],
            tileAt: (x, y) => y != row ? 0 : x == West.Bounds.Right - 1 ? slant : x == West.Bounds.Right ? next : 0
        );
        void Load() => TestWorlds.Parser(map: _map, world: _world).Execute(
            regions: [West, east],
            regionFiles: new Dictionary<string, byte[]> { [West.Name] = FileOf(West), [east.Name] = FileOf(east) },
            beacons: [First]
        );

        if (!refused)
        {
            Load();
            return;
        }

        var tile = $"({West.Bounds.Right - 1}, {row})";
        Assert.Contains(expectedSubstring: tile, actualString: Assert.Throws<FormatException>(Load).Message);
        Assert.Empty(_map.Regions);
    }

    [Fact]
    public void RefusesAnEnemyTypeTheGameDoesNotKnow()
    {
        var files = Files();
        files[East.Name] = TestWorlds.FileWithEnemies(East, solid: [], TestEnemyTypes.GhostAt(x: 110, y: 9));

        RefusesAndKeepsTheMap(problem: "east.region", files, First);
        RefusesAndKeepsTheMap(problem: "'ghost'", files, First);
    }

    [Fact]
    public void ATileOutsideEveryRegionIsSolid()
    {
        Parse(beacons: First);

        Assert.Equal(expected: TileType.Solid, actual: TileAt(x: 50, y: 0));
    }

    [Fact]
    public void SpawnsOnTheFirstBeaconAndLightsOnlyIt()
    {
        Parse(files: null, First, Second);

        Assert.Equal(expected: First, actual: _map.Spawn);
        Assert.Equal(expected: [First, Second], actual: _map.Beacons.Select(beacon => beacon.Tile));
        Assert.Equal(expected: [true, false], actual: _map.Beacons.Select(beacon => beacon.Active));
    }

    [Fact]
    public void ClearsTheEnemiesAndLayersOfTheLevelBefore()
    {
        TestTileMaps.TextParser(_map).Execute("P.N\n###");
        _map.Layers = TestTileMaps.WithALayer().Layers;

        Parse(beacons: First);

        Assert.Empty(_map.EnemySpawns);
        Assert.Empty(_map.Layers);
    }

    private void RefusesAndKeepsTheMap(string problem, Dictionary<string, byte[]>? files, params TileCoordinate[] beacons)
    {
        TestTileMaps.TextParser(_map).Execute("P.N\n###");
        var regions = _map.Regions;

        var exception = Assert.Throws<FormatException>(() => Parse(files, beacons));

        Assert.Contains(expectedSubstring: problem, actualString: exception.Message);
        Assert.Same(expected: regions, actual: _map.Regions);
        Assert.NotEmpty(_map.EnemySpawns);
    }

    [Fact]
    public void RefusesAWorldWithoutBeacons() => RefusesAndKeepsTheMap(problem: "beacons.json", files: null);

    [Fact]
    public void RefusesARegionWithoutAFile()
    {
        var files = Files();
        files.Remove(East.Name);

        RefusesAndKeepsTheMap(problem: "east.region", files, First);
    }

    [Fact]
    public void RefusesABrokenRegionFile()
    {
        var files = Files();
        files[East.Name] = files[East.Name][..10];

        RefusesAndKeepsTheMap(problem: "east.region", files, First);
    }

    [Theory]
    [InlineData(1, 0, 0, 0)]
    [InlineData(0, 1, 0, 0)]
    [InlineData(0, 0, 1, 0)]
    [InlineData(0, 0, 0, 1)]
    public void RefusesARegionFileThatDisagreesWithRegionsJson(int x, int y, int width, int height)
    {
        var bounds = East.Bounds;
        var other = new Rectangle(
            x: bounds.X + x,
            y: bounds.Y + y,
            width: bounds.Width + width,
            height: bounds.Height + height
        );
        var files = Files();
        files[East.Name] = TestWorlds.File(East with { Bounds = other });

        RefusesAndKeepsTheMap(problem: "east.region", files, First);
    }
}
