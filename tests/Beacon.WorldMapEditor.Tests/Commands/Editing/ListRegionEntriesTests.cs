namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ListRegionEntriesTests
{
    private static EditorState State(EditorMode mode)
    {
        var state = new EditorState { Mode = mode };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        state.Regions.Add(TestEditing.Region(name: "same", x: 50, y: 0));
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "same",
                Bounds: new Rectangle(x: 0, y: 0, width: 5, height: 5),
                Layer: new SecondaryLayer()
            )
        );
        return state;
    }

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
    public void OtherModesListOnlyTheirOwn(EditorMode mode, int count, bool secondary)
    {
        var entries = new ListRegionEntries().Execute(State(mode)).Entries;

        Assert.Equal(expected: count, actual: entries.Count);
        Assert.All(collection: entries, action: entry => Assert.Equal(expected: secondary, actual: entry.Secondary));
    }
}
