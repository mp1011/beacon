namespace Beacon.RegionEditor.Tests.Commands.Files;

public class OpenRegionDocumentTests
{
    [Fact]
    public void ReadsRegionsInFileOrderAndResetsTheEditor()
    {
        using var folder = new TestSheets.TempDirectory();
        var path = folder.File(name: "a.json", text: """{ "regions": { "zed": "1,2,3,4", "abc": "5,6,7,8" } }""");
        var state = TestSheets.State(selected: 1);
        state.Dirty = true;

        new OpenRegionDocument().Execute(state, jsonPath: path, imageSize: new Size(width: 20, height: 30));

        Assert.Equal(expected: ["zed", "abc"], actual: state.Document.Regions.Select(region => region.Name));
        Assert.Equal(expected: new PixelRect(X: 5, Y: 6, Width: 7, Height: 8), actual: state.Document.Regions[1].Rect);
        Assert.Equal(expected: path, actual: state.Document.Path);
        Assert.Equal(expected: new Size(width: 20, height: 30), actual: state.ImageSize);
        Assert.Equal(expected: -1, actual: state.SelectedIndex);
        Assert.False(state.Dirty);
    }

    [Theory]
    [InlineData("""{ "regions": {}, "duration": 4 }""")]
    [InlineData("""{ "animations": {} }""")]
    [InlineData("""{ "regions": { "a": "1,2,0,4" } }""")]
    public void RefusesAFileItCouldNotSaveBack(string json)
    {
        using var folder = new TestSheets.TempDirectory();
        var path = folder.File(name: "a.json", text: json);
        var state = TestSheets.State();
        var before = state.Document;

        Assert.Throws<FormatException>(
            () => new OpenRegionDocument().Execute(state, jsonPath: path, imageSize: new Size(width: 8, height: 8))
        );
        Assert.Same(expected: before, actual: state.Document);
    }
}
