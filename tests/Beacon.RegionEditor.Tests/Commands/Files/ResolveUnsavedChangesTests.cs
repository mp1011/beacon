namespace Beacon.RegionEditor.Tests.Commands.Files;

public class ResolveUnsavedChangesTests
{
    private readonly ResolveUnsavedChanges _resolve = new(new SaveRegionDocument(new FormatRegionJson()));

    [Fact]
    public void DoesNotAskWithoutChanges() =>
        Assert.True(_resolve.Execute(TestSheets.State(), ask: () => throw new InvalidOperationException("asked")));

    [Theory]
    [InlineData(UnsavedChoice.Save, true, true)]
    [InlineData(UnsavedChoice.Discard, true, false)]
    [InlineData(UnsavedChoice.Cancel, false, false)]
    public void DoesWhatIsChosen(UnsavedChoice choice, bool proceed, bool saved)
    {
        using var folder = new TestSheets.TempDirectory();
        var path = folder.File("a.json");
        var state = new EditorState { Document = new RegionDocument(path, regions: []), Dirty = true };

        Assert.Equal(expected: proceed, actual: _resolve.Execute(state, ask: () => choice));
        Assert.Equal(expected: saved, actual: File.Exists(path));
    }
}
