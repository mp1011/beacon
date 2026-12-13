namespace Beacon.RegionEditor.Tests.Commands.Files;

public class OpenRegionSheetTests
{
    private readonly SheetImage _sheet = new();

    private OpenRegionSheet Open() => new(new OpenRegionDocument(), _sheet);

    [Fact]
    public void OpensTheJsonWithTheImageBesideIt()
    {
        using var folder = new TestSheets.TempDirectory();
        var path = folder.File(name: "a.pixels.json", text: """{ "regions": { "a": "1,2,3,4" } }""");
        using (var image = new Bitmap(width: 12, height: 9))
        {
            image.Save(filename: folder.File("a.pixels.png"), format: ImageFormat.Png);
        }

        var state = new EditorState();
        Open().Execute(state, jsonPath: path);

        Assert.Equal(expected: new Size(width: 12, height: 9), actual: state.ImageSize);
        Assert.Equal(expected: new Size(width: 12, height: 9), actual: _sheet.Image!.Size);
        Assert.Single(state.Document.Regions);
        _sheet.Dispose();
    }

    [Fact]
    public void KeepsTheOpenSheetWithoutAnImage()
    {
        using var folder = new TestSheets.TempDirectory();
        var path = folder.File(name: "a.json", text: """{ "regions": {} }""");
        var state = TestSheets.State();
        var before = state.Document;

        Assert.Throws<FileNotFoundException>(() => Open().Execute(state, jsonPath: path));
        Assert.Same(expected: before, actual: state.Document);
        Assert.Null(_sheet.Image);
    }
}
