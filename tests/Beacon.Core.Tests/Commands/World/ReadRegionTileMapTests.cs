namespace Beacon.Core.Tests.Commands.World;

public class ReadRegionTileMapTests
{
    private static byte[] Valid() => new WriteRegionTileMap().Execute(
        bounds: new Rectangle(x: 0, y: 0, width: 16, height: 16),
        sheets: ["tiles"],
        tileAt: (_, _) => 1
    );

    private static void Refuses(byte[] bytes) =>
        Assert.Throws<FormatException>(() => new ReadRegionTileMap().Execute(bytes));

    [Theory]
    [InlineData(0)] // the magic
    [InlineData(4)] // the version
    public void RefusesAChangedByte(int offset)
    {
        var bytes = Valid();
        bytes[offset]++;

        Refuses(bytes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(9)]
    [InlineData(20)]
    [InlineData(100)]
    public void RefusesATruncatedFile(int length) => Refuses(Valid()[..length]);

    [Fact]
    public void RefusesBytesAfterTheTiles() => Refuses([.. Valid(), 0]);

    private static int Mixed(int x, int y) => (x + y) % 3 switch
    {
        0 => 0,
        1 => TileId.Pack(slot: 0, cell: 8),
        _ => TileId.Pack(slot: 2, cell: 5),
    };

    [Fact]
    public void ReadsBackThreeSheetsInOrderWithEveryTileEvenWhenOneIsUnused()
    {
        var bytes = new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: -2, y: 3, width: 16, height: 17),
            sheets: ["tiles", "unused", "rock"],
            tileAt: Mixed
        );

        var region = new ReadRegionTileMap().Execute(bytes);

        Assert.Equal(expected: ["tiles", "unused", "rock"], actual: region.Sheets);
        for (var x = 0; x < region.Width; x++)
        {
            for (var y = 0; y < region.Height; y++)
            {
                Assert.Equal(expected: Mixed(x: x - 2, y: y + 3), actual: region.Tiles[x, y]);
            }
        }
    }

    [Fact]
    public void ReadsAVersionOneFileWithItsOneSheet()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(output: stream, encoding: System.Text.Encoding.UTF8, leaveOpen: true))
        {
            writer.Write("BWRG"u8);
            writer.Write((ushort)1);
            writer.Write((byte)4);
            writer.Write("rock"u8);
            writer.Write(7);
            writer.Write(-9);
            writer.Write((ushort)16);
            writer.Write((ushort)16);
            for (var i = 0; i < 256; i++)
            {
                writer.Write((ushort)(i % 5));
            }
        }

        var region = new ReadRegionTileMap().Execute(stream.ToArray());

        Assert.Equal(expected: ["rock"], actual: region.Sheets);
        Assert.Equal(expected: new TileCoordinate(X: 7, Y: -9), actual: region.Origin);
        Assert.Equal(expected: 3, actual: region.Tiles[3, 0]);
        Assert.Equal(expected: 1, actual: region.Tiles[0, 1]);
    }

    [Fact]
    public void RefusesATileWhoseSlotIsPastTheList() => Refuses(new WriteRegionTileMap().Execute(
        bounds: new Rectangle(x: 0, y: 0, width: 16, height: 16),
        sheets: ["tiles", "rock"],
        tileAt: (_, _) => TileId.Pack(slot: 2, cell: 1)
    ));

    [Fact]
    public void RefusesAnEmptyCellInALaterSlot() => Refuses(new WriteRegionTileMap().Execute(
        bounds: new Rectangle(x: 0, y: 0, width: 16, height: 16),
        sheets: ["tiles", "rock"],
        tileAt: (_, _) => TileId.Pack(slot: 1, cell: 0)
    ));

    [Fact]
    public void RefusesATruncatedNameList()
    {
        var bytes = new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: 0, y: 0, width: 16, height: 16),
            sheets: ["tiles", "rock"],
            tileAt: (_, _) => 0
        );

        // The count says two names; the file ends inside the second.
        Refuses(bytes[..(4 + 2 + 1 + (1 + 5) + 3)]);
    }

    [Fact]
    public void RefusesAnEmptyOrRepeatedNameList()
    {
        var empty = Valid();
        empty[6] = 0;

        Refuses(empty);
        Assert.Throws<ArgumentException>(() => new TileRegion(
            origin: new TileCoordinate(X: 0, Y: 0),
            tiles: new int[16, 16],
            sheets: ["a", "a"]
        ));
    }
}
