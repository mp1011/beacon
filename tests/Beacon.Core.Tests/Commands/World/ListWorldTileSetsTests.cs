namespace Beacon.Core.Tests.Commands.World;

public class ListWorldTileSetsTests
{
    private static readonly Rectangle Square = new(x: 0, y: 0, width: 16, height: 16);

    private static byte[] MainFile(string[] sheets, Func<int, int, int> tileAt) =>
        new WriteRegionTileMap().Execute(bounds: Square, sheets, tileAt);

    private static byte[] Secondary(string[] sheets, Func<int, int, int> tileAt) =>
        new WriteSecondaryRegion().Execute(
            new WorldRegion(Name: "bg", Bounds: Square, Layer: new SecondaryLayer()),
            sheets,
            tiles: (
                from x in Enumerable.Range(start: 0, count: Square.Width)
                from y in Enumerable.Range(start: 0, count: Square.Height)
                select new TileCoordinate(x, y)
            ).ToDictionary(keySelector: tile => tile, elementSelector: tile => tileAt(arg1: tile.X, arg2: tile.Y))
        );

    private static IReadOnlyList<string> List(byte[][] main, byte[][] secondary) =>
        new ListWorldTileSets(new ReadRegionTileMap(), new ReadSecondaryRegion()).Execute(
            regionFiles: Named(main),
            secondaryFiles: Named(secondary)
        );

    private static IEnumerable<KeyValuePair<string, byte[]>> Named(byte[][] files) =>
        files.Select((bytes, index) => KeyValuePair.Create(key: $"file{index}", value: bytes));

    [Fact]
    public void CoversMainAndSecondaryRegionsOnceEachWithTilesFirst()
    {
        var main = MainFile(
            sheets: ["tiles", "rock"],
            tileAt: (x, y) => x == 1 ? TileId.Pack(slot: 1, cell: 3) : 0
        );
        var mainAgain = MainFile(
            sheets: ["rock", "tiles"],
            tileAt: (x, y) => x == 1 ? TileId.Pack(slot: 0, cell: 3) : 0
        );
        var secondary = Secondary(
            sheets: ["temple", "rock"],
            tileAt: (x, y) => x == 2 ? TileId.Pack(slot: x == 2 && y == 0 ? 0 : 1, cell: 4) : 0
        );

        var names = List(main: [main, mainAgain], secondary: [secondary]);

        Assert.Equal(expected: ["tiles", "rock", "temple"], actual: names);
    }

    [Fact]
    public void LeavesOutASetThatNoTileUses()
    {
        var main = MainFile(sheets: ["tiles", "unused"], tileAt: (x, y) => x == 1 ? 5 : 0);

        Assert.Equal(expected: ["tiles"], actual: List(main: [main], secondary: []));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ABrokenFileFailsNamingIt(bool isMain)
    {
        byte[][] broken = [[1, 2, 3]];

        var exception = Assert.Throws<FormatException>(
            () => List(main: isMain ? broken : [], secondary: isMain ? [] : broken)
        );

        Assert.Contains(expectedSubstring: "file0", actualString: exception.Message);
    }

    [Fact]
    public void ListsTilesEvenForNoFiles() => Assert.Equal(expected: ["tiles"], actual: List(main: [], secondary: []));
}
