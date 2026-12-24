namespace Beacon.Core.Tests.Commands.World;

public class ReadSecondaryRegionTests
{
    private static readonly Rectangle Square = new(x: 0, y: 0, width: 16, height: 16);

    private static readonly Dictionary<TileCoordinate, int> Sparse = new()
    {
        [new(X: 3, Y: 2)] = 7,
        [new(X: 5, Y: 4)] = 9,
    };

    private static byte[] Write(Rectangle bounds, SecondaryLayer? layer = null) =>
        new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: layer ?? new SecondaryLayer()),
            sheets: ["tiles"],
            tiles: Sparse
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

    private static byte[] Masked(Rectangle bounds, params TileCoordinate[] mask) =>
        new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: new SecondaryLayer()),
            sheets: ["tiles"],
            tiles: Sparse,
            mask: mask.ToHashSet()
        );

    [Fact]
    public void ReadsBackTheMaskedTilesInsideTheBounds()
    {
        var bounds = new Rectangle(x: -3, y: 2, width: 9, height: 5);

        var read = Read(Masked(bounds, new(X: -3, Y: 2), new(X: 5, Y: 6), new(X: 6, Y: 6)));

        Assert.Equal(expected: [new(X: -3, Y: 2), new(X: 5, Y: 6)], actual: read.Mask!.OrderBy(tile => tile.X));
    }

    [Fact]
    public void AMaskOfNothingIsNotSavedAndReadsBackAsNone()
    {
        var withNone = Masked(Square);

        Assert.Equal(expected: Write(Square), actual: withNone);
        Assert.Null(Read(withNone).Mask);
    }

    [Fact]
    public void RefusesAMaskCutShort()
    {
        var bytes = Masked(Square, new TileCoordinate(X: 1, Y: 1));

        Assert.Throws<FormatException>(() => Read(bytes[..^1]));
    }

    [Fact]
    public void RefusesAMaskedTileOutsideTheBounds()
    {
        var bytes = Masked(Square, new TileCoordinate(X: 1, Y: 1));
        bytes[^2] = (byte)Square.Height;

        Assert.Throws<FormatException>(() => Read(bytes));
    }

    [Fact]
    public void StoresOnlyTheRectangleOfPaintedTiles()
    {
        var read = Read(Write(new Rectangle(x: 0, y: 0, width: 10, height: 8)));

        Assert.Equal(expected: new TileCoordinate(X: 3, Y: 2), actual: read.TileOrigin);
        Assert.Equal(expected: (3, 3), actual: (read.Tiles.GetLength(0), read.Tiles.GetLength(1)));
        Assert.Equal(expected: 7, actual: read.Tiles[0, 0]);
        Assert.Equal(expected: 9, actual: read.Tiles[2, 2]);
    }

    [Fact]
    public void ReadsBackTheLargestRegionWithoutStoringItsArea()
    {
        const int size = CheckWorldRegionPlacement.MaxSecondarySize;
        var bounds = new Rectangle(x: -100, y: -100, width: size, height: size);
        var corner = new TileCoordinate(X: size - 101, Y: size - 101);

        var bytes = Masked(bounds, corner);
        var read = Read(bytes);

        Assert.True(bytes.Length < 100);
        Assert.Equal(expected: bounds, actual: read.Region.Bounds);
        Assert.Equal(expected: [corner], actual: read.Mask!);
    }

    [Fact]
    public void RefusesStoredTilesWiderThanAMainRegion()
    {
        var bounds = new Rectangle(x: 0, y: 0, width: 1000, height: 16);
        var bytes = new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: new SecondaryLayer()),
            sheets: ["tiles"],
            tiles: new Dictionary<TileCoordinate, int> { [new(X: 0, Y: 0)] = 7 }
        );
        // The stored width sits before the stored height and the one tile.
        BitConverter.GetBytes((ushort)(TileRegion.MaxSize + 1)).CopyTo(array: bytes, index: bytes.Length - 6);

        var error = Assert.Throws<FormatException>(() => Read([.. bytes, .. new byte[TileRegion.MaxSize * 2]]));

        Assert.Contains(expectedSubstring: "on a side", actualString: error.Message);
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadsBackThreeSheetsWithAndWithoutAMask(bool masked)
    {
        var bounds = new Rectangle(x: -3, y: 2, width: 12, height: 9);
        var bytes = new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "hills", Bounds: bounds, Layer: new SecondaryLayer()),
            sheets: ["tiles", "unused", "temple"],
            tiles: new Dictionary<TileCoordinate, int>
            {
                [new(X: 0, Y: 4)] = TileId.Pack(slot: 0, cell: 7),
                [new(X: 2, Y: 6)] = TileId.Pack(slot: 2, cell: 9),
            },
            mask: masked ? new HashSet<TileCoordinate> { new(X: -2, Y: 2) } : null
        );

        var read = Read(bytes);

        Assert.Equal(expected: ["tiles", "unused", "temple"], actual: read.Sheets);
        Assert.Equal(expected: ["tiles", "unused", "temple"], actual: read.Region.TileSets);
        Assert.Equal(expected: TileId.Pack(slot: 2, cell: 9), actual: read.Tiles[2, 2]);
        Assert.Equal(expected: masked, actual: read.Mask is not null);
        Assert.True(!masked || read.Mask!.Contains(new TileCoordinate(X: -2, Y: 2)));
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
        Assert.Equal(expected: new TileCoordinate(X: 1, Y: 1), actual: read.TileOrigin);
        Assert.Equal(expected: 3, actual: read.Tiles[0, 0]);
        Assert.Equal(expected: 4, actual: read.Tiles[1, 0]);
        TileCoordinate[] expected = mask ? [new(X: 0, Y: 0), new(X: 2, Y: 0)] : [];
        Assert.Equal(expected: expected, actual: (read.Mask ?? new HashSet<TileCoordinate>()).OrderBy(tile => tile.X));
    }

    [Fact]
    public void ReadsVersionThreeWithItsMaskOfOneBitPerTile()
    {
        // Without a mask, version 3 has the layout of version 4. The flag follows the bounds and the one sheet name.
        var bytes = Write(Square);
        bytes[4] = 3;
        bytes[4 + 2 + 6 + 4 + 16 + 1 + 12 + 1 + 6] = 1;
        var bitmap = new byte[Square.Width * Square.Height / 8];
        bitmap[0] = 0b101;

        var read = Read([.. bytes, .. bitmap]);

        Assert.Equal(expected: 7, actual: read.Tiles[0, 0]);
        Assert.Equal(expected: [new(X: 0, Y: 0), new(X: 2, Y: 0)], actual: read.Mask!.OrderBy(tile => tile.X));
    }

    [Fact]
    public void RefusesATileWhoseSlotIsPastTheListAndAnUnknownVersion()
    {
        var region = new WorldRegion(Name: "hills", Bounds: Square, Layer: new SecondaryLayer());
        var past = new WriteSecondaryRegion().Execute(
            region,
            sheets: ["tiles"],
            tiles: new Dictionary<TileCoordinate, int> { [new(X: 1, Y: 1)] = TileId.Pack(slot: 1, cell: 1) }
        );
        var unknown = Write(Square);
        unknown[4] = 9;

        Assert.Throws<FormatException>(() => Read(past));
        Assert.Throws<FormatException>(() => Read(unknown));
    }
}
