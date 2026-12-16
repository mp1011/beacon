namespace Beacon.Core.Tests.Commands.World;

public class StreamWorldRegionsTests
{
    private static readonly WorldRegion Home = TestWorlds.Region(name: "home", x: 0, y: 0);

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly Player _player = new();
    private readonly WorldStreaming _world = new() { LoadDistance = 4, UnloadDistance = 9 };

    public StreamWorldRegionsTests()
    {
        _world.Regions = [new ReadRegionTileMap().Execute(TestWorlds.File(Home))];
        new PlaceTileRegions(_map).Execute([]);
        _world.Loaded = _map.Regions;
    }

    [Fact]
    public void LoadsTheRegionsNearThePlayer()
    {
        new PlaceOnTile().Execute(body: _player, tile: new TileCoordinate(X: 8, Y: 8));

        new StreamWorldRegions(
            _player,
            new PlaceNearbyRegions(tileMap: _map, _world, new PlaceTileRegions(_map))
        )
            .Execute();

        Assert.Equal(expected: _world.Regions, actual: _map.Regions);
    }
}
