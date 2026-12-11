namespace Beacon.Core.Tests.Commands.Level;

public class SplitIntoTileRegionsTests
{
    private readonly SplitIntoTileRegions _command = new();

    private static TileType[,] Checkerboard(int width, int height)
    {
        var grid = new TileType[width, height];
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                grid[x, y] = (x * 7 + y * 3) % 5 == 0 ? TileType.Solid : TileType.Empty;
            }
        }

        return grid;
    }

    private static FindTileType Placed(IReadOnlyList<TileRegion> regions)
    {
        var map = new TileMap();
        new PlaceTileRegions(map).Execute(regions);
        return new FindTileType(map);
    }

    [Fact]
    public void SplitsALargeGridIntoTheFewestEqualRegions()
    {
        var regions = _command.Execute(new TileType[1024, 1024]);

        Assert.Equal(expected: 16, actual: regions.Count);
        Assert.All(collection: regions, action: r => Assert.Equal(expected: (256, 256), actual: (r.Width, r.Height)));
    }

    [Fact]
    public void SplitsAnAxisJustOverTheMaximumEvenly()
    {
        var regions = _command.Execute(new TileType[257, 20]);

        Assert.Equal(expected: [128, 129], actual: regions.Select(r => r.Width).Order());
        Assert.All(collection: regions, action: r => Assert.Equal(expected: 20, actual: r.Height));
    }

    [Fact]
    public void KeepsAGridWithinTheLimitsAsOneRegionAtTheOrigin()
    {
        var region = Assert.Single(_command.Execute(new TileType[64, 22]));

        Assert.Equal(expected: new TileCoordinate(X: 0, Y: 0), actual: region.Origin);
        Assert.Equal(expected: (64, 22), actual: (region.Width, region.Height));
    }

    [Fact]
    public void PadsASmallGridWithSolidTiles()
    {
        var grid = new TileType[3, 2];
        grid[2, 1] = TileType.Solid;

        var region = Assert.Single(_command.Execute(grid));

        Assert.Equal(expected: (16, 16), actual: (region.Width, region.Height));
        Assert.Equal(expected: TileType.Empty, actual: region.Tiles[0, 0]);
        Assert.Equal(expected: TileType.Solid, actual: region.Tiles[2, 1]);
        Assert.Equal(expected: TileType.Solid, actual: region.Tiles[3, 0]);
        Assert.Equal(expected: TileType.Solid, actual: region.Tiles[0, 2]);
    }

    [Theory]
    [InlineData(600, 300)]
    [InlineData(5, 300)]
    [InlineData(513, 17)]
    public void EveryTileReadsBackUnchangedOnceThePiecesArePlaced(int width, int height)
    {
        var grid = Checkerboard(width, height);

        var find = Placed(_command.Execute(grid));

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                Assert.Equal(expected: grid[x, y], actual: find.Execute(new TileCoordinate(x, y)));
            }
        }
    }
}
