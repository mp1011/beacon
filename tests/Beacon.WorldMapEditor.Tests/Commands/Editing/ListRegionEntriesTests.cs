namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ListRegionEntriesTests
{
    private static EditorState State(EditorMode mode) => TestEditing.MainAndSameNamedSecondary(mode);

    [Fact]
    public void TilesModeListsMainThenSecondaryAndTellsEqualNamesApart()
    {
        var entries = new ListRegionEntries().Execute(State(EditorMode.Tiles)).Entries;

        Assert.Equal(expected: [false, false, true], actual: entries.Select(entry => entry.Secondary));
        Assert.NotEqual(expected: entries[1].Label, actual: entries[2].Label);
    }

    [Theory]
    [InlineData(EditorMode.Regions, 2, false)]
    [InlineData(EditorMode.SecondaryRegions, 1, true)]
    [InlineData(EditorMode.ObjectPlacement, 2, false)]
    public void OtherModesListOnlyTheirOwn(EditorMode mode, int count, bool secondary)
    {
        var entries = new ListRegionEntries().Execute(State(mode)).Entries;

        Assert.Equal(expected: count, actual: entries.Count);
        Assert.All(collection: entries, action: entry => Assert.Equal(expected: secondary, actual: entry.Secondary));
    }
}
