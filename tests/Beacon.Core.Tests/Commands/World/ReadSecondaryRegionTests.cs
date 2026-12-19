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
            sheets: ["tiles"],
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
        Assert.Equal(expected: "tiles", actual: read.Sheets[0]);
    }

    [Fact]
    public void ReadsBackAMaskOverTheFullBounds()
    {
        var bounds = new Rectangle(x: -3, y: 2, width: 9, height: 5);
        var bytes = new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: new SecondaryLayer()),
            sheets: ["tiles"],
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
            sheets: ["tiles"],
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
            sheets: ["tiles"],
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

    private static int Mixed(int x, int y) => (x, y) switch
    {
        (3, 2) => TileId.Pack(slot: 0, cell: 7),
        (5, 4) => TileId.Pack(slot: 2, cell: 9),
        _ => 0,
    };

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadsBackThreeSheetsWithAndWithoutAMask(bool masked)
    {
        var bounds = new Rectangle(x: -3, y: 2, width: 12, height: 9);
        var bytes = new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: new SecondaryLayer()),
            sheets: ["tiles", "unused", "temple"],
            tileAt: (x, y) => Mixed(x: x - bounds.X, y: y - bounds.Y),
            maskAt: masked ? (x, y) => (x + y) % 2 == 0 : null
        );

        var read = Read(bytes);

        Assert.Equal(expected: ["tiles", "unused", "temple"], actual: read.Sheets);
        Assert.Equal(expected: ["tiles", "unused", "temple"], actual: read.Region.TileSets);
        Assert.Equal(expected: TileId.Pack(slot: 2, cell: 9), actual: read.Tiles[5, 4]);
        Assert.Equal(expected: masked, actual: read.Mask is not null);
        Assert.True(!masked || read.Mask![1, 0]);
    }

    /// <summary>The layout of versions 1 and 2, whose one sheet name sits before the stored rectangle.</summary>
    private static byte[] Old(ushort version, bool mask)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(output: stream, encoding: System.Text.Encoding.UTF8, leaveOpen: true))
        {
            writer.Write("BWSR"u8);
            writer.Write(version);
            writer.Write((byte)5);
            writer.Write("hills"u8);
            writer.Write(2);
            writer.Write(0.5);
            writer.Write(0.5);
            writer.Write((byte)0);
            writer.Write(0);
            writer.Write(0);
            writer.Write((ushort)8);
            writer.Write((ushort)8);
            writer.Write((byte)4);
            writer.Write("rock"u8);
            writer.Write(1);
            writer.Write(1);
            writer.Write((ushort)2);
            writer.Write((ushort)1);
            writer.Write((ushort)3);
            writer.Write((ushort)4);
            if (mask)
            {
                writer.Write((byte)0b101);
                writer.Write(new byte[7]);
            }
        }

        return stream.ToArray();
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    public void ReadsTheOlderVersionsWithTheirOneSheet(int version, bool mask)
    {
        var read = Read(Old((ushort)version, mask));

        Assert.Equal(expected: ["rock"], actual: read.Sheets);
        Assert.Equal(expected: 3, actual: read.Tiles[1, 1]);
        Assert.Equal(expected: 4, actual: read.Tiles[2, 1]);
        Assert.Equal(expected: mask, actual: read.Mask is not null);
        Assert.Equal(expected: mask, actual: read.Mask?[0, 0] ?? mask);
    }

    [Fact]
    public void RefusesATileWhoseSlotIsPastTheListAndAnUnknownVersion()
    {
        var region = new WorldRegion(Name: "hills", Bounds: Square, Layer: new SecondaryLayer());
        var past = new WriteSecondaryRegion().Execute(
            region,
            sheets: ["tiles"],
            tileAt: (x, y) => (x, y) == (1, 1) ? TileId.Pack(slot: 1, cell: 1) : 0
        );
        var unknown = Write(Square);
        unknown[4] = 9;

        Assert.Throws<FormatException>(() => Read(past));
        Assert.Throws<FormatException>(() => Read(unknown));
    }
}
