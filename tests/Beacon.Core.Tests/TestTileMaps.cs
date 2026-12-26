namespace Beacon.Core.Tests;

/// <summary>Builds tile maps for tests. Outside every region is solid, so open space must be placed explicitly.</summary>
internal static class TestTileMaps
{
    /// <summary>How far the default open map extends from the origin each way: well past the Beacon's light.</summary>
    private const int OpenReach = LightMap.FalloffRadius + 80;

    /// <summary>
    /// A map whose regions are empty over a rectangle, by default <see cref="OpenReach"/> tiles each way from the
    /// origin: wider than the Beacon's light reaches from near the origin.
    /// </summary>
    public static TileMap Open(int left = -OpenReach, int top = -OpenReach, int width = 2 * OpenReach, int height = 2 * OpenReach)
    {
        var map = new TileMap().WithSheet();
        var regions = new SplitIntoTileRegions().Execute(new int[width, height])
            .Select(r => new TileRegion(origin: new TileCoordinate(X: r.Origin.X + left, Y: r.Origin.Y + top), r.Tiles))
            .ToArray();
        new PlaceTileRegions(map).Execute(regions);
        return map;
    }

    /// <summary>Registers a stand-in for the shipped tile sheet: an 8 column sheet whose ids 1 to 64 are all solid.</summary>
    public static TileMap WithSheet(this TileMap map)
    {
        map.Sheets[TileSheet.DefaultName] = new TileSheet(
            Name: TileSheet.DefaultName,
            Image: "tiles.pixels.png",
            Columns: 8,
            Types: Enumerable.Range(start: 1, count: 64).Concat(ExtraTiles.Keys).ToDictionary(
                keySelector: id => id,
                elementSelector: id => ExtraTiles.GetValueOrDefault(key: id, defaultValue: TileType.Solid)
            )
        );
        return map;
    }

    /// <summary>A map still holding a tile layer, as after loading a level that has one.</summary>
    public static TileMap WithALayer()
    {
        var layer = new TileLayer(
            Order: -1,
            ParallaxX: 1,
            ParallaxY: 1,
            Origin: default,
            WorldWidth: 1,
            WorldHeight: 1,
            Tiles: new int[1, 1]
        );
        return new TileMap { Layers = [layer] };
    }

    /// <summary>Puts a Beacon on a tile, replacing any the map has.</summary>
    public static void SetBeacon(this TileMap map, int x, int y, bool active = true) =>
        map.Beacons = [new LevelBeacon(new TileCoordinate(x, y), active)];

    /// <summary>Adds a Beacon on a tile to those the map has.</summary>
    public static void AddBeacon(this TileMap map, int x, int y, bool active = true) =>
        map.Beacons = [.. map.Beacons, new LevelBeacon(new TileCoordinate(x, y), active)];

    public static FindTileType TypeFinder(this TileMap map) => new(tileMap: map, new FindTileCell(map));

    /// <summary>The light tracer over this map's regions.</summary>
    public static TraceBeaconLight Tracer(this TileMap map, LightMap light) =>
        new(
            tileMap: map,
            lightMap: light,
            new BuildSolidWindow(map),
            new TraceLightWindow(),
            // Off, so that tests of what the light does at a tile read the exact traced path lengths.
            new SpreadLightWindow(new LightSpreadTuning { MaxIterations = 0 })
        );

    /// <summary>The light commands' choice of cache or tracer, for a level unless given a streaming world.</summary>
    public static LightActiveBeacons Lighter(
        this TileMap map,
        LightMap light,
        WorldStreaming? world = null,
        LightCache? cache = null) => new(
            tileMap: map,
            lightMap: light,
            world: world ?? new WorldStreaming(),
            lightCache: cache ?? new LightCache(),
            traceBeaconLight: map.Tracer(light)
        );

    /// <summary>The id of the stand-in sheet's one platform tile.</summary>
    private const int PlatformTile = 200;
    internal const int WindowTile = 201;
    private const int BackgroundTile = 202;
    private const int WaterTile = 203;

    private static readonly Dictionary<int, TileType> ExtraTiles = new()
    {
        [PlatformTile] = TileType.Platform,
        [WindowTile] = TileType.Window,
        [BackgroundTile] = TileType.Background,
        [WaterTile] = TileType.Water,
    };

    public static FindPlatformTops PlatformFinder(this TileMap map) => new(map.TypeFinder());

    public static MoveWithTileCollision Collider(this TileMap map) =>
        new(
            findBlockingTiles: map.BlockerFinder(),
            findPlatformTops: map.PlatformFinder(),
            findJoinedTiles: map.JoinedFinder(),
            findFloorSurface: map.FloorFinder(),
            isNearSlant: new IsNearSlant(map.ShapeFinder()),
            moveAlongSlants: map.SlantMover()
        );

