namespace Beacon.RegionEditor.Tests.Commands.Files;

public class SaveRegionDocumentTests
{
    [Fact]
    public void WritesTheFormattedDocumentAndClearsDirty()
    {
        using var folder = new TestSheets.TempDirectory();
        var path = folder.File("a.json");
        var state = new EditorState
        {
            Document = new RegionDocument(path, regions: [new NamedRegion(Name: "a", Rect: TestSheets.First)]),
            Dirty = true,
        };

        new SaveRegionDocument(new FormatRegionJson()).Execute(state);

        Assert.Equal(expected: new FormatRegionJson().Execute(state.Document), actual: File.ReadAllText(path));
        Assert.False(state.Dirty);
    }
}
