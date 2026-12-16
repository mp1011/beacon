namespace Beacon.Core.Tests.Commands.World;

public class PlaceNearbyRegionsTests
{
    private const int Load = 4;
    private const int Unload = 9;

    /// <summary>Columns 100 to 119 and rows 50 to 69.</summary>
    private static readonly WorldRegion Far = TestWorlds.Region(name: "far", x: 100, y: 50);

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly WorldStreaming _world = new() { LoadDistance = Load, UnloadDistance = Unload };

    public PlaceNearbyRegionsTests()
    {
        _world.Regions = [new ReadRegionTileMap().Execute(TestWorlds.File(Far))];
        new PlaceTileRegions(_map).Execute([]);
        _world.Loaded = _map.Regions;
    }

    private bool Stream(int x, int y) =>
        new PlaceNearbyRegions(tileMap: _map, _world, new PlaceTileRegions(_map)).Execute(new TileCoordinate(x, y));

    private bool IsLoaded() => _map.TypeFinder().Execute(new TileCoordinate(X: 110, Y: 60)) == TileType.Empty;

    [Theory]
    [InlineData(100 - Load, 60)]
    [InlineData(119 + Load, 60)]
    [InlineData(110, 50 - Load)]
    [InlineData(110, 69 + Load)]
    [InlineData(100 - Load, 50 - Load)]
    [InlineData(110, 60)]
    public void LoadsARegionWithinTheLoadDistanceOfItsRectangle(int x, int y)
    {
        Assert.True(Stream(x, y));
        Assert.True(IsLoaded());
    }

    [Theory]
    [InlineData(99 - Load, 60)]
    [InlineData(120 + Load, 60)]
    [InlineData(110, 49 - Load)]
    [InlineData(110, 70 + Load)]
    public void LeavesARegionBeyondTheLoadDistanceUnloaded(int x, int y)
    {
        Assert.False(Stream(x, y));
        Assert.False(IsLoaded());
    }

    [Fact]
    public void KeepsALoadedRegionUpToTheUnloadDistanceAndUnloadsItBeyond()
    {
        Stream(x: 100 - Load, y: 60);

        Assert.False(Stream(x: 100 - Unload, y: 60));
        Assert.True(IsLoaded());

        Assert.True(Stream(x: 99 - Unload, y: 60));
        Assert.False(IsLoaded());
    }

    [Fact]
    public void PacingAcrossTheLoadDistanceLoadsOnce()
    {
        var changes = 0;
        for (var step = 0; step < 20; step++)
        {
            changes += Stream(x: step % 2 == 0 ? 99 - Load : 101 - Load, y: 60) ? 1 : 0;
        }

        Assert.Equal(expected: 1, actual: changes);
        Assert.True(IsLoaded());
    }

    [Fact]
    public void LeavesAnUnchangedSetInPlace()
    {
        Stream(x: 100, y: 60);
        var placed = _map.Regions;

        Assert.False(Stream(x: 101, y: 60));

        Assert.Same(expected: placed, actual: _map.Regions);
    }

    [Fact]
    public void DoesNothingWhileALevelIsLoaded()
    {
        TestTileMaps.TextParser(_map).Execute("P\n#");
        var level = _map.Regions;

        Assert.False(Stream(x: 100, y: 60));

        Assert.Same(expected: level, actual: _map.Regions);
    }
}
