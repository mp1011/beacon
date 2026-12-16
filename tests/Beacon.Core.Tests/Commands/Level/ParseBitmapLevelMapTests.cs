namespace Beacon.Core.Tests.Commands.Level;

public class ParseBitmapLevelMapTests
{
    private readonly TileMap _map = new();

    /// <summary>Palette order is deliberately unlike the Windows one: the colour matters, not its index.</summary>
    private static readonly (char Marker, byte R, byte G, byte B)[] Palette =
    [
        ('N', 0, 0, 128),
        ('#', 128, 0, 0),
        ('.', 0, 0, 0),
        ('P', 0, 128, 0),
        ('B', 128, 128, 0),
        ('b', 64, 64, 0),
        ('J', 0, 128, 128),
        ('?', 255, 255, 255),
        ('X', 0x11, 0x22, 0x33),
    ];

    private void Parse(params string[] rows) => Parse(Bitmap(rows));

    private void Parse(byte[] bitmap) => TestTileMaps.BitmapParser(_map).Execute(bitmap);

    /// <summary>A 4 bpp uncompressed Windows bitmap with one pixel per character, top row first.</summary>
    private static byte[] Bitmap(string[] rows, bool topDown = false)
    {
        var width = rows[0].Length;
        var stride = (width * 4 + 31) / 32 * 4;
        var pixelOffset = 14 + 40 + Palette.Length * 4;
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write("BM"u8);
        writer.Write(pixelOffset + stride * rows.Length);
        writer.Write(0);
        writer.Write(pixelOffset);
        writer.Write(40);
        writer.Write(width);
        writer.Write(topDown ? -rows.Length : rows.Length);
        writer.Write((short)1);
        writer.Write((short)4);
        writer.Write(0); // BI_RGB
        writer.Write(stride * rows.Length);
        writer.Write(0);
        writer.Write(0);
        writer.Write(Palette.Length);
        writer.Write(0);

        foreach (var colour in Palette)
        {
            writer.Write([colour.B, colour.G, colour.R, (byte)0]);
        }

        foreach (var row in topDown ? rows : rows.Reverse())
        {
            var line = new byte[stride];
            for (var x = 0; x < width; x++)
            {
                var index = Array.FindIndex(array: Palette, match: c => c.Marker == row[x]);
                line[x / 2] |= (byte)(x % 2 == 0 ? index << 4 : index);
            }

            writer.Write(line);
        }

        return stream.ToArray();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MapsEachPixelToATileByColourInEitherRowOrder(bool topDown)
    {
        // Five pixels wide, so rows end mid-byte and are padded.
        Parse(Bitmap(rows: [".....", ".P..#", "##.N."], topDown));

        Assert.Equal(
            expected: [new TileCoordinate(X: 0, Y: 2), new TileCoordinate(X: 1, Y: 2), new TileCoordinate(X: 4, Y: 1)],
            actual: _map.SolidsWithin(width: 5, height: 3)
        );
        Assert.Equal(expected: new TileCoordinate(X: 1, Y: 1), actual: _map.Spawn);
        Assert.Equal(expected: [new TileCoordinate(X: 3, Y: 2)], actual: _map.TilesOf(TestEnemyTypes.Orc));
    }

    [Fact]
    public void EveryNpcPixelIsAnOrcSpawn()
    {
        Parse(Bitmap(rows: ["N.N", "P.N"], topDown: true));

        Assert.Equal(
            expected: [new TileCoordinate(X: 0, Y: 0), new TileCoordinate(X: 2, Y: 0), new TileCoordinate(X: 2, Y: 1)],
            actual: _map.TilesOf(TestEnemyTypes.Orc)
        );
    }

    [Fact]
    public void RedPixelsBecomeTileAhAndBlackPixelsStayEmpty()
    {
        Parse("P#.");

        var cells = new FindTileCell(_map);
        Assert.Equal(expected: 8, actual: cells.Execute(new TileCoordinate(X: 1, Y: 0))?.Id);
        Assert.Equal(expected: 0, actual: cells.Execute(new TileCoordinate(X: 2, Y: 0))?.Id);
        Assert.Equal(expected: TileType.Solid, actual: _map.TypeFinder().Execute(new TileCoordinate(X: 1, Y: 0)));
    }

    [Fact]
    public void ParsingAgainReplacesThePreviousMapAndNpcSpawn()
    {
        Parse("P##N");
        Parse("#P");

        Assert.Equal(expected: [new TileCoordinate(X: 0, Y: 0)], actual: _map.SolidsWithin(width: 2, height: 1));
        Assert.Equal(expected: TileType.Solid, actual: _map.TypeFinder().Execute(new TileCoordinate(X: 2, Y: 0)));
        Assert.Equal(expected: new TileCoordinate(X: 1, Y: 0), actual: _map.Spawn);
        Assert.Empty(_map.TilesOf(TestEnemyTypes.Orc));
    }

    [Fact]
    public void StoresTheJawBatSpawnFromItsColourAsAnEmptyTile()
    {
        Parse(".P.", "#.J");

        Assert.Equal(expected: [new TileCoordinate(X: 2, Y: 1)], actual: _map.TilesOf(TestEnemyTypes.JawBat));
        Assert.Equal(expected: [new TileCoordinate(X: 0, Y: 1)], actual: _map.SolidsWithin(width: 3, height: 2));
    }

    [Fact]
    public void StoresEveryJawBatSpawnInReadingOrder()
    {
        Parse("J.J", "P.J");

        Assert.Equal(
            expected: [new TileCoordinate(X: 0, Y: 0), new TileCoordinate(X: 2, Y: 0), new TileCoordinate(X: 2, Y: 1)],
            actual: _map.TilesOf(TestEnemyTypes.JawBat)
        );
    }

    [Fact]
    public void WithoutAJawBatColourThereIsNoJawBatEvenAfterAMapThatHadOne()
    {
        Parse("P.J");
        Parse(".P.");

        Assert.Empty(_map.TilesOf(TestEnemyTypes.JawBat));
    }

    [Fact]
    public void StoresTheBeaconTileFromItsColourAsAnEmptyTile()
    {
        Parse(".P.", "#.B");

        Assert.Equal(expected: new TileCoordinate(X: 2, Y: 1), actual: Assert.Single(_map.Beacons).Tile);
        Assert.Equal(expected: [new TileCoordinate(X: 0, Y: 1)], actual: _map.SolidsWithin(width: 3, height: 2));
    }

    [Fact]
    public void WithoutABeaconColourTheLevelHasNoBeaconsEvenAfterAMapThatHadOne()
    {
        Parse("P.B");
        Parse(".P.");

        Assert.Empty(_map.Beacons);
    }

    [Fact]
    public void TheBrighterBeaconColourIsActiveAndTheDarkerOneInactive()
    {
        Parse("PB.b", ".b.B");

        Assert.Equal(
            expected: [(1, 0, true), (3, 0, false), (1, 1, false), (3, 1, true)],
            actual: _map.Beacons.Select(b => (b.Tile.X, b.Tile.Y, b.Active)).ToArray()
        );
    }

    [Theory]
    [InlineData("##.")]
    [InlineData("P.P")]
    [InlineData("P.?")]
    public void RejectsAMapWithoutExactlyOneSpawnOrWithUnknownColours(string row) =>
        Assert.Throws<FormatException>(() => Parse(row));

    [Theory]
    [InlineData(0, 'X')] // signature
    [InlineData(28, 8)] // bits per pixel
    [InlineData(30, 2)] // RLE4 compression
    public void RejectsAnythingButAnUncompressedSixteenColourBitmap(int offset, int value)
    {
        var bitmap = Bitmap(["P#"]);
        bitmap[offset] = (byte)value;

        Assert.Throws<FormatException>(() => Parse(bitmap));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(20)]
    [InlineData(60)]
    [InlineData(75)]
    public void RejectsATruncatedBitmap(int length) =>
        Assert.Throws<FormatException>(() => Parse(Bitmap(["P#"])[..length]));

    [Fact]
    public void ForgetsThePreviousLevelsLayers()
    {
        var map = TestTileMaps.WithALayer();
        var level = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "level02.bmp"));

        TestTileMaps.BitmapParser(map).Execute(level);

        Assert.Empty(map.Layers);
    }

    [Fact]
    public void ARegisteredColourSpawnsItsTypeAtItsTile()
    {
        var types = TestEnemyTypes.Registry("""
            { "types": [
              { "name": "orc", "kind": "orc", "stats": "s", "sheet": "s", "image": "i", "marker": "N", "colour": "000080" },
              { "name": "brute", "kind": "orc", "stats": "s", "sheet": "s", "image": "i", "marker": "Q", "colour": "112233" }
            ] }
            """);

        TestTileMaps.BitmapParser(_map, enemyTypes: types).Execute(Bitmap(rows: [".XN", "P.#"]));

        Assert.Equal(
            expected: [
                TestEnemyTypes.BruteAt(x: 1, y: 0),
                TestEnemyTypes.OrcAt(x: 2, y: 0),
            ],
            actual: _map.EnemySpawns
        );
    }

    [Fact]
    public void AnUnregisteredColourStillThrows()
    {
        var error = Assert.Throws<FormatException>(() => Parse("P.X"));

        Assert.Equal(expected: "Unexpected colour #112233 at row 1, column 3 of the level map.", actual: error.Message);
    }
}
