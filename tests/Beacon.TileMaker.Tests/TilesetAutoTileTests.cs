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
    public void FieldsAreSavedAndReopened()
    {
        using var sheet = NewSheet();
        TileCommands.SetAutoGroup(sheet: sheet, x: 0, y: 0, group: " grass ");
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, side: AutoSide.Left, names: ["ab", " BC ", "", "AB"]);
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, side: AutoSide.Top, names: ["AA"]);
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, side: AutoSide.Right, names: ["BA"]);
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, side: AutoSide.Bottom, names: ["BB"]);

        var entry = SavedEntry(sheet);
        Assert.Equal(expected: "grass", actual: (string?)entry["auto_group"]);
        Assert.Equal(expected: """["AB","BC"]""", actual: entry["auto_left"]!.ToJsonString());
        Assert.Equal(expected: """["AA"]""", actual: entry["auto_top"]!.ToJsonString());
        Assert.Equal(expected: """["BA"]""", actual: entry["auto_right"]!.ToJsonString());
        Assert.Equal(expected: """["BB"]""", actual: entry["auto_bottom"]!.ToJsonString());

        using var reopened = TileCommands.Load(PngPath);
        Assert.Equal(expected: "grass", actual: reopened.AutoGroupAt(x: 0, y: 0));
        Assert.Equal(expected: ["AB", "BC"], actual: reopened.AutoTilesAt(x: 0, y: 0, side: AutoSide.Left));
    }

    [Fact]
    public void BlankFieldsAreNotWritten()
    {
        using var sheet = NewSheet();
        TileCommands.SetAutoGroup(sheet: sheet, x: 0, y: 0, group: "grass");
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, side: AutoSide.Left, names: ["AB"]);

        TileCommands.SetAutoGroup(sheet: sheet, x: 0, y: 0, group: " ");
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, side: AutoSide.Left, names: [" "]);

        Assert.Equal(expected: ["type", "tags"], actual: SavedEntry(sheet).Select(field => field.Key));
        Assert.Null(sheet.AutoGroupAt(x: 0, y: 0));
        Assert.Empty(sheet.AutoTilesAt(x: 0, y: 0, side: AutoSide.Left));
    }

    [Fact]
    public void ACellWithoutATypeIsRejected()
    {
        using var sheet = NewSheet();
        Assert.Throws<InvalidOperationException>(
            () => TileCommands.SetAutoGroup(sheet: sheet, x: 1, y: 0, group: "grass")
        );
        Assert.Null(sheet.MetadataAt(x: 1, y: 0));
    }

    [Theory]
    [InlineData("AA", true)]
    [InlineData("BC", true)]
    [InlineData("AD", false)]
    [InlineData("CA", false)]
    [InlineData("A", false)]
    [InlineData("A1", false)]
    public void KnowsWhichNamesAreCells(string name, bool expected)
    {
        using var sheet = NewSheet();
        Assert.Equal(expected, actual: sheet.HasCell(name));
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
