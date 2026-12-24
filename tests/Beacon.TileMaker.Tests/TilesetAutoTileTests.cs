using System.Text.Json.Nodes;

namespace Beacon.TileMaker.Tests;

public class TilesetAutoTileTests : IDisposable
{
    private readonly string dir = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: dir, recursive: true);

    private string PngPath => Path.Combine(dir, path2: "sheet.png");

    private static TilesetSheet NewSheet()
    {
        var sheet = new TilesetSheet(name: "sheet", tilesX: 3, tilesY: 2);
        TileCommands.SetMetadata(sheet: sheet, x: 0, y: 0, type: "solid", tags: []);
        return sheet;
    }

    private JsonObject SavedEntry(TilesetSheet sheet)
    {
        TileCommands.Save(sheet, PngPath);
        return JsonNode.Parse(File.ReadAllText(Path.Combine(dir, path2: "sheet.json")))!["AA"]!.AsObject();
    }

    [Fact]
    public void CountsAreSavedAndReopened()
    {
        using var sheet = NewSheet();
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, tilesX: 3, tilesY: 2);

        var entry = SavedEntry(sheet);
        Assert.Equal(expected: "3", actual: entry["auto_tiles_x"]?.ToJsonString());
        Assert.Equal(expected: "2", actual: entry["auto_tiles_y"]?.ToJsonString());

        using var reopened = TileCommands.Load(PngPath);
        Assert.Equal(expected: new Size(width: 3, height: 2), actual: reopened.AutoTilesAt(x: 0, y: 0));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(2, null)]
    [InlineData(null, 2)]
    public void WithEitherCountBlankNeitherIsWritten(int? tilesX, int? tilesY)
    {
        using var sheet = NewSheet();
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, tilesX: 2, tilesY: 2);
        Assert.NotNull(sheet.AutoTilesAt(x: 0, y: 0));

        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, tilesX, tilesY);

        Assert.Equal(expected: ["type", "tags"], actual: SavedEntry(sheet).Select(field => field.Key));
        Assert.Null(sheet.AutoTilesAt(x: 0, y: 0));
    }

    [Fact]
    public void ACellWithoutATypeIsRejected()
    {
        using var sheet = NewSheet();
        Assert.Throws<InvalidOperationException>(
            () => TileCommands.SetAutoTiles(sheet: sheet, x: 1, y: 0, tilesX: 1, tilesY: 1)
        );
        Assert.Null(sheet.MetadataAt(x: 1, y: 0));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, -1)]
    public void ACountThatIsNotPositiveIsRejected(int tilesX, int tilesY)
    {
        using var sheet = NewSheet();
        Assert.Throws<ArgumentOutOfRangeException>(
            () => TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, tilesX, tilesY)
        );
    }

    [Fact]
    public void MagentaBecomesTransparentOnLoadAndStaysSoWhenSaved()
    {
        using (var image = new Bitmap(width: 16, height: 16))
        {
            using var g = Graphics.FromImage(image);
            g.Clear(Color.FromArgb(alpha: 255, red: 255, green: 0, blue: 255));
            image.SetPixel(x: 3, y: 4, color: Color.Red);
            image.Save(PngPath);
        }

        using (var sheet = TileCommands.Load(PngPath)) TileCommands.Save(sheet, PngPath);

        using var saved = new Bitmap(PngPath);
        Assert.Equal(expected: 0, actual: saved.GetPixel(x: 0, y: 0).A);
        Assert.Equal(expected: Color.Red.ToArgb(), actual: saved.GetPixel(x: 3, y: 4).ToArgb());
    }
}
