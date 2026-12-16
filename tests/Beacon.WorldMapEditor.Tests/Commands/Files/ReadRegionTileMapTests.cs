namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public class ReadRegionTileMapTests
{
    private static byte[] Valid() => new WriteRegionTileMap().Execute(
        bounds: new Rectangle(x: 0, y: 0, width: 16, height: 16),
        sheet: "tiles",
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
}
