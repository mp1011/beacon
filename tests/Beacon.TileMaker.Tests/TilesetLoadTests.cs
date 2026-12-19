using Beacon.TileMaker;
using Xunit;

namespace Beacon.TileMaker.Tests;

public class TilesetLoadTests : IDisposable
{
    private readonly string dir = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: dir, recursive: true);

    private string WriteSheet(string name, bool withJson)
    {
        var path = Path.Combine(dir, name + ".pixels.png");
        using (var bmp = new Bitmap(width: 48, height: 32))
        {
            bmp.SetPixel(x: 0, y: 0, Color.Red);
            bmp.SetPixel(x: 47, y: 0, Color.Green);
            bmp.SetPixel(x: 0, y: 31, Color.Blue);
            bmp.SetPixel(x: 47, y: 31, Color.White);
            bmp.Save(filename: path);
        }
        if (withJson)
        {
            var json = """{"AA":{"type":"solid","tags":["x"]},"BC":{"type":"water","tags":[]}}""";
            File.WriteAllText(Path.Combine(dir, name + ".pixels.json"), contents: json);
        }
        return path;
    }

    [Fact]
    public void LoadsDimensionsPixelsAndMetadataByKey()
    {
        using var sheet = TilesetSheet.Load(WriteSheet(name: "rock", withJson: true));
        Assert.Equal(expected: "rock.pixels", actual: sheet.Name);
        Assert.Equal(expected: (3, 2), actual: (sheet.TilesX, sheet.TilesY));
        Assert.Equal(expected: Color.Red.ToArgb(), actual: sheet.Image.GetPixel(x: 0, y: 0).ToArgb());
        Assert.Equal(expected: Color.Green.ToArgb(), actual: sheet.Image.GetPixel(x: 47, y: 0).ToArgb());
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: sheet.Image.GetPixel(x: 0, y: 31).ToArgb());
        Assert.Equal(expected: Color.White.ToArgb(), actual: sheet.Image.GetPixel(x: 47, y: 31).ToArgb());
        Assert.Equal(expected: "solid", actual: (string?)sheet.MetadataAt(x: 0, y: 0)?["type"]);
        Assert.Equal(expected: "water", actual: (string?)sheet.MetadataAt(x: 2, y: 1)?["type"]);
        Assert.Null(sheet.MetadataAt(x: 1, y: 0));
    }

    [Fact]
    public void PngWithoutSidecarOpensWithEmptyMetadata()
    {
        using var sheet = TilesetSheet.Load(WriteSheet(name: "solo", withJson: false));
        Assert.Equal(expected: (3, 2), actual: (sheet.TilesX, sheet.TilesY));
        Assert.Null(sheet.MetadataAt(x: 0, y: 0));
    }

    [Fact]
    public void UnreadablePngThrowsAndLeavesNothingOpen()
    {
        var path = Path.Combine(dir, path2: "bad.png");
        File.WriteAllText(path, contents: "not a png");
        Assert.ThrowsAny<Exception>(() => TilesetSheet.Load(path));
    }

    [Fact]
    public void NonMultipleOfCellSizeIsRejected()
    {
        var path = Path.Combine(dir, path2: "odd.png");
        using (var bmp = new Bitmap(width: 20, height: 16)) bmp.Save(filename: path);
        Assert.Throws<InvalidDataException>(() => TilesetSheet.Load(path));
    }

    [Fact]
    public void MalformedSidecarIsRejected()
    {
        var path = WriteSheet(name: "m", withJson: false);
        File.WriteAllText(Path.Combine(dir, path2: "m.pixels.json"), contents: "{ nope");
        Assert.ThrowsAny<Exception>(() => TilesetSheet.Load(path));
    }

    [Theory]
    [InlineData(0, 0, "AA")]
    [InlineData(7, 0, "AH")]
    [InlineData(0, 1, "BA")]
    [InlineData(2, 1, "BC")]
    public void TileKeyIsRowLetterThenColumnLetter(int x, int y, string key) =>
        Assert.Equal(expected: key, actual: TilesetSheet.TileKey(x, y));
}
