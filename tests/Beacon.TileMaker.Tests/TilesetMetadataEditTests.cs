
namespace Beacon.TileMaker.Tests;

public class TilesetMetadataEditTests : IDisposable
{
    private readonly string dir = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: dir, recursive: true);

    private TilesetSheet Load(string json)
    {
        var path = Path.Combine(dir, "t.pixels.png");
        using (var bmp = new Bitmap(width: 48, height: 32)) bmp.Save(filename: path);
        File.WriteAllText(Path.Combine(dir, "t.pixels.json"), contents: json);
        return TileCommands.Load(path);
    }

    [Fact]
    public void EditChangesOnlyTheSelectedEntryAndKeepsOtherFields()
    {
        using var sheet = Load("""{"AA":{"type":"solid","tags":[],"extra":5},"AB":{"type":"water","tags":["w"]}}""");
        TileCommands.SetMetadata(sheet: sheet, x: 0, y: 0, type: "platform", tags: ["a", " b "]);
        Assert.Equal(expected: "platform", actual: sheet.TypeAt(x: 0, y: 0));
        Assert.Equal(expected: ["a", "b"], actual: sheet.TagsAt(x: 0, y: 0));
        Assert.Equal(expected: 5, actual: (int?)sheet.MetadataAt(x: 0, y: 0)?["extra"]);
        Assert.Equal(expected: "water", actual: sheet.TypeAt(x: 1, y: 0));
        Assert.Equal(expected: ["w"], actual: sheet.TagsAt(x: 1, y: 0));
    }

    [Fact]
    public void CellWithoutEntryGetsOne()
    {
        using var sheet = Load("{}");
        Assert.Null(sheet.TypeAt(x: 2, y: 1));
        TileCommands.SetMetadata(sheet: sheet, x: 2, y: 1, type: "solid", tags: ["t"]);
        Assert.Equal(expected: "solid", actual: sheet.TypeAt(x: 2, y: 1));
        Assert.Equal(expected: ["t"], actual: sheet.TagsAt(x: 2, y: 1));
    }

    [Fact]
    public void BlankTypeOrOutOfRangeCellIsRejectedWithoutChange()
    {
        using var sheet = Load("""{"AA":{"type":"solid","tags":[]}}""");
        Assert.Throws<ArgumentException>(() => TileCommands.SetMetadata(sheet: sheet, x: 0, y: 0, type: " ", tags: []));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => TileCommands.SetMetadata(sheet: sheet, x: 9, y: 0, type: "solid", tags: [])
        );
        Assert.Equal(expected: "solid", actual: sheet.TypeAt(x: 0, y: 0));
    }
}
