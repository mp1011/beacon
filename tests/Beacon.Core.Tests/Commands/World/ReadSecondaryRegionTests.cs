namespace Beacon.Core.Tests.Commands.World;

public class ReadSecondaryRegionTests
{
    private static readonly Rectangle Square = new(x: 0, y: 0, width: 16, height: 16);

    private static int Sparse(int x, int y) => (x, y) switch
    {
        (3, 2) => 7,
        (5, 4) => 9,
        _ => 0,
    };

    private static byte[] Write(Rectangle bounds, SecondaryLayer? layer = null) =>
        new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: layer ?? new SecondaryLayer()),
            sheet: "tiles",
            tileAt: Sparse
        );

    private static SecondaryRegionTiles Read(byte[] bytes) => new ReadSecondaryRegion().Execute(bytes);

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ReadsBackEveryField(bool repeatX, bool repeatY)
    {
        var layer = new SecondaryLayer(Order: 3, ParallaxX: -0.5, ParallaxY: 1.25, RepeatX: repeatX, RepeatY: repeatY);
        var bounds = new Rectangle(x: -4, y: 9, width: 20, height: 17);

        var read = Read(Write(bounds, layer));

        Assert.Equal(expected: new WorldRegion(Name: "hills", Bounds: bounds, Layer: layer), actual: read.Region);
        Assert.Equal(expected: "tiles", actual: read.Sheet);
    }

    [Fact]
    public void RebuildsTheFullMapWithTilesWhereTheyWere()
    {
        var read = Read(Write(new Rectangle(x: 0, y: 0, width: 10, height: 8)));

        Assert.Equal(expected: 10, actual: read.Tiles.GetLength(0));
        Assert.Equal(expected: 8, actual: read.Tiles.GetLength(1));
        for (var x = 0; x < 10; x++)
        {
            for (var y = 0; y < 8; y++)
            {
                Assert.Equal(expected: Sparse(x: x, y: y), actual: read.Tiles[x, y]);
            }
        }
    }

    [Fact]
    public void RejectsAnotherMagic()
    {
        var bytes = Write(Square);
        bytes[0] = (byte)'X';

        Assert.Throws<FormatException>(() => Read(bytes));
    }

    [Fact]
    public void RejectsAnotherVersion()
    {
        var bytes = Write(Square);
        bytes[4] = 2;

        Assert.Throws<FormatException>(() => Read(bytes));
    }

    [Fact]
    public void RejectsATruncatedFile()
    {
        var bytes = Write(Square);

        Assert.Throws<FormatException>(() => Read(bytes[..^1]));
        Assert.Throws<FormatException>(() => Read(bytes[..10]));
    }

    [Fact]
    public void RejectsAnOverlongFile() => Assert.Throws<FormatException>(() => Read([.. Write(Square), 0]));
}
