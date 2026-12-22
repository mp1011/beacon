namespace Beacon.Core.Tests.Commands.World;

public class WriteRegionTileMapTests
{
    // Magic, version, sheet count, sheet name with its length, origin and size.
    private const int HeaderBytes = 4 + 2 + 1 + (1 + 5) + 8 + 4;

    /// <summary>A different id for every tile near the origin.</summary>
    private static int TileAt(int x, int y) => (y * 100 + x) & 0x3FF;

    private static byte[] Write(Rectangle bounds) =>
        new WriteRegionTileMap().Execute(bounds, sheets: ["tiles"], tileAt: TileAt);

    [Fact]
    public void WritesTheHeaderThenTwoBytesATileThenTheEnemyCount()
    {
        var bytes = Write(new Rectangle(x: 3, y: 5, width: 16, height: 16));

        byte[] header =
        [
            (byte)'B', (byte)'W', (byte)'R', (byte)'G',
            3, 0,
            1,
            5, (byte)'t', (byte)'i', (byte)'l', (byte)'e', (byte)'s',
            3, 0, 0, 0,
            5, 0, 0, 0,
            16, 0,
            16, 0,
        ];
        Assert.Equal(expected: header, actual: bytes[..HeaderBytes]);
        Assert.Equal(expected: HeaderBytes + 16 * 16 * 2 + 2, actual: bytes.Length);
        Assert.Equal(expected: [0, 0], actual: bytes[^2..]);
    }

    [Fact]
    public void WritesEachEnemyAsItsTypeAndItsPlaceInTheRegion()
    {
        var bytes = new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: 100, y: -50, width: 300, height: 16),
            sheets: ["tiles"],
            tileAt: (_, _) => 0,
            enemies: [new EnemySpawn(Type: "orc", Tile: new TileCoordinate(X: 100 + 258, Y: -45))]
        );

        byte[] enemies = [1, 0, 3, (byte)'o', (byte)'r', (byte)'c', 2, 1, 5, 0];
        Assert.Equal(expected: enemies, actual: bytes[^enemies.Length..]);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(16, 0)]
    [InlineData(0, 16)]
    public void RefusesAnEnemyOutsideTheBounds(int x, int y) =>
        Assert.Throws<ArgumentException>(() => new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: 0, y: 0, width: 16, height: 16),
            sheets: ["tiles"],
            tileAt: (_, _) => 0,
            enemies: [new EnemySpawn(Type: "orc", Tile: new TileCoordinate(x, y))]
        ));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-30, -70)]
    public void ReadsBackWhatWasWritten(int originX, int originY)
    {
        var region = new ReadRegionTileMap().Execute(Write(new Rectangle(originX, originY, width: 16, height: 20)));

        Assert.Equal(expected: new TileCoordinate(originX, originY), actual: region.Origin);
        Assert.Equal(expected: "tiles", actual: region.Sheets[0]);
        Assert.Equal(expected: (16, 20), actual: (region.Width, region.Height));
        for (var x = 0; x < region.Width; x++)
        {
            for (var y = 0; y < region.Height; y++)
            {
                Assert.Equal(expected: TileAt(x: originX + x, y: originY + y), actual: region.Tiles[x, y]);
            }
        }
    }

    [Fact]
    public void WritesTilesRowByRow()
    {
        var bytes = Write(new Rectangle(x: 0, y: 0, width: 16, height: 40));

        var offset = HeaderBytes + (33 * 16 + 7) * 2;
        Assert.Equal(expected: TileAt(x: 7, y: 33), actual: BitConverter.ToUInt16(value: bytes, startIndex: offset));
    }
}
