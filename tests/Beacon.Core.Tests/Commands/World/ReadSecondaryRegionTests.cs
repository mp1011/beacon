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
    public void ReadsBackAMaskOverTheFullBounds()
    {
        var bounds = new Rectangle(x: -3, y: 2, width: 9, height: 5);
        var bytes = new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: new SecondaryLayer()),
            sheet: "tiles",
            tileAt: Sparse,
            maskAt: (x, y) => (x + y) % 3 == 0
        );

        var read = Read(bytes);

        Assert.NotNull(read.Mask);
        for (var x = 0; x < bounds.Width; x++)
        {
            for (var y = 0; y < bounds.Height; y++)
            {
                Assert.Equal(expected: (x + bounds.X + y + bounds.Y) % 3 == 0, actual: read.Mask[x, y]);
            }
        }
    }

    [Fact]
    public void AMaskOfNothingIsNotSavedAndReadsBackAsNone()
    {
        var withNone = new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: Square, Layer: new SecondaryLayer()),
            sheet: "tiles",
            tileAt: Sparse,
            maskAt: (_, _) => false
        );

        Assert.Equal(expected: Write(Square), actual: withNone);
        Assert.Null(Read(withNone).Mask);
    }

    [Fact]
    public void RefusesAMaskCutShort()
    {
        var bytes = new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: Square, Layer: new SecondaryLayer()),
            sheet: "tiles",
            tileAt: Sparse,
            maskAt: (_, _) => true
        );

        Assert.Throws<FormatException>(() => Read(bytes[..^1]));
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