    public static SeparateBodies Separator(this TileMap map) =>
        new(
            findBlockingTiles: map.BlockerFinder(),
            findPlatformTops: map.PlatformFinder(),
            isNearSlant: new IsNearSlant(map.ShapeFinder()),
            moveAlongSlants: map.SlantMover()
        );

    public static FindTileShape ShapeFinder(this TileMap map) => new(tileMap: map, new FindTileCell(map));

    public static FindFloorSurface FloorFinder(this TileMap map) => new(map.ShapeFinder());

    public static FindJoinedTiles JoinedFinder(this TileMap map) =>
        new(findTileShape: map.ShapeFinder(), findFloorSurface: map.FloorFinder());

    public static FindBlockingTiles BlockerFinder(this TileMap map) => new(
        findSolidTiles: new FindSolidTiles(map.TypeFinder()),
        findTileShape: map.ShapeFinder(),
        findJoinedTiles: map.JoinedFinder(),
        isNearSlant: new IsNearSlant(map.ShapeFinder())
    );

    public static MoveAlongSlants SlantMover(this TileMap map) =>
        new(stepAlongFloor: new StepAlongFloor(map.FloorFinder()), findBlockingTiles: map.BlockerFinder());

    public static PushOutOfTiles Pusher(this TileMap map) =>
        new(findBlockingTiles: map.BlockerFinder(), stepAlongFloor: new StepAlongFloor(map.FloorFinder()));

    public static IsLedgeAhead LedgeFinder(this TileMap map) => new(
        findBlockingTiles: map.BlockerFinder(),
        findPlatformTops: map.PlatformFinder(),
        findFloorSurface: map.FloorFinder(),
        isNearSlant: new IsNearSlant(map.ShapeFinder())
    );

    /// <summary>The number of a slanted tile, added to the stand-in sheet if it has none like it.</summary>
    public static int SlantTile(this TileMap map, TileType type, double left, double right)
    {
        const int firstSlant = 300;
        var sheet = map.Sheets[TileSheet.DefaultName];
        var shape = new TileShape(type, new Slant(LeftY: left, RightY: right));
        var known = sheet.Slants.Keys.Where(id => sheet.ShapeOf(id) == shape).ToList();
        if (known.Count > 0)
        {
            return known[0];
        }

        var added = firstSlant + sheet.Slants.Count;
        map.Sheets[TileSheet.DefaultName] = sheet with
        {
            Types = new Dictionary<int, TileType>(sheet.Types) { [added] = type },
            Slants = new Dictionary<int, Slant>(sheet.Slants) { [added] = shape.Slant },
        };
        return added;
    }

    public static void SetSlant(this TileMap map, int x, int y, TileType type, double left, double right)
    {
        var region = map.RegionAt(x, y);
        region.Tiles[x - region.Origin.X, y - region.Origin.Y] = map.SlantTile(type, left, right);
    }

    private static TileRegion RegionAt(this TileMap map, int x, int y) => map.Regions.Single(r =>
        x >= r.Origin.X && y >= r.Origin.Y && x - r.Origin.X < r.Width && y - r.Origin.Y < r.Height);

    public static void SetPlatform(this TileMap map, int x, int y) => map.Set(x, y, TileType.Platform);

    /// <summary>Sets a tile inside one of the map's regions.</summary>
    public static void Set(this TileMap map, int x, int y, TileType type)
    {
        var region = map.RegionAt(x, y);
        region.Tiles[x - region.Origin.X, y - region.Origin.Y] = type switch
        {
            TileType.Solid => TileSheet.WallTile,
            TileType.Platform => PlatformTile,
            TileType.Window => WindowTile,
            TileType.Background => BackgroundTile,
            TileType.Water => WaterTile,
            _ => 0,
        };
    }

    public static void SetSolid(this TileMap map, int x, int y) => map.Set(x, y, TileType.Solid);

    /// <summary>The solid tiles in the rectangle from (0,0) of the given size, ordered by X then Y.</summary>
    public static IReadOnlyList<TileCoordinate> SolidsWithin(this TileMap map, int width, int height)
    {
        var find = map.TypeFinder();
        var found = new List<TileCoordinate>();
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                if (find.Execute(new TileCoordinate(x, y)) == TileType.Solid)
                {
                    found.Add(new TileCoordinate(x, y));
                }
            }
        }

        return found;
    }

    public static ParseLevelMap TextParser(TileMap map, EnemyTypeRegistry? enemyTypes = null) => new(
        tileMap: map.WithSheet(),
        enemyTypes: enemyTypes ?? TestEnemyTypes.Registry(),
        new SplitIntoTileRegions(),
        new PlaceTileRegions(map)
    );

    public static ParseBitmapLevelMap BitmapParser(TileMap map, EnemyTypeRegistry? enemyTypes = null) =>
        new(
            tileMap: map.WithSheet(),
            enemyTypes: enemyTypes ?? TestEnemyTypes.Registry(),
            new SplitIntoTileRegions(),
            new PlaceTileRegions(map)
        );
}
