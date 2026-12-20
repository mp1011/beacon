using System.Text.Json.Nodes;

namespace Beacon.TileMaker.Tests;

public class TilesetSaveTests : IDisposable
{
    private readonly string dir = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: dir, recursive: true);

    private string PngPath => Path.Combine(dir, path2: "sheet.png");
    private string JsonPath => Path.Combine(dir, path2: "sheet.json");

    private static TilesetSheet NewSheetWithBlock()
    {
        var sheet = new TilesetSheet(name: "sheet", tilesX: 3, tilesY: 2);
        using var block = new Bitmap(width: 16, height: 16);
        using (var g = Graphics.FromImage(block)) g.Clear(Color.Red);
        sheet.SelectAt(pixelX: 16, pixelY: 0);
        TileCommands.Insert(sheet: sheet, artwork: block);
        TileCommands.SetMetadata(sheet: sheet, x: 1, y: 0, type: "solid", tags: ["a"]);
        return sheet;
    }

    [Fact]
    public void SavesPngWithAlphaAndSidecarThatReopens()
    {
        using var sheet = NewSheetWithBlock();
        TileCommands.Save(sheet, PngPath);
        using var reopened = TileCommands.Load(PngPath);
        Assert.Equal(expected: (3, 2), actual: (reopened.TilesX, reopened.TilesY));
        Assert.Equal(expected: 0, actual: reopened.Image.GetPixel(x: 0, y: 0).A);
        Assert.Equal(expected: Color.Red.ToArgb(), actual: reopened.Image.GetPixel(x: 20, y: 5).ToArgb());
        Assert.Equal(expected: "solid", actual: reopened.TypeAt(x: 1, y: 0));
        Assert.Equal(expected: ["a"], actual: reopened.TagsAt(x: 1, y: 0));
        Assert.Null(reopened.MetadataAt(x: 0, y: 0));
    }

    [Fact]
    public void SavingAnOpenedSheetUpdatesTheSamePairAndKeepsUnrelatedEntries()
    {
        using (var sheet = NewSheetWithBlock()) TileCommands.Save(sheet, PngPath);
        File.WriteAllText(JsonPath, contents: """{"BC":{"type":"water","tags":[]},"extra":5}""");
        using (var opened = TileCommands.Load(PngPath))
        {
            TileCommands.SetMetadata(sheet: opened, x: 0, y: 0, type: "platform", tags: []);
            TileCommands.Save(sheet: opened, pngPath: opened.PngPath!);
        }
        using var again = TileCommands.Load(PngPath);
        Assert.Equal(expected: "platform", actual: again.TypeAt(x: 0, y: 0));
        Assert.Equal(expected: "water", actual: again.TypeAt(x: 2, y: 1));
        Assert.Equal(expected: 5, actual: (int?)JsonNode.Parse(File.ReadAllText(JsonPath))?["extra"]);
        Assert.Equal(expected: 2, actual: Directory.GetFiles(dir).Length);
    }

    [Fact]
    public void WriteFailureLeavesOldPairIntactAndRetrySucceeds()
    {
        using var sheet = NewSheetWithBlock();
        TileCommands.Save(sheet, PngPath);
        var oldPng = File.ReadAllBytes(PngPath);
        File.Delete(JsonPath);
        Directory.CreateDirectory(JsonPath); // blocks the sidecar write
        File.WriteAllText(Path.Combine(JsonPath, path2: "x"), contents: "x");
        TileCommands.SetMetadata(sheet: sheet, x: 0, y: 1, type: "water", tags: []);
        Assert.ThrowsAny<Exception>(() => TileCommands.Save(sheet, PngPath));
        Assert.Equal(expected: oldPng, actual: File.ReadAllBytes(PngPath));
        Assert.Equal(expected: 2, actual: Directory.GetFileSystemEntries(dir).Length);

        Directory.Delete(path: JsonPath, recursive: true);
        TileCommands.Save(sheet, PngPath);
        using var reopened = TileCommands.Load(PngPath);
        Assert.Equal(expected: "water", actual: reopened.TypeAt(x: 0, y: 1));
    }
}
